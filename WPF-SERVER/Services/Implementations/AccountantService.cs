using System;
using System.Linq;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using WPF_SERVER.Data;

namespace WPF_SERVER.Services.Implementations
{
    internal class AccountantService
    {
        private readonly LibraryContext _context;

        public AccountantService(LibraryContext context)
        {
            _context = context;
        }

        public string ProcessRequest(string body)
        {
            try
            {
                string action = body.Split('|')[0];

                var parameters = body.Split('|')
                    .Skip(1)
                    .Select(p => p.Split('='))
                    .ToDictionary(a => a[0], a => a.Length > 1 ? a[1] : null);

                return action switch
                {
                    "GET_FEES" => HandleGetFees(parameters),
                    "GET_FEES_STATS" => HandleGetFeesStats(parameters),
                    _ => JsonSerializer.Serialize(new { status = "error", message = "Unknown command" })
                };
            }
            catch (Exception ex)
            {
                return JsonSerializer.Serialize(new { status = "error", message = ex.Message });
            }
        }

        // ------------------- Xử lý GET_FEES -------------------
        private string HandleGetFees(Dictionary<string, string?> parameters)
        {
            try
            {
                string? searchName = parameters.GetValueOrDefault("searchName");
                DateTime? startDate = DateTime.TryParse(parameters.GetValueOrDefault("startDate"), out var s) ? s : null;
                DateTime? endDate = DateTime.TryParse(parameters.GetValueOrDefault("endDate"), out var e) ? e : null;
                int page = int.TryParse(parameters.GetValueOrDefault("page"), out var p) ? p : 1;
                int pageSize = int.TryParse(parameters.GetValueOrDefault("pageSize"), out var ps) ? ps : 5;

                var query = _context.BorrowCards
                    .Include(b => b.Card).ThenInclude(c => c.User)
                    .Include(b => b.Book)
                    .AsQueryable();

                // Bộ lọc
                if (!string.IsNullOrEmpty(searchName))
                    query = query.Where(b => b.Card.User.FullName.Contains(searchName));

                if (startDate.HasValue)
                    query = query.Where(b => b.BorrowDate >= startDate.Value);

                if (endDate.HasValue)
                    query = query.Where(b => b.BorrowDate <= endDate.Value);

                int total = query.Count();

                var data = query
                    .OrderByDescending(b => b.BorrowDate)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(b => new
                    {
                        b.BorrowID,
                        b.BorrowDate,
                        b.DueDate,
                        b.ReturnDate,
                        b.Status,
                        Card = new { b.Card.CardID, User = new { b.Card.User.FullName } },
                        Book = new { b.Book.BookID, b.Book.Title }
                    })
                    .ToList();

                return JsonSerializer.Serialize(new
                {
                    total,
                    totalPages = (int)Math.Ceiling((double)total / pageSize),
                    data
                });
            }
            catch (Exception ex)
            {
                return JsonSerializer.Serialize(new { status = "error", message = $"GET_FEES error: {ex.Message}" });
            }
        }

        // ------------------- Xử lý GET_FEES_STATS -------------------
        private string HandleGetFeesStats(Dictionary<string, string?> parameters)
        {
            try
            {
                string? searchName = parameters.GetValueOrDefault("searchName");
                DateTime? startDate = DateTime.TryParse(parameters.GetValueOrDefault("startDate"), out var s) ? s : null;
                DateTime? endDate = DateTime.TryParse(parameters.GetValueOrDefault("endDate"), out var e) ? e : null;

                var query = _context.BorrowCards
                    .Include(b => b.Card).ThenInclude(c => c.User)
                    .Include(b => b.Book)
                    .AsQueryable();

                // Bộ lọc
                if (!string.IsNullOrEmpty(searchName))
                    query = query.Where(b => b.Card.User.FullName.Contains(searchName));

                if (startDate.HasValue)
                    query = query.Where(b => b.BorrowDate >= startDate.Value);

                if (endDate.HasValue)
                    query = query.Where(b => b.BorrowDate <= endDate.Value);

                var data = query
                    .OrderByDescending(b => b.BorrowDate)
                    .Select(b => new
                    {
                        b.BorrowID,
                        b.BorrowDate,
                        b.DueDate,
                        b.ReturnDate,
                        b.Status,
                        Card = new { b.Card.CardID, User = new { b.Card.User.FullName } },
                        Book = new { b.Book.BookID, b.Book.Title }
                    })
                    .ToList();

                return JsonSerializer.Serialize(new { data });
            }
            catch (Exception ex)
            {
                return JsonSerializer.Serialize(new { status = "error", message = $"GET_FEES_STATS error: {ex.Message}" });
            }
        }
    }
}
