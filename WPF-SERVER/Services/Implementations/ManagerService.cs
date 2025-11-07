

using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using WPF_SERVER.Data;
using WPF_SERVER.Services.Interfaces;

namespace WPF_SERVER.Services.Implementations
{
    public class ManagerService : IManagerService
    {
        private readonly LibraryContext _context;
        private readonly JsonSerializerOptions _options;

        public ManagerService(LibraryContext context)
        {
            _context = context;
            _options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        public string ProcessRequest(string body)
        {
            if (string.IsNullOrWhiteSpace(body))
                return Error("Empty request");

            var parts = body.Split('|');
            var action = parts[0].ToUpper();

            return action switch
            {
                "GET_ACTIVE_USERS" => GetActiveUsers(parts),
                "GET_BOOK_STATS" => GetBookStats(parts),
                _ => Error("UNKNOWN_ACTION")
            };
        }



        private string GetActiveUsers(string[] parts)
        {
            int top = parts.Length > 1 && int.TryParse(parts[1], out var t) ? t : 10;
            string searchName = null;
            DateTime? start = null, end = null;
            int page = 1, pageSize = 10;

            for (int i = 2; i < parts.Length; i++)
            {
                var kv = parts[i].Split('=');
                if (kv.Length == 2)
                {
                    if (kv[0] == "searchName") searchName = kv[1];
                    if (kv[0] == "startDate" && DateTime.TryParse(kv[1], out var s)) start = s;
                    if (kv[0] == "endDate" && DateTime.TryParse(kv[1], out var e)) end = e;
                    if (kv[0] == "page" && int.TryParse(kv[1], out var p)) page = p;
                }
            }

            var query = _context.BorrowCards
                .Include(b => b.Card)
                .ThenInclude(c => c.User)
                .AsQueryable();

            query = query.Where(b => b.ReturnDate.HasValue && b.ReturnDate.Value <= b.DueDate);

            if (!string.IsNullOrEmpty(searchName))
                query = query.Where(b => b.Card.User.FullName.Contains(searchName));

            if (start.HasValue)
                query = query.Where(b => b.BorrowDate >= start.Value);
            if (end.HasValue)
                query = query.Where(b => b.BorrowDate <= end.Value);

            var users = query
                .GroupBy(b => new { b.Card.User.UserID, b.Card.User.FullName })
                .Select(g => new
                {
                    UserID = g.Key.UserID,
                    FullName = g.Key.FullName,
                    BorrowCount = g.Count(),
                    LastBorrowDate = g.Max(b => (DateTime?)b.BorrowDate)
                })
                .OrderByDescending(x => x.BorrowCount)
                .Take(top)
                .ToList();

            int totalCount = users.Count;
            int totalPages = totalCount > 0 ? (int)Math.Ceiling(totalCount / (double)pageSize) : 1;
            var paged = users.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            return Success(paged, totalPages);
        }
        private string GetBookStats(string[] parts)
        {
            int page = 1, pageSize = 10;
            string searchTitle = null;

            for (int i = 1; i < parts.Length; i++)
            {
                var kv = parts[i].Split('=');
                if (kv.Length == 2)
                {
                    if (kv[0] == "page" && int.TryParse(kv[1], out var p)) page = p;
                    if (kv[0] == "pageSize" && int.TryParse(kv[1], out var ps)) pageSize = ps;
                    if (kv[0] == "searchTitle") searchTitle = kv[1];
                }
            }

            var query = from bc in _context.BookCopies
                        join b in _context.Books on bc.BookID equals b.BookID
                        group bc by new { b.BookID, b.Title } into g
                        select new
                        {
                            BookID = g.Key.BookID,
                            Title = g.Key.Title,
                            Total = g.Count(),
                            Available = g.Count(c => c.Status == "Available"),
                            Borrowed = g.Count(c => c.Status == "Borrowed")
                        };

            if (!string.IsNullOrEmpty(searchTitle))
                query = query.Where(x => x.Title.Contains(searchTitle));

            var result = query.OrderBy(x => x.BookID).ToList();

            int totalCount = result.Count;
            int totalPages = totalCount > 0 ? (int)Math.Ceiling(totalCount / (double)pageSize) : 1;
            var paged = result.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            return Success(paged, totalPages);
        }

        private string Success(object data, int? totalPages = null)
        {
            object payload = totalPages.HasValue
                ? new { status = "success", data, totalPages }
                : new { status = "success", data };

            return JsonSerializer.Serialize(payload, _options);
        }

        private string Error(string msg) =>
            JsonSerializer.Serialize(new { status = "error", message = msg }, _options);
    }
}