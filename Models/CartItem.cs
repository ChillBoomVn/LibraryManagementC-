using System.Text.Json.Serialization;

namespace ProjectPRN222.Models
{
    public class CartItem
    {
        public int CartItemID { get; set; }
        public int CartID { get; set; }
        public int BookID { get; set; }
        public int Quantity { get; set; } = 1;

        public Cart Cart { get; set; } = null!;
        [JsonIgnore]
        public Book Book { get; set; } = null!;
    }
}
