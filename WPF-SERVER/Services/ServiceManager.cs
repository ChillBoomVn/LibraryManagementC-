using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using WPF_SERVER.Data;
using WPF_SERVER.Services.Implementations;
using WPF_SERVER.Services.Interfaces;

namespace WPF_SERVER.Services
{
    internal class ServiceManager
    {
        public BookService_HoangSon BookService { get; }
        public AuthService AuthService { get; }

        public ManagerService ManagerService { get; } 

        public UserService UserService { get; }
        public AccountantService AccountantService { get; }
        public BookService_DuyTuan LibrarianService { get; }


        public ServiceManager(LibraryContext context)
        {
            BookService = new BookService_HoangSon(context);
            AuthService = new AuthService(context);

            ManagerService = new ManagerService(context);

            AccountantService=new AccountantService(context);
            LibrarianService = new BookService_DuyTuan(context);
            UserService = new UserService(context);


        }

        public string ProcessRequest(string request)
        {
            if (string.IsNullOrWhiteSpace(request))
                return JsonSerializer.Serialize(new { status = "error", message = "Empty request" });

            var parts = request.Split('|', 2);
            var command = parts[0].ToUpperInvariant();
            var body = parts.Length > 1 ? parts[1] : "";

            return command switch
            {
                "BOOK" => BookService.ProcessRequest(body),
                "AUTH" => AuthService.ProcessRequest(body),

                "MANAGER" => ManagerService.ProcessRequest(body),

                "USER" => UserService.ProcessRequest(body),
                "ACCOUNTANT" => AccountantService.ProcessRequest(body),
                "LIBRARIAN" => LibrarianService.ProcessRequest(body),

                _ => JsonSerializer.Serialize(new { status = "error", message = "UNKNOWN_COMMAND" })
            };
        }
    }
}
