namespace WPF_SERVER.Models
{
    public class Category
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; } = null!;

        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
