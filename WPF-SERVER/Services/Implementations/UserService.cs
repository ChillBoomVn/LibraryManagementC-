using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using WPF_SERVER.Data;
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

        public string ProcessRequest(string request)
        {
            try
            {
                if (request.StartsWith(TcpProtocol.PROFILE_UPDATE))
                {
                    return ProcessProfileUpdateRequest(request);
                }
                else if (request == "GET_ALL_USERS")
                {
                    return GetAllUsers();
                }
                else if (request == "GET_USER_STATS")
                {
                    return GetUserStats();
                }
                else if (request == TcpProtocol.PING)
                {
                    return TcpProtocol.PONG;
                }

                return "ERROR|Unknown command";
            }
            catch (Exception ex)
            {
                return $"ERROR|{ex.Message}";
            }
        }

        private string GetUserStats()
        {
            try
            {
                var totalUsers = _context.Users.Count();
                var totalManagers = _context.Users.Count(u => u.Role != null && u.Role.RoleName == "Manager");
                var totalMembers = _context.Users.Count(u => u.Role != null && u.Role.RoleName == "Member");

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
    }
}
