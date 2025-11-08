namespace MVC_Client.Models.Manager
{
    public class BorrowReportItem
    {
        public string Period { get; set; } = "";
        public int Borrowed { get; set; }
        public int Returned { get; set; }
        public int Overdue { get; set; }
    }
}