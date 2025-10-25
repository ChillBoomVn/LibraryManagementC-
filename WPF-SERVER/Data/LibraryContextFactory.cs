using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace WPF_SERVER.Data
{
    public class LibraryContextFactory : IDesignTimeDbContextFactory<LibraryContext>
    {
        public LibraryContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<LibraryContext>();
            optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=LibraryManagement;User Id=sa;Password=123456789;Trusted_Connection=True;TrustServerCertificate=True");
            return new LibraryContext(optionsBuilder.Options);
        }
    }
}
