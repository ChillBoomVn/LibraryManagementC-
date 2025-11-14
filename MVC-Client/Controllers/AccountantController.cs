using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using MVC_Client.Models;
using MVC_Client.Models.Phong;
using MVC_Client.Services;
namespace MVC_Client.Controllers
{
    public class AccountantController : BaseController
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


        public async Task<IActionResult> Fees(string? searchName, string? dateType, DateTime? startDate, DateTime? endDate, int page = 1)
        {
            int pageSize = 5;

            // --- Request 1: Lấy danh sách BorrowCard (phân trang) ---
            string listRequest = $"ACCOUNTANT|GET_FEES|searchName={searchName}|dateType={dateType}|startDate={startDate:yyyy-MM-dd}|endDate={endDate:yyyy-MM-dd}|page={page}|pageSize={pageSize}";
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
            string statsRequest = $"ACCOUNTANT|GET_FEES_STATS";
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

            ViewData["DateType"] = dateType;
            ViewData["TotalPages"] = totalPages;
            ViewData["CurrentPage"] = page;
            ViewData["SearchName"] = searchName;
            ViewData["StartDate"] = startDate?.ToString("yyyy-MM-dd");
            ViewData["EndDate"] = endDate?.ToString("yyyy-MM-dd");
            ViewData["PageSize"] = pageSize;

            return View(pagedData);
        }


        public async Task<IActionResult> Penalties(string? searchName, string? searchBook, string? status, string? dateType, DateTime? startDate, DateTime? endDate, int page = 1)
        {

            int pageSize = 5;

            string request =
                $"ACCOUNTANT|GET_PENALTY|searchName={searchName}|searchBook={searchBook}|status={status}|dateType={dateType}|startDate={startDate:yyyy-MM-dd}|endDate={endDate:yyyy-MM-dd}|page={page}|pageSize={pageSize}";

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


                    var penalties = new Dictionary<int, double>();
                    foreach (var b in data)
                    {
                        DateTime checkDate = b.ReturnDate ?? DateTime.Now;
                        int overdueDays = (checkDate > b.DueDate)
                            ? (checkDate - b.DueDate).Days
                            : 0;

                        double penalty = overdueDays * 5000;
                        penalties[b.BorrowID] = penalty;
                    }



                    ViewBag.Penalties = penalties;
                    ViewData["TotalPages"] = totalPages;
                    ViewData["CurrentPage"] = page;
                    ViewData["SearchName"] = searchName;
                    ViewData["SearchBook"] = searchBook;
                    ViewData["DateType"] = dateType;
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

        public async Task<IActionResult> Reports(int? year, int? month)
        {
            try
            {
                int selectedYear = year ?? DateTime.Now.Year;
                int? selectedMonth = month;

                string request = $"ACCOUNTANT|GET_REPORTS|year={selectedYear}|month={selectedMonth}";
                string response = await _tcpClient.SendRequestAsync(request);

                // --- 2️⃣ Kiểm tra phản hồi ---
                if (response.StartsWith("ERROR"))
                {
                    ViewBag.Error = response;
                    return View(new List<BorrowCard>());
                }


                using (JsonDocument doc = JsonDocument.Parse(response))
                {

                    // --- 4️⃣ Đọc dữ liệu ---
                    var summary = doc.RootElement.GetProperty("summary");
                    var monthlyRevenue = JsonSerializer.Deserialize<List<Dictionary<string, object>>>(
                        doc.RootElement.GetProperty("monthlyRevenue").GetRawText(),
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    var topBooks = JsonSerializer.Deserialize<List<BorrowCard>>(
                        doc.RootElement.GetProperty("topBooks").GetRawText(),
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    var topDebtors = JsonSerializer.Deserialize<List<TopDebtorReport>>(
                        doc.RootElement.GetProperty("topDebtors").GetRawText(),
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    var borrowCards = JsonSerializer.Deserialize<List<BorrowCard>>(
                        doc.RootElement.GetProperty("data").GetRawText(),
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    // --- 5️⃣ Gửi sang View ---
                    ViewBag.SelectedYear = summary.GetProperty("year").GetInt32();
                    ViewBag.SelectedMonth = summary.GetProperty("month").ValueKind != JsonValueKind.Null
                        ? summary.GetProperty("month").GetInt32()
                        : (int?)null;
                    ViewBag.TotalBorrowed = summary.GetProperty("totalBorrowed").GetInt32();
                    ViewBag.TotalReturned = summary.GetProperty("totalReturned").GetInt32();
                    ViewBag.TotalOverdue = summary.GetProperty("totalOverdue").GetInt32();
                    ViewBag.TotalFine = summary.GetProperty("totalFine").GetDecimal();
                    ViewBag.GrandTotal = summary.GetProperty("grandTotal").GetInt32();
                    ViewBag.MonthlyRevenue = monthlyRevenue;
                    ViewBag.TopBooks = topBooks;
                    ViewBag.TopDebtors = topDebtors;

                    return View(borrowCards);



                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Lỗi khi tải báo cáo: {ex.Message}";
                return View();
            }
        }

        public async Task<IActionResult> SendMail(string to, string subject, string body)
        {
            string request = $"ACCOUNTANT|SEND_MAIL|to={to}|subject={subject}|body={body}";
            string response = await _tcpClient.SendRequestAsync(request);

            try
            {
                var json = JsonSerializer.Deserialize<JsonElement>(response);
                string status = json.GetProperty("status").GetString();
                string message = json.GetProperty("message").GetString();

                if (status == "success")
                    return Content("Email đã được gửi thành công!");
                else
                    return Content($"Lỗi: {message}");
            }
            catch
            {
                return Content($"Phản hồi không hợp lệ: {response}");
            }
        }


    }

}
