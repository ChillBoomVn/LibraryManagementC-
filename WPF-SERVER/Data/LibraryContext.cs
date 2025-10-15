using Microsoft.EntityFrameworkCore;
using WPF_SERVER.Models;
using System;

namespace WPF_SERVER.Data
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options)
            : base(options)
        {
        }

        // DbSet cho từng bảng
        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UserAccount> UserAccounts { get; set; }
        public DbSet<Card> Cards { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<BorrowCard> BorrowCards { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ----- Role -----
            modelBuilder.Entity<Role>()
                .HasKey(r => r.RoleID);

            modelBuilder.Entity<Role>()
                .Property(r => r.RoleName)
                .IsRequired()
                .HasMaxLength(50);

            // ----- User -----
            modelBuilder.Entity<User>()
                .HasKey(u => u.UserID);

            // ----- Card -----
            modelBuilder.Entity<Card>()
                .HasKey(c => c.CardID);

            modelBuilder.Entity<Card>()
                .HasOne(c => c.User)
                .WithMany(u => u.Cards)
                .HasForeignKey(c => c.UserID)
                .OnDelete(DeleteBehavior.Cascade);

            // ----- Category -----
            modelBuilder.Entity<Category>()
                .HasKey(c => c.CategoryID);

            // ----- Book -----
            modelBuilder.Entity<Book>()
                .HasKey(b => b.BookID);

            modelBuilder.Entity<Book>()
                .HasOne(b => b.Category)
                .WithMany(c => c.Books)
                .HasForeignKey(b => b.CategoryID)
                .OnDelete(DeleteBehavior.SetNull);

            // ----- BorrowCard -----
            modelBuilder.Entity<BorrowCard>()
                .HasKey(bc => bc.BorrowID);

            modelBuilder.Entity<BorrowCard>()
                .HasOne(bc => bc.Card)
                .WithMany(c => c.BorrowCards)
                .HasForeignKey(bc => bc.CardID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BorrowCard>()
                .HasOne(bc => bc.Book)
                .WithMany(b => b.BorrowCards)
                .HasForeignKey(bc => bc.BookID)
                .OnDelete(DeleteBehavior.Cascade);

            // ----- Cart -----
            modelBuilder.Entity<Cart>()
                .HasKey(c => c.CartID);

            modelBuilder.Entity<Cart>()
                .HasOne(c => c.User)
                .WithMany(u => u.Carts)
                .HasForeignKey(c => c.UserID)
                .OnDelete(DeleteBehavior.Cascade);

            // ----- CartItem -----
            modelBuilder.Entity<CartItem>()
                .HasKey(ci => ci.CartItemID);

            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.Cart)
                .WithMany(c => c.Items)
                .HasForeignKey(ci => ci.CartID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.Book)
                .WithMany(b => b.CartItems)
                .HasForeignKey(ci => ci.BookID)
                .OnDelete(DeleteBehavior.Cascade);

            // ----- UserAccount -----
            modelBuilder.Entity<UserAccount>()
                .HasKey(ua => ua.Id);

            modelBuilder.Entity<UserAccount>()
                .HasOne(ua => ua.User)
                .WithOne()
                .HasForeignKey<UserAccount>(ua => ua.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserAccount>()
                .HasOne(ua => ua.Role)
                .WithMany()
                .HasForeignKey(ua => ua.RoleID)
                .OnDelete(DeleteBehavior.SetNull);

            // ----- Enum/Status -----
            modelBuilder.Entity<BorrowCard>()
                .Property(bc => bc.Status)
                .HasMaxLength(20);

            modelBuilder.Entity<Card>()
                .Property(c => c.Status)
                .HasMaxLength(20);

            // =====================
            // 🔹 DỮ LIỆU MẪU (SEED)
            // =====================

            // Roles
            modelBuilder.Entity<Role>().HasData(
                new Role { RoleID = 1, RoleName = "Admin" },
                new Role { RoleID = 2, RoleName = "User" }
            );

            // Users
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    UserID = 1,
                    FullName = "Nguyen Van A",
                    Email = "vana@example.com",
                    Phone = "0123456789",
                    Address = "Ha Noi",
                    CreatedAt = new DateTime(2025, 1, 1)
                },
                new User
                {
                    UserID = 2,
                    FullName = "Tran Thi B",
                    Email = "thib@example.com",
                    Phone = "0987654321",
                    Address = "HCM",
                    CreatedAt = new DateTime(2025, 1, 2)
                }
            );

            // UserAccounts
            modelBuilder.Entity<UserAccount>().HasData(
                new UserAccount
                {
                    Id = 1,
                    UserName = "admin",
                    Password = "123456",
                    UserId = 1,
                    RoleID = 1
                },
                new UserAccount
                {
                    Id = 2,
                    UserName = "user",
                    Password = "password",
                    UserId = 2,
                    RoleID = 2
                }
            );

            // Categories
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryID = 1, CategoryName = "Lập trình" },
                new Category { CategoryID = 2, CategoryName = "Tiểu thuyết" }
            );

            // Books
            modelBuilder.Entity<Book>().HasData(
                new Book
                {
                    BookID = 1,
                    Title = "C# Cơ bản",
                    Author = "Nguyen Van Lap",
                    Publisher = "NXB Giáo Dục",
                    YearPublished = 2020,
                    CategoryID = 1,
                    Quantity = 10,
                    Status = "ton tai"
                },
                new Book
                {
                    BookID = 2,
                    Title = "Harry Potter",
                    Author = "J. K. Rowling",
                    Publisher = "Bloomsbury",
                    YearPublished = 2001,
                    CategoryID = 2,
                    Quantity = 5,
                    Status = "Ton tai"
                }
            );

            // Cards
            modelBuilder.Entity<Card>().HasData(
                new Card
                {
                    CardID = 1,
                    UserID = 1,
                    IssueDate = new DateTime(2025, 1, 5),
                    ExpiryDate = new DateTime(2026, 1, 5),
                    Status = "Active"
                },
                new Card
                {
                    CardID = 2,
                    UserID = 2,
                    IssueDate = new DateTime(2025, 1, 6),
                    ExpiryDate = new DateTime(2026, 1, 6),
                    Status = "Active"
                }
            );

            // BorrowCards
            modelBuilder.Entity<BorrowCard>().HasData(
                new BorrowCard
                {
                    BorrowID = 1,
                    CardID = 1,
                    BookID = 1,
                    BorrowDate = new DateTime(2025, 2, 1),
                    DueDate = new DateTime(2025, 2, 10),
                    ReturnDate = new DateTime(2025, 2, 9),
                    Status = "Returned"
                },
                new BorrowCard
                {
                    BorrowID = 2,
                    CardID = 2,
                    BookID = 2,
                    BorrowDate = new DateTime(2025, 2, 5),
                    DueDate = new DateTime(2025, 2, 15),
                    ReturnDate = null,
                    Status = "Borrowed"
                }
            );

            // Carts
            modelBuilder.Entity<Cart>().HasData(
                new Cart
                {
                    CartID = 1,
                    UserID = 1,
                    CreatedAt = new DateTime(2025, 1, 15)
                },
                new Cart
                {
                    CartID = 2,
                    UserID = 2,
                    CreatedAt = new DateTime(2025, 1, 16)
                }
            );

            // CartItems
            modelBuilder.Entity<CartItem>().HasData(
                new CartItem
                {
                    CartItemID = 1,
                    CartID = 1,
                    BookID = 1,
                    Quantity = 1
                },
                new CartItem
                {
                    CartItemID = 2,
                    CartID = 2,
                    BookID = 2,
                    Quantity = 2
                }
            );
        }
    }
}
