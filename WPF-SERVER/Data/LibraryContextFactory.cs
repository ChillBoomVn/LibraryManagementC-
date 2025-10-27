using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace WPF_SERVER.Data
{
    public class LibraryContextFactory : IDesignTimeDbContextFactory<LibraryContext>
    {
        public LibraryContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<LibraryContext>();
<<<<<<< HEAD
            optionsBuilder.UseSqlServer("Server=DESKTOP-NGUYEN1\\MSSQLSERVER01;uid=sa;pwd=123; database=PRN222_LibraryManagement_ProjectTeam;TrustServerCertificate=true;");
=======
            optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=LibraryManagement;User Id=sa;Password=123456789;Trusted_Connection=True;TrustServerCertificate=True");
>>>>>>> 04a192a9da84c0a101cbca7c09f16aa4f16e9526
            return new LibraryContext(optionsBuilder.Options);
        }
    }
}
