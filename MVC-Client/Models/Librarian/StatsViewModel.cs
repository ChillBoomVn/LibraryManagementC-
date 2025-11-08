namespace MVC_Client.Models.Librarian
{
    public class StatsViewModel
    {
        public int TotalBooks { get; set; }
        public int CurrentlyBorrowed { get; set; }
        public int Returned { get; set; }
        public int Overdue { get; set; }
        public int DamagedCopies { get; set; }
        public int LostCopies { get; set; }
    }
}
