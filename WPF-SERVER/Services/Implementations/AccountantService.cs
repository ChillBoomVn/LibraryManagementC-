using System;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using WPF_SERVER.Data;
using WPF_SERVER.Models;
using System.Net;
using System.Net.Mail;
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
                    "GET_PENALTY" => HandleGetPenalty(parameters),
                    "GET_REPORTS" => HandleGetReport(parameters),
                    "SEND_MAIL" => HandleSendMail(parameters),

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
                string? dateType = parameters.GetValueOrDefault("dateType");
                DateTime? startDate = DateTime.TryParse(parameters.GetValueOrDefault("startDate"), out var s) ? s : null;
                DateTime? endDate = DateTime.TryParse(parameters.GetValueOrDefault("endDate"), out var e) ? e : null;
                int page = int.TryParse(parameters.GetValueOrDefault("page"), out var p) ? p : 1;
                int pageSize = int.TryParse(parameters.GetValueOrDefault("pageSize"), out var ps) ? ps : 5;

                var query = _context.BorrowCards
                    .Include(b => b.Card).ThenInclude(c => c.User)
                    .Include(b => b.BookCopy).ThenInclude(bc => bc.Book)
                    .AsQueryable();

                // Bộ lọc
                if (!string.IsNullOrEmpty(searchName))
                    query = query.Where(b => b.Card.User.FullName.Contains(searchName));
                if (startDate.HasValue || endDate.HasValue)
                {
                    DateTime start = startDate ?? DateTime.MinValue;
                    DateTime end = endDate ?? DateTime.Now;

                    if (dateType == "return")
                    {
                        query = query.Where(b => b.ReturnDate != null &&
                                                 b.ReturnDate >= start &&
                                                 b.ReturnDate <= end);
                    }
                    else
                    {
                        query = query.Where(b => b.BorrowDate >= start &&
                                                 b.BorrowDate <= end);
                    }
                }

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
                        BookCopy = new
                        {
                            b.BookCopy.CopyID,
                            Book = new { b.BookCopy.Book.BookID, b.BookCopy.Book.Title }
                        }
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
                var data = _context.BorrowCards
                    .Include(b => b.Card).ThenInclude(c => c.User)
                    .Include(b => b.BookCopy).ThenInclude(bc => bc.Book)
                    .Select(b => new
                    {
                        b.BorrowID,
                        b.BorrowDate,
                        b.DueDate,
                        b.ReturnDate,
                        b.Status,
                        Card = new { b.Card.CardID, User = new { b.Card.User.FullName } },
                        BookCopy = new
                        {
                            b.BookCopy.CopyID,
                            Book = new { b.BookCopy.Book.BookID, b.BookCopy.Book.Title }
                        }
                    })
                    .ToList();

                return JsonSerializer.Serialize(new { data });
            }
            catch (Exception ex)
            {
                return JsonSerializer.Serialize(new { status = "error", message = $"GET_FEES_STATS error: {ex.Message}" });
            }
        }


        // ------------------- Xử lý GET_PENALTY -------------------
        private string HandleGetPenalty(Dictionary<string, string?> parameters)
        {
            try
            {
                string? searchName = parameters.GetValueOrDefault("searchName");
                string? searchBook = parameters.GetValueOrDefault("searchBook");
                string? status = parameters.GetValueOrDefault("status");
                string? dateType = parameters.GetValueOrDefault("dateType");
                DateTime? startDate = DateTime.TryParse(parameters.GetValueOrDefault("startDate"), out var s) ? s : null;
                DateTime? endDate = DateTime.TryParse(parameters.GetValueOrDefault("endDate"), out var e) ? e : null;
                int page = int.TryParse(parameters.GetValueOrDefault("page"), out var p) ? p : 1;
                int pageSize = int.TryParse(parameters.GetValueOrDefault("pageSize"), out var ps) ? ps : 5;

                var query = _context.BorrowCards
                    .Include(b => b.Card).ThenInclude(c => c.User)
                    .Include(b => b.BookCopy).ThenInclude(bc => bc.Book)
                    .AsQueryable();


                if (!string.IsNullOrEmpty(searchName))
                    query = query.Where(b => b.Card.User.FullName.Contains(searchName));

                if (!string.IsNullOrEmpty(searchBook))
                    query = query.Where(b => b.BookCopy.Book.Title.Contains(searchBook));

                if (!string.IsNullOrEmpty(status))
                    query = query.Where(b => b.Status == status);

                if (startDate.HasValue || endDate.HasValue)
                {
                    DateTime start = startDate ?? DateTime.MinValue;
                    DateTime end = endDate ?? DateTime.Now;

                    if (dateType == "return")
                    {
                        query = query.Where(b => b.ReturnDate != null &&
                                                 b.ReturnDate >= start &&
                                                 b.ReturnDate <= end);
                    }
                    else
                    {
                        query = query.Where(b => b.BorrowDate >= start &&
                                                 b.BorrowDate <= end);
                    }
                }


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
                            Card = new
                            {
                                b.Card.CardID,
                                User = new
                                {
                                    b.Card.User.FullName,
                                    b.Card.User.Email
                                }
                            },
                            BookCopy = new
                            {
                                b.BookCopy.CopyID,
                                Book = new { b.BookCopy.Book.BookID, b.BookCopy.Book.Title }
                            }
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
                return JsonSerializer.Serialize(new
                {
                    status = "error",
                    message = $"GET_PENALTY error: {ex.Message}"
                });
            }
        }


        // ------------------- Xử lý GET_REPORTS -------------------
        private string HandleGetReport(Dictionary<string, string?> parameters)
        {
            try
            {
                int year = DateTime.Now.Year;
                int? month = null;

                if (parameters.TryGetValue("year", out var yearValue) && int.TryParse(yearValue, out var y))
                    year = y;

                if (parameters.TryGetValue("month", out var monthValue) && int.TryParse(monthValue, out var m))
                    month = m;

                double penaltyPerDay = 5000.0;
                DateTime today = DateTime.Today;

                var query = _context.BorrowCards
                    .Include(b => b.BookCopy).ThenInclude(bc => bc.Book)
                    .Include(b => b.Card).ThenInclude(c => c.User)
                    .Where(b => b.DueDate.Year == year)
                    .AsQueryable();

                if (month.HasValue)
                    query = query.Where(b => b.DueDate.Month == month.Value);

                var borrowCards = query.ToList();

                int totalBorrowed = borrowCards.Count(b => b.Status.Equals("Borrowed", StringComparison.OrdinalIgnoreCase));
                int totalReturned = borrowCards.Count(b => b.Status.Equals("Returned", StringComparison.OrdinalIgnoreCase));
                int totalOverdue = borrowCards.Count(b => b.Status.Equals("Overdue", StringComparison.OrdinalIgnoreCase));
                int grandTotal = borrowCards.Count();

                double totalFine = borrowCards.Sum(b =>
                {
                    DateTime checkDate = b.ReturnDate ?? today;
                    int overdueDays = (checkDate > b.DueDate) ? (checkDate - b.DueDate).Days : 0;
                    return overdueDays * penaltyPerDay;
                });

                var perCardMonthRevenue = borrowCards
                    .Select(b =>
                    {
                        DateTime checkDate = b.ReturnDate ?? today;
                        int overdueDays = (checkDate > b.DueDate) ? (checkDate - b.DueDate).Days : 0;
                        double revenue = overdueDays * penaltyPerDay;
                        return new { Month = b.DueDate.Month, Revenue = revenue };
                    })
                    .Where(x => x.Revenue > 0)
                    .ToList();

                var monthlyRevenueRaw = perCardMonthRevenue
                    .GroupBy(x => x.Month)
                    .Select(g => new
                    {
                        Month = g.Key,
                        Revenue = g.Sum(x => x.Revenue)
                    })
                    .ToList();

                var monthlyRevenue = Enumerable.Range(1, 12)
                    .Select(m => new
                    {
                        Month = m,
                        Revenue = monthlyRevenueRaw.FirstOrDefault(x => x.Month == m)?.Revenue ?? 0
                    })
                    .ToList();

                var topBooks = borrowCards
                    .Where(b => b.BookCopy != null && b.BookCopy.Book != null)
                    .GroupBy(b => new { b.BookCopy.Book.BookID, b.BookCopy.Book.Title })
                    .Select(g => new
                    {
                        BookID = g.Key.BookID,
                        BookTitle = g.Key.Title,
                        BorrowCount = g.Count()
                    })
                    .OrderByDescending(x => x.BorrowCount)
                    .Take(5)
                    .ToList();

                var topDebtors = borrowCards
                    .Select(b =>
                    {
                        DateTime checkDate = b.ReturnDate ?? today;
                        int overdueDays = (checkDate > b.DueDate) ? (checkDate - b.DueDate).Days : 0;
                        double fineAmount = overdueDays * penaltyPerDay;

                        return new
                        {
                            CardID = b.CardID,
                            FullName = b.Card.User.FullName,
                            Fine = fineAmount
                        };
                    })
                    .Where(x => x.Fine > 0)
                    .GroupBy(x => new { x.CardID, x.FullName })
                    .Select(g => new
                    {
                        CardID = g.Key.CardID,
                        FullName = g.Key.FullName,
                        TotalFine = g.Sum(x => x.Fine)
                    })
                    .OrderByDescending(x => x.TotalFine)
                    .Take(5)
                    .ToList();

                var detailedData = borrowCards.Select(b => new
                {
                    b.BorrowID,
                    b.BorrowDate,
                    b.DueDate,
                    b.ReturnDate,
                    b.Status,
                    BookCopyInfo = new
                    {
                        b.CopyID,
                        b.BookCopy.Barcode,
                        BookTitle = b.BookCopy.Book.Title
                    },
                    UserInfo = new
                    {
                        CardID = b.CardID,
                        b.Card.User.FullName,
                        b.Card.User.Email
                    }
                });

                var result = new
                {
                    status = "success",
                    summary = new
                    {
                        year,
                        month,
                        totalBorrowed,
                        totalReturned,
                        totalOverdue,
                        grandTotal,
                        totalFine
                    },
                    monthlyRevenue,
                    topBooks,
                    topDebtors,
                    data = detailedData
                };

                return JsonSerializer.Serialize(result, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
            }
            catch (Exception ex)
            {
                return JsonSerializer.Serialize(new
                {
                    status = "error",
                    message = $"GET_REPORTS error: {ex.Message}"
                });
            }
        }

        //Them ngay 13/11
        private string HandleSendMail(Dictionary<string, string?> parameters)
        {
            try
            {
                if (!parameters.ContainsKey("to") || !parameters.ContainsKey("subject") || !parameters.ContainsKey("body"))
                    return JsonSerializer.Serialize(new { status = "error", message = "Missing parameters" });

                string to = parameters["to"] ?? "";
                string subject = parameters["subject"] ?? "";
                string body = parameters["body"] ?? "";

                SendEmail(to, subject, body);
                return JsonSerializer.Serialize(new { status = "success", message = "Mail sent successfully" });
            }
            catch (Exception ex)
            {
                return JsonSerializer.Serialize(new { status = "error", message = ex.Message });
            }
        }


        private void SendEmail(string to, string subject, string body)
        {
            string fromEmail = "hongphongbs7b@gmail.com";
            string fromPassword = "uihs qqwt gnvk ugqw";

            SmtpClient smtp = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                Credentials = new NetworkCredential(fromEmail, fromPassword),
                EnableSsl = true
            };

            MailMessage message = new MailMessage(fromEmail, to, subject, body)
            {
                IsBodyHtml = false
            };

            smtp.Send(message);
        }




    }
}
