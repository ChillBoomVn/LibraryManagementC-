using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace WPF_SERVER.Data
{
    public class LibraryContextFactory : IDesignTimeDbContextFactory<LibraryContext>
    {
        public LibraryContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<LibraryContext>();
            optionsBuilder.UseSqlServer("Server=MSI;uid=sa;pwd=123456; database=PRN222_LibraryManagement_ProjectTeam;TrustServerCertificate=true;");
            return new LibraryContext(optionsBuilder.Options);
        }
    }
}
