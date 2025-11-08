namespace MVC_Client.Models.Manager
{
    public class BookStatsViewModel
    {
        public int TotalCopies { get; set; }
        public int Borrowed { get; set; }
        public int Available { get; set; }
        public int Unavailable { get; set; }
    }
}