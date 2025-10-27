using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using WPF_SERVER.Data;
using WPF_SERVER.Services.Implementations;

namespace WPF_SERVER.Services
{
    internal class ServiceManager
    {
        public BookService_HoangSon BookService { get; }
        public AuthService AuthService { get; }
<<<<<<< HEAD
=======
        public AccountantService AccountantService { get; }
>>>>>>> 04a192a9da84c0a101cbca7c09f16aa4f16e9526

        public ServiceManager(LibraryContext context)
        {
            BookService = new BookService_HoangSon(context);
            AuthService = new AuthService(context);
<<<<<<< HEAD
=======
            AccountantService=new AccountantService(context);
>>>>>>> 04a192a9da84c0a101cbca7c09f16aa4f16e9526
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
<<<<<<< HEAD
=======
                "ACCOUNTANT" => AccountantService.ProcessRequest(body),
>>>>>>> 04a192a9da84c0a101cbca7c09f16aa4f16e9526
                _ => JsonSerializer.Serialize(new { status = "error", message = "UNKNOWN_COMMAND" })
            };
        }
    }
}
