// MVC_Client/Controllers/ManagerController.cs
using Microsoft.AspNetCore.Mvc;
using MVC_Client.Services;
using System.Text.Json;
using System.Threading.Tasks;

public class ManagerController : Controller
{
    private readonly TcpClientService _tcpClient;

    public ManagerController()
    {
        _tcpClient = new TcpClientService();
    }

    public IActionResult Index()
    {
        return View();
    }

    public async Task<IActionResult> BorrowReport(string? searchName, DateTime? startDate, DateTime? endDate, string groupBy = "day", int page = 1)
    {
        int pageSize = 5;
        startDate ??= DateTime.Today.AddMonths(-1);
        endDate ??= DateTime.Today;

        // Request danh sách báo cáo mượn trả (phân trang)
        string listRequest = $"MANAGER|GET_BORROW_REPORT|{startDate:yyyy-MM-dd}|{endDate:yyyy-MM-dd}|{groupBy}|page={page}|pageSize={pageSize}";
        string listResponse = await _tcpClient.SendRequestAsync(listRequest);

        if (listResponse.StartsWith("ERROR"))
        {
            ViewBag.Error = listResponse;
            return View(new List<dynamic>());
        }

        List<dynamic> pagedData = new();
        int totalPages = 1;
        try
        {
            using (JsonDocument doc = JsonDocument.Parse(listResponse))
            {
                totalPages = doc.RootElement.GetProperty("totalPages").GetInt32();
                pagedData = JsonSerializer.Deserialize<List<dynamic>>(
                    doc.RootElement.GetProperty("data").GetRawText(),
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                ) ?? new List<dynamic>();
            }
        }
        catch (Exception ex)
        {
            ViewBag.Error = $"JSON parse error (list): {ex.Message}";
            return View(new List<dynamic>());
        }

        // Request dữ liệu thống kê toàn bộ cho biểu đồ
        string statsRequest = $"MANAGER|GET_BORROW_REPORT|{startDate:yyyy-MM-dd}|{endDate:yyyy-MM-dd}|{groupBy}";
        string statsResponse = await _tcpClient.SendRequestAsync(statsRequest);

        if (!statsResponse.StartsWith("ERROR"))
        {
            try
            {
                using (JsonDocument doc = JsonDocument.Parse(statsResponse))
                {
                    var allData = JsonSerializer.Deserialize<List<dynamic>>(
                        doc.RootElement.GetProperty("data").GetRawText(),
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                    ) ?? new List<dynamic>();

                    ViewBag.Periods = allData.Select(d => d.Period).ToList();
                    ViewBag.BorrowedCounts = allData.Select(d => d.Borrowed).ToList();
                    ViewBag.ReturnedCounts = allData.Select(d => d.Returned).ToList();
                    ViewBag.OverdueCounts = allData.Select(d => d.Overdue).ToList();
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"JSON parse error (stats): {ex.Message}";
            }
        }

        ViewData["TotalPages"] = totalPages;
        ViewData["CurrentPage"] = page;
        ViewData["SearchName"] = searchName;
        ViewData["StartDate"] = startDate?.ToString("yyyy-MM-dd");
        ViewData["EndDate"] = endDate?.ToString("yyyy-MM-dd");
        ViewData["GroupBy"] = groupBy;
        ViewData["PageSize"] = pageSize;

        return View(pagedData);
    }

    public async Task<IActionResult> BookStats(string? searchName, DateTime? startDate, DateTime? endDate, int page = 1)
    {
        int pageSize = 5;

        // Request danh sách thống kê sách (phân trang)
        string listRequest = $"MANAGER|GET_BOOK_STATS|searchName={searchName}|startDate={startDate:yyyy-MM-dd}|endDate={endDate:yyyy-MM-dd}|page={page}|pageSize={pageSize}";
        string listResponse = await _tcpClient.SendRequestAsync(listRequest);

        if (listResponse.StartsWith("ERROR"))
        {
            ViewBag.Error = listResponse;
            return View(new List<dynamic>());
        }

        List<dynamic> pagedData = new();
        int totalPages = 1;
        try
        {
            using (JsonDocument doc = JsonDocument.Parse(listResponse))
            {
                totalPages = doc.RootElement.GetProperty("totalPages").GetInt32();
                pagedData = JsonSerializer.Deserialize<List<dynamic>>(
                    doc.RootElement.GetProperty("data").GetRawText(),
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                ) ?? new List<dynamic>();
            }
        }
        catch (Exception ex)
        {
            ViewBag.Error = $"JSON parse error (list): {ex.Message}";
            return View(new List<dynamic>());
        }

        // Request dữ liệu thống kê toàn bộ cho biểu đồ
        string statsRequest = $"MANAGER|GET_BOOK_STATS|searchName={searchName}|startDate={startDate:yyyy-MM-dd}|endDate={endDate:yyyy-MM-dd}";
        string statsResponse = await _tcpClient.SendRequestAsync(statsRequest);

        if (!statsResponse.StartsWith("ERROR"))
        {
            try
            {
                using (JsonDocument doc = JsonDocument.Parse(statsResponse))
                {
                    var stats = JsonSerializer.Deserialize<dynamic>(
                        doc.RootElement.GetProperty("data").GetRawText(),
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                    );

                    ViewBag.TotalCopies = stats.totalCopies;
                    ViewBag.Borrowed = stats.borrowed;
                    ViewBag.Available = stats.available;
                    ViewBag.Unavailable = stats.unavailable;
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"JSON parse error (stats): {ex.Message}";
            }
        }

        ViewData["TotalPages"] = totalPages;
        ViewData["CurrentPage"] = page;
        ViewData["SearchName"] = searchName;
        ViewData["StartDate"] = startDate?.ToString("yyyy-MM-dd");
        ViewData["EndDate"] = endDate?.ToString("yyyy-MM-dd");
        ViewData["PageSize"] = pageSize;

        return View(pagedData);
    }

    public async Task<IActionResult> ActiveUsers(string? searchName, DateTime? startDate, DateTime? endDate, int top = 10, int page = 1)
    {
        int pageSize = 5;

        // Request danh sách người dùng tích cực (phân trang)
        string listRequest = $"MANAGER|GET_ACTIVE_USERS|{top}|searchName={searchName}|startDate={startDate:yyyy-MM-dd}|endDate={endDate:yyyy-MM-dd}|page={page}|pageSize={pageSize}";
        string listResponse = await _tcpClient.SendRequestAsync(listRequest);

        if (listResponse.StartsWith("ERROR"))
        {
            ViewBag.Error = listResponse;
            return View(new List<dynamic>());
        }

        List<dynamic> pagedData = new();
        int totalPages = 1;
        try
        {
            using (JsonDocument doc = JsonDocument.Parse(listResponse))
            {
                totalPages = doc.RootElement.GetProperty("totalPages").GetInt32();
                pagedData = JsonSerializer.Deserialize<List<dynamic>>(
                    doc.RootElement.GetProperty("data").GetRawText(),
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                ) ?? new List<dynamic>();
            }
        }
        catch (Exception ex)
        {
            ViewBag.Error = $"JSON parse error (list): {ex.Message}";
            return View(new List<dynamic>());
        }

        // Request dữ liệu thống kê toàn bộ cho biểu đồ
        string statsRequest = $"MANAGER|GET_ACTIVE_USERS|{top}|searchName={searchName}|startDate={startDate:yyyy-MM-dd}|endDate={endDate:yyyy-MM-dd}";
        string statsResponse = await _tcpClient.SendRequestAsync(statsRequest);

        if (!statsResponse.StartsWith("ERROR"))
        {
            try
            {
                using (JsonDocument doc = JsonDocument.Parse(statsResponse))
                {
                    var allData = JsonSerializer.Deserialize<List<dynamic>>(
                        doc.RootElement.GetProperty("data").GetRawText(),
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                    ) ?? new List<dynamic>();

                    ViewBag.FullNames = allData.Select(d => d.FullName).ToList();
                    ViewBag.BorrowCounts = allData.Select(d => d.BorrowCount).ToList();
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"JSON parse error (stats): {ex.Message}";
            }
        }

        ViewData["TotalPages"] = totalPages;
        ViewData["CurrentPage"] = page;
        ViewData["SearchName"] = searchName;
        ViewData["StartDate"] = startDate?.ToString("yyyy-MM-dd");
        ViewData["EndDate"] = endDate?.ToString("yyyy-MM-dd");
        ViewData["Top"] = top;
        ViewData["PageSize"] = pageSize;

        return View(pagedData);
    }

    public async Task<IActionResult> StaffPerformance(string? searchName, DateTime? startDate, DateTime? endDate, int page = 1)
    {
        int pageSize = 5;
        startDate ??= DateTime.Today.AddMonths(-1);
        endDate ??= DateTime.Today;

        // Request danh sách hiệu suất nhân viên (phân trang)
        string listRequest = $"MANAGER|GET_STAFF_PERFORMANCE|{startDate:yyyy-MM-dd}|{endDate:yyyy-MM-dd}|searchName={searchName}|page={page}|pageSize={pageSize}";
        string listResponse = await _tcpClient.SendRequestAsync(listRequest);

        if (listResponse.StartsWith("ERROR"))
        {
            ViewBag.Error = listResponse;
            return View(new List<dynamic>());
        }

        List<dynamic> pagedData = new();
        int totalPages = 1;
        try
        {
            using (JsonDocument doc = JsonDocument.Parse(listResponse))
            {
                totalPages = doc.RootElement.GetProperty("totalPages").GetInt32();
                pagedData = JsonSerializer.Deserialize<List<dynamic>>(
                    doc.RootElement.GetProperty("data").GetRawText(),
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                ) ?? new List<dynamic>();
            }
        }
        catch (Exception ex)
        {
            ViewBag.Error = $"JSON parse error (list): {ex.Message}";
            return View(new List<dynamic>());
        }

        // Request dữ liệu thống kê toàn bộ cho biểu đồ
        string statsRequest = $"MANAGER|GET_STAFF_PERFORMANCE|{startDate:yyyy-MM-dd}|{endDate:yyyy-MM-dd}|searchName={searchName}";
        string statsResponse = await _tcpClient.SendRequestAsync(statsRequest);

        if (!statsResponse.StartsWith("ERROR"))
        {
            try
            {
                using (JsonDocument doc = JsonDocument.Parse(statsResponse))
                {
                    var allData = JsonSerializer.Deserialize<List<dynamic>>(
                        doc.RootElement.GetProperty("data").GetRawText(),
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                    ) ?? new List<dynamic>();

                    ViewBag.FullNames = allData.Select(d => d.FullName).ToList();
                    ViewBag.BorrowProcessed = allData.Select(d => d.BorrowProcessed).ToList();
                    ViewBag.ReturnProcessed = allData.Select(d => d.ReturnProcessed).ToList();
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"JSON parse error (stats): {ex.Message}";
            }
        }

        ViewData["TotalPages"] = totalPages;
        ViewData["CurrentPage"] = page;
        ViewData["SearchName"] = searchName;
        ViewData["StartDate"] = startDate?.ToString("yyyy-MM-dd");
        ViewData["EndDate"] = endDate?.ToString("yyyy-MM-dd");
        ViewData["PageSize"] = pageSize;

        return View(pagedData);
    }

    public async Task<IActionResult> PurchaseSuggestions(string? searchName, DateTime? startDate, DateTime? endDate, int page = 1)
    {
        int pageSize = 5;

        // Request danh sách đề xuất mua sách (phân trang)
        string listRequest = $"MANAGER|GET_PURCHASE_SUGGESTIONS|searchName={searchName}|startDate={startDate:yyyy-MM-dd}|endDate={endDate:yyyy-MM-dd}|page={page}|pageSize={pageSize}";
        string listResponse = await _tcpClient.SendRequestAsync(listRequest);

        if (listResponse.StartsWith("ERROR"))
        {
            ViewBag.Error = listResponse;
            return View(new List<dynamic>());
        }

        List<dynamic> pagedData = new();
        int totalPages = 1;
        try
        {
            using (JsonDocument doc = JsonDocument.Parse(listResponse))
            {
                totalPages = doc.RootElement.GetProperty("totalPages").GetInt32();
                pagedData = JsonSerializer.Deserialize<List<dynamic>>(
                    doc.RootElement.GetProperty("data").GetRawText(),
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                ) ?? new List<dynamic>();
            }
        }
        catch (Exception ex)
        {
            ViewBag.Error = $"JSON parse error (list): {ex.Message}";
            return View(new List<dynamic>());
        }

        // Request dữ liệu thống kê toàn bộ cho biểu đồ
        string statsRequest = $"MANAGER|GET_PURCHASE_SUGGESTIONS|searchName={searchName}|startDate={startDate:yyyy-MM-dd}|endDate={endDate:yyyy-MM-dd}";
        string statsResponse = await _tcpClient.SendRequestAsync(statsRequest);

        if (!statsResponse.StartsWith("ERROR"))
        {
            try
            {
                using (JsonDocument doc = JsonDocument.Parse(statsResponse))
                {
                    var allData = JsonSerializer.Deserialize<List<dynamic>>(
                        doc.RootElement.GetProperty("data").GetRawText(),
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                    ) ?? new List<dynamic>();

                    ViewBag.Titles = allData.Select(d => d.Title).ToList();
                    ViewBag.SuggestedBuy = allData.Select(d => d.SuggestedBuy).ToList();
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"JSON parse error (stats): {ex.Message}";
            }
        }

        ViewData["TotalPages"] = totalPages;
        ViewData["CurrentPage"] = page;
        ViewData["SearchName"] = searchName;
        ViewData["StartDate"] = startDate?.ToString("yyyy-MM-dd");
        ViewData["EndDate"] = endDate?.ToString("yyyy-MM-dd");
        ViewData["PageSize"] = pageSize;

        return View(pagedData);
    }
}