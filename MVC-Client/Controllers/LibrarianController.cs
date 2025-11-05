using Microsoft.AspNetCore.Mvc;
using MVC_Client.Models;
using MVC_Client.Models.Librarian;
using MVC_Client.Services;
using System.Text.Json;
using System.Threading.Tasks;
using Card = MVC_Client.Models.Librarian.Card;

namespace MVC_Client.Controllers
{
    public class LibrarianController : BaseController
    {
        private readonly TcpClientService _tcp;

        public LibrarianController()
        {
            _tcp = new TcpClientService();
        }

        // =========================
        // CARD REQUEST MANAGEMENT
        // =========================
        public async Task<IActionResult> Cards()
        {
            string resp = await _tcp.SendRequestAsync("LIBRARIAN|GET_CARDS");
            if (resp.StartsWith("ERROR")) { ViewBag.Error = resp; return View(new List<Models.Librarian.Card>()); }
            var list = JsonSerializer.Deserialize<List<Models.Librarian.Card>>(resp, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<Card>();
            return View(list);
        }

        [HttpPost]
        public async Task<IActionResult> ApproveCard(int id)
        {
            string resp = await _tcp.SendRequestAsync($"LIBRARIAN|APPROVE_CARD:{id}");
            if (resp == "OK") TempData["Message"] = "Đã duyệt thẻ."; else TempData["Error"] = resp;
            return RedirectToAction(nameof(Cards));
        }

        [HttpPost]
        public async Task<IActionResult> RejectCard(int id, string? reason)
        {
            string cmd = string.IsNullOrWhiteSpace(reason)
                ? $"LIBRARIAN|REJECT_CARD:{id}"
                : $"LIBRARIAN|REJECT_CARD:{id}:{reason}";
            string resp = await _tcp.SendRequestAsync(cmd);
            if (resp == "OK") TempData["Message"] = "Đã từ chối thẻ."; else TempData["Error"] = resp;
            return RedirectToAction(nameof(Cards));
        }

        [HttpPost]
        public async Task<IActionResult> MarkCardExpired(int id)
        {
            string resp = await _tcp.SendRequestAsync($"LIBRARIAN|MARK_CARD_EXPIRED:{id}");
            if (resp == "OK") TempData["Message"] = "Đã đánh dấu hết hạn."; else TempData["Error"] = resp;
            return RedirectToAction(nameof(Cards));
        }

        // Dashboard (stats)
        public async Task<IActionResult> Index()
        {
            string resp = await _tcp.SendRequestAsync("LIBRARIAN|GET_STATS");
            if (resp.StartsWith("ERROR"))
            {
                ViewBag.Error = resp;
                return View(new StatsViewModel());
            }

            if (string.IsNullOrWhiteSpace(resp) || (!resp.TrimStart().StartsWith("{") && !resp.TrimStart().StartsWith("[")))
            {
                ViewBag.Error = "Invalid server response: " + resp;
                return View(new StatsViewModel());
            }

            try
            {
                var stats = JsonSerializer.Deserialize<StatsViewModel>(resp, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                return View(stats ?? new StatsViewModel());
            }
            catch (JsonException ex)
            {
                // log resp and exception
                ViewBag.Error = $"Invalid JSON from server: {ex.Message}";
                return View(new StatsViewModel());
            }

        }

        // BOOKS: list + search
        public async Task<IActionResult> Books(string q)
        {
            string resp = string.IsNullOrWhiteSpace(q)
                ? await _tcp.SendRequestAsync("LIBRARIAN|GET_ALL_BOOKS")
                : await _tcp.SendRequestAsync("LIBRARIAN|SEARCH_BOOKS:" + q);

            if (resp.StartsWith("ERROR"))
            {
                ViewBag.Error = resp;
                return View(new List<Book>());
            }

            var books = JsonSerializer.Deserialize<List<Book>>(resp, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<Book>();
            ViewBag.Query = q;
            return View(books);
        }

        // GET: create form
        [HttpGet]
        public async Task<IActionResult> CreateBook()
        {
            // load categories
            string cats = await _tcp.SendRequestAsync("LIBRARIAN|GET_ALL_CATEGORIES");
            var categories = !cats.StartsWith("ERROR")
                ? JsonSerializer.Deserialize<List<Category>>(cats, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<Category>()
                : new List<Category>();

            ViewBag.Categories = categories;
            return View("BookForm" ,new Book());
        }

        [HttpPost]
        public async Task<IActionResult> CreateBook(Book model)
        {
            if (!ModelState.IsValid) return View(model);

            string json = JsonSerializer.Serialize(model);
            string resp = await _tcp.SendRequestAsync("LIBRARIAN|ADD_BOOK:" + json);
            if (resp == "OK")
            {
                TempData["Message"] = "Thêm sách thành công.";
                return RedirectToAction(nameof(Books));
            }

            ViewBag.Error = resp;
            // reload categories
            string cats = await _tcp.SendRequestAsync("LIBRARIAN|GET_ALL_CATEGORIES");
            ViewBag.Categories = !cats.StartsWith("ERROR")
                ? JsonSerializer.Deserialize<List<Category>>(cats, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<Category>()
                : new List<Category>();

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> EditBook(int id)
        {
            string resp = await _tcp.SendRequestAsync($"LIBRARIAN|GET_BOOK:{id}");
            if (resp == "NOT_FOUND" || resp.StartsWith("ERROR"))
            {
                TempData["Error"] = resp;
                return RedirectToAction(nameof(Books));
            }

            var book = JsonSerializer.Deserialize<Book>(resp, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new Book();

            string cats = await _tcp.SendRequestAsync("LIBRARIAN|GET_ALL_CATEGORIES");
            ViewBag.Categories = !cats.StartsWith("ERROR")
                ? JsonSerializer.Deserialize<List<Category>>(cats, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<Category>()
                : new List<Category>();

            return View("BookForm", book);
        }

        [HttpPost]
        public async Task<IActionResult> EditBook(Book model)
        {
            if (!ModelState.IsValid) return View(model);

            string json = JsonSerializer.Serialize(model);
            string resp = await _tcp.SendRequestAsync("LIBRARIAN|UPDATE_BOOK:" + json);
            if (resp == "OK")
            {
                TempData["Message"] = "Cập nhật sách thành công.";
                return RedirectToAction(nameof(Books));
            }

            ViewBag.Error = resp;
            string cats = await _tcp.SendRequestAsync("LIBRARIAN|GET_ALL_CATEGORIES");
            ViewBag.Categories = !cats.StartsWith("ERROR")
                ? JsonSerializer.Deserialize<List<Category>>(cats, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<Category>()
                : new List<Category>();

            return View("BookForm", model);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteBook(int id)
        {
            string resp = await _tcp.SendRequestAsync($"LIBRARIAN|DELETE_BOOK:{id}");
            if (resp == "OK")
                TempData["Message"] = "Xóa sách thành công.";
            else
                TempData["Error"] = resp;
            return RedirectToAction(nameof(Books));
        }

        // CATEGORIES
        public async Task<IActionResult> Categories()
        {
            string resp = await _tcp.SendRequestAsync("LIBRARIAN|GET_ALL_CATEGORIES");
            if (resp.StartsWith("ERROR"))
            {
                ViewBag.Error = resp;
                return View(new List<Category>());
            }
            var list = JsonSerializer.Deserialize<List<Category>>(resp, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<Category>();
            return View(list);
        }

        [HttpGet]
        public IActionResult CreateCategory() => View("CategoryForm", new Category());

        [HttpPost]
        public async Task<IActionResult> CreateCategory(Category model)
        {
            if (!ModelState.IsValid) return View(model);
            string json = JsonSerializer.Serialize(model);
            string resp = await _tcp.SendRequestAsync("LIBRARIAN|ADD_CATEGORY:" + json);
            if (resp == "OK") { TempData["Message"] = "Thêm thể loại thành công."; return RedirectToAction(nameof(Categories)); }
            ViewBag.Error = resp;
            return View( model);
        }

        [HttpGet]
        public async Task<IActionResult> EditCategory(int id)
        {
            string resp = await _tcp.SendRequestAsync("LIBRARIAN|GET_ALL_CATEGORIES");
            if (resp.StartsWith("ERROR")) { TempData["Error"] = resp; return RedirectToAction(nameof(Categories)); }
            var cats = JsonSerializer.Deserialize<List<Category>>(resp, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<Category>();
            var cat = cats.FirstOrDefault(c => c.CategoryID == id);
            if (cat == null) { TempData["Error"] = "Not found"; return RedirectToAction(nameof(Categories)); }
            return View("CategoryForm", cat);
        }

        [HttpPost]
        public async Task<IActionResult> EditCategory(Category model)
        {
            if (!ModelState.IsValid) return View(model);
            string json = JsonSerializer.Serialize(model);
            string resp = await _tcp.SendRequestAsync("LIBRARIAN|UPDATE_CATEGORY:" + json);
            if (resp == "OK") { TempData["Message"] = "Cập nhật thể loại thành công."; return RedirectToAction(nameof(Categories)); }
            ViewBag.Error = resp;
            return View("CategoryForm", model);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            string resp = await _tcp.SendRequestAsync($"LIBRARIAN|DELETE_CATEGORY:{id}");
            if (resp == "OK") TempData["Message"] = "Xóa thể loại thành công."; else TempData["Error"] = resp;
            return RedirectToAction(nameof(Categories));
        }

        // BORROW REQUESTS (approve / deny)
        public async Task<IActionResult> BorrowRequests()
        {
            string resp = await _tcp.SendRequestAsync("LIBRARIAN|GET_BORROW_REQUESTS");
            
            // Log response to debug
            Console.WriteLine($"📥 GET_BORROW_REQUESTS Response length: {resp.Length}");
            
            if (resp != null && resp.StartsWith("ERROR")) 
            { 
                ViewBag.Error = resp; 
                Console.WriteLine($"❌ Server error: {resp}");
                return View(new List<BorrowRequest>()); 
            }

            if (string.IsNullOrWhiteSpace(resp))
            {
                ViewBag.Error = "Server returned empty response";
                Console.WriteLine("⚠️ Empty response from server");
                return View(new List<BorrowRequest>());
            }

            try
            {
                // Configure JSON options to handle mismatches between server and client models
                var options = new JsonSerializerOptions 
                { 
                    PropertyNameCaseInsensitive = true,
                    AllowTrailingCommas = true,
                    ReadCommentHandling = System.Text.Json.JsonCommentHandling.Skip
                };
                
                var list = JsonSerializer.Deserialize<List<BorrowRequest>>(resp, options);
                
                // Log details about each item
                if (list != null && list.Count > 0)
                {
                    Console.WriteLine($"✅ BorrowRequests: Successfully deserialized {list.Count} items");
                    for (int i = 0; i < Math.Min(5, list.Count); i++)
                    {
                        var item = list[i];
                        Console.WriteLine($"  [{i}] BorrowID={item.BorrowID}, Status={item.Status}, CardID={item.CardID}, CopyID={item.CopyID}");
                    }
                }
                else
                {
                    Console.WriteLine($"⚠️ BorrowRequests: List is null or empty");
                }
                
                return View(list ?? new List<BorrowRequest>());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Deserialize error: {ex.Message}");
                if (resp != null && resp.Length > 0)
                {
                    var previewLength = Math.Min(500, resp.Length);
                    Console.WriteLine($"Response preview (first {previewLength} chars): {resp.Substring(0, previewLength)}");
                }
                ViewBag.Error = $"Error deserializing response: {ex.Message}";
            }
            return View(new List<BorrowRequest>());
        }

        [HttpPost]
        public async Task<IActionResult> ApproveBorrow(int borrowId, int? selectedCopyId)
        {
            string cmd = selectedCopyId.HasValue
                ? $"LIBRARIAN|APPROVE_BORROW:{borrowId}:{selectedCopyId.Value}"
                : $"LIBRARIAN|APPROVE_BORROW:{borrowId}";

            string resp = await _tcp.SendRequestAsync(cmd);
            if (resp == "OK") TempData["Message"] = "Duyệt yêu cầu thành công."; else TempData["Error"] = resp;
            return RedirectToAction(nameof(BorrowRequests));
        }

        [HttpPost]
        public async Task<IActionResult> DenyBorrow(int borrowId, string reason)
        {

            if (string.IsNullOrWhiteSpace(reason)) { TempData["Error"] = "Cần nhập lý do từ chối."; return RedirectToAction(nameof(BorrowRequests)); }
            string resp = await _tcp.SendRequestAsync($"LIBRARIAN|DENY_BORROW:{borrowId}:{reason}");
            if (resp == "OK") TempData["Message"] = "Từ chối yêu cầu thành công."; else TempData["Error"] = resp;
            return RedirectToAction(nameof(BorrowRequests));
        }

        [HttpPost]
        public async Task<IActionResult> MarkOverdue(int borrowId)
        {
            string resp = await _tcp.SendRequestAsync($"LIBRARIAN|MARK_OVERDUE:{borrowId}");
            if (resp == "OK") TempData["Message"] = "Đã đánh dấu quá hạn."; else TempData["Error"] = resp;
            return RedirectToAction(nameof(BorrowRequests));
        }

        // CONFIRM RETURN
        [HttpPost]
        public async Task<IActionResult> ConfirmReturn(int borrowId, string newCopyStatus = "Available")
        {
            string resp = await _tcp.SendRequestAsync($"LIBRARIAN|CONFIRM_RETURN:{borrowId}:{newCopyStatus}");
            if (resp == "OK") TempData["Message"] = "Xác nhận trả thành công."; else TempData["Error"] = resp;
            return RedirectToAction(nameof(BorrowRequests));
        }

        [HttpGet]
        public async Task<IActionResult> CardDetails(int id)
        {
            // 1. Gửi lệnh GET_CARD:[id] đến Server
            string resp = await _tcp.SendRequestAsync($"LIBRARIAN|GET_CARD:{id}");

            // 2. Xử lý lỗi
            if (resp.StartsWith("ERROR"))
            {
                TempData["Error"] = resp;
                // Quay lại trang trước đó (ví dụ: Lịch sử mượn)
                return RedirectToAction(nameof(BorrowHistory));
            }

            // 3. Kiểm tra JSON hợp lệ (an toàn)
            if (string.IsNullOrWhiteSpace(resp) || !resp.TrimStart().StartsWith("{"))
            {
                TempData["Error"] = "Server trả về dữ liệu thẻ không hợp lệ: " + resp;
                return RedirectToAction(nameof(BorrowHistory));
            }

            // 4. Giải mã và hiển thị View
            try
            {
                // Đảm bảo bạn có file "Card.cs" trong thư mục "Models"
                var card = JsonSerializer.Deserialize<Models.Librarian.Card>(resp, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (card == null)
                {
                    TempData["Error"] = "Không thể giải mã dữ liệu thẻ.";
                    return RedirectToAction(nameof(BorrowHistory));
                }

                // Trả về một View tên là "CardDetails.cshtml" (bạn cần tạo file này)
                return View("CardDetails", card);
            }
            catch (JsonException ex)
            {
                TempData["Error"] = $"Lỗi JSON khi đọc thẻ: {ex.Message}";
                return RedirectToAction(nameof(BorrowHistory));
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetBookCopiesAsJson(int id)
        {
            // 1. Gửi lệnh GET_BOOKCOPIES:[id] đến Server
            string resp = await _tcp.SendRequestAsync($"LIBRARIAN|GET_BOOKCOPIES:{id}");

            // 2. Xử lý lỗi từ Server TCP
            if (resp.StartsWith("ERROR"))
            {
                return Json(new { success = false, message = resp });
            }

            // 3. Kiểm tra JSON hợp lệ (phải là một mảng "[...]")
            if (string.IsNullOrWhiteSpace(resp) || !resp.TrimStart().StartsWith("["))
            {
                return Json(new { success = false, message = "Invalid data from server: " + resp });
            }

            // 4. Giải mã và trả về JSON
            try
            {
                // Đảm bảo bạn có file "BookCopy.cs" trong thư mục "Models"
                var copies = JsonSerializer.Deserialize<List<Models.Librarian.BookCopy>>(resp, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (copies == null)
                {
                    return Json(new { success = false, message = "Could not deserialize book copy data." });
                }

                // Trả về JSON thành công (chứa danh sách các bản sao)
                return Json(new { success = true, copies = copies });
            }
            catch (JsonException ex)
            {
                return Json(new { success = false, message = $"JSON Error: {ex.Message}" });
            }
        }

        // Available copies by BookID for approval modal
        [HttpGet]
        public async Task<IActionResult> GetAvailableCopiesAsJson(int bookId)
        {
            string resp = await _tcp.SendRequestAsync($"LIBRARIAN|GET_AVAILABLE_COPIES:{bookId}");
            if (resp.StartsWith("ERROR"))
            {
                return Json(new { success = false, message = resp });
            }

            if (string.IsNullOrWhiteSpace(resp) || !resp.TrimStart().StartsWith("["))
            {
                return Json(new { success = false, message = "Invalid data from server: " + resp });
            }

            try
            {
                var copies = JsonSerializer.Deserialize<List<Models.Librarian.BookCopy>>(resp, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                return Json(new { success = true, copies });
            }
            catch (JsonException ex)
            {
                return Json(new { success = false, message = $"JSON Error: {ex.Message}" });
            }
        }

        // History
        public async Task<IActionResult> BorrowHistory()
        {
            string resp = await _tcp.SendRequestAsync("LIBRARIAN|GET_BORROW_HISTORY_ALL");
            if (resp.StartsWith("ERROR")) { ViewBag.Error = resp; return View(new List<BorrowRequest>()); }

            if (string.IsNullOrWhiteSpace(resp) || (!resp.TrimStart().StartsWith("{") && !resp.TrimStart().StartsWith("[")))
    {
        ViewBag.Error = "Invalid server response: " + resp;
        return View(new List<BorrowRequest>());
    }

    try
    {
        var list = JsonSerializer.Deserialize<List<BorrowRequest>>(resp, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                   ?? new List<BorrowRequest>();
        return View(list);
    }
    catch (JsonException ex)
    {
        ViewBag.Error = $"Invalid JSON from server: {ex.Message}";
        // consider logging resp
        return View(new List<BorrowRequest>());
    }
}


        // ==========================================================
        // ACTION MỚI ĐỂ CUNG CẤP DỮ LIỆU CARD (JSON) CHO AJAX
        // ==========================================================
        [HttpGet]
        public async Task<IActionResult> GetCardInfoAsJson(int id)
        {
            // 1. Gửi lệnh GET_CARD:[id] đến Server
            string resp = await _tcp.SendRequestAsync($"LIBRARIAN|GET_CARD:{id}");

            // 2. Xử lý lỗi từ Server TCP
            if (resp.StartsWith("ERROR"))
            {
                // Trả về JSON báo lỗi
                return Json(new { success = false, message = resp });
            }

            // 3. Kiểm tra JSON hợp lệ (an toàn)
            if (string.IsNullOrWhiteSpace(resp) || !resp.TrimStart().StartsWith("{"))
            {
                return Json(new { success = false, message = "Invalid data from server: " + resp });
            }

            // 4. Giải mã và trả về JSON
            try
            {
                // Đảm bảo bạn có file "Card.cs" trong thư mục "Models"
                var card = JsonSerializer.Deserialize<Card>(resp, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (card == null)
                {
                    return Json(new { success = false, message = "Could not deserialize card data." });
                }

                // Trả về JSON thành công (chứa đối tượng card)
                return Json(new { success = true, card = card });
            }
            catch (JsonException ex)
            {
                return Json(new { success = false, message = $"JSON Error: {ex.Message}" });
            }
        }
    }
}