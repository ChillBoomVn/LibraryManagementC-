using Microsoft.AspNetCore.Mvc;
using ProjectPRN222.Models;

namespace ProjectPRN222.Controllers
{
    public class ViewBagController : Controller
    {
        public IActionResult Index()
        {
            List<Role> role = new List<Role> 
            {  new Role { RoleID = 1, RoleName = "Admin" },
               new Role { RoleID = 2, RoleName = "Employee" },
               new Role { RoleID = 3, RoleName = "User" }};
            ViewBag.Roles = role;
            ViewData["Role"] = role;
            return View("ViewBag");
        }
    }
}
