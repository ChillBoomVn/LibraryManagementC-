    using Microsoft.EntityFrameworkCore;
    using System.Text.Json;
    using System.Text.Json.Serialization;
    using WPF_SERVER.Data;
    using WPF_SERVER.Models;

    namespace WPF_SERVER.Services
    {
        public class BookService_HoangSon
        {
            private readonly LibraryContext _context;
            private readonly JsonSerializerOptions _options;

            // 👇 Thêm logger để ghi log ra ListBox GUI
            private readonly Action<string>? _logger;

            public BookService_HoangSon(LibraryContext context, Action<string>? logger = null)
            {
                _context = context;
                _logger = logger;
                _options = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.IgnoreCycles,
                    PropertyNameCaseInsensitive = true
                };
            }

            public string ProcessRequest(string request)
            {
                try
                {
                    _logger?.Invoke($"🟢 Xử lý request: {request}");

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

                    if (request.StartsWith("ADD_BOOK:", StringComparison.OrdinalIgnoreCase))
                    {
                        var json = request["ADD_BOOK:".Length..];
                        var book = JsonSerializer.Deserialize<Book>(json);
                        _context.Books.Add(book);
                        _context.SaveChanges();
                        _logger?.Invoke($"✅ Thêm sách mới: {book?.Title}");
                        return "OK";
                    }

                    if (request.StartsWith("UPDATE_BOOK:", StringComparison.OrdinalIgnoreCase))
                    {
                        var json = request["UPDATE_BOOK:".Length..];
                        var book = JsonSerializer.Deserialize<Book>(json);
                        _context.Books.Update(book);
                        _context.SaveChanges();
                        _logger?.Invoke($"✏️ Cập nhật sách: {book?.BookID}");
                        return "OK";
                    }

                    if (request.StartsWith("DELETE_BOOK:", StringComparison.OrdinalIgnoreCase))
                    {
                        int id = int.Parse(request.Split(':')[1]);
                        var book = _context.Books.FirstOrDefault(b => b.BookID == id);
                        if (book == null) return "NOT_FOUND";
                        _context.Books.Remove(book);
                        _context.SaveChanges();
                        _logger?.Invoke($"🗑️ Xóa sách ID={id}");
                        return "OK";
                    }
                    if (request.StartsWith("ADD_BORROWCARD:", StringComparison.OrdinalIgnoreCase))
                    {
                        try
                        {
                            var json = request["ADD_BORROWCARD:".Length..];
                            var jsonDoc = JsonDocument.Parse(json);
                            var root = jsonDoc.RootElement;

                            int userId = root.GetProperty("UserId").GetInt32();
                            var cartItems = JsonSerializer.Deserialize<List<BorrowCartItem>>(
                                root.GetProperty("Cart").GetRawText(), _options);

                            // 🔹 1. Kiểm tra xem user có thẻ hợp lệ chưa
                            var activeCard = _context.Cards
                                .FirstOrDefault(c => c.UserID == userId && c.Status == "Active" && c.ExpiryDate >= DateTime.Now);

                            if (activeCard == null)
                            {
                                return $"ERROR: Người dùng {userId} chưa có thẻ hợp lệ. Vui lòng tạo thẻ trước khi mượn sách.";
                            }

                            // 🔹 2. Kiểm tra xem thẻ này có đang mượn sách chưa trả không
                            //bool hasUnreturned = _context.BorrowCards
                            //    .Any(b => b.CardID == activeCard.CardID && b.Status != "Returned" );

                            //if (hasUnreturned)
                            //{
                            //    return $"ERROR: Thẻ {activeCard.CardID} hiện đang có sách chưa trả. Hãy trả sách hoặc tạo thẻ mới.";
                            //}
                            int unreturnedCount = _context.BorrowCards.Count(d => d.CardID == activeCard.CardID && d.Status != "Returned" && d.Status != "Cancelled");

                            if (unreturnedCount > 5)
                            {
                                return $"ERROR: Thẻ {activeCard.CardID} hiện đang có {unreturnedCount} sách chưa trả. " +
                                       "Vui lòng trả bớt sách trước khi mượn thêm.";
                            }
                            // 🔹 3. Thêm các sách vào BorrowCards
                            int addedCount = 0;
                            foreach (var item in cartItems!)
                            {
                                var availableCopy = _context.BookCopies
                                    .FirstOrDefault(c => c.BookID == item.BookID && c.Status == "Available");
                            
                                if (availableCopy == null)
                                    return $"ERROR: Không có bản sao khả dụng cho sách ";

                                var borrow = new BorrowCard
                                {
                                    CardID = activeCard.CardID,
                                    CopyID = availableCopy.CopyID,
                                    BorrowDate = DateTime.Now,
                                    DueDate = DateTime.Now.AddDays(14),
                                    Status = "Pending"
                                };


                                _context.BorrowCards.Add(borrow);
                                availableCopy.Status = "Available";
                                addedCount++;
                            }

                            _context.SaveChanges();

                            _logger?.Invoke($"✅ User {userId} (CardID {activeCard.CardID}) đã mượn {addedCount} sách.");
                            return "OK";
                        }
                        catch (Exception ex)
                        {
                            _logger?.Invoke($"❌ Lỗi khi thêm BorrowCard: {ex}");
                            return "ERROR: " + ex.Message;
                        }
                    }
                    // view list book was borrowed

                    if (request.StartsWith("GET_BORROWED:", StringComparison.OrdinalIgnoreCase))
                    {
                        try
                        {
                            int userId = int.Parse(request["GET_BORROWED:".Length..]);
                            var card = _context.Cards.FirstOrDefault(c => c.UserID == userId);

                            if (card == null)
                                return JsonSerializer.Serialize(new { status = "error", message = "User chưa có thẻ mượn" });

                            var borrowedBooks = (from br in _context.BorrowCards
                                                 join bc in _context.BookCopies on br.CopyID equals bc.CopyID
                                                 join b in _context.Books on bc.BookID equals b.BookID
                                                 where br.CardID == card.CardID
                                                 orderby br.BorrowDate descending
                                                 select new
                                                 {
                                                     b.Title,
                                                     b.Author,
                                                     b.ImagePath,
                                                     br.BorrowDate,
                                                     br.DueDate,
                                                     br.Status
                                                 }).ToList();


                            return JsonSerializer.Serialize(borrowedBooks, _options);
                        }
                        catch (Exception ex)
                        {
                            _logger?.Invoke($"❌ Lỗi GET_BORROWED: {ex}");
                            return JsonSerializer.Serialize(new { status = "error", message = ex.Message });
                        }
                    }
                    //view card by userId
                    if (request.StartsWith("GET_CARDS_BY_USER:", StringComparison.OrdinalIgnoreCase))
                    {
                        try
                        {
                            int userId = int.Parse(request["GET_CARDS_BY_USER:".Length..]);

                            var cards = _context.Cards
                                .Where(c => c.UserID == userId)
                                .Select(c => new
                                {
                                    c.CardID,
                                    c.IssueDate,
                                    c.ExpiryDate,
                                    c.Status,
                                    BorrowedBooks = c.BorrowCards.Select(br => new
                                    {
                                        br.BorrowID,
                                        br.BookCopy.Book.Title,
                                        br.BookCopy.Book.Author,
                                        br.BookCopy.Book.ImagePath,
                                        br.BorrowDate,
                                        br.DueDate,
                                        br.Status
                                    }).ToList()
                                })
                                .OrderByDescending(c => c.CardID)
                                .ToList();

                            return JsonSerializer.Serialize(cards, _options);
                        }
                        catch (Exception ex)
                        {
                            _logger?.Invoke($"❌ Lỗi GET_CARDS_BY_USER: {ex}");
                            return JsonSerializer.Serialize(new { status = "error", message = ex.Message });
                        }
                    }
                    if (request.StartsWith("ADD_CARD:", StringComparison.OrdinalIgnoreCase))
                    {
                        try
                        {
                            int userId = int.Parse(request["ADD_CARD:".Length..]);
                        
                            // 🔹 Kiểm tra người dùng đã có thẻ Active chưa
                            var existingActiveCard = _context.Cards
                                .FirstOrDefault(c => c.UserID == userId && c.Status == "Active" && c.ExpiryDate > DateTime.Now);

                            if (existingActiveCard != null)
                            {
                                return $"ERROR: Người dùng  đã có thẻ hoạt động.";
                            }

                            // 🔹 Tạo thẻ mới
                            var newCard = new Card
                            {
                                UserID = userId,
                                IssueDate = DateTime.Now,
                                ExpiryDate = DateTime.Now.AddYears(1),
                                Status = "Requested"
                            };

                            _context.Cards.Add(newCard);
                            _context.SaveChanges();

                            _logger?.Invoke($"✅ Đã tạo thẻ mới cho UserID={userId}, CardID={newCard.CardID}");
                            return "OK";
                        }
                        catch (Exception ex)
                        {
                            _logger?.Invoke($"❌ Lỗi khi tạo thẻ: {ex}");
                            return "ERROR: " + ex.Message;
                        }
                    }
                if (request.StartsWith("SEARCH_BOOK:", StringComparison.OrdinalIgnoreCase))
                {
                    try
                    {
                        string keyword = request["SEARCH_BOOK:".Length..].Trim().ToLower();

                        var result = _context.Books
                            .Include(b => b.Category)
                            .Where(b =>
                                b.Title.ToLower().Contains(keyword) ||
                                (b.Author != null && b.Author.ToLower().Contains(keyword)) ||
                                (b.Publisher != null && b.Publisher.ToLower().Contains(keyword)))
                            .ToList();

                        _logger?.Invoke($"🔍 Tìm thấy {result.Count} sách với từ khóa '{keyword}'");

                        return JsonSerializer.Serialize(result, _options);
                    }
                    catch (Exception ex)
                    {
                        _logger?.Invoke($"❌ Lỗi SEARCH_BOOK: {ex}");
                        return "ERROR: " + ex.Message;
                    }
                }


                if (request.StartsWith("DELETE_BORROW_REQUEST:", StringComparison.OrdinalIgnoreCase))
                    {
                        try
                        {
                            int borrowId = int.Parse(request.Split(':')[1]);
                            var borrow = _context.BorrowCards.FirstOrDefault(b => b.BorrowID == borrowId);

                            if (borrow == null)
                            {
                                return "ERROR: Không tìm thấy yêu cầu mượn.";
                            }

                            if (borrow.Status != "Pending")
                            {
                                return "ERROR: Chỉ có thể xóa yêu cầu đang chờ duyệt (Pending).";
                            }

                            // Trả lại bản sao sách (book copy)
                            var copy = _context.BookCopies.FirstOrDefault(c => c.CopyID == borrow.CopyID);
                            if (copy != null)
                            {
                                copy.Status = "Available";
                            }

                            _context.BorrowCards.Remove(borrow);
                            _context.SaveChanges();

                            _logger?.Invoke($"🗑️ Đã xóa yêu cầu mượn BorrowID={borrowId}");
                            return "OK";
                        }
                        catch (Exception ex)
                        {
                            _logger?.Invoke($"❌ Lỗi khi xóa yêu cầu: {ex}");
                            return "ERROR: " + ex.Message;
                        }
                    }

                    if (request.StartsWith("GET_ALL_CATEGORIES", StringComparison.OrdinalIgnoreCase))
                    {
                        var categories = _context.Categories.ToList();
                        return JsonSerializer.Serialize(categories, _options);
                    }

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
        public class BorrowCartItem
        {
            public int BookID { get; set; }
            public string? Title { get; set; }
            public string? Author { get; set; }
            public string? ImagePath { get; set; }
        }

    }
