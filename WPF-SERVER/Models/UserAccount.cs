namespace WPF_SERVER.Models
{
    public class UserAccount
    {
        public int Id { get; set; } // Khóa chính cho bảng UserAccount
        public string UserName { get; set; } = null!;
        public string Password { get; set; } = null!;

        // Khóa ngoại đến User
        public int UserId { get; set; }
        public User User { get; set; }

        // Khóa ngoại đến Role
        public int? RoleID { get; set; }
        public Role? Role { get; set; }
    }
}
