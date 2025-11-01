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

        // 👇 Thêm logger để ghi log ra ListBox GUI
        private readonly Action<string>? _logger;

        public UserService(LibraryContext context, Action<string>? logger = null)
        {
            _context = context;
            _logger = logger;
        }

        public string ProcessRequest(string request)
        {
            throw new NotImplementedException();
        }
        //public string ProcessRequest(string request)
        //{
        //    try
        //    {
        //        if (request.StartsWith(TcpProtocol.LOGIN_REQUEST))
        //        {
        //            return ProcessGetRequest(request);
        //        }
        //        // Các request khác của bạn (book, etc.)
        //        /*else if (request.StartsWith("GET_BOOKS"))
        //        {
        //            return ProcessGetBooks(request);
        //        }*/
        //        else if (request == TcpProtocol.PING)
        //        {
        //            return TcpProtocol.PONG;
        //        }

        //        return "ERROR|Unknown command";
        //    }
        //    catch (Exception ex)
        //    {
        //        return $"ERROR|{ex.Message}";
        //    }
        //}
    }
}
