namespace MVC_Client.Models
{
    public class Book
    {
        public int BookID { get; set; }
        public string Title { get; set; } = null!;
        public string? Author { get; set; }
        public string? Publisher { get; set; }
        public int? YearPublished { get; set; }
        public int? CategoryID { get; set; }
        public int Quantity { get; set; }

        public Category? Category { get; set; }

        public string Status { get; set; } = null!;
        public string? Description { get; set; }
        public string? ImagePath { get; set; }  
<<<<<<< HEAD
=======

>>>>>>> 04a192a9da84c0a101cbca7c09f16aa4f16e9526
        //public ICollection<BorrowCard> BorrowCards { get; set; } = new List<BorrowCard>();
        //public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    }

    public class Category
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; } = null!;

        public string? ImagePath { get; set; }

    }

}
