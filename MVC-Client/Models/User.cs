namespace MVC_Client.Models
{
    public class User
    {
        public int UserID { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;

        public string Password { get; set; } = null!;
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public int? RoleID { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation
        public ICollection<Card> Cards { get; set; }
        public ICollection<Cart> Carts { get; set; }
    }
}
public class UserStats
{
    public int TotalUsers { get; set; }
    public int TotalManagers { get; set; }
    public int TotalMembers { get; set; }
}
