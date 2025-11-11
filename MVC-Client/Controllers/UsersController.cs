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
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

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


                        HttpContext.Session.SetString("AuthToken", token);
                        HttpContext.Session.SetInt32("UserId", userId);
                        HttpContext.Session.SetInt32("RoleId", roleId);
                        HttpContext.Session.SetString("Email", model.Email);

                        return roleId switch
                        {
                            1 => RedirectToAction("Index", "Users"),
                            2 => RedirectToAction("Index", "Home"),
                            3 => RedirectToAction("Index", "Librarian"),
                            4 => RedirectToAction("Index", "Home"),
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
            return RedirectToAction("Login", "Users");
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
        public async Task<IActionResult> Index(int page = 1, int pageSize = 10, string search = "", int? roleFilter = null, string sort = "newest")
        {
            // Kiểm tra quyền Admin
            var roleCheck = CheckAdminRole();
            if (roleCheck != null) return roleCheck;

            // 1️⃣ Lấy danh sách users từ server
            string userListResponse = await _tcpClient.SendRequestAsync("USER|GET_ALL_USERS");

            if (string.IsNullOrWhiteSpace(userListResponse) || !userListResponse.TrimStart().StartsWith("["))
            {
                Console.WriteLine("⚠️ Server response is not valid JSON:");
                Console.WriteLine(userListResponse);
                ViewBag.Error = "Server returned invalid data.";
                return View(new PagedResult<User>(new List<User>(), 0, page, pageSize));
            }

            if (userListResponse.StartsWith("ERROR"))
            {
                ViewBag.Error = userListResponse;
                return View(new PagedResult<User>(new List<User>(), 0, page, pageSize));
            }

            var users = JsonSerializer.Deserialize<List<User>>(userListResponse, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (users == null)
            {
                ViewBag.Error = "Failed to parse user data.";
                return View(new PagedResult<User>(new List<User>(), 0, page, pageSize));
            }

            // 2️⃣ Lấy thống kê
            string statsResponse = await _tcpClient.SendRequestAsync("USER|GET_USER_STATS");

            if (statsResponse.StartsWith("ERROR"))
            {
                ViewBag.Error = statsResponse;
                // Vẫn tiếp tục hiển thị users nhưng không có stats
            }
            else
            {
                var stats = JsonSerializer.Deserialize<UserStats>(statsResponse, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                ViewBag.TotalUsers = stats?.TotalUsers ?? users.Count;
                ViewBag.TotalManagers = stats?.TotalManagers ?? 0;
                ViewBag.TotalMembers = stats?.TotalMembers ?? 0;
            }

            var filteredUsers = users;

            // filter search
            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower();
                filteredUsers = filteredUsers.Where(u =>
                    (u.FullName?.ToLower().Contains(search) ?? false) ||
                    (u.Email?.ToLower().Contains(search) ?? false) ||
                    (u.Phone?.Contains(search) ?? false)
                ).ToList();
            }

            // Filter role
            if (roleFilter.HasValue)
            {
                filteredUsers = filteredUsers.Where(u => u.RoleID == roleFilter.Value).ToList();
            }

            // Sort
            filteredUsers = sort switch
            {
                "oldest" => filteredUsers.OrderBy(u => u.UserID).ToList(),
                "name" => filteredUsers.OrderBy(u => u.FullName).ToList(),
                _ => filteredUsers.OrderByDescending(u => u.UserID).ToList() // newest
            };

            // Paging
            var pagedResult = PagedResult<User>.CreateFromList(filteredUsers, page, pageSize);

            // save filter
            ViewBag.CurrentSearch = search;
            ViewBag.CurrentRoleFilter = roleFilter;
            ViewBag.CurrentSort = sort;
            ViewBag.PageSize = pageSize;

            return View(pagedResult);
        }

        // GET: Users/GetUserDetail
        [HttpGet]
        public async Task<IActionResult> GetUserDetail(int id)
        {
            try
            {
                string response = await _tcpClient.SendRequestAsync($"USER|GET_USER_BY_ID|{id}");

                if (response.StartsWith("ERROR"))
                {
                    return Json(new { success = false, message = response });
                }

                var user = JsonSerializer.Deserialize<User>(response, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return Json(new { success = true, user = user });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // POST: Users/AddUser
        [HttpPost]
        public async Task<IActionResult> AddUser(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // Gán lỗi để hiển thị trong modal
                TempData["ErrorMessage"] = "Dữ liệu không hợp lệ!";
                return RedirectToAction("Index");
            }

            try
            {
                // Mặc định role = 5 (Khách hàng)
                model.RoleId = 5;

                var userData = JsonSerializer.Serialize(new
                {
                    model.FullName,
                    model.Email,
                    model.Phone,
                    model.Password,
                    model.Address,
                    model.RoleId
                });

                string response = await _tcpClient.SendRequestAsync($"USER|ADD_USER|{userData}");

                if (response.StartsWith("ERROR"))
                {
                    TempData["ErrorMessage"] = response;
                    return RedirectToAction("Index");
                }

                TempData["SuccessMessage"] = "Thêm người dùng thành công!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Có lỗi xảy ra: {ex.Message}";
                return RedirectToAction("Index");
            }
        }



        // POST: Users/UpdateUserRole
        [HttpPost]
        public async Task<IActionResult> UpdateUserRole([FromBody] UpdateRoleRequest request)
        {
            try
            {
                string response = await _tcpClient.SendRequestAsync($"USER|UPDATE_ROLE|{request.UserId}|{request.RoleId}");

                if (response.StartsWith("ERROR"))
                {
                    return Json(new { success = false, message = response });
                }

                return Json(new { success = true, message = "Cập nhật vai trò thành công" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // POST: Users/DeleteUser
        [HttpPost]
        public async Task<IActionResult> DeleteUser(int id)
        {
            try
            {
                string response = await _tcpClient.SendRequestAsync($"USER|DELETE_USER|{id}");

                if (response.StartsWith("ERROR"))
                {
                    return Json(new { success = false, message = response });
                }

                return Json(new { success = true, message = "Xóa người dùng thành công" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public class UpdateRoleRequest
        {
            public int UserId { get; set; }
            public int RoleId { get; set; }
        }
    }
}
