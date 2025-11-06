using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MVC_Client.Models;
using MVC_Client.Models.ViewModels;
using MVC_Client.Services;

namespace MVC_Client.Controllers
{
    public class UsersController : BaseController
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
                        int roleId = int.Parse(parts[3]);

                        // Lưu thông tin vào Session
                        HttpContext.Session.SetString("AuthToken", token);
                        HttpContext.Session.SetInt32("UserId", userId);
                        HttpContext.Session.SetInt32("RoleId", roleId);
                        HttpContext.Session.SetString("Email", model.Email);

                        /*return roleId switch
                        {
                            1 => RedirectToAction("Index", "Home"),       // User
                            2 => RedirectToAction("Index", "Librarian"),  // Thủ thư
                            3 => RedirectToAction("Index", "Secretary"),  // Kế toán
                            4 => RedirectToAction("Index", "Manager"),    // Manager
                            5 => RedirectToAction("Index", "Admin"),      // Admin
                            _ => RedirectToAction("Index", "Home")        // Mặc định
                        };*/

                        /// TEST demo to redirect to action
                        return roleId switch
                        {
                            2 => RedirectToAction("Index", "Librarian"),  // Thủ thư
                            5 => RedirectToAction("Index", "Users"),      // Admin
                            _ => RedirectToAction("Index", "Home")        // Mặc định
                        };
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

        // Logout - Xóa session và chuyển về trang Login
        [HttpPost]
        public IActionResult Logout()
        {
            // Xóa toàn bộ session
            HttpContext.Session.Clear();

            return RedirectToAction("Login", "Users");
        }

        // Hoặc có thể dùng GET nếu muốn logout qua link
        [HttpGet]
        public IActionResult LogoutGet()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }

        public IActionResult Register()
        {
            return View();
        }

        //POST data
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Gửi request đăng ký với đầy đủ thông tin
                    string request = $"AUTH|REGISTER|{model.FullName}|{model.Email}|{model.Password}|{model.Phone}|{model.Address}";
                    string response = await _tcpClient.SendRequestAsync(request);

                    // Response: REGISTER_OK|token|userId|roleId
                    if (response.StartsWith("REGISTER_OK"))
                    {
                        var parts = response.Split('|');
                        string token = parts[1];
                        int userId = int.Parse(parts[2]);
                        int roleId = int.Parse(parts[3]);

                        // Lưu thông tin vào Session
                        HttpContext.Session.SetString("AuthToken", token);
                        HttpContext.Session.SetInt32("UserId", userId);
                        HttpContext.Session.SetInt32("RoleId", roleId);
                        HttpContext.Session.SetString("Email", model.Email);

                        // Thông báo đăng ký thành công
                        TempData["SuccessMessage"] = "Đăng ký tài khoản thành công!";

                        // Redirect theo role
                        return roleId switch
                        {
                            5 => RedirectToAction("Index", "Admin"),      // Admin
                            4 => RedirectToAction("Index", "Manager"),    // Quản lý
                            3 => RedirectToAction("Index", "Accountant"), // Kế toán
                            2 => RedirectToAction("Index", "Librarian"),  // Thủ thư
                            1 => RedirectToAction("Index", "Home"),       // Người dùng
                            _ => RedirectToAction("Index", "Home")        // Mặc định
                        };
                    }
                    else if (response.StartsWith("REGISTER_FAIL"))
                    {
                        var parts = response.Split('|');
                        string errorMessage = parts.Length > 1 ? parts[1] : "Đăng ký thất bại!";
                        ModelState.AddModelError("", errorMessage);
                    }
                    else if (response.StartsWith("EMAIL_EXISTS"))
                    {
                        ModelState.AddModelError("Email", "Email này đã được đăng ký!");
                    }
                    else if (response.StartsWith("PHONE_EXISTS"))
                    {
                        ModelState.AddModelError("Phone", "Số điện thoại này đã được đăng ký!");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Đăng ký thất bại! Vui lòng thử lại.");
                    }
                }
                catch (Exception ex)
                {
                    // Log lỗi nếu cần
                    // _logger.LogError(ex, "Lỗi khi đăng ký tài khoản");
                    ModelState.AddModelError("", "Lỗi kết nối server! Vui lòng thử lại sau.");
                }
            }
            return View(model);
        }

        public IActionResult AccessDenied()
        {
            ViewBag.RoleName = HttpContext.Session.GetInt32("RoleId") switch
            {
                1 => "User",
                2 => "Librarian",
                3 => "Secretary",
                4 => "Manager",
                5 => "Admin",
                _ => "Unknown"
            };
            return View();
        }

        // Xem hồ sơ cá nhân - Tất cả user
        public async Task<IActionResult> Profile()
        {
            var authCheck = CheckAuth();
            if (authCheck != null) return authCheck;

            // Xem profile của chính mình
            return View();
        }

        // Quản lý tất cả user - Chỉ Admin
        public async Task<IActionResult> Index()
        {
            var roleCheck = CheckAdminRole();
            if (roleCheck != null) return roleCheck;

            // Logic lấy danh sách user
            // 1️. Lấy danh sách user
            /*string userListResponse = await _tcpClient.SendRequestAsync("GET_ALL_USERS", null);
            List<User> users = new();

            if (!userListResponse.StartsWith("ERROR"))
            {
                users = JsonSerializer.Deserialize<List<User>>(userListResponse, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }*/

            string userListResponse = await _tcpClient.SendRequestAsync("GET_ALL_USERS");
            if (string.IsNullOrWhiteSpace(userListResponse) || !userListResponse.TrimStart().StartsWith("["))
            {
                Console.WriteLine("⚠️ Server response is not valid JSON:");
                Console.WriteLine(userListResponse);
                ViewBag.Error = "Server returned invalid data.";
                return View(new List<User>());
            }
            if (userListResponse.StartsWith("ERROR"))
            {
                ViewBag.Error = userListResponse;
                return View(new List<User>());
            }

            var users = JsonSerializer.Deserialize<List<User>>(userListResponse, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            // 2️. Lấy thống kê
            string statsResponse = await _tcpClient.SendRequestAsync("GET_USER_STATS");
            //var stats = new { TotalUsers = 0, TotalManagers = 0, TotalMembers = 0 };

            if (statsResponse.StartsWith("ERROR"))
            {
                ViewBag.Error = userListResponse;
                return View(new List<User>());
            }

            var stats = JsonSerializer.Deserialize<UserStats>(statsResponse, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            // 3️⃣ Gửi dữ liệu ra View
            ViewBag.TotalUsers = stats?.TotalUsers ?? 0;
            ViewBag.TotalManagers = stats?.TotalManagers ?? 0;
            ViewBag.TotalMembers = stats?.TotalMembers ?? 0;
            return View(users);
            //return View();
        }

        // Tạo user mới - Chỉ Admin
        public IActionResult Create()
        {
            var roleCheck = CheckAdminRole();
            if (roleCheck != null) return roleCheck;

            return View();
        }

        /*[HttpPost]
        public async Task<IActionResult> Create(UserViewModel model)
        {
            var roleCheck = CheckAdminRole();
            if (roleCheck != null) return roleCheck;

            // Logic tạo user
            return RedirectToAction(nameof(Index));
        }*/

        // Xóa user - Chỉ Admin
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var roleCheck = CheckAdminRole();
            if (roleCheck != null) return roleCheck;

            // Logic xóa user
            return RedirectToAction(nameof(Index));
        }
    }
}
