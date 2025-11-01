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
                else if (request.StartsWith(TcpProtocol.REGISTER_REQUEST))
                {
                    return ProcessRegisterRequest(request);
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

        //  REGISTER PROCESSOR
        private string ProcessRegisterRequest(string request)
        {
            try
            {
                var parts = request.Split('|');
                if (parts.Length != 6 || parts[0] != TcpProtocol.REGISTER_REQUEST)
                {
                    return TcpProtocol.REGISTER_FAILED;
                }

                string fullName = parts[1];
                string email = parts[2];
                string password = parts[3];
                string phone = parts[4];
                string address = parts[5];

                // Kiểm tra email đã tồn tại
                var existingEmail = _context.Users.FirstOrDefault(u => u.Email == email);
                if (existingEmail != null)
                {
                    _logger?.Invoke($"[{DateTime.Now:HH:mm:ss}] Register failed: Email already exists - {email}");
                    return TcpProtocol.REGISTER_EMAIL_EXISTS + "|Email này đã được đăng ký";
                }

                // Kiểm tra số điện thoại đã tồn tại
                var existingPhone = _context.Users.FirstOrDefault(u => u.Phone == phone);
                if (existingPhone != null)
                {
                    _logger?.Invoke($"[{DateTime.Now:HH:mm:ss}] Register failed: Phone already exists - {phone}");
                    return TcpProtocol.REGISTER_PHONE_EXISTS + "|Số điện thoại này đã được đăng ký";
                }

                // Tạo user mới
                var newUser = new User
                {
                    FullName = fullName,
                    Email = email,
                    Password = password, // Nên hash password trước khi lưu
                    Phone = phone,
                    Address = address,
                    RoleID = 1, // Mặc định là User (roleId = 1)
                    CreatedAt = DateTime.Now
                };

                _context.Users.Add(newUser);
                _context.SaveChanges();

                // Tạo token cho user mới đăng ký
                string token = Guid.NewGuid().ToString();

                // Log thông tin đăng ký thành công
                _logger?.Invoke($"[{DateTime.Now:HH:mm:ss}] New user registered: {email} - {fullName}");

                // Trả về: REGISTER_OK|token|userId|roleId
                return $"{TcpProtocol.REGISTER_SUCCESS}|{token}|{newUser.UserID}|{newUser.RoleID}";
            }
            catch (Exception ex)
            {
                _logger?.Invoke($"[{DateTime.Now:HH:mm:ss}] Register error: {ex.Message}");
                Console.WriteLine($"Register error: {ex.Message}");
                return TcpProtocol.REGISTER_FAILED + "|Có lỗi xảy ra trong quá trình đăng ký";
            }
        }
    }
}
