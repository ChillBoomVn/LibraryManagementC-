using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace WPF_SERVER.Data
{
    public class LibraryContextFactory : IDesignTimeDbContextFactory<LibraryContext>
    {
        public LibraryContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<LibraryContext>();
            optionsBuilder.UseSqlServer("Server=HOANGSON\\SQLEXPRESS;Database=LibraryManagement;User Id=sa;Password=123456;TrustServerCertificate=True;");
            return new LibraryContext(optionsBuilder.Options);
        }
    }
}
