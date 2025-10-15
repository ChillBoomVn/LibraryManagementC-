using Microsoft.AspNetCore.Mvc;
using MVC_Client.Models;
using MVC_Client.Services;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;

namespace MVC_Client.Controllers
{
    public class BooksController : Controller
    {
        private readonly TcpClientService _tcpClient;

        public BooksController()
        {
            _tcpClient = new TcpClientService();
        }

        public async Task<IActionResult> Index()
        {
            string response = await _tcpClient.SendRequestAsync("GET_ALL_BOOKS");
            if (response.StartsWith("ERROR"))
            {
                ViewBag.Error = response;
                return View(new List<Book>());
            }

            var books = JsonSerializer.Deserialize<List<Book>>(response, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return View(books);
        }
    }
}
