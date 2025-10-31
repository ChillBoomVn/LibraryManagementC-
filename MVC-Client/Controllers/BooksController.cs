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
        public async Task<IActionResult> HomeListBook_hoangSon(int? categoryId)
        {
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

            // --- Lọc theo CategoryID nếu có ---
            if (categoryId.HasValue)
            {
                HomeListBook_hoangSon = HomeListBook_hoangSon.Where(b => b.CategoryID == categoryId.Value).ToList();
            }

            // --- Trả về view ---
            return View(HomeListBook_hoangSon);
            // --- Trả về view ---
            //return View("HomeListBook_hoangSon", books);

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
                ViewBag.Error = "Giỏ mượn sách đang trống.";
                return RedirectToAction("Cart_hoangSon");
            }

            string json = JsonSerializer.Serialize(cart);
            string response = await _tcpClient.SendRequestAsync("ADD_BORROWCARD:" + json);

            if (response.StartsWith("ERROR"))
            {
                ViewBag.Error = "Có lỗi khi gửi yêu cầu mượn sách.";
                return RedirectToAction("Cart_hoangSon");
            }

            // ✅ Xóa giỏ sau khi mượn thành công
            HttpContext.Session.Remove("BorrowCart");

            TempData["Message"] = "Đã gửi yêu cầu mượn sách thành công!";
            return RedirectToAction("HomeListBook_hoangSon");
        }
    }
}
