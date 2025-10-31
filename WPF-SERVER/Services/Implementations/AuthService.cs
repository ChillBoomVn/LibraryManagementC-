using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WPF_SERVER.Data;
using WPF_SERVER.Models;
using WPF_SERVER.Network;
using WPF_SERVER.Services.Interfaces;

namespace WPF_SERVER.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly LibraryContext _context;
        private readonly JsonSerializerOptions _options;

        // 👇 Thêm logger để ghi log ra ListBox GUI
        private readonly Action<string>? _logger;

        public AuthService(LibraryContext context, Action<string>? logger = null)
        {
            _context = context;
            _logger = logger;
            _options = new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.IgnoreCycles,
                PropertyNameCaseInsensitive = true
            };
        }

        public string ProcessRequest(string request)
        {
            try
            {
                if (request.StartsWith(TcpProtocol.LOGIN_REQUEST))
                {
                    return ProcessLoginRequest(request);
                }
                // Các request khác của bạn (book, etc.)
                /*else if (request.StartsWith("GET_BOOKS"))
                {
                    return ProcessGetBooks(request);
                }*/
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

        //  LOGIN PROCESSOR
        private string ProcessLoginRequest(string request)
        {
            try
            {
                var parts = request.Split('|');
                if (parts.Length != 3 || parts[0] != TcpProtocol.LOGIN_REQUEST)
                {
                    return TcpProtocol.LOGIN_FAILED;
                }

                string email = parts[1];
                string password = parts[2];

                var userAccount = _context.Users
                    .Include(u => u.Role)
                    .FirstOrDefault(u => u.Email == email && u.Password == password);

                if (userAccount != null)
                {
                    string token = Guid.NewGuid().ToString();

                    // Log thông tin đăng nhập
                    _logger?.Invoke($"[{DateTime.Now:HH:mm:ss}] User logged in: {email} (Role: {userAccount.RoleID})");

                    // Trả về: LOGIN_OK|token|userId|roleId
                    return $"{TcpProtocol.LOGIN_SUCCESS}|{token}|{userAccount.UserID}|{userAccount.RoleID}";
                }

                return TcpProtocol.LOGIN_FAILED;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Login error: {ex.Message}");
                return TcpProtocol.LOGIN_FAILED;
            }
        }
    }
}
