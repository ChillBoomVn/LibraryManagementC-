using Microsoft.AspNetCore.Mvc;
using MVC_Client.Models;
using MVC_Client.Services;
using System.Collections.Generic;
using System.Text.Json;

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
            string response = await _tcpClientService.SendRequestAsync("GET_ALL_BOOKS");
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
