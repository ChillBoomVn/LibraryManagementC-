using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using WPF_SERVER.Data;
using WPF_SERVER.Models;
using WPF_SERVER.Services.Interfaces;

namespace WPF_SERVER.Services.Implementations
{
    internal class UserService : IUserService
    {
        private readonly LibraryContext _context;

        private readonly Action<string>? _logger;

        public UserService(LibraryContext context, Action<string>? logger = null)
        {
            _context = context;
            _logger = logger;
        }

        public string ProcessRequest(string body)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(body))
                    return "ERROR|Empty request";

                var parts = body.Split('|', 2);
                var action = parts[0].Trim().ToUpper();
                var path = parts.Length > 1 ? parts[1].Trim() : null;

                switch (action)
                {
                    case "PROFILE_UPDATE":
                        if (string.IsNullOrEmpty(path))
                            return "ERROR|Missing data for PROFILE_UPDATE";
                        return ProcessProfileUpdateRequest(path);

                    case "GET_ALL_USERS":
                        return GetAllUsers();

                    case "GET_USER_STATS":
                        return GetUserStats();

                    case "GET_USER_BY_ID":
                        if (string.IsNullOrEmpty(path))
                            return "ERROR|Missing user ID";
                        return GetUserById(path);

                    case "ADD_USER":
                        if (string.IsNullOrEmpty(path))
                            return "ERROR|Missing user data";
                        return AddUser(path);

                    case "DELETE_USER":
                        if (string.IsNullOrEmpty(path))
                            return "ERROR|Missing user ID";
                        return PostDeleteUser(path);

                    case "PING":
                        return TcpProtocol.PONG;

                    default:
                        return $"ERROR|Unknown command: {action}";
                }
            }
            catch (Exception ex)
            {
                _logger?.Invoke($"[UserService] ProcessRequest error: {ex.Message}");
                return $"ERROR|{ex.Message}";
            }
        }
        private string GetUserStats()
        {
            try
            {
                var totalUsers = _context.Users.Count();
                var totalManagers = _context.Users.Count(u => u.Role != null && u.RoleID == 2);
                var totalMembers = _context.Users.Count(u => u.Role != null && (u.RoleID == 2 || u.RoleID == 3 || u.RoleID == 4 || u.RoleID == 5));

                var stats = new
                {
                    TotalUsers = totalUsers,
                    TotalManagers = totalManagers,
                    TotalMembers = totalMembers
                };

                return JsonSerializer.Serialize(stats);
            }
            catch (Exception ex)
            {
                _logger?.Invoke($"[UserService] GetUserStats error: {ex.Message}");
                return $"ERROR|{ex.Message}";
            }
        }

        private string GetAllUsers()
        {
            try
            {
                var users = _context.Users
                    .Select(u => new
                    {
                        u.UserID,
                        u.FullName,
                        u.Email,
                        u.Phone,
                        u.Address,
                        u.RoleID,
                        RoleName = u.Role != null ? u.Role.RoleName : "Unknown",
                        u.CreatedAt
                    })
                    .ToList();

                return JsonSerializer.Serialize(users);
            }
            catch (Exception ex)
            {
                _logger?.Invoke($"[UserService] GetAllUsers error: {ex.Message}");
                return $"ERROR|{ex.Message}";
            }
        }

        private string ProcessProfileUpdateRequest(string request)
        {
            try
            {
                // Request format: PROFILE_UPDATE|userId|fullName|email|phone|address
                var parts = request.Split('|');

                if (parts.Length < 6)
                {
                    return $"{TcpProtocol.PROFILE_UPDATE_FAILED}|Invalid request format";
                }

                int userId = int.Parse(parts[1]);
                string fullName = parts[2];
                string email = parts[3];
                string phone = parts[4];
                string address = parts[5];

                // Tìm user trong database
                var user = _context.Users.FirstOrDefault(u => u.UserID == userId);
                if (user == null)
                {
                    return $"{TcpProtocol.PROFILE_UPDATE_FAILED}|User not found";
                }

                // CHECK EMAIL DUPLIACATE EXCEPT SELF
                bool emailExists = _context.Users.Any(u => u.Email == email && u.UserID != userId);
                if (emailExists)
                {
                    return TcpProtocol.EMAIL_EXISTS;
                }

                // UPDATE INFO
                user.FullName = fullName;
                user.Email = email;
                user.Phone = phone;
                user.Address = address;

                _context.Users.Update(user);
                _context.SaveChanges();

                _logger?.Invoke($"[{DateTime.Now:HH:mm:ss}] Updated profile: {user.Email} (ID: {userId})");

                return TcpProtocol.PROFILE_UPDATE_SUCCESS;
            }
            catch (Exception ex)
            {
                _logger?.Invoke($"[{DateTime.Now:HH:mm:ss}] Update profile error: {ex.Message}");
                return $"{TcpProtocol.PROFILE_UPDATE_FAILED}|{ex.Message}";
            }
        }

        private string GetUserById(string request)
        {
            try
            {
                // Request format: GET_USER_BY_ID|userId
                
                if (!int.TryParse(request, out int userId))
                {
                    return "ERROR|Invalid user ID";
                }

                var user = _context.Users
                    .Where(u => u.UserID == userId)
                    .Select(u => new
                    {
                        u.UserID,
                        u.FullName,
                        u.Email,
                        u.Phone,
                        u.Address,
                        u.RoleID,
                        RoleName = u.Role != null ? u.Role.RoleName : "Unknown",
                        u.CreatedAt
                    })
                    .FirstOrDefault();

                if (user == null)
                {
                    return "ERROR|User not found";
                }

                _logger?.Invoke($"[{DateTime.Now:HH:mm:ss}] Get user by ID: {userId}");
                return JsonSerializer.Serialize(user);
            }
            catch (Exception ex)
            {
                _logger?.Invoke($"[UserService] GetUserById error: {ex.Message}");
                return $"ERROR|{ex.Message}";
            }
        }

        private string AddUser(string request)
        {
            try
            {
                // Request format: ADD_USER|jsonData
                var parts = request.Split(new[] { '|' }, 2);
                if (parts.Length < 2)
                {
                    return "ERROR|Invalid request format";
                }

                var jsonData = parts[1];
                var userData = JsonSerializer.Deserialize<UserDTO>(jsonData, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (userData == null)
                {
                    return "ERROR|Invalid user data";
                }

                // Validate email
                if (string.IsNullOrWhiteSpace(userData.Email))
                {
                    return "ERROR|Email is required";
                }

                // Check email exists
                bool emailExists = _context.Users.Any(u => u.Email == userData.Email);
                if (emailExists)
                {
                    return "ERROR|Email already exists";
                }

                // Hash password (nên sử dụng BCrypt hoặc similar)
                //string hashedPassword = HashPassword(userData.Password);

                // Create new user
                var newUser = new User
                {
                    FullName = userData.FullName,
                    Email = userData.Email,
                    Phone = userData.Phone,
                    Address = userData.Address,
                    Password = userData.Password,
                    RoleID = userData.RoleID,
                    CreatedAt = DateTime.Now
                };

                _context.Users.Add(newUser);
                _context.SaveChanges();

                _logger?.Invoke($"[{DateTime.Now:HH:mm:ss}] Added new user: {newUser.Email} (ID: {newUser.UserID})");

                return "SUCCESS|User added successfully";
            }
            catch (Exception ex)
            {
                _logger?.Invoke($"[UserService] AddUser error: {ex.Message}");
                return $"ERROR|{ex.Message}";
            }
        }

        private string PostDeleteUser(string request)
        {
            try
            {
                // Request format: DELETE_USER|userId
                
                if (!int.TryParse(request, out int userId))
                {
                    return "ERROR|Invalid user ID";
                }

                var user = _context.Users.FirstOrDefault(u => u.UserID == userId);
                if (user == null)
                {
                    return "ERROR|User not found";
                }

                // Check if user has related data (optional - prevent deleting users with loans, etc.)
                // var hasLoans = _context.Loans.Any(l => l.UserID == userId);
                // if (hasLoans)
                // {
                //     return "ERROR|Cannot delete user with active loans";
                // }

                _context.Users.Remove(user);
                _context.SaveChanges();

                _logger?.Invoke($"[{DateTime.Now:HH:mm:ss}] Deleted user: {user.Email} (ID: {userId})");

                return "SUCCESS|User deleted successfully";
            }
            catch (Exception ex)
            {
                _logger?.Invoke($"[UserService] DeleteUser error: {ex.Message}");
                return $"ERROR|{ex.Message}";
            }
        }
    }

    public class UserDTO
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Password { get; set; }
        public int RoleID { get; set; }
    }
}
