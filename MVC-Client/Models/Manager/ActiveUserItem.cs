using System;

namespace MVC_Client.Models.Manager
{
    public class ActiveUserItem
    {
        public int UserID { get; set; }
        public string FullName { get; set; } = "";
        public int BorrowCount { get; set; }
        public DateTime? LastBorrow { get; set; }
    }
}