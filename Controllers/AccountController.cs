using Microsoft.AspNetCore.Mvc;

namespace ProjectPRN222.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
