<<<<<<< HEAD
﻿

namespace MVC_Client.Models
=======
﻿namespace MVC_Client.Models
>>>>>>> origin/main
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
<<<<<<< HEAD
        public ICollection<BorrowCard> BorrowCards { get; set; }
=======
        public ICollection<BorrowCard> BorrowCards { get; set; } = new List<BorrowCard>();
>>>>>>> origin/main
    }
}
