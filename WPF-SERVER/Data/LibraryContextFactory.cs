using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace WPF_SERVER.Data
{
    public class LibraryContextFactory : IDesignTimeDbContextFactory<LibraryContext>
    {
        public LibraryContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<LibraryContext>();
            optionsBuilder.UseSqlServer("server=localhost;database=PRN222_LibraryManagement_ProjectTeam;Integrated Security=SSPI;TrustServerCertificate=true");
            return new LibraryContext(optionsBuilder.Options);
        }
    }
}
