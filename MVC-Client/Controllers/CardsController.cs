using Microsoft.AspNetCore.Mvc;
using MVC_Client.Models;
using MVC_Client.Models.ViewModels;
using MVC_Client.Services;
using System.Text.Json;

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

            return View(cards ?? new List<CardWithBooksViewModel>());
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
