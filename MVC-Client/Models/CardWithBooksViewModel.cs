namespace MVC_Client.Models;
using System.Text.Json.Serialization;

public class CardWithBooksViewModel
{
    public int CardID { get; set; }
    public DateTime IssueDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    public string Status { get; set; } = "Active";

    // Danh sách sách đang mượn theo thẻ này
    public List<BorrowedBookViewModel> BorrowedBooks { get; set; } = new();
}

public class BorrowedBookViewModel
{
    [JsonPropertyName("BorrowID")]
    public int BorrowId { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string? ImagePath { get; set; }
    public DateTime BorrowDate { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal Fine { get; set; } = 0;

}


