// WPF_SERVER/Services/Implementations/ManagerService.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using System.Text.Json.Serialization;
using WPF_SERVER.Data;
using WPF_SERVER.Models;
using WPF_SERVER.Services.Interfaces;

namespace WPF_SERVER.Services.Implementations
{
    public class ManagerService : IManagerService
    {
        private readonly LibraryContext _context;
        private readonly JsonSerializerOptions _options;

        // 👇 Thêm logger để ghi log ra ListBox GUI
        private readonly Action<string>? _logger;

        public ManagerService(LibraryContext context, Action<string>? logger = null)
        {
            _context = context;
            _logger = logger;
            _options = new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.IgnoreCycles,
                PropertyNameCaseInsensitive = true
            };
        }

        public string ProcessRequest(string body)
        {
            if (string.IsNullOrWhiteSpace(body))
                return JsonSerializer.Serialize(new { status = "error", message = "Empty request" });

            var parts = body.Split('|');
            var action = parts[0].ToUpper();

            return action switch
            {
                "GET_BORROW_REPORT" => GetBorrowReport(parts),
                "GET_BOOK_STATS" => GetBookStats(),
                "GET_ACTIVE_USERS" => GetActiveUsers(parts),
                "GET_STAFF_PERFORMANCE" => GetStaffPerformance(parts),
                "GET_PURCHASE_SUGGESTIONS" => GetPurchaseSuggestions(),
                _ => JsonSerializer.Serialize(new { status = "error", message = "UNKNOWN_ACTION" })
            };
        }

        private string GetBorrowReport(string[] parts)
        {
            var start = DateTime.Parse(parts[1]);
            var end = DateTime.Parse(parts[2]);
            var groupBy = parts.Length > 3 ? parts[3].ToLower() : "day";

            var query = _context.BorrowCards
                .Where(b => b.BorrowDate >= start && b.BorrowDate <= end);

            var grouped = groupBy switch
            {
                "month" => query.GroupBy(b => new { b.BorrowDate.Year, b.BorrowDate.Month, Day = 0 }),
                "year" => query.GroupBy(b => new { b.BorrowDate.Year, Month = 0, Day = 0 }),
                _ => query.GroupBy(b => new { b.BorrowDate.Year, b.BorrowDate.Month, b.BorrowDate.Day })
            };

            var result = grouped.Select(g => new
            {
                Period = groupBy == "year" ? g.Key.Year.ToString() :
                         groupBy == "month" ? $"{g.Key.Year}-{g.Key.Month:D2}" :
                         $"{g.Key.Year}-{g.Key.Month:D2}-{g.Key.Day:D2}",
                Borrowed = g.Count(),
                Returned = g.Count(b => b.ReturnDate != null),
                Overdue = g.Count(b => b.DueDate < DateTime.Today && b.ReturnDate == null)
            })
            .OrderBy(x => x.Period)
            .ToList();

            return JsonSerializer.Serialize(new { status = "success", data = result });
        }

        private string GetBookStats()
        {
            var totalCopies = _context.BookCopies.Count();
            var borrowed = _context.BorrowCards.Count(b => b.ReturnDate == null);
            var available = _context.BookCopies.Count(c => c.Status == "Available");
            var unavailable = totalCopies - available;

            return JsonSerializer.Serialize(new
            {
                status = "success",
                data = new { totalCopies, borrowed, available, unavailable }
            });
        }

        private string GetActiveUsers(string[] parts)
        {
            int top = parts.Length > 1 ? int.Parse(parts[1]) : 10;

            var users = _context.BorrowCards
                .Include(b => b.Card.User)
                .GroupBy(b => b.Card.User.FullName)
                .Select(g => new
                {
                    FullName = g.Key,
                    BorrowCount = g.Count(),
                    LastBorrow = g.Max(b => b.BorrowDate)
                })
                .OrderByDescending(x => x.BorrowCount)
                .Take(top)
                .ToList();

            return JsonSerializer.Serialize(new { status = "success", data = users });
        }

        private string GetStaffPerformance(string[] parts)
        {
            var start = DateTime.Parse(parts[1]);
            var end = DateTime.Parse(parts[2]);

            var staff = _context.Users
                .Include(u => u.Role)
                .Where(u => u.Role.RoleName == "Librarian" || u.Role.RoleName == "Accountant")
                .Select(u => new
                {
                    FullName = u.FullName,
                    Role = u.Role.RoleName,
                    BorrowProcessed = _context.BorrowCards.Count(b => b.BorrowDate >= start && b.BorrowDate <= end),
                    ReturnProcessed = _context.BorrowCards.Count(b => b.ReturnDate >= start && b.ReturnDate <= end && b.ReturnDate != null)
                })
                .ToList();

            return JsonSerializer.Serialize(new { status = "success", data = staff });
        }

        private string GetPurchaseSuggestions()
        {
            var suggestions = _context.Books
                .Include(b => b.BorrowCards)
                .Select(b => new
                {
                    b.BookID,
                    b.Title,
                    b.Author,
                    CurrentQuantity = b.Quantity,
                    BorrowedTimes = b.BorrowCards.Count,
                    AvailableCopies = _context.BookCopies.Count(c => c.BookID == b.BookID && c.Status == "Available"),
                    SuggestedBuy = b.Quantity < 3 ? 5 - b.Quantity : (b.Quantity < 5 && b.BorrowCards.Count > 10) ? 3 : 0
                })
                .Where(b => b.SuggestedBuy > 0)
                .OrderBy(b => b.CurrentQuantity)
                .ThenByDescending(b => b.BorrowedTimes)
                .Take(10)
                .ToList();

            return JsonSerializer.Serialize(new { status = "success", data = suggestions });
        }
    }
}