namespace ProjectPRN222.Models
{
    public class Role
    {
        public int RoleID { get; set; }
        public string RoleName { get; set; } = null!;

        // Quan hệ 1-n: 1 Role có nhiều User
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
