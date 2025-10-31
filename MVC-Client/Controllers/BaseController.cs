using Microsoft.AspNetCore.Mvc;

namespace MVC_Client.Controllers
{
    public class BaseController : Controller
    {
        protected int? CurrentUserId => HttpContext.Session.GetInt32("UserId");
        protected int? CurrentRoleId => HttpContext.Session.GetInt32("RoleId");
        protected string? CurrentEmail => HttpContext.Session.GetString("Email");
        protected string? AuthToken => HttpContext.Session.GetString("AuthToken");

        protected bool IsAuthenticated => CurrentUserId.HasValue;
        protected bool IsUser => CurrentRoleId == 1;
        protected bool IsLibrarian => CurrentRoleId == 2;
        protected bool IsSecretary => CurrentRoleId == 3;
        protected bool IsManager => CurrentRoleId == 4;
        protected bool IsAdmin => CurrentRoleId == 5;
        
        // Kiểm tra đã đăng nhập hay chưa
        protected IActionResult CheckAuth()
        {
            if (!IsAuthenticated)
            {
                return RedirectToAction("Login", "Account");
            }
            return null;
        }

        // Kiểm tra từng Role cụ thể
        protected IActionResult CheckAdminRole()
        {
            var authCheck = CheckAuth();
            if (authCheck != null) return authCheck;

            if (!IsAdmin)
            {
                return RedirectToAction("AccessDenied", "Account");
            }
            return null;
        }

        protected IActionResult CheckManagerRole()
        {
            var authCheck = CheckAuth();
            if (authCheck != null) return authCheck;

            if (!IsManager)
            {
                return RedirectToAction("AccessDenied", "Account");
            }
            return null;
        }

        protected IActionResult CheckSecretaryRole()
        {
            var authCheck = CheckAuth();
            if (authCheck != null) return authCheck;

            if (!IsSecretary)
            {
                return RedirectToAction("AccessDenied", "Account");
            }
            return null;
        }

        protected IActionResult CheckLibrarianRole()
        {
            var authCheck = CheckAuth();
            if (authCheck != null) return authCheck;

            if (!IsLibrarian)
            {
                return RedirectToAction("AccessDenied", "Account");
            }
            return null;
        }

        // Kiểm tra nhiều Role cùng 1 lúc
        // Ví dụ 1 trang nhưng sẽ có nhiều Role vào được
        protected IActionResult CheckRoles(params int[] allowedRoleIds)
        {
            var authCheck = CheckAuth();
            if (authCheck != null) return authCheck;

            if (!CurrentRoleId.HasValue || !allowedRoleIds.Contains(CurrentRoleId.Value))
            {
                return RedirectToAction("AccessDenied", "Account");
            }
            return null;
        }

        // Kiểm tra role có quyền cao hơn hoặc bằng
        /*protected bool HasMinimumRole(int minimumRoleId)
        {
            return CurrentRoleId.HasValue && CurrentRoleId.Value >= minimumRoleId;
        }*/
    }
}
