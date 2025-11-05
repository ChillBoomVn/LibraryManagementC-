using System;

namespace MVC_Client.Models.Librarian
{
    public class BorrowRequest
    {
        public int BorrowID { get; set; }
        public int CardID { get; set; }
        public int? CopyID { get; set; } // Cho phép NULL để hiển thị records có CopyID=NULL
        public int? BookID { get; set; } // Cho phép NULL - dùng khi CopyID=NULL
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string Status { get; set; }
        public Card? Card { get; set; }
        public BookCopy? BookCopy { get; set; }
        public Book? Book { get; set; } // Navigation đến Book khi CopyID=NULL
    }

    public class BookCopy
    {
        public int CopyID { get; set; }
        public int BookID { get; set; }

        public string? Barcode { get; set; }
        public string? Status { get; set; }
        public string? Location { get; set; }
        public DateTime CreatedAt { get; set; }
        public Book? Book { get; set; }
    }

    public class Card
    {
        public int CardID { get; set; }
        public int UserID { get; set; }

        public DateTime? IssueDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? Status { get; set; }
        public User? User { get; set; }
    }

    public class User
    {
        public int UserID { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public int? RoleID { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
