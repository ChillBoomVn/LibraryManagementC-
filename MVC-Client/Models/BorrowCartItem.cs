namespace MVC_Client.Models
{
    public class BorrowCartItem
    {
        public int BookID { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
    }
}
