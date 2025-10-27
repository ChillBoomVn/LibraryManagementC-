namespace WPF_SERVER.Models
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

        


        public string? Desctiption { get; set; }
        public string? ImagePath { get; set; }  // Lưu đường dẫn (vd: "Static/img/book/DNT.jpg")
<<<<<<< HEAD
=======
        public string? Description { get; set; }

>>>>>>> 04a192a9da84c0a101cbca7c09f16aa4f16e9526

        // Quan he
        public Category? Category { get; set; }
        public ICollection<BookCopy> BookCopies { get; set; } = new List<BookCopy>();

        public ICollection<BorrowCard> BorrowCards { get; set; } = new List<BorrowCard>();
        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    }
}
