using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows;
using WPF_SERVER.Data;
using WPF_SERVER.Models;

namespace WPF_SERVER.Services
{
    public class BookService_DuyTuan
    {
        private readonly LibraryContext _context;
        private readonly JsonSerializerOptions _options;

        private readonly Action<string>? _logger;

        public BookService_DuyTuan(LibraryContext context, Action<string>? logger = null)
        {
            _context = context;
            _logger = logger;
            _options = new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.IgnoreCycles,
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                MaxDepth = 128
            };
        }

        private object MapBorrowCard(BorrowCard borrow)
        {
            var card = borrow.Card;
            var user = card?.User;
            var bookCopy = borrow.BookCopy;
            var book = bookCopy?.Book;
            var category = book?.Category;

            var bookDto = book == null ? null : new
            {
                book.BookID,
                book.Title,
                book.Author,
                book.Publisher,
                book.YearPublished,
                book.CategoryID,
                book.Quantity,
                book.Description,
                book.ImagePath,
                Category = category == null ? null : new
                {
                    category.CategoryID,
                    category.CategoryName,
                    category.ImagePath
                }
            };

            return new
            {
                borrow.BorrowID,
                borrow.CardID,
                CopyID = borrow.CopyID == 0 ? (int?)null : borrow.CopyID,
                BookID = bookDto?.BookID,
                borrow.BorrowDate,
                borrow.DueDate,
                borrow.ReturnDate,
                borrow.Status,
                Card = card == null ? null : new
                {
                    card.CardID,
                    card.UserID,
                    IssueDate = card.IssueDate,
                    ExpiryDate = card.ExpiryDate,
                    card.Status,
                    User = user == null ? null : new
                    {
                        user.UserID,
                        user.FullName,
                        user.Email,
                        user.Phone,
                        user.Address,
                        user.RoleID,
                        user.CreatedAt
                    }
                },
                BookCopy = bookCopy == null ? null : new
                {
                    bookCopy.CopyID,
                    bookCopy.BookID,
                    bookCopy.Barcode,
                    bookCopy.Status,
                    bookCopy.Location,
                    bookCopy.CreatedAt,
                    Book = bookDto
                },
                Book = bookCopy == null ? bookDto : null
            };
        }

