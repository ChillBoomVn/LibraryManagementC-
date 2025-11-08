namespace MVC_Client.Models.Manager
{
    public class PurchaseSuggestionItem
    {
        public int BookID { get; set; }
        public string Title { get; set; } = "";
        public string? Author { get; set; }
        public int CurrentQuantity { get; set; }
        public int BorrowedTimes { get; set; }
        public int AvailableCopies { get; set; }
        public int SuggestedBuy { get; set; }
    }
}