using Microsoft.AspNetCore.Mvc;
using MVC_Client.Models;
using MVC_Client.Models.ViewModels;
using MVC_Client.Services;
using System.Text.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MVC_Client.Controllers
{
    public class CardsController : Controller
    {
        private readonly TcpClientService _tcpClient;

        public CardsController()
        {
            _tcpClient = new TcpClientService();
        }

        public async Task<IActionResult> MyCards()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                TempData["Message"] = "❌ Bạn cần đăng nhập để xem thẻ mượn.";
                return RedirectToAction("Login", "Users");
            }

            string response = await _tcpClient.SendRequestAsync($"BOOK|GET_CARDS_BY_USER:{userId}");

            if (string.IsNullOrWhiteSpace(response))
            {
                TempData["Message"] = "❌ Không nhận được phản hồi từ server.";
                return View(new List<CardWithBooksViewModel>());
            }

            if (response.TrimStart().StartsWith("{"))
            {
                var json = JsonSerializer.Deserialize<Dictionary<string, string>>(response);
                if (json != null && json.ContainsKey("status") && json["status"] == "error")
                {
                    TempData["Message"] = json["message"];
                    return View(new List<CardWithBooksViewModel>());
                }
            }

            var cards = JsonSerializer.Deserialize<List<CardWithBooksViewModel>>(response,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            var finePerDay = 5000; // 5000 VND / ngày
            var finesByCard = new Dictionary<int, decimal>();

            if (cards != null)
            {
                foreach (var card in cards)
                {
                    decimal cardFine = 0;

                    foreach (var book in card.BorrowedBooks)
                    {
                        // Nếu sách quá hạn
                        if (book.Status.Equals("Overdue", StringComparison.OrdinalIgnoreCase))
                        {
                            var daysOverdue = (DateTime.Now - book.DueDate).Days;
                            if (daysOverdue > 0)
                            {
                                book.Fine = daysOverdue * finePerDay; // tiền phạt cho từng sách
                                cardFine += book.Fine; // cộng dồn tổng tiền phạt thẻ
                            }
                        }
                    }

                    // Lưu tổng tiền phạt thẻ vào dictionary
                    finesByCard[card.CardID] = cardFine;
                }
            }

            // Đưa tổng tiền phạt thẻ vào ViewBag
            ViewBag.FinesByCard = finesByCard;



            return View(cards ?? new List<CardWithBooksViewModel>());
        }
        // GET: /Cards/Create
        public IActionResult Create()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                TempData["Message"] = "❌ Bạn cần đăng nhập để tạo thẻ.";
                return RedirectToAction("Login", "Users");
            }

            return View();
        }

        // POST: /Cards/CreateConfirmed
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateConfirmed()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                TempData["Message"] = "❌ Bạn cần đăng nhập để tạo thẻ.";
                return RedirectToAction("Login", "Users");
            }

            string response = await _tcpClient.SendRequestAsync($"BOOK|ADD_CARD:{userId}");

            if (response.StartsWith("OK", StringComparison.OrdinalIgnoreCase))
            {
                TempData["Message"] = "✅ Đã tạo thẻ mượn mới thành công!";
                return RedirectToAction("MyCards");
            }
            else if (response.StartsWith("ERROR:", StringComparison.OrdinalIgnoreCase))
            {
                TempData["Message"] = "❌ " + response["ERROR:".Length..].Trim();
            }
            else
            {
                TempData["Message"] = $"⚠️ Lỗi không xác định: {response}";
            }

            return View("Create");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteBorrowRequest(int borrowId)
        {
            string response = await _tcpClient.SendRequestAsync($"BOOK|DELETE_BORROW_REQUEST:{borrowId}");

            if (response.StartsWith("OK", StringComparison.OrdinalIgnoreCase))
            {
                TempData["Message"] = "✅ Đã xóa yêu cầu mượn sách thành công.";
            }
            else
            {
                TempData["Message"] = $"❌ Lỗi khi xóa yêu cầu: {response}";
            }

            return RedirectToAction("MyCards");
        }


    }
}
