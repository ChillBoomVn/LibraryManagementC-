using Microsoft.AspNetCore.Mvc;
using MVC_Client.Services;
using System.Text.Json;

namespace MVC_Client.Controllers
{
    public class ManagerController : BaseController
    {
        private readonly TcpClientService _tcp;
        public ManagerController(TcpClientService tcp) => _tcp = tcp;

        public async Task<IActionResult> Index()
        {
            return View();
        }


        [HttpGet]
        public async Task<IActionResult> ActiveUsers(string searchName, DateTime? startDate, DateTime? endDate, int top = 10, int page = 1)
        {
            if (CheckManagerRole() is IActionResult chk) return chk;

            startDate ??= DateTime.Today.AddMonths(-1);
            endDate ??= DateTime.Today;

            string req = $"MANAGER|GET_ACTIVE_USERS|{top}";
            if (!string.IsNullOrEmpty(searchName)) req += $"|searchName={searchName}";
            if (startDate.HasValue) req += $"|startDate={startDate:yyyy-MM-dd}";
            if (endDate.HasValue) req += $"|endDate={endDate:yyyy-MM-dd}";
            req += $"|page={page}";

            string res = await _tcp.SendRequestAsync(req);
            var model = new List<object>();
            int totalPages = 1;

            if (res.Contains("\"status\":\"success\""))
            {
                using var doc = JsonDocument.Parse(res);
                totalPages = doc.RootElement.GetProperty("totalPages").GetInt32();
                var data = doc.RootElement.GetProperty("data").EnumerateArray();
                foreach (var item in data)
                {
                    model.Add(new
                    {
                        UserID = item.GetProperty("UserID").GetInt32(),
                        FullName = item.GetProperty("FullName").GetString(),
                        BorrowCount = item.GetProperty("BorrowCount").GetInt32(),
                        LastBorrowDate = item.TryGetProperty("LastBorrowDate", out var dt) ? (DateTime?)dt.GetDateTime() : null,
     
                    });
                }
            }
            else
            {
                ViewBag.Error = "Không thể lấy dữ liệu người dùng tích cực.";
            }

            string chartReq = req.Replace($"|page={page}", "");
            string chartRes = await _tcp.SendRequestAsync(chartReq);
            if (chartRes.Contains("\"status\":\"success\""))
            {
                using var doc = JsonDocument.Parse(chartRes);
                var all = doc.RootElement.GetProperty("data").EnumerateArray();
                ViewBag.FullNames = new List<string>();
                ViewBag.BorrowCounts = new List<int>();
                foreach (var item in all)
                {
                    ViewBag.FullNames.Add(item.GetProperty("FullName").GetString());
                    ViewBag.BorrowCounts.Add(item.GetProperty("BorrowCount").GetInt32());
                }
            }

            ViewData["SearchName"] = searchName;
            ViewData["StartDate"] = startDate.Value.ToString("yyyy-MM-dd");
            ViewData["EndDate"] = endDate.Value.ToString("yyyy-MM-dd");
            ViewData["Top"] = top;
            ViewData["CurrentPage"] = page;
            ViewData["TotalPages"] = totalPages;

            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> BookStats(int page = 1, int pageSize = 10, string searchTitle = null)
        {
            if (CheckManagerRole() is IActionResult chk) return chk;

            string req = $"MANAGER|GET_BOOK_STATS|page={page}|pageSize={pageSize}";
            if (!string.IsNullOrEmpty(searchTitle)) req += $"|searchTitle={searchTitle}";

            string res = await _tcp.SendRequestAsync(req);

            var model = new List<object>();
            int totalPages = 1;

            if (res.Contains("\"status\":\"success\""))
            {
                using var doc = JsonDocument.Parse(res);
                totalPages = doc.RootElement.GetProperty("totalPages").GetInt32();
                var data = doc.RootElement.GetProperty("data").EnumerateArray();
                foreach (var item in data)
                {
                    model.Add(new
                    {
                        BookID = item.GetProperty("BookID").GetInt32(),
                        Title = item.GetProperty("Title").GetString(),
                        Total = item.GetProperty("Total").GetInt32(),
                        Available = item.GetProperty("Available").GetInt32(),
                        Borrowed = item.GetProperty("Borrowed").GetInt32()
                    });
                }
            }

            ViewData["SearchTitle"] = searchTitle;
            ViewData["CurrentPage"] = page;
            ViewData["TotalPages"] = totalPages;

            return View(model);
        }
    }
    }