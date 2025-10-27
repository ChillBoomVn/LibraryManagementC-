using Microsoft.AspNetCore.Mvc;
using MVC_Client.Models.ViewModels;
using MVC_Client.Services;

namespace MVC_Client.Controllers
{
    public class UsersController : Controller
    {
        private readonly TcpClientService _tcpClient;

        public UsersController()
        {
            _tcpClient = new TcpClientService();
        }
        //GET data
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        //POST data
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    string request = $"AUTH|LOGIN|{model.Email}|{model.Password}";
                    string response = await _tcpClient.SendRequestAsync(request);

                    if (response.StartsWith("LOGIN_OK"))
                    {
                        var parts = response.Split('|');
                        string token = parts[1];
                        int userId = int.Parse(parts[2]);
                        string role = parts[3];
                        string username = parts.Length > 4 ? parts[4] : model.Email.Split('@')[0];

                        // ✅ Lưu vào Session
                        HttpContext.Session.SetString("AuthToken", token);
                        HttpContext.Session.SetInt32("UserId", userId);
                        HttpContext.Session.SetString("Role", role);
                        HttpContext.Session.SetString("Username", username);

                        return RedirectToAction("Index", "Home");
                    }

                    else
                    {
                        ModelState.AddModelError("", "Email hoặc mật khẩu không đúng!");
                    }
                }
                catch
                {
                    ModelState.AddModelError("", "Lỗi kết nối server!");
                }
            }
            return View(model);
        }

        public IActionResult Register()
        {
            return View();
        }
    }
}
