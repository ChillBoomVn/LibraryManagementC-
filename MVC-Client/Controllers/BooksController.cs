using Microsoft.AspNetCore.Mvc;
using MVC_Client.Models;
using MVC_Client.Services;
using System.Net.Sockets;
using System.Text.Json;
using System.Threading.Tasks;

namespace MVC_Client.Controllers
{
    public class BooksController : BaseController
    {
        private readonly TcpClientService _tcpClient;

        public BooksController()
        {
            _tcpClient = new TcpClientService();
        }

        public async Task<IActionResult> Index()
        {
            var username = HttpContext.Session.GetString("Username");
            ViewBag.Username = username;
            string response = await _tcpClient.SendRequestAsync("BOOK|GET_ALL_BOOKS");
            if (response.StartsWith("ERROR"))
            {
                ViewBag.Error = response;
                return View(new List<Book>());
            }
            Console.WriteLine($"[BOOK RESPONSE]: {response}");
            var books = JsonSerializer.Deserialize<List<Book>>(response, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return View(books);
        }


        // action Detail
        public async Task<IActionResult> Detail_hoangSon(int id)
        {
            string response = await _tcpClient.SendRequestAsync($"BOOK|GET_BOOK:{id}");

            if (response == "NOT_FOUND")
            {
                return NotFound();
            }
            else if (response.StartsWith("ERROR"))
            {
                ViewBag.Error = response;
                return View();
            }

            var book = JsonSerializer.Deserialize<Book>(response, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return View(book); // Truyền xuống Detail.cshtml
        }



        //Books/HomeListBook_hoangSon
        public async Task<IActionResult> HomeListBook_hoangSon(int? categoryId, int page = 1, int pageSize = 6)
        {
            var username = HttpContext.Session.GetString("Username");
            ViewBag.Username = username;

            // --- Lấy toàn bộ sách ---
            string responseBooks = await _tcpClient.SendRequestAsync("BOOK|GET_ALL_BOOKS");
            if (responseBooks.StartsWith("ERROR"))
            {
                ViewBag.Error = responseBooks;
                return View(new List<Book>());
            }

            var HomeListBook_hoangSon = JsonSerializer.Deserialize<List<Book>>(responseBooks, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new List<Book>();

            // --- Lấy danh sách thể loại ---
            string responseCategories = await _tcpClient.SendRequestAsync("BOOK|GET_ALL_CATEGORIES");
            if (!responseCategories.StartsWith("ERROR"))
            {
                var categories = JsonSerializer.Deserialize<List<Category>>(responseCategories, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                ViewBag.Categories = categories;
            }
            else
            {
                ViewBag.Categories = new List<Category>();
            }

            // --- Lọc theo thể loại ---
            if (categoryId.HasValue)
            {
                HomeListBook_hoangSon = HomeListBook_hoangSon
                    .Where(b => b.CategoryID == categoryId.Value)
                    .ToList();
            }

            // --- Tính toán phân trang ---
            int totalItems = HomeListBook_hoangSon.Count;
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            // Giới hạn trang hợp lệ
            page = Math.Max(1, Math.Min(page, totalPages));

            var pagedBooks = HomeListBook_hoangSon
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // --- Gửi thông tin cho View ---
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.CategoryId = categoryId;

            return View(pagedBooks);
        }
    






        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////


        private List<BorrowCartItem> GetCart()
        {
            var json = HttpContext.Session.GetString("BorrowCart");
            if (string.IsNullOrEmpty(json))
                return new List<BorrowCartItem>();
            return JsonSerializer.Deserialize<List<BorrowCartItem>>(json) ?? new List<BorrowCartItem>();
        }

        private void SaveCart(List<BorrowCartItem> cart)
        {
            var json = JsonSerializer.Serialize(cart);
            HttpContext.Session.SetString("BorrowCart", json);
        }
        //Action thêm sách vào giỏ
        [HttpPost]
        public async Task<IActionResult> AddToCart(int id)
        {
            string response = await _tcpClient.SendRequestAsync($"BOOK|GET_BOOK:{id}");
            if (response == "NOT_FOUND" || response.StartsWith("ERROR"))
            {
                return RedirectToAction("HomeListBook_hoangSon");
            }

            var book = JsonSerializer.Deserialize<Book>(response, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            var cart = GetCart();

            if (!cart.Any(c => c.BookID == book.BookID))
            {
                cart.Add(new BorrowCartItem
                {
                    BookID = book.BookID,
                    Title = book.Title,
                    Author = book.Author,
                    ImagePath = book.ImagePath
                });
            }

            SaveCart(cart);

            // Sau khi thêm → chuyển đến giỏ
            return RedirectToAction("Cart_hoangSon");
        }
        public IActionResult Cart_hoangSon()
        {
            var cart = GetCart();         // lấy List<BorrowCartItem> từ Session
                                          // debug: bạn có thể ghi log để kiểm tra model
            System.Diagnostics.Debug.WriteLine($"Cart count: {cart?.Count ?? 0}");
            return View(cart);            // MUST: trả View với model đúng kiểu
        }



        [HttpPost]
        public IActionResult RemoveFromCart(int id)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.BookID == id);
            if (item != null)
                cart.Remove(item);

            SaveCart(cart);
            return RedirectToAction("Cart_hoangSon");
        }

        //Gửi danh sách lên Server (xác nhận mượn)

        [HttpPost]
        public async Task<IActionResult> ConfirmBorrow()
        {
            var cart = GetCart();
            if (cart == null || !cart.Any())
            {
                TempData["Message"] = "❗ Giỏ mượn sách đang trống.";
                return RedirectToAction("Cart_hoangSon");
            }

            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                TempData["Message"] = "❗ Bạn cần đăng nhập để mượn sách.";
                return RedirectToAction("Login", "Users");
            }

            var data = new
            {
                UserId = userId,
                Cart = cart
            };

            string json = JsonSerializer.Serialize(data);
            string response = await _tcpClient.SendRequestAsync("BOOK|ADD_BORROWCARD:" + json);

            // 🔹 Nếu server trả về lỗi có nội dung cụ thể
            if (response.StartsWith("ERROR"))
            {
                // Cắt phần "ERROR: ..." để hiển thị
                string message = response.Length > 6 ? response[6..] : "Lỗi không xác định.";
                TempData["Message"] = $"❌ {message}";
                return RedirectToAction("Cart_hoangSon");
            }

            // 🔹 Thành công
            HttpContext.Session.Remove("BorrowCart");
            TempData["Message"] = "✅ Đã gửi yêu cầu mượn sách thành công!";
            return RedirectToAction("Cart_hoangSon");
        }



        [HttpGet]
        public async Task<IActionResult> Search(string search)
        {
            var username = HttpContext.Session.GetString("Username");
            ViewBag.Username = username;

            if (string.IsNullOrWhiteSpace(search))
            {
                return RedirectToAction("HomeListBook_hoangSon");
            }

            string response = await _tcpClient.SendRequestAsync($"BOOK|SEARCH_BOOK:{search}");

            if (response.StartsWith("ERROR"))
            {
                ViewBag.Error = response;
                return View("HomeListBook_hoangSon", new List<Book>());
            }

            var books = JsonSerializer.Deserialize<List<Book>>(response, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new List<Book>();

            // Lấy categories để hiển thị dropdown
            string responseCategories = await _tcpClient.SendRequestAsync("BOOK|GET_ALL_CATEGORIES");
            if (!responseCategories.StartsWith("ERROR"))
            {
                var categories = JsonSerializer.Deserialize<List<Category>>(responseCategories, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                ViewBag.Categories = categories;
            }

            ViewBag.SearchKeyword = search;
            return View("HomeListBook_hoangSon", books);
        }




        public async Task<IActionResult> BorrowedBooks_hoangSon()
        {
            // ✅ 1. Lấy thông tin user từ Session
            int? userId = HttpContext.Session.GetInt32("UserId");
            string username = HttpContext.Session.GetString("Username");
            string role = HttpContext.Session.GetString("Role");

            if (userId == null)
            {
                TempData["Error"] = "Bạn cần đăng nhập để xem sách đã mượn.";
                return RedirectToAction("Login", "Users");
            }

            try
            {
                // ✅ 2. Gửi request đến server qua TCP
                string request = $"BOOK|GET_BORROWED:{userId}";
                string response = await _tcpClient.SendRequestAsync(request);

                // ✅ 3. Kiểm tra phản hồi rỗng
                if (string.IsNullOrWhiteSpace(response))
                {
                    TempData["Error"] = "Không nhận được phản hồi từ server.";
                    return View(new List<BorrowedBookViewModel>());
                }

                // ✅ 4. Trường hợp server trả về lỗi (ví dụ: {"status":"error","message":"User not found"})
                if (response.TrimStart().StartsWith("{"))
                {
                    var json = JsonSerializer.Deserialize<Dictionary<string, string>>(response);
                    if (json != null && json.ContainsKey("status") && json["status"] == "error")
                    {
                        TempData["Error"] = json.ContainsKey("message") ? json["message"] : "Lỗi khi tải danh sách sách mượn.";
                        return View(new List<BorrowedBookViewModel>());
                    }
                }

                // ✅ 5. Deserialize danh sách sách mượn
                var books = JsonSerializer.Deserialize<List<BorrowedBookViewModel>>(response,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                // ✅ 6. Hiển thị View
                ViewBag.Username = username;
                return View(books ?? new List<BorrowedBookViewModel>());
            }
            catch (Exception ex)
            {
                // ✅ 7. Bắt lỗi chung
                TempData["Error"] = "Không thể kết nối đến server: " + ex.Message;
                return View(new List<BorrowedBookViewModel>());
            }
        }


    }


}
