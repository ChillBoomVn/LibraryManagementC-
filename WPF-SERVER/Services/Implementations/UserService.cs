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
