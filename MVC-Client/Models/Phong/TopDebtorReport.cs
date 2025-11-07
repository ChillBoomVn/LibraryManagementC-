namespace MVC_Client.Models.Phong
{
    public class TopDebtorReport
    {
        public int CardID { get; set; }
        public string FullName { get; set; } = string.Empty;
        public decimal TotalFine { get; set; }
    }
}
