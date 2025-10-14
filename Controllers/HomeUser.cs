using Microsoft.AspNetCore.Mvc;
using ProjectPRN222.Helpers;
using ProjectPRN222.Models;
using System.Text.Json;

namespace ProjectPRN222.Controllers
{
    public class HomeUser : Controller
    {
        public async Task<IActionResult> Index()
        {
            // Gửi yêu cầu đến TCP server WPF
            string response = await TcpClientHelper.SendRequestAsync("GET_ALL_BOOKS");

            // Nếu lỗi kết nối
            if (response.StartsWith("ERROR"))
            {
                ViewBag.Error = response;
                return View(new List<Book>());
            }

            // Nếu server không hiểu lệnh
            if (response == "UNKNOWN_COMMAND")
            {
                ViewBag.Error = "Server không hiểu lệnh yêu cầu.";
                return View(new List<Book>());
            }

            // Nếu server trả về JSON danh sách sách
            try
            {
                var books = JsonSerializer.Deserialize<List<Book>>(response,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                return View(books ?? new List<Book>());
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Không thể đọc dữ liệu từ server: {ex.Message}";
                return View(new List<Book>());
            }
        }
    }
}
