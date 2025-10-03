using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProjectPRN222.Data;

namespace ProjectPRN222
{
    public static class DatabaseInitializer
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<LibraryContext>();

            try
            {
                if (context.Database.EnsureCreated()) // hoặc context.Database.Migrate()
                {
                    Console.WriteLine("✅ Database created successfully.");
                }
                else
                {
                    Console.WriteLine("ℹ️ Database already exists.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Database initialization failed: " + ex.Message);
            }
        }
    }
}
