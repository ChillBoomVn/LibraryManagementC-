using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using MVC_Client.Models;
using MVC_Client.Services;
namespace MVC_Client.Controllers
{
    public class AccountantController : Controller
    {
        private readonly TcpClientService _tcpClient;

        public AccountantController()
        {
            _tcpClient = new TcpClientService();
        }

        public IActionResult Index()
        {
            return View();
        }


        public async Task<IActionResult> Fees(string? searchName, DateTime? startDate, DateTime? endDate, int page = 1)
        {
            int pageSize = 5;

            // --- Request 1: Lấy danh sách BorrowCard (phân trang) ---
            string listRequest = $"ACCOUNTANT|GET_FEES|searchName={searchName}|startDate={startDate:yyyy-MM-dd}|endDate={endDate:yyyy-MM-dd}|page={page}|pageSize={pageSize}";
            string listResponse = await _tcpClient.SendRequestAsync(listRequest);

            if (listResponse.StartsWith("ERROR"))
            {
                ViewBag.Error = listResponse;
                return View(new List<BorrowCard>());
            }

            List<BorrowCard> pagedData = new();
            int totalPages = 1;
            try
            {
                using (JsonDocument doc = JsonDocument.Parse(listResponse))
                {
                    totalPages = doc.RootElement.GetProperty("totalPages").GetInt32();

                    pagedData = JsonSerializer.Deserialize<List<BorrowCard>>(
                        doc.RootElement.GetProperty("data").GetRawText(),
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                    ) ?? new List<BorrowCard>();
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"JSON parse error (list): {ex.Message}";
                return View(new List<BorrowCard>());
            }

            // --- Request 2: Lấy dữ liệu thống kê toàn bộ ---
            string statsRequest = $"ACCOUNTANT|GET_FEES_STATS|searchName={searchName}|startDate={startDate:yyyy-MM-dd}|endDate={endDate:yyyy-MM-dd}";
            string statsResponse = await _tcpClient.SendRequestAsync(statsRequest);

            if (!statsResponse.StartsWith("ERROR"))
            {
                try
                {
                    using (JsonDocument doc = JsonDocument.Parse(statsResponse))
                    {
                        var allData = JsonSerializer.Deserialize<List<BorrowCard>>(
                            doc.RootElement.GetProperty("data").GetRawText(),
                            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                        );

                        // Tính toán thống kê
                        var borrowCountByCustomer = allData
                            .GroupBy(b => b.Card?.User?.FullName ?? "Không xác định")
                            .Select(g => new
                            {
                                Customer = g.Key,
                                BorrowCount = g.Count()
                            })
                            .ToList();

                        int borrowedCount = allData.Count(b => b.Status.Equals("Borrowed", StringComparison.OrdinalIgnoreCase));
                        int overdueCount = allData.Count(b => b.Status.Equals("Overdue", StringComparison.OrdinalIgnoreCase));
                        int returnedCount = allData.Count(b => b.Status.Equals("Returned", StringComparison.OrdinalIgnoreCase));

                        // Gửi dữ liệu sang View
                        ViewBag.CustomerNames = borrowCountByCustomer.Select(x => x.Customer).ToList();
                        ViewBag.BorrowCounts = borrowCountByCustomer.Select(x => x.BorrowCount).ToList();
                        ViewBag.BorrowedCount = borrowedCount;
                        ViewBag.OverdueCount = overdueCount;
                        ViewBag.ReturnedCount = returnedCount;
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.ErrorStats = $"JSON parse error (stats): {ex.Message}";
                }
            }
            else
            {
                ViewBag.ErrorStats = statsResponse;
            }

            // --- Thông tin phân trang ---
            ViewData["TotalPages"] = totalPages;
            ViewData["CurrentPage"] = page;
            ViewData["SearchName"] = searchName;
            ViewData["StartDate"] = startDate?.ToString("yyyy-MM-dd");
            ViewData["EndDate"] = endDate?.ToString("yyyy-MM-dd");
            ViewData["PageSize"] = pageSize;

            return View(pagedData);
        }


        public async Task<IActionResult> Payments()
        {

            return View();
        }

        public async Task<IActionResult> Penalties(string? searchName, string? searchBook, string? status, DateTime? startDate, DateTime? endDate, int page = 1)
        {

            int pageSize = 5;

            string request =
                $"ACCOUNTANT|GET_PENALTY|searchName={searchName}|searchBook={searchBook}|status={status}|startDate={startDate:yyyy-MM-dd}|endDate={endDate:yyyy-MM-dd}|page={page}|pageSize={pageSize}";

            string response = await _tcpClient.SendRequestAsync(request);
            Console.WriteLine($"Response from server: {response}");

            if (response.StartsWith("ERROR"))
            {
                ViewBag.Error = response;
                return View(new List<BorrowCard>());
            }

            try
            {
                using (JsonDocument doc = JsonDocument.Parse(response))
                {
                    int total = doc.RootElement.GetProperty("total").GetInt32();
                    int totalPages = doc.RootElement.GetProperty("totalPages").GetInt32();

                    var data = JsonSerializer.Deserialize<List<BorrowCard>>(
                        doc.RootElement.GetProperty("data").GetRawText(),
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                    ) ?? new List<BorrowCard>();


                    ViewData["TotalPages"] = totalPages;
                    ViewData["CurrentPage"] = page;
                    ViewData["SearchName"] = searchName;
                    ViewData["SearchBook"] = searchBook;
                    ViewData["Status"] = status;
                    ViewData["StartDate"] = startDate?.ToString("yyyy-MM-dd");
                    ViewData["EndDate"] = endDate?.ToString("yyyy-MM-dd");
                    ViewData["PageSize"] = pageSize;

                    return View(data);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Lỗi phân tích JSON: {ex.Message}";
                return View(new List<BorrowCard>());
            }
        }
        public async Task<IActionResult> Reports()
        {

            return View();
        }

    }
}
