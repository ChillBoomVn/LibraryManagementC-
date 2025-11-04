namespace MVC_Client.Models
{
<<<<<<< HEAD
=======

    // giỏ hàng của sơn 
>>>>>>> origin/main
    public class Cart
    {
        public int CartID { get; set; }
        public int UserID { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public User User { get; set; } = null!;
        public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
    }
}
