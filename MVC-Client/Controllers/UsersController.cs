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

                        // save info to Session
                        HttpContext.Session.SetString("AuthToken", token);
                        HttpContext.Session.SetInt32("UserId", userId);
                        HttpContext.Session.SetInt32("RoleId", roleId);
                        HttpContext.Session.SetString("Email", model.Email);

                        return roleId switch
                        {
                            1 => RedirectToAction("Index", "Users"),
                            2 => RedirectToAction("Index", "Manager"),
                            3 => RedirectToAction("Index", "Librarian"),  
                            4 => RedirectToAction("Index", "Accountant"),
                            5 => RedirectToAction("Index", "Home"),  
                            _ => RedirectToAction("Index", "Home")        // Default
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

        // Logout - Delete session and return to Login page
        [HttpPost]
        public IActionResult Logout()
        {
            // delete session
            HttpContext.Session.Clear();

            return RedirectToAction("Login", "Users");
        }
       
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
                    // Sent request
                    string request = $"AUTH|REGISTER|{model.FullName}|{model.Email}|{model.Password}|{model.Phone}|{model.Address}";
                    string response = await _tcpClient.SendRequestAsync(request);

                    // Response: REGISTER_OK|token|userId|roleId
                    if (response.StartsWith("REGISTER_OK"))
                    {
                        var parts = response.Split('|');
                        string token = parts[1];
                        int userId = int.Parse(parts[2]);
                        int roleId = int.Parse(parts[3]);

                        // save to Session
                        HttpContext.Session.SetString("AuthToken", token);
                        HttpContext.Session.SetInt32("UserId", userId);
                        HttpContext.Session.SetInt32("RoleId", roleId);
                        HttpContext.Session.SetString("Email", model.Email);

                        // notification success
                        TempData["SuccessMessage"] = "Đăng ký tài khoản thành công!";

                        // Redirect theo role
                        return roleId switch
                        {
                            1 => RedirectToAction("Index", "Admin"),      // Admin
                            2 => RedirectToAction("Index", "Manager"),    // Quản lý
                            4 => RedirectToAction("Index", "Accountant"), // Kế toán
                            3 => RedirectToAction("Index", "Librarian"),  // Thủ thư
                            5 => RedirectToAction("Index", "Home"),       // Người dùng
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
                5 => "User",
                3 => "Librarian",
                4 => "Accountant",
                2 => "Manager",
                1 => "Admin",
                _ => "Unknown"
            };
                        return View();
        }

        // view profile - all user
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            // GET info user từ session
            int? userId = HttpContext.Session.GetInt32("UserId");
            string? token = HttpContext.Session.GetString("AuthToken");

            // if not login → Login page
            if (userId == null || string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Users");
            }

            try
            {
                string request = $"AUTH|GET_PROFILE|{userId}";
                string response = await _tcpClient.SendRequestAsync(request);

                if (response.StartsWith("PROFILE_OK"))
                {
                    var parts = response.Split('|');
                    var user = new User
                    {
                        UserID = userId.Value,
                        FullName = parts[1],
                        Email = parts[2],
                        Phone = parts[3],
                        Address = parts[4],
                    };
                    return View(user);
                }
                else
                {
                    ViewBag.ErrorMessage = "Không thể tải thông tin người dùng.";
                    return View("Error");
                }
            }
            catch
            {
                ViewBag.ErrorMessage = "Lỗi kết nối đến server.";
                return View("Error");
            }
        }

        // POST: Account/UpdateProfile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(User model)
        {
            // GET UserId from Session
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null || userId != model.UserID)
            {
                TempData["ErrorMessage"] = "Phiên đăng nhập đã hết hạn!";
                return RedirectToAction("Login", "Users");
            }

            // Bỏ validation cho các trường không cần
            ModelState.Remove("Password");
            ModelState.Remove("Cards");
            ModelState.Remove("Carts");

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Dữ liệu không hợp lệ!";
                return RedirectToAction("Profile");
            }

            try
            {
                // Sent request to server by TCP
                // Format: ACCOUNT|UPDATE|UserId|FullName|Email|Phone|Address
                string request = $"USER|PROFILE_UPDATE|{userId}|{model.FullName}|{model.Email}|{model.Phone}|{model.Address}";
                string response = await _tcpClient.SendRequestAsync(request);

                
                if (response.StartsWith("PROFILE_UPDATE_OK"))
                {
                    // Cập nhật lại session
                    HttpContext.Session.SetString("FullName", model.FullName ?? "");
                    HttpContext.Session.SetString("Email", model.Email ?? "");

                    TempData["SuccessMessage"] = "Cập nhật thông tin thành công!";
                    return RedirectToAction("Profile");
                }
                else if (response.StartsWith("EMAIL_EXISTS"))
                {
                    TempData["ErrorMessage"] = "Email này đã được sử dụng bởi tài khoản khác!";
                    return View("Profile", model);
                }
                else if (response.StartsWith("PROFILE_UPDATE_FAIL"))
                {
                    var parts = response.Split('|');
                    string message = parts.Length > 1 ? parts[1] : "Cập nhật thất bại!";
                    TempData["ErrorMessage"] = message;
                    return View("Profile", model);
                }
                else
                {
                    TempData["ErrorMessage"] = "Phản hồi không hợp lệ từ server!";
                    return RedirectToAction("Profile");
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Không thể kết nối đến server. Vui lòng thử lại!";
                return RedirectToAction("Profile");
            }
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(string CurrentPassword, string NewPassword, string ConfirmPassword)
        {
            // Logic đổi mật khẩu
            TempData["PasswordSuccess"] = "Đổi mật khẩu thành công!";
            return RedirectToAction("Profile");
        }

        // manage user - only Admin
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
