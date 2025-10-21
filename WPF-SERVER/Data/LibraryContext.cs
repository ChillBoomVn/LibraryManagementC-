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
        public DbSet<BookCopy> BookCopies { get; set; }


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
                .HasOne(bc => bc.BookCopy)
                .WithMany(bc2 => bc2.BorrowCards)
                .HasForeignKey(bc => bc.CopyID)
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
    new Role { RoleID = 1, RoleName = "User" },
    new Role { RoleID = 2, RoleName = "Librarian" },
    new Role { RoleID = 3, RoleName = "Secretary" },
    new Role { RoleID = 4, RoleName = "Manager" },
    new Role { RoleID = 5, RoleName = "Admin" }
);

            // Roles
            // ==================================================================================================
            var users = new List<User>();
            for (int i = 1; i <= 20; i++)
            {
                users.Add(new User
                {
                    UserID = i,
                    FullName = $"User {i}",
                    Email = $"user{i}@fpt.edu.vn",
                    Phone = $"01234567{i:D2}",
                    Address = $"Address {i}",
                    CreatedAt = new DateTime(2025, 1, i % 28 + 1)
                });
            }
            modelBuilder.Entity<User>().HasData(users);
            // ==================================================================================================
            var books = new List<Book>
    {
        new Book
        {
            BookID = 1,
            Title = "Clean Code",
            Author = "Robert C. Martin",
            Publisher = "Prentice Hall",
            YearPublished = 2008,
            CategoryID = 1,
            Quantity = 10,
            Desctiption = "A handbook of agile software craftsmanship.",
            ImagePath = "Static/img/book/DNT.png"
        },
        new Book
        {
            BookID = 2,
            Title = "The Pragmatic Programmer",
            Author = "Andrew Hunt, David Thomas",
            Publisher = "Addison-Wesley",
            YearPublished = 1999,
            CategoryID = 1,
            Quantity = 8,
            Desctiption = "Practical advice for programmers.",
            ImagePath = "Static/img/book/GOT.jpg"
        },
        new Book
        {
            BookID = 3,
            Title = "Harry Potter and the Sorcerer's Stone",
            Author = "J.K. Rowling",
            Publisher = "Bloomsbury",
            YearPublished = 1997,
            CategoryID = 1,
            Quantity = 15,
            Desctiption = "The first book in the Harry Potter series.",
            ImagePath = "Static/img/book/GOT2.jpg"
        },
        new Book
        {
            BookID = 4,
            Title = "Deep Learning with Python",
            Author = "François Chollet",
            Publisher = "Manning",
            YearPublished = 2017,
            CategoryID = 1,
            Quantity = 5,
            Desctiption = "Guide to deep learning using Keras.",
            ImagePath = "Static/img/book/GOT3.jpg"
        },
        new Book
        {
            BookID = 5,
            Title = "The Art of War",
            Author = "Sun Tzu",
            Publisher = "Unknown",
            YearPublished = -500,
            CategoryID = 1,
            Quantity = 7,
            Desctiption = "Ancient Chinese military treatise.",
            ImagePath = "Static/img/book/Laptrinh.jpg"
        }
    };
            modelBuilder.Entity<Book>().HasData(books);


            // ==================================================================================================
            var bookCopies = new List<BookCopy>();
            for (int i = 1; i <= 20; i++)
            {
                bookCopies.Add(new BookCopy
                {
                    CopyID = i,
                    BookID = ((i - 1) % 5) + 1,

                    Barcode = $"BC-{i:D3}",
                    Status = (i % 3 == 0) ? "Borrowed" : "Available",
                    Location = $"Shelf-{i % 5 + 1}",
                    CreatedAt = new DateTime(2025, 1, (i % 28) + 1)
                });
            }
            modelBuilder.Entity<BookCopy>().HasData(bookCopies);


            // ==================================================================================================
            var cards = new List<Card>();
            for (int i = 1; i <= 20; i++)
            {
                cards.Add(new Card
                {
                    CardID = i,
                    UserID = i,
                    IssueDate = new DateTime(2025, 1, 5).AddDays(i),
                    ExpiryDate = new DateTime(2026, 1, 5).AddDays(i),
                    Status = "Active"
                });
            }
            modelBuilder.Entity<Card>().HasData(cards);

            // ==================================================================================================
            var borrowCards = new List<BorrowCard>();
            for (int i = 1; i <= 20; i++)
            {
                borrowCards.Add(new BorrowCard
                {
                    BorrowID = i,
                    CardID = i,
                    CopyID = i,
                    BorrowDate = new DateTime(2025, 2, (i % 28) + 1),
                    DueDate = new DateTime(2025, 3, (i % 28) + 1),
                    ReturnDate = (i % 2 == 0) ? new DateTime(2025, 3, (i % 28) + 1) : null,
                    Status = (i % 2 == 0) ? "Returned" : "Borrowed"
                });
            }
            modelBuilder.Entity<BorrowCard>().HasData(borrowCards);

            // ==================================================================================================

            var carts = new List<Cart>();
            for (int i = 1; i <= 20; i++)
            {
                carts.Add(new Cart
                {
                    CartID = i,
                    UserID = i,
                    CreatedAt = new DateTime(2025, 1, (i % 28) + 1)
                });
            }
            modelBuilder.Entity<Cart>().HasData(carts);
            // ==================================================================================================
            var cartItems = new List<CartItem>();
            for (int i = 1; i <= 20; i++)
            {
                cartItems.Add(new CartItem
                {
                    CartItemID = i,
                    CartID = i,
                    BookID = ((i - 1) % 5) + 1,

                    Quantity = (i % 3) + 1
                });
            }
            modelBuilder.Entity<CartItem>().HasData(cartItems);

            // ==================================================================================================
            var categories = new List<Category>
{
    new Category
    {
        CategoryID = 1,
        CategoryName = "Tiểu thuyết",
        ImagePath = "Static/img/book/Tieuthuyet.jpg"
    },
    new Category
    {
        CategoryID = 2,
        CategoryName = "Lập trình",
        ImagePath = "Static/img/book/Laptrinh.jpg"
    }
};

            modelBuilder.Entity<Category>().HasData(categories);


        }
    }
}
