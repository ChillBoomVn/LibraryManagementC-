namespace ProjectPRN222.Models
{
    public class Book
    {
        public int BookID { get; set; }
        public string Title { get; set; } = null!;
        public string? Author { get; set; }
        public string? Publisher { get; set; }
        public int? YearPublished { get; set; }
        public int? CategoryID { get; set; }
        public int Quantity { get; set; } = 0;

        // Quan hệ
        public Category? Category { get; set; }
        public ICollection<BorrowCard> BorrowCards { get; set; } = new List<BorrowCard>();
        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    }
}
