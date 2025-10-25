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
                        var cartItems = JsonSerializer.Deserialize<List<Dictionary<string, object>>>(json);

                        int addedCount = 0;
                        foreach (var item in cartItems)
                        {
                            int copyId = 0;
                            if (item.ContainsKey("CopyID") || item.ContainsKey("copyid"))
                            {
                                copyId = Convert.ToInt32(item.ContainsKey("CopyID") ? item["CopyID"] : item["copyid"]);
                            }
                            else if (item.ContainsKey("BookID") || item.ContainsKey("bookid"))
                            {
                                int bookId = Convert.ToInt32(item.ContainsKey("BookID") ? item["BookID"] : item["bookid"]);
                                // tìm 1 bản thể còn available
                                var availableCopy = _context.BookCopies
                                    .FirstOrDefault(c => c.BookID == bookId && c.Status == "Available");
                                if (availableCopy == null)
                                    return $"ERROR: No available copy for BookID {bookId}";
                                copyId = availableCopy.CopyID;
                            }
                            else
                            {
                                throw new Exception("Missing CopyID or BookID in item.");
                            }

                            var copy = _context.BookCopies.FirstOrDefault(c => c.CopyID == copyId);
                            if (copy == null)
                                return $"ERROR: CopyID {copyId} NOT_FOUND";
                            if (!string.Equals(copy.Status, "Available", StringComparison.OrdinalIgnoreCase))
                                return $"ERROR: CopyID {copyId} NOT_AVAILABLE";

                            var borrow = new BorrowCard
                            {
                                CopyID = copyId,
                                CardID = 1,
                                BorrowDate = DateTime.Now,
                                DueDate = DateTime.Now.AddDays(14),
                                Status = "Borrowed"
                            };

                            _context.BorrowCards.Add(borrow);
                            copy.Status = "Borrowed";
                            addedCount++;
                        }

                        _context.SaveChanges();
                        _logger?.Invoke($"✅ Đã thêm {addedCount} phiếu mượn và cập nhật trạng thái bản thể.");
                        return "OK";
                    }
                    catch (Exception ex)
                    {
                        _logger?.Invoke($"❌ Lỗi khi thêm BorrowCard: {ex.Message}");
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
}
