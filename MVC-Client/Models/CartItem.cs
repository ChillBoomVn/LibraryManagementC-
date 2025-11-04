namespace MVC_Client.Models
{
<<<<<<< HEAD
=======
    // giỏ hàng của sơn 
>>>>>>> origin/main
    public class CartItem
    {
        public int CartItemID { get; set; }
        public int CartID { get; set; }
        public int BookID { get; set; }
        public int Quantity { get; set; } = 1;

        public Cart Cart { get; set; } = null!;
        public Book Book { get; set; } = null!;
    }
}
