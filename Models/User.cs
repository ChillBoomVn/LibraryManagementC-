namespace ProjectPRN222.Models
{
    public class User
    {
        public int UserID { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public int? RoleID { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Quan hệ
        public Role? Role { get; set; }
        public ICollection<Card> Cards { get; set; } = new List<Card>();
        public ICollection<Cart> Carts { get; set; } = new List<Cart>();
    }
}