        public string ProcessRequest(string request)
        {
            try
            {
                _logger?.Invoke($"🟢 Xử lý request: {request}");

                // -------------------------
                // BOOKS / CATEGORIES CRUD
                // -------------------------
                if (request.StartsWith("GET_ALL_BOOKS", StringComparison.OrdinalIgnoreCase))
                {
                    var list = _context.Books.Include(b => b.Category).ToList();
                    _logger?.Invoke($"📚 Trả về {list.Count} sách");
                    return JsonSerializer.Serialize(list, _options);
                }

                if (request.StartsWith("GET_BOOK:", StringComparison.OrdinalIgnoreCase))
                {
                    int id = int.Parse(request.Split(':')[1]);
                    var book = _context.Books.Include(b => b.Category).FirstOrDefault(b => b.BookID == id);
                    return book == null ? "NOT_FOUND" : JsonSerializer.Serialize(book, _options);
                }

                if (request.StartsWith("SEARCH_BOOKS:", StringComparison.OrdinalIgnoreCase))
                {
                    var q = request["SEARCH_BOOKS:".Length..].Trim();
                    var list = _context.Books
                        .Include(b => b.Category)
                        .Where(b =>
                            (!string.IsNullOrEmpty(b.Title) && EF.Functions.Like(b.Title, $"%{q}%")) ||
                            (!string.IsNullOrEmpty(b.Author) && EF.Functions.Like(b.Author, $"%{q}%")) ||
                            (!string.IsNullOrEmpty(b.Publisher) && EF.Functions.Like(b.Publisher, $"%{q}%"))
                        )
                        .ToList();
                    return JsonSerializer.Serialize(list, _options);
                }

                if (request.StartsWith("ADD_BOOK:", StringComparison.OrdinalIgnoreCase))
                {
                    // BẮT BUỘC: Sử dụng Transaction. 
                    // Nếu việc tạo BookCopies thất bại, cuốn sách vừa tạo cũng sẽ bị rollback (hủy).
                    using (var transaction = _context.Database.BeginTransaction())
                    {
                        try
                        {
                            var json = request["ADD_BOOK:".Length..];
                            var book = JsonSerializer.Deserialize<Book>(json);

                            // Lấy thời gian tạo. Dùng chung cho cả sách và các bản sao.
                            var creationTime = DateTime.Now;
                            // book.CreatedAt = creationTime; // Bạn cũng có thể set cho sách nếu model Book có

                            // --- BƯỚC 1: Thêm Sách ---
                            _context.Books.Add(book);

                            // --- BƯỚC 2: Lưu Sách để lấy BookID ---
                            // Phải SaveChanges() ở đây để Entity Framework/DB tạo ra BookID
                            _context.SaveChanges();

                            // 'book.BookID' bây giờ đã có ID của cuốn sách vừa tạo

                            // --- BƯỚC 3: Tạo các bản sao (BookCopies) ---
                            var newCopiesList = new List<BookCopy>();
                            for (int i = 0; i < book.Quantity; i++)
                            {
                                var newCopy = new BookCopy
                                {
                                    BookID = book.BookID, // Dùng BookID vừa lấy được
                                    Status = "Available",
                                    CreatedAt = creationTime,
                                    // Đặt barcode tạm. 
                                    // Bắt buộc phải có giá trị, không thể để trống.
                                    Barcode = $"TEMP-{i}"
                                };
                                newCopiesList.Add(newCopy);
                            }

                            // Thêm tất cả bản sao vào context
                            _context.BookCopies.AddRange(newCopiesList);

                            // --- BƯỚC 4: Lưu các bản sao để lấy CopyID ---
                            _context.SaveChanges();

                            // 'newCopiesList' bây giờ đã chứa các 'BookCopy' với 'CopyID' được gán.

                            // --- BƯỚC 5: Cập nhật Barcode theo đúng yêu cầu (BC-0 + CopyID) ---
                            foreach (var copy in newCopiesList)
                            {
                                copy.Barcode = $"BC-0{copy.CopyID}";
                            }

                            // --- BƯỚC 6: Lưu lại thay đổi Barcode ---
                            _context.SaveChanges();

                            // --- BƯỚC 7: Hoàn tất Transaction ---
                            // Nếu tất cả các bước trên thành công, xác nhận thay đổi
                            transaction.Commit();

                            _logger?.Invoke($"✅ Thêm sách mới: {book?.Title} và {book.Quantity} bản sao.");
                            return "OK";
                        }
                        catch (Exception ex)
                        {
                            // Nếu có bất kỳ lỗi nào ở 6 bước trên, HỦY BỎ toàn bộ
                            transaction.Rollback();
                            _logger?.Invoke($"❌ LỖI Thêm sách: {ex.Message}");
                            return $"ERROR: {ex.Message}";
                        }
                    }
                }

                if (request.StartsWith("UPDATE_BOOK:", StringComparison.OrdinalIgnoreCase))
                {
                    var json = request["UPDATE_BOOK:".Length..];
                    var incoming = JsonSerializer.Deserialize<Book>(json);
                    if (incoming == null) return "ERROR: invalid payload";

                    var existing = _context.Books.Find(incoming.BookID);
                    if (existing == null) return "NOT_FOUND";

                    // map chỉ các thuộc tính cho phép cập nhật
                    existing.Title = incoming.Title;
                    existing.Author = incoming.Author;
                    existing.Publisher = incoming.Publisher;
                    existing.YearPublished = incoming.YearPublished;
                    existing.CategoryID = incoming.CategoryID;
                    existing.Quantity = incoming.Quantity;
                    existing.Description = incoming.Description;
                    existing.ImagePath = incoming.ImagePath;

                    _context.SaveChanges();
                    _logger?.Invoke($"✏️ Cập nhật sách: {existing.BookID}");
                    return "OK";
                }

                // Xử lý yêu cầu lấy danh sách các bản sao (BookCopies) của một cuốn sách (theo BookID)
                if (request.StartsWith("GET_BOOKCOPIES:", StringComparison.OrdinalIgnoreCase))
                {
                    try
                    {
                        // 1. Tách phần BookID (dạng số) ra khỏi lệnh
                        var bookIdString = request["GET_BOOKCOPIES:".Length..].Trim();

                        // 2. Chuyển đổi ID từ string sang int (số nguyên)
                        if (!int.TryParse(bookIdString, out int bookId))
                        {
                            // Trả về lỗi nếu client gửi ID không phải là số (ví dụ: "GET_BOOKCOPIES:abc")
                            return "ERROR: Invalid BookID format. Must be a number.";
                        }

                        // 3. Truy vấn CSDL để lấy danh sách BookCopies
                        // Chỉ lấy các bản sao khớp với BookID
                        var copies = _context.BookCopies
                                             .Where(c => c.BookID == bookId)
                                             .OrderBy(c => c.CopyID) // Sắp xếp theo ID bản sao cho nhất quán
                                             .ToList();

                        // 4. Trả về danh sách (JSON).
                        // Nếu sách này không có bản sao nào, server sẽ trả về "[]" (một mảng rỗng),
                        // điều này là hoàn toàn chính xác và không phải là lỗi.

                        // (Giả định _options của bạn đã có ReferenceHandler.IgnoreCycles)
                        return JsonSerializer.Serialize(copies, _options);
                    }
                    catch (Exception ex)
                    {
                        _logger?.Invoke($"❌ LỖI khi xử lý GET_BOOKCOPIES (ID: {request}): {ex.Message}");
                        return $"ERROR: {ex.Message}";
                    }
                }

                if (request.StartsWith("DELETE_BOOK:", StringComparison.OrdinalIgnoreCase))
                {
                    int id = int.Parse(request.Split(':')[1]);
                    var book = _context.Books
                        .Include(b => b.BookCopies)
                        .ThenInclude(bc => bc.BorrowCards)
                        .FirstOrDefault(b => b.BookID == id);
                    if (book == null) return "NOT_FOUND";
                    
                    // Kiểm tra xem có BookCopy nào đang được mượn không (ReturnDate == null)
                    bool hasActiveBorrows = book.BookCopies
                        .Any(bc => bc.BorrowCards.Any(borrow => borrow.ReturnDate == null));
                    
                    if (hasActiveBorrows)
                    {
                        _logger?.Invoke($"❌ Không thể xóa sách ID={id}: Sách đang được mượn");
                        return "ERROR: Không thể xóa sách này vì sách đang được mượn. Vui lòng đợi người dùng trả sách trước khi xóa.";
                    }
                    
                    _context.Books.Remove(book);
                    _context.SaveChanges();
                    _logger?.Invoke($"🗑️ Xóa sách ID={id}");
                    return "OK";
                }

                // -------------------------
                // CATEGORY MANAGEMENT
                // -------------------------
                if (request.StartsWith("GET_ALL_CATEGORIES", StringComparison.OrdinalIgnoreCase))
                {
                    var categories = _context.Categories.ToList();
                    return JsonSerializer.Serialize(categories, _options);
                }

                if (request.StartsWith("ADD_CATEGORY:", StringComparison.OrdinalIgnoreCase))
                {
                    var json = request["ADD_CATEGORY:".Length..];
                    var cat = JsonSerializer.Deserialize<Category>(json);
                    _context.Categories.Add(cat);
                    _context.SaveChanges();
                    _logger?.Invoke($"✅ Thêm thể loại: {cat?.CategoryName}");
                    return "OK";
                }

                if (request.StartsWith("UPDATE_CATEGORY:", StringComparison.OrdinalIgnoreCase))
                {
                    var json = request["UPDATE_CATEGORY:".Length..];
                    var incoming = JsonSerializer.Deserialize<Category>(json);
                    if (incoming == null) return "ERROR: invalid payload";

                    var existing = _context.Categories.Find(incoming.CategoryID);
                    if (existing == null) return "NOT_FOUND";

                    existing.CategoryName = incoming.CategoryName;
                    existing.ImagePath = incoming.ImagePath;

                    _context.SaveChanges();
                    _logger?.Invoke($"✏️ Cập nhật thể loại: {existing.CategoryID}");
                    return "OK";
                }

                if (request.StartsWith("DELETE_CATEGORY:", StringComparison.OrdinalIgnoreCase))
                {
                    int id = int.Parse(request.Split(':')[1]);
                    var cat = _context.Categories.FirstOrDefault(c => c.CategoryID == id);
                    if (cat == null) return "NOT_FOUND";
                    _context.Categories.Remove(cat);
                    _context.SaveChanges();
                    _logger?.Invoke($"🗑️ Xóa thể loại ID={id}");
                    return "OK";
                }

                // Xử lý yêu cầu lấy thông tin thẻ bằng CardID
                if (request.StartsWith("GET_CARD:", StringComparison.OrdinalIgnoreCase))
                {
                    try
                    {
                        // 1. Tách phần ID (dạng số) ra khỏi lệnh
                        var cardIdString = request["GET_CARD:".Length..].Trim();

                        // 2. Chuyển đổi ID từ string sang int (số nguyên)
                        if (!int.TryParse(cardIdString, out int cardId))
                        {
                            // Trả về lỗi nếu client gửi ID không phải là số (ví dụ: "GET_CARD:abc")
                            return "ERROR: Invalid CardID format. Must be a number.";
                        }

                        // 3. Tìm thẻ (Card) trong CSDL bằng ID
                        // Dùng .Include(c => c.User) để lấy kèm thông tin User (chủ thẻ)
                        var card = _context.Cards
                                           .Include(c => c.User)
                                           .FirstOrDefault(c => c.CardID == cardId);

                        // 4. Xử lý nếu không tìm thấy thẻ
                        if (card == null)
                        {
                            return $"ERROR: Card not found with ID: {cardId}";
                        }

                        // 5. Thành công: Trả về đối tượng Card (và User) dưới dạng JSON
                        // QUAN TRỌNG: Hãy đảm bảo _options của bạn đã có
                        // ReferenceHandler.IgnoreCycles như chúng ta đã nói,
                        // vì .Include(c => c.User) có thể gây ra lỗi vòng lặp JSON.
                        return JsonSerializer.Serialize(card, _options);
                    }
                    catch (Exception ex)
                    {
                        _logger?.Invoke($"❌ LỖI khi xử lý GET_CARD (ID: {request}): {ex.Message}");
                        return $"ERROR: {ex.Message}";
                    }
                }

                // ==========================
                // CARD MANAGEMENT (Librarian)
                // ==========================
                if (request.StartsWith("GET_CARDS", StringComparison.OrdinalIgnoreCase))
                {
                    // Return all cards with attached user info
                    var cards = _context.Cards
                        .Include(c => c.User)
                        .OrderBy(c => c.CardID)
                        .ToList();
                    return JsonSerializer.Serialize(cards, _options);
                }

                if (request.StartsWith("APPROVE_CARD:", StringComparison.OrdinalIgnoreCase))
                {
                    var idStr = request.Split(':')[1];
                    if (!int.TryParse(idStr, out int cardId)) return "ERROR: Invalid CardID";
                    var card = _context.Cards.FirstOrDefault(c => c.CardID == cardId);
                    if (card == null) return "NOT_FOUND";
                    if (!string.Equals(card.Status, "Requested", StringComparison.OrdinalIgnoreCase))
                        return $"ERROR: Card {cardId} is not in Requested state";

                    card.Status = "Active";
                    if (card.IssueDate == default) card.IssueDate = DateTime.Now;
                    if (card.ExpiryDate == default || card.ExpiryDate <= DateTime.Now)
                        card.ExpiryDate = DateTime.Now.AddYears(1);

                    _context.SaveChanges();
                    _logger?.Invoke($"✅ Approve CardID={cardId} -> Active, Expiry={card.ExpiryDate:yyyy-MM-dd}");
                    return "OK";
                }

                if (request.StartsWith("REJECT_CARD:", StringComparison.OrdinalIgnoreCase))
                {
                    // format: REJECT_CARD:<CardID>[:<reason>]
                    var parts = request.Split(':', 3);
                    if (parts.Length < 2) return "ERROR: Missing CardID";
                    if (!int.TryParse(parts[1], out int cardId)) return "ERROR: Invalid CardID";
                    var reason = parts.Length >= 3 ? parts[2] : string.Empty;

                    var card = _context.Cards.FirstOrDefault(c => c.CardID == cardId);
                    if (card == null) return "NOT_FOUND";
                    if (!string.Equals(card.Status, "Requested", StringComparison.OrdinalIgnoreCase))
                        return $"ERROR: Card {cardId} is not in Requested state";

                    // NOTE: Card.Status is limited to 20 chars in the model.
                    // To avoid DB errors, we store only "Rejected" and log the reason.
                    card.Status = "Rejected";
                    _context.SaveChanges();
                    if (!string.IsNullOrWhiteSpace(reason))
                        _logger?.Invoke($"❌ Reject CardID={cardId} | Reason: {reason}");
                    else
                        _logger?.Invoke($"❌ Reject CardID={cardId}");
                    return "OK";
                }

                if (request.StartsWith("MARK_CARD_EXPIRED:", StringComparison.OrdinalIgnoreCase))
                {
                    var idStr = request.Split(':')[1];
                    if (!int.TryParse(idStr, out int cardId)) return "ERROR: Invalid CardID";
                    var card = _context.Cards.FirstOrDefault(c => c.CardID == cardId);
                    if (card == null) return "NOT_FOUND";
                    if (!string.Equals(card.Status, "Active", StringComparison.OrdinalIgnoreCase))
                        return $"ERROR: Card {cardId} is not Active";
                    if (DateTime.Now <= card.ExpiryDate)
                        return $"ERROR: Card {cardId} has not passed ExpiryDate";

                    card.Status = "Expired";
                    _context.SaveChanges();
                    _logger?.Invoke($"⚠️ Mark expired CardID={cardId}");
                    return "OK";
                }

                // -------------------------
                // BORROW FLOW (request -> approve/deny -> return)
                // - ADD_BORROWCARD: client submits cart (BookID or CopyID)
                //   Server will create BorrowCard with Status = "Pending"
                //   and reserve a copy by setting BookCopy.Status = "Reserved"
                // - GET_BORROW_REQUESTS: list all requests (changed to return all statuses)
                // - APPROVE_BORROW:<BorrowID> : set Status="Borrowed", BorrowDate=Now, DueDate=Now+14, BookCopy.Status="Borrowed"
                // - DENY_BORROW:<BorrowID>:<reason> : set Status="Denied|reason", release reserved copy back to "Available"
                // - CONFIRM_RETURN:<BorrowID>:<newCopyStatus> : set ReturnDate=Now, Status="Returned", set copy status accordingly (Available/Damaged/Lost)
                // - GET_BORROW_HISTORY_ALL : return all borrow records (for history)
                // - GET_STATS : return simple statistics
                // -------------------------

                if (request.StartsWith("ADD_BORROWCARD:", StringComparison.OrdinalIgnoreCase))
                {
                    try
                    {
                        var json = request["ADD_BORROWCARD:".Length..];
                        var cartItems = JsonSerializer.Deserialize<List<Dictionary<string, object>>>(json);

                        int addedCount = 0;
                        foreach (var item in cartItems)
                        {
                            int copyId = 0;
                            if (item.ContainsKey("CopyID") || item.ContainsKey("copyid"))
                            {
                                copyId = Convert.ToInt32(item.ContainsKey("CopyID") ? item["CopyID"] : item["copyid"]);
                                // verify copy exists and is Available
                                var copy = _context.BookCopies.FirstOrDefault(c => c.CopyID == copyId);
                                if (copy == null) return $"ERROR: CopyID {copyId} NOT_FOUND";
                                if (!string.Equals(copy.Status, "Available", StringComparison.OrdinalIgnoreCase))
                                    return $"ERROR: CopyID {copyId} NOT_AVAILABLE";

                                // reserve it for this request
                                copy.Status = "Reserved";
                                var borrow = new BorrowCard
                                {
                                    CopyID = copyId,
                                    CardID = 1,
                                    BorrowDate = DateTime.MinValue, // not yet borrowed
                                    DueDate = DateTime.MinValue,
                                    Status = "Pending"
                                };
                                _context.BorrowCards.Add(borrow);
                            }
                            else if (item.ContainsKey("BookID") || item.ContainsKey("bookid"))
                            {
                                int bookId = Convert.ToInt32(item.ContainsKey("BookID") ? item["BookID"] : item["bookid"]);
                                // tìm 1 bản thể còn Available
                                var availableCopy = _context.BookCopies
                                    .FirstOrDefault(c => c.BookID == bookId && c.Status == "Available");
                                if (availableCopy == null)
                                    return $"ERROR: No available copy for BookID {bookId}";

                                // reserve the copy
                                availableCopy.Status = "Reserved";
                                var borrow = new BorrowCard
                                {
                                    CopyID = availableCopy.CopyID,
                                    CardID = 1,
                                    BorrowDate = DateTime.MinValue,
                                    DueDate = DateTime.MinValue,
                                    Status = "Pending"
                                };
                                _context.BorrowCards.Add(borrow);
                            }
                            else
                            {
                                throw new Exception("Missing CopyID or BookID in item.");
                            }

                            addedCount++;
                        }

                        _context.SaveChanges();
                        _logger?.Invoke($"✅ Đã tạo {addedCount} yêu cầu mượn (Reserved copy) và lưu BorrowCard với trạng thái Pending.");
                        return "OK";
                    }
                    catch (Exception ex)
                    {
                        _logger?.Invoke($"❌ Lỗi khi thêm BorrowCard: {ex.Message}");
                        return "ERROR: " + ex.Message;
                    }
                }

                if (request.StartsWith("GET_BORROW_REQUESTS", StringComparison.OrdinalIgnoreCase))
                {
                    // Lấy TẤT CẢ bản ghi trong BorrowCards, bao gồm cả những record có CopyID=NULL
                    try
                    {
                        // Include cả BookCopy và Book (cho trường hợp CopyID=NULL nhưng có BookID)
                        var reqs = _context.BorrowCards
                            .AsNoTracking()
                            .Include(b => b.BookCopy)
                                .ThenInclude(c => c.Book)
                                    .ThenInclude(b => b.Category)
                            .Include(b => b.Card)
                                .ThenInclude(c => c.User)
                            .OrderByDescending(b => b.BorrowID)
                            .ToList();

                        _logger?.Invoke($"📋 Trả về {reqs.Count} yêu cầu mượn từ bảng BorrowCards");

                        // Ghi chú: Model BorrowCard không còn lưu BookID, chỉ lưu CopyID và liên kết qua BookCopy -> Book
                        var nullCopyCount = reqs.Count(b => b.CopyID == 0);
                        if (nullCopyCount > 0)
                        {
                            _logger?.Invoke($"  ⚠️ Tìm thấy {nullCopyCount} record có CopyID = 0");
                        }

                        var dtoList = reqs.Select(MapBorrowCard).ToList();
                        return JsonSerializer.Serialize(dtoList, _options);
                    }
                    catch (Exception ex)
                    {
                        _logger?.Invoke($"❌ Lỗi khi lấy BorrowCards: {ex.Message}");
                        try
                        {
                            // Fallback: thử lại với include đầy đủ
                            var simpleReqs = _context.BorrowCards
                                .AsNoTracking()
                                .Include(b => b.BookCopy)
                                    .ThenInclude(c => c.Book)
                                        .ThenInclude(b => b.Category)
                                .Include(b => b.Card)
                                    .ThenInclude(c => c.User)
                                .OrderByDescending(b => b.BorrowID)
                                .ToList();
                            _logger?.Invoke($"📋 Fallback: Trả về {simpleReqs.Count} yêu cầu");
                            var fallbackDto = simpleReqs.Select(MapBorrowCard).ToList();
                            return JsonSerializer.Serialize(fallbackDto, _options);
                        }
                        catch (Exception fallbackEx)
                        {
                            _logger?.Invoke($"❌ Fallback cũng lỗi: {fallbackEx.Message}");
                            return JsonSerializer.Serialize(new List<object>(), _options);
                        }
                    }
                }



                if (request.StartsWith("APPROVE_BORROW:", StringComparison.OrdinalIgnoreCase))
                {
                    // Formats supported:
                    // APPROVE_BORROW:<BorrowID>
                    // APPROVE_BORROW:<BorrowID>:<CopyID>
                    var parts = request.Split(':');
                    if (parts.Length < 2) return "ERROR: Missing BorrowID";
                    int borrowId = int.Parse(parts[1]);
                    int? providedCopyId = parts.Length >= 3 && int.TryParse(parts[2], out var tmpCid) ? tmpCid : (int?)null;

                    var borrow = _context.BorrowCards.Include(b => b.BookCopy).FirstOrDefault(b => b.BorrowID == borrowId);
                    if (borrow == null) return "NOT_FOUND";
                    if (!string.Equals(borrow.Status, "Pending", StringComparison.OrdinalIgnoreCase))
                        return $"ERROR: BorrowID {borrowId} not in Pending state";

                    // Determine copyId to use
                    int? copyIdToUse = (int?)borrow.CopyID ?? providedCopyId;
                    if (copyIdToUse == null)
                    {
                        return $"ERROR: CopyID required. Provide an available copy for the book.";
                    }

                    // Validate selected copy: must exist and be Available or Reserved
                    var copy = _context.BookCopies.Include(c => c.Book).FirstOrDefault(c => c.CopyID == copyIdToUse.GetValueOrDefault());
                    if (copy == null) return $"ERROR: CopyID {copyIdToUse.GetValueOrDefault()} NOT_FOUND";
                    var isAcceptableStatus = string.Equals(copy.Status, "Available", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(copy.Status, "Reserved", StringComparison.OrdinalIgnoreCase);
                    if (!isAcceptableStatus)
                        return $"ERROR: CopyID {copy.CopyID} not Available/Reserved";

                    // Approve: assign CopyID if missing, set dates and statuses
                    borrow.CopyID = copy.CopyID;
                    borrow.BorrowDate = DateTime.Now;
                    borrow.DueDate = DateTime.Now.AddDays(14);
                    borrow.Status = "Borrowed";

                    copy.Status = "Borrowed";

                    _context.SaveChanges();
                    _logger?.Invoke($"✅ Duyệt BorrowID={borrowId} với CopyID={copy.CopyID}. Copy chuyển sang Borrowed.");
                    return "OK";
                }

                if (request.StartsWith("DENY_BORROW:", StringComparison.OrdinalIgnoreCase))
                {
                    // format: DENY_BORROW:<BorrowID>:<reason>
                    var parts = request.Split(':', 3);
                    if (parts.Length < 3) return "ERROR: Missing reason";
                    int borrowId = int.Parse(parts[1]);
                    var reason = parts[2];

                    var borrow = _context.BorrowCards.Include(b => b.BookCopy).FirstOrDefault(b => b.BorrowID == borrowId);
                    if (borrow == null) return "NOT_FOUND";
                    if (!string.Equals(borrow.Status, "Pending", StringComparison.OrdinalIgnoreCase))
                        return $"ERROR: BorrowID {borrowId} not in Pending state";

                    // release reserved copy (if it was reserved)
                    var copy = borrow.BookCopy ?? _context.BookCopies.FirstOrDefault(c => c.CopyID == borrow.CopyID);
                    if (copy != null && string.Equals(copy.Status, "Reserved", StringComparison.OrdinalIgnoreCase))
                    {
                        copy.Status = "Available";
                    }

                    // store denial reason in Status field (simple approach to avoid schema change)
                    borrow.Status = $"Denied|{reason}";
                    _context.SaveChanges();
                    _logger?.Invoke($"❌ Từ chối BorrowID={borrowId}. Lý do: {reason}");
                    return "OK";
                }

                if (request.StartsWith("CONFIRM_RETURN:", StringComparison.OrdinalIgnoreCase))
                {
                    // format: CONFIRM_RETURN:<BorrowID>:<newCopyStatus>
                    var parts = request.Split(':', 3);
                    if (parts.Length < 3) return "ERROR: Missing parameters";
                    int borrowId = int.Parse(parts[1]);
                    var newCopyStatus = parts[2]; // e.g., "Available", "Damaged", "Lost"

                    var borrow = _context.BorrowCards.Include(b => b.BookCopy).FirstOrDefault(b => b.BorrowID == borrowId);
                    if (borrow == null) return "NOT_FOUND";

                    borrow.ReturnDate = DateTime.Now;
                    borrow.Status = "Returned";

                    var copy = borrow.BookCopy ?? _context.BookCopies.FirstOrDefault(c => c.CopyID == borrow.CopyID);
                    if (copy != null)
                    {
                        // update copy status based on provided newCopyStatus
                        copy.Status = string.IsNullOrWhiteSpace(newCopyStatus) ? "Available" : newCopyStatus;
                    }

                    _context.SaveChanges();
                    _logger?.Invoke($"✅ Xác nhận trả BorrowID={borrowId}. Cập nhật trạng thái bản thể -> {newCopyStatus}");
                    return "OK";
                }

                if (request.StartsWith("GET_BORROW_HISTORY_ALL", StringComparison.OrdinalIgnoreCase))
                {
                    var list = _context.BorrowCards
                        .AsNoTracking()
                        .Include(b => b.BookCopy)
                            .ThenInclude(c => c.Book)
                                .ThenInclude(b => b.Category)
                        .Include(b => b.Card)
                            .ThenInclude(c => c.User)
                        .OrderByDescending(b => b.BorrowDate)
                        .ToList();
                    var dtoList = list.Select(MapBorrowCard).ToList();
                    return JsonSerializer.Serialize(dtoList, _options);
                }

                // Mark a borrow as Overdue when DueDate has passed and current status is Borrowed
                if (request.StartsWith("MARK_OVERDUE:", StringComparison.OrdinalIgnoreCase))
                {
                    var idStr = request.Split(':')[1];
                    if (!int.TryParse(idStr, out int borrowId)) return "ERROR: Invalid BorrowID";
                    var borrow = _context.BorrowCards.FirstOrDefault(b => b.BorrowID == borrowId);
                    if (borrow == null) return "NOT_FOUND";
                    if (!string.Equals(borrow.Status, "Borrowed", StringComparison.OrdinalIgnoreCase))
                        return $"ERROR: BorrowID {borrowId} is not in Borrowed status";
                    if (borrow.DueDate > DateTime.Now)
                        return $"ERROR: BorrowID {borrowId} is not past due";

                    borrow.Status = "Overdue";
                    _context.SaveChanges();
                    _logger?.Invoke($"⚠️ Đánh dấu quá hạn BorrowID={borrowId}");
                    return "OK";
                }

                // Get available copies for a BookID (for approval modal)
                if (request.StartsWith("GET_AVAILABLE_COPIES:", StringComparison.OrdinalIgnoreCase))
                {
                    var idStr = request["GET_AVAILABLE_COPIES:".Length..].Trim();
                    if (!int.TryParse(idStr, out int bookId)) return "ERROR: Invalid BookID";
                    var copies = _context.BookCopies
                        .Where(c => c.BookID == bookId && c.Status == "Available")
                        .OrderBy(c => c.CopyID)
                        .ToList();
                    return JsonSerializer.Serialize(copies, _options);
                }

                if (request.StartsWith("GET_STATS", StringComparison.OrdinalIgnoreCase))
                {
                    var now = DateTime.Now;
                    var borrowed = _context.BorrowCards.Count(b => b.Status == "Borrowed");
                    var returned = _context.BorrowCards.Count(b => b.Status == "Returned");
                    var overdue = _context.BorrowCards.Count(b => b.Status == "Borrowed" && b.DueDate < now);
                    var damaged = _context.BookCopies.Count(c => c.Status == "Damaged");
                    var lost = _context.BookCopies.Count(c => c.Status == "Lost");
                    var totalBooks = _context.Books.Count();

                    var stats = new
                    {
                        TotalBooks = totalBooks,
                        CurrentlyBorrowed = borrowed,
                        Returned = returned,
                        Overdue = overdue,
                        DamagedCopies = damaged,
                        LostCopies = lost
                    };

                    return JsonSerializer.Serialize(stats, _options);
                }

                // -------------------------
                // UPDATE BOOK / COPY STATUS
                // -------------------------
                if (request.StartsWith("UPDATE_BOOK_STATUS:", StringComparison.OrdinalIgnoreCase))
                {
                    // format: UPDATE_BOOK_STATUS:<BookID>:<Status>
                    var parts = request.Split(':', 3);
                    if (parts.Length < 3) return "ERROR: Missing parameters";
                    int bookId = int.Parse(parts[1]);
                    var status = parts[2];

                    var book = _context.Books.FirstOrDefault(b => b.BookID == bookId);
                    if (book == null) return "NOT_FOUND";
                    // book.Status = status;
                    // optional: also update copies statuses if status indicates global change
                    // do not force change if it's per-copy; but when library marks book as 'Removed' we update copies
                    if (status.Equals("Removed", StringComparison.OrdinalIgnoreCase) ||
                        status.Equals("Lost", StringComparison.OrdinalIgnoreCase))
                    {
                        var copies = _context.BookCopies.Where(c => c.BookID == bookId).ToList();
                        foreach (var c in copies)
                        {
                            c.Status = status;
                        }
                    }

                    _context.SaveChanges();
                    _logger?.Invoke($"✏️ Cập nhật trạng thái sách BookID={bookId} -> {status}");
                    return "OK";
                }

                if (request.StartsWith("UPDATE_COPY_STATUS:", StringComparison.OrdinalIgnoreCase))
                {
                    // format: UPDATE_COPY_STATUS:<CopyID>:<Status>
                    var parts = request.Split(':', 3);
                    if (parts.Length < 3) return "ERROR: Missing parameters";
                    int copyId = int.Parse(parts[1]);
                    var status = parts[2];

                    var copy = _context.BookCopies.FirstOrDefault(c => c.CopyID == copyId);
                    if (copy == null) return "NOT_FOUND";
                    copy.Status = status;
                    _context.SaveChanges();
                    _logger?.Invoke($"✏️ Cập nhật trạng thái bản thể CopyID={copyId} -> {status}");
                    return "OK";
                }

                // -------------------------
                // PING
                // -------------------------
                if (request.StartsWith("PING", StringComparison.OrdinalIgnoreCase))
                    return "PONG";

                _logger?.Invoke($"⚠️ Lệnh không hợp lệ: {request}");
                return "UNKNOWN_COMMAND";
            }
            catch (Exception ex)
            {
                _logger?.Invoke($"❌ Lỗi xử lý request: {ex.Message}\n{ex.StackTrace}");
                return $"ERROR: {ex.Message}";
            }
        }
    }
}
