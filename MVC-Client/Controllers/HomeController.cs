using Microsoft.AspNetCore.Mvc;
using MVC_Client.Models;
using MVC_Client.Services;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;

namespace MVC_Client.Controllers
{
    public class HomeController : Controller
    {
        private readonly TcpClientService _tcpClientService;

        public HomeController(TcpClientService tcpClientService)
        {
            _tcpClientService = tcpClientService;
        }

        public async Task<IActionResult> Index()
        {
            // Lấy danh sách sách
            string bookResponse = await _tcpClientService.SendRequestAsync("BOOK|GET_ALL_BOOKS");
            List<Book> books = new();

            if (!bookResponse.StartsWith("ERROR"))
            {
                books = JsonSerializer.Deserialize<List<Book>>(bookResponse, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new List<Book>();
            }
            else
            {
                ViewBag.Error = bookResponse;
            }

            // ✅ Lấy thêm danh sách category
            string categoryResponse = await _tcpClientService.SendRequestAsync("BOOK|GET_ALL_CATEGORIES");
            List<Category> categories = new();

            if (!categoryResponse.StartsWith("ERROR"))
            {
                categories = JsonSerializer.Deserialize<List<Category>>(categoryResponse, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new List<Category>();
            }

            // Gửi category sang View qua ViewBag
            ViewBag.Categories = categories;

            return View(books);
        }
    }
}
