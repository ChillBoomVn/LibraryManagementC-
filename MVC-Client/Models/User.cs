namespace MVC_Client.Models
{
    public class User
    {
        public int UserID { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
<<<<<<< HEAD

=======
>>>>>>> origin/main
        public string Password { get; set; } = null!;
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public int? RoleID { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
<<<<<<< HEAD
        // Navigation
        public ICollection<Card> Cards { get; set; }
        public ICollection<Cart> Carts { get; set; }
    }
}
=======

        public Role? Role { get; set; }

        // Quan he
        public ICollection<Card> Cards { get; set; } = new List<Card>();
        public ICollection<Cart> Carts { get; set; } = new List<Cart>();
    }
}

public class UserStats
{
    public int TotalUsers { get; set; }
    public int TotalManagers { get; set; }
    public int TotalMembers { get; set; }
}
>>>>>>> origin/main
