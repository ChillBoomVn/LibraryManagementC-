using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers
{
    public class HomeController : Controller
    {
        
        // Action cho trang chủ
        public IActionResult Index()
        {
            List<string> names = new List<string> { "An", "Bình", "Cường" };
            // Có thể truyền dữ liệu sang view nếu cần
            ViewData["Message"] = "Chào mừng đến hệ thống quản lý thư viện!";
            return View(names);
        }

        // Ví dụ: Action About (nếu bạn cần thêm)
        public IActionResult About()
        {
            return View();
        }
    }
}
