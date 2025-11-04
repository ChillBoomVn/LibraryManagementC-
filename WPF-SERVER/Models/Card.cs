using WPF_SERVER.Models;

namespace MVC_Client.Models
{
    public class Card
    {
        public int CardID { get; set; }
        public int UserID { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public string Status { get; set; } = "Active";

        // Quan hệ
        public User User { get; set; } = null!;
        public ICollection<BorrowCard> BorrowCards { get; set; } = new List<BorrowCard>();
    }
}
