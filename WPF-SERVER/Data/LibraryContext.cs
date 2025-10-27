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

            modelBuilder.Entity<User>()
                .Property(u => u.Password)
                .IsRequired()
                .HasMaxLength(100);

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
<<<<<<< HEAD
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
                    Password = "123",
                    Phone = $"01234567{i:D2}",
                    Address = $"Address {i}",
                    //RoleID = ((i - 1) % 5) + 1,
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
=======
                new Role { RoleID = 1, RoleName = "Admin" },
                new Role { RoleID = 2, RoleName = "Manager" },
                new Role { RoleID = 3, RoleName = "Librarian" },
                new Role { RoleID = 4, RoleName = "Accountant" },
                new Role { RoleID = 5, RoleName = "User" }

            );
            // ----- Users -----
            modelBuilder.Entity<User>().HasData(
                new User { UserID = 1, FullName = "Nguyen Van A", Email = "vana@example.com", Password = "123456", Phone = "0901234567", Address = "Hà Nội", RoleID = 1, CreatedAt = new DateTime(2025, 1, 1) },
                new User { UserID = 2, FullName = "Tran Thi B", Email = "thib@example.com", Password = "123456", Phone = "0912345678", Address = "TP. Hồ Chí Minh", RoleID = 2, CreatedAt = new DateTime(2025, 1, 2) },
                new User { UserID = 3, FullName = "Le Van C", Email = "levanc@example.com", Password = "123456", Phone = "0923456789", Address = "Đà Nẵng", RoleID = 3, CreatedAt = new DateTime(2025, 1, 3) },
                new User { UserID = 4, FullName = "Pham Thi D", Email = "phamthid@example.com", Password = "123456", Phone = "0934567890", Address = "Cần Thơ", RoleID = 4, CreatedAt = new DateTime(2025, 1, 4) },
                new User { UserID = 5, FullName = "Hoang Van E", Email = "hoange@example.com", Password = "123456", Phone = "0945678901", Address = "Hải Phòng", RoleID = 5, CreatedAt = new DateTime(2025, 1, 5) },
                new User { UserID = 6, FullName = "Bui Thi F", Email = "buithif@example.com", Password = "123456", Phone = "0956789012", Address = "Huế", RoleID = 5, CreatedAt = new DateTime(2025, 1, 6) },
                new User { UserID = 7, FullName = "Dang Van G", Email = "dangvang@example.com", Password = "123456", Phone = "0967890123", Address = "Quảng Nam", RoleID = 5, CreatedAt = new DateTime(2025, 1, 7) },
                new User { UserID = 8, FullName = "Do Thi H", Email = "dothih@example.com", Password = "123456", Phone = "0978901234", Address = "Nam Định", RoleID = 5, CreatedAt = new DateTime(2025, 1, 8) },
                new User { UserID = 9, FullName = "Nguyen Van I", Email = "nguyenvani@example.com", Password = "123456", Phone = "0989012345", Address = "Hà Nam", RoleID = 5, CreatedAt = new DateTime(2025, 1, 9) },
                new User { UserID = 10, FullName = "Tran Thi J", Email = "tranthij@example.com", Password = "123456", Phone = "0990123456", Address = "Ninh Bình", RoleID = 5, CreatedAt = new DateTime(2025, 1, 10) },
                new User { UserID = 11, FullName = "Le Van K", Email = "levank@example.com", Password = "123456", Phone = "0901112233", Address = "Bắc Ninh", RoleID = 5, CreatedAt = new DateTime(2025, 1, 11) },
                new User { UserID = 12, FullName = "Pham Thi L", Email = "phamthil@example.com", Password = "123456", Phone = "0911223344", Address = "Thanh Hóa", RoleID = 5, CreatedAt = new DateTime(2025, 1, 12) },
                new User { UserID = 13, FullName = "Hoang Van M", Email = "hoangm@example.com", Password = "123456", Phone = "0922334455", Address = "Nghệ An", RoleID = 5, CreatedAt = new DateTime(2025, 1, 13) },
                new User { UserID = 14, FullName = "Bui Thi N", Email = "buithin@example.com", Password = "123456", Phone = "0933445566", Address = "Hà Tĩnh", RoleID = 5, CreatedAt = new DateTime(2025, 1, 14) },
                new User { UserID = 15, FullName = "Dang Van O", Email = "dangvano@example.com", Password = "123456", Phone = "0944556677", Address = "Quảng Bình", RoleID = 5, CreatedAt = new DateTime(2025, 1, 15) },
                new User { UserID = 16, FullName = "Do Thi P", Email = "dothip@example.com", Password = "123456", Phone = "0955667788", Address = "Quảng Trị", RoleID = 5, CreatedAt = new DateTime(2025, 1, 16) },
                new User { UserID = 17, FullName = "Nguyen Van Q", Email = "nguyenvanq@example.com", Password = "123456", Phone = "0966778899", Address = "Thừa Thiên Huế", RoleID = 5, CreatedAt = new DateTime(2025, 1, 17) },
                new User { UserID = 18, FullName = "Tran Thi R", Email = "tranthir@example.com", Password = "123456", Phone = "0977889900", Address = "Quảng Ngãi", RoleID = 5, CreatedAt = new DateTime(2025, 1, 18) },
                new User { UserID = 19, FullName = "Le Van S", Email = "levans@example.com", Password = "123456", Phone = "0988990011", Address = "Bình Định", RoleID = 5, CreatedAt = new DateTime(2025, 1, 19) },
                new User { UserID = 20, FullName = "Pham Thi T", Email = "phamthit@example.com", Password = "123456", Phone = "0999001122", Address = "Phú Yên", RoleID = 5, CreatedAt = new DateTime(2025, 1, 20) },
                new User { UserID = 21, FullName = "Hoang Van U", Email = "hoangu@example.com", Password = "123456", Phone = "0902223344", Address = "Khánh Hòa", RoleID = 5, CreatedAt = new DateTime(2025, 1, 21) },
                new User { UserID = 22, FullName = "Bui Thi V", Email = "buithiv@example.com", Password = "123456", Phone = "0913334455", Address = "Ninh Thuận", RoleID = 5, CreatedAt = new DateTime(2025, 1, 22) },
                new User { UserID = 23, FullName = "Dang Van W", Email = "dangvanw@example.com", Password = "123456", Phone = "0924445566", Address = "Bình Thuận", RoleID = 5, CreatedAt = new DateTime(2025, 1, 23) },
                new User { UserID = 24, FullName = "Do Thi X", Email = "dothix@example.com", Password = "123456", Phone = "0935556677", Address = "Đắk Lắk", RoleID = 5, CreatedAt = new DateTime(2025, 1, 24) },
                new User { UserID = 25, FullName = "Nguyen Van Y", Email = "nguyenvany@example.com", Password = "123456", Phone = "0946667788", Address = "Lâm Đồng", RoleID = 5, CreatedAt = new DateTime(2025, 1, 25) },
                new User { UserID = 26, FullName = "Tran Thi Z", Email = "tranthiz@example.com", Password = "123456", Phone = "0957778899", Address = "Gia Lai", RoleID = 5, CreatedAt = new DateTime(2025, 1, 26) },
                new User { UserID = 27, FullName = "Le Van An", Email = "levanan@example.com", Password = "123456", Phone = "0968889900", Address = "Kon Tum", RoleID = 5, CreatedAt = new DateTime(2025, 1, 27) },
                new User { UserID = 28, FullName = "Pham Thi Binh", Email = "phamthibinh@example.com", Password = "123456", Phone = "0979990011", Address = "Đắk Nông", RoleID = 5, CreatedAt = new DateTime(2025, 1, 28) },
                new User { UserID = 29, FullName = "Hoang Van Cuong", Email = "hoangcuong@example.com", Password = "123456", Phone = "0980001122", Address = "Bình Dương", RoleID = 5, CreatedAt = new DateTime(2025, 1, 29) },
                new User { UserID = 30, FullName = "Bui Thi Dung", Email = "buithidung@example.com", Password = "123456", Phone = "0991112233", Address = "Bà Rịa - Vũng Tàu", RoleID = 5, CreatedAt = new DateTime(2025, 1, 30) },
                new User { UserID = 31, FullName = "Dang Van Em", Email = "dangvanem@example.com", Password = "123456", Phone = "0902223345", Address = "Đồng Nai", RoleID = 5, CreatedAt = new DateTime(2025, 2, 1) },
                new User { UserID = 32, FullName = "Do Thi Giang", Email = "dothigiang@example.com", Password = "123456", Phone = "0913334456", Address = "Long An", RoleID = 5, CreatedAt = new DateTime(2025, 2, 2) },
                new User { UserID = 33, FullName = "Nguyen Van Hung", Email = "nguyenhung@example.com", Password = "123456", Phone = "0924445567", Address = "Tiền Giang", RoleID = 5, CreatedAt = new DateTime(2025, 2, 3) },
                new User { UserID = 34, FullName = "Tran Thi Hien", Email = "tranthihien@example.com", Password = "123456", Phone = "0935556678", Address = "Vĩnh Long", RoleID = 5, CreatedAt = new DateTime(2025, 2, 4) },
                new User { UserID = 35, FullName = "Le Van Khoa", Email = "levankhoa@example.com", Password = "123456", Phone = "0946667789", Address = "Bến Tre", RoleID = 5, CreatedAt = new DateTime(2025, 2, 5) },
                new User { UserID = 36, FullName = "Pham Thi Lan", Email = "phamthilan@example.com", Password = "123456", Phone = "0957778890", Address = "Trà Vinh", RoleID = 5, CreatedAt = new DateTime(2025, 2, 6) },
                new User { UserID = 37, FullName = "Hoang Van Minh", Email = "hoangminh@example.com", Password = "123456", Phone = "0968889901", Address = "Sóc Trăng", RoleID = 5, CreatedAt = new DateTime(2025, 2, 7) },
                new User { UserID = 38, FullName = "Bui Thi Nga", Email = "buithinga@example.com", Password = "123456", Phone = "0979990012", Address = "Bạc Liêu", RoleID = 5, CreatedAt = new DateTime(2025, 2, 8) },
                new User { UserID = 39, FullName = "Dang Van Phuc", Email = "dangphuc@example.com", Password = "123456", Phone = "0980001123", Address = "Cà Mau", RoleID = 5, CreatedAt = new DateTime(2025, 2, 9) },
                new User { UserID = 40, FullName = "Do Thi Quynh", Email = "dothiquynh@example.com", Password = "123456", Phone = "0991112234", Address = "An Giang", RoleID = 5, CreatedAt = new DateTime(2025, 2, 10) },
                new User { UserID = 41, FullName = "Nguyen Van Son", Email = "nguyenson@example.com", Password = "123456", Phone = "0902223346", Address = "Kiên Giang", RoleID = 5, CreatedAt = new DateTime(2025, 2, 11) },
                new User { UserID = 42, FullName = "Tran Thi Trang", Email = "tranthitrang@example.com", Password = "123456", Phone = "0913334457", Address = "Hậu Giang", RoleID = 5, CreatedAt = new DateTime(2025, 2, 12) },
                new User { UserID = 43, FullName = "Le Van Tuan", Email = "levantuan@example.com", Password = "123456", Phone = "0924445568", Address = "Bắc Giang", RoleID = 5, CreatedAt = new DateTime(2025, 2, 13) },
                new User { UserID = 44, FullName = "Pham Thi Uyen", Email = "phamthiu@example.com", Password = "123456", Phone = "0935556679", Address = "Hưng Yên", RoleID = 5, CreatedAt = new DateTime(2025, 2, 14) },
                new User { UserID = 45, FullName = "Hoang Van Viet", Email = "hoangviet@example.com", Password = "123456", Phone = "0946667780", Address = "Thái Bình", RoleID = 5, CreatedAt = new DateTime(2025, 2, 15) },
                new User { UserID = 46, FullName = "Bui Thi Xuan", Email = "buithixuan@example.com", Password = "123456", Phone = "0957778891", Address = "Phú Thọ", RoleID = 5, CreatedAt = new DateTime(2025, 2, 16) },
                new User { UserID = 47, FullName = "Dang Van Yen", Email = "dangyen@example.com", Password = "123456", Phone = "0968889902", Address = "Lào Cai", RoleID = 5, CreatedAt = new DateTime(2025, 2, 17) },
                new User { UserID = 48, FullName = "Do Thi Huong", Email = "dothihuong@example.com", Password = "123456", Phone = "0979990013", Address = "Yên Bái", RoleID = 5, CreatedAt = new DateTime(2025, 2, 18) },
                new User { UserID = 49, FullName = "Nguyen Van Phong", Email = "nguyenphong@example.com", Password = "123456", Phone = "0980001124", Address = "Tuyên Quang", RoleID = 5, CreatedAt = new DateTime(2025, 2, 19) },
                new User { UserID = 50, FullName = "Tran Thi Ngan", Email = "tranthingan@example.com", Password = "123456", Phone = "0991112235", Address = "Hòa Bình", RoleID = 5, CreatedAt = new DateTime(2025, 2, 20) }
            );





            // Categories
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryID = 1, CategoryName = "Lập trình" },
                new Category { CategoryID = 2, CategoryName = "Tiểu thuyết" },
                new Category { CategoryID = 3, CategoryName = "Kinh tế" },
                new Category { CategoryID = 4, CategoryName = "Khoa học" },
                new Category { CategoryID = 5, CategoryName = "Tâm lý - Kỹ năng sống" },
                new Category { CategoryID = 6, CategoryName = "Giáo dục - Học tập" },
                new Category { CategoryID = 7, CategoryName = "Thiếu nhi" },
                new Category { CategoryID = 8, CategoryName = "Công nghệ thông tin" },
                new Category { CategoryID = 9, CategoryName = "Lịch sử - Địa lý" },
                new Category { CategoryID = 10, CategoryName = "Nghệ thuật - Thiết kế" }
            );


            // Books
            modelBuilder.Entity<Book>().HasData(
                new Book { BookID = 1, Title = "Lập Trình C# Cơ Bản", Author = "Nguyễn Văn An", Publisher = "NXB Trẻ", YearPublished = 2020, CategoryID = 1, Quantity = 10, ImagePath = "images/csharp.jpg", Description = "Hướng dẫn lập trình C# từ cơ bản đến nâng cao." },
                new Book { BookID = 2, Title = "Java Cho Người Mới Bắt Đầu", Author = "Trần Minh Bảo", Publisher = "NXB Giáo Dục", YearPublished = 2019, CategoryID = 1, Quantity = 12, ImagePath = "images/java.jpg", Description = "Nhập môn lập trình Java cho sinh viên CNTT." },
                new Book { BookID = 3, Title = "Python Toàn Tập", Author = "Lê Thị Cúc", Publisher = "NXB Lao Động", YearPublished = 2021, CategoryID = 1, Quantity = 8, ImagePath = "images/python.jpg", Description = "Khám phá ngôn ngữ Python qua ví dụ thực tế." },
                new Book { BookID = 4, Title = "Cấu Trúc Dữ Liệu & Giải Thuật", Author = "Phạm Quốc Dũng", Publisher = "NXB Bách Khoa", YearPublished = 2022, CategoryID = 1, Quantity = 6, ImagePath = "images/datastructure.jpg", Description = "Cẩm nang thuật toán và cấu trúc dữ liệu cho lập trình viên." },
                new Book { BookID = 5, Title = "Lập Trình Web Với ASP.NET", Author = "Đỗ Văn Em", Publisher = "NXB CNTT", YearPublished = 2023, CategoryID = 1, Quantity = 9, ImagePath = "images/aspnet.jpg", Description = "Xây dựng website động bằng ASP.NET Core MVC." },

                new Book { BookID = 6, Title = "Harry Potter và Hòn Đá Phù Thủy", Author = "J.K. Rowling", Publisher = "Bloomsbury", YearPublished = 2001, CategoryID = 2, Quantity = 10, ImagePath = "images/harrypotter1.jpg", Description = "Tập đầu tiên trong series huyền thoại Harry Potter." },
                new Book { BookID = 7, Title = "Đắc Nhân Tâm", Author = "Dale Carnegie", Publisher = "NXB Tổng Hợp", YearPublished = 2018, CategoryID = 2, Quantity = 20, ImagePath = "images/dacnhantam.jpg", Description = "Cẩm nang ứng xử và nghệ thuật giao tiếp trong cuộc sống." },
                new Book { BookID = 8, Title = "Tôi Thấy Hoa Vàng Trên Cỏ Xanh", Author = "Nguyễn Nhật Ánh", Publisher = "NXB Trẻ", YearPublished = 2015, CategoryID = 2, Quantity = 15, ImagePath = "images/hoavang.jpg", Description = "Câu chuyện tuổi thơ trong sáng và cảm động." },
                new Book { BookID = 9, Title = "Nhà Giả Kim", Author = "Paulo Coelho", Publisher = "NXB Văn Học", YearPublished = 2010, CategoryID = 2, Quantity = 18, ImagePath = "images/nhagiakim.jpg", Description = "Hành trình đi tìm ước mơ và ý nghĩa cuộc sống." },
                new Book { BookID = 10, Title = "Sherlock Holmes Toàn Tập", Author = "Arthur Conan Doyle", Publisher = "NXB Văn Học", YearPublished = 2016, CategoryID = 2, Quantity = 12, ImagePath = "images/sherlock.jpg", Description = "Những vụ án trinh thám nổi tiếng của Sherlock Holmes." },

                new Book { BookID = 11, Title = "Cha Giàu Cha Nghèo", Author = "Robert Kiyosaki", Publisher = "NXB Trẻ", YearPublished = 2019, CategoryID = 3, Quantity = 25, ImagePath = "images/chagiau.jpg", Description = "Bài học tài chính cá nhân từ góc nhìn thực tế." },
                new Book { BookID = 12, Title = "Bí Mật Tư Duy Triệu Phú", Author = "T. Harv Eker", Publisher = "NXB Lao Động", YearPublished = 2017, CategoryID = 3, Quantity = 15, ImagePath = "images/trieuphu.jpg", Description = "Tư duy và thói quen của những người thành công." },
                new Book { BookID = 13, Title = "Quốc Gia Khởi Nghiệp", Author = "Dan Senor", Publisher = "NXB Thế Giới", YearPublished = 2014, CategoryID = 3, Quantity = 10, ImagePath = "images/startupnation.jpg", Description = "Bí quyết thành công của nền kinh tế Israel." },
                new Book { BookID = 14, Title = "Tư Duy Nhanh Và Chậm", Author = "Daniel Kahneman", Publisher = "NXB Tri Thức", YearPublished = 2020, CategoryID = 3, Quantity = 14, ImagePath = "images/tuduy.jpg", Description = "Khám phá hai hệ thống tư duy của con người." },
                new Book { BookID = 15, Title = "Chiến Lược Đại Dương Xanh", Author = "W. Chan Kim", Publisher = "NXB Kinh Tế", YearPublished = 2018, CategoryID = 3, Quantity = 13, ImagePath = "images/blueocean.jpg", Description = "Cách tạo ra thị trường mới không có đối thủ." },

                new Book { BookID = 16, Title = "Lược Sử Thời Gian", Author = "Stephen Hawking", Publisher = "NXB Khoa Học", YearPublished = 2015, CategoryID = 4, Quantity = 8, ImagePath = "images/thoigian.jpg", Description = "Giải thích những bí ẩn lớn của vũ trụ." },
                new Book { BookID = 17, Title = "Vũ Trụ Trong Vỏ Hạt Dẻ", Author = "Stephen Hawking", Publisher = "NXB Khoa Học", YearPublished = 2016, CategoryID = 4, Quantity = 9, ImagePath = "images/vutru.jpg", Description = "Khám phá không gian, thời gian và lỗ đen." },
                new Book { BookID = 18, Title = "Nguồn Gốc Các Loài", Author = "Charles Darwin", Publisher = "NXB Khoa Học", YearPublished = 2012, CategoryID = 4, Quantity = 7, ImagePath = "images/darwin.jpg", Description = "Công trình khoa học kinh điển về tiến hóa." },
                new Book { BookID = 19, Title = "Hạt Cơ Bản", Author = "Brian Cox", Publisher = "NXB Tri Thức", YearPublished = 2020, CategoryID = 4, Quantity = 6, ImagePath = "images/particle.jpg", Description = "Khám phá thế giới lượng tử và hạt cơ bản." },
                new Book { BookID = 20, Title = "Trí Tuệ Nhân Tạo", Author = "Stuart Russell", Publisher = "NXB Công Nghệ", YearPublished = 2023, CategoryID = 4, Quantity = 12, ImagePath = "images/ai.jpg", Description = "Giới thiệu về AI và tương lai của nhân loại." },

                new Book { BookID = 21, Title = "Dám Bị Ghét", Author = "Ichiro Kishimi", Publisher = "NXB Trẻ", YearPublished = 2021, CategoryID = 5, Quantity = 15, ImagePath = "images/dambighet.jpg", Description = "Khám phá triết lý sống tự do và hạnh phúc." },
                new Book { BookID = 22, Title = "Sức Mạnh Của Thói Quen", Author = "Charles Duhigg", Publisher = "NXB Lao Động", YearPublished = 2020, CategoryID = 5, Quantity = 10, ImagePath = "images/habit.jpg", Description = "Cách hình thành và thay đổi thói quen." },
                new Book { BookID = 23, Title = "Người Giàu Có Nhất Thành Babylon", Author = "George Clason", Publisher = "NXB Kinh Tế", YearPublished = 2019, CategoryID = 5, Quantity = 11, ImagePath = "images/babylon.jpg", Description = "Những nguyên tắc tài chính đơn giản mà hiệu quả." },
                new Book { BookID = 24, Title = "Tĩnh Tâm Giữa Cuộc Sống Hối Hả", Author = "Thích Nhật Từ", Publisher = "NXB Tôn Giáo", YearPublished = 2022, CategoryID = 5, Quantity = 13, ImagePath = "images/tinhtam.jpg", Description = "Sách hướng dẫn sống chậm, sống bình an." },
                new Book { BookID = 25, Title = "Khéo Ăn Nói Sẽ Có Được Thiên Hạ", Author = "Trác Nhã", Publisher = "NXB Trẻ", YearPublished = 2018, CategoryID = 5, Quantity = 14, ImagePath = "images/kheoanno.jpg", Description = "Nghệ thuật giao tiếp và ứng xử thông minh." },

                new Book { BookID = 26, Title = "Phương Pháp Học Tập Siêu Tốc", Author = "Tony Buzan", Publisher = "NXB Giáo Dục", YearPublished = 2016, CategoryID = 6, Quantity = 10, ImagePath = "images/hoctap.jpg", Description = "Cải thiện khả năng ghi nhớ và học nhanh." },
                new Book { BookID = 27, Title = "Mind Map - Bản Đồ Tư Duy", Author = "Tony Buzan", Publisher = "NXB Giáo Dục", YearPublished = 2015, CategoryID = 6, Quantity = 9, ImagePath = "images/mindmap.jpg", Description = "Phương pháp tư duy trực quan giúp ghi nhớ hiệu quả." },
                new Book { BookID = 28, Title = "Học Giỏi Không Khó", Author = "Nguyễn Thành Nhân", Publisher = "NXB Trẻ", YearPublished = 2021, CategoryID = 6, Quantity = 11, ImagePath = "images/hocgioi.jpg", Description = "Bí quyết học tập hiệu quả cho học sinh." },
                new Book { BookID = 29, Title = "English Grammar in Use", Author = "Raymond Murphy", Publisher = "Cambridge", YearPublished = 2020, CategoryID = 6, Quantity = 20, ImagePath = "images/grammar.jpg", Description = "Ngữ pháp tiếng Anh dễ hiểu và thực tế." },
                new Book { BookID = 30, Title = "Tư Duy Logic", Author = "Nguyễn Văn Dũng", Publisher = "NXB Tri Thức", YearPublished = 2019, CategoryID = 6, Quantity = 10, ImagePath = "images/logic.jpg", Description = "Cách tư duy phản biện và giải quyết vấn đề." },

                new Book { BookID = 31, Title = "Doraemon Tập 1", Author = "Fujiko F. Fujio", Publisher = "NXB Kim Đồng", YearPublished = 1992, CategoryID = 7, Quantity = 25, ImagePath = "images/doraemon1.jpg", Description = "Truyện tranh kinh điển của Nhật Bản về chú mèo máy." },
                new Book { BookID = 32, Title = "Thần Đồng Đất Việt", Author = "Lê Linh", Publisher = "NXB Trẻ", YearPublished = 2005, CategoryID = 7, Quantity = 18, ImagePath = "images/thandong.jpg", Description = "Truyện tranh Việt Nam nổi tiếng về tuổi thơ." },
                new Book { BookID = 33, Title = "Totto-Chan Bên Cửa Sổ", Author = "Tetsuko Kuroyanagi", Publisher = "NXB Trẻ", YearPublished = 2018, CategoryID = 7, Quantity = 10, ImagePath = "images/tottochan.jpg", Description = "Câu chuyện cảm động về cô bé Totto-Chan." },
                new Book { BookID = 34, Title = "Kính Vạn Hoa", Author = "Nguyễn Nhật Ánh", Publisher = "NXB Kim Đồng", YearPublished = 2012, CategoryID = 7, Quantity = 16, ImagePath = "images/kinhvanhoa.jpg", Description = "Truyện dài hấp dẫn dành cho thiếu nhi Việt Nam." },
                new Book { BookID = 35, Title = "Chiếc Thuyền Ngoài Xa", Author = "Nguyễn Minh Châu", Publisher = "NXB Văn Học", YearPublished = 1987, CategoryID = 7, Quantity = 14, ImagePath = "images/chiecvthuyen.jpg", Description = "Truyện ngắn nổi tiếng về tình người và nhân sinh." },

                new Book { BookID = 36, Title = "Machine Learning Cơ Bản", Author = "Andrew Ng", Publisher = "NXB CNTT", YearPublished = 2020, CategoryID = 8, Quantity = 12, ImagePath = "images/ml.jpg", Description = "Giới thiệu về học máy và các thuật toán cơ bản." },
                new Book { BookID = 37, Title = "Deep Learning Với Python", Author = "François Chollet", Publisher = "O’Reilly", YearPublished = 2021, CategoryID = 8, Quantity = 10, ImagePath = "images/deeplearning.jpg", Description = "Ứng dụng deep learning trong thực tế." },
                new Book { BookID = 38, Title = "Cơ Sở Dữ Liệu", Author = "Nguyễn Thanh Tùng", Publisher = "NXB Giáo Dục", YearPublished = 2019, CategoryID = 8, Quantity = 8, ImagePath = "images/database.jpg", Description = "Kiến thức nền tảng về thiết kế và truy vấn cơ sở dữ liệu." },
                new Book { BookID = 39, Title = "An Toàn Mạng", Author = "Kevin Mitnick", Publisher = "NXB Công Nghệ", YearPublished = 2017, CategoryID = 8, Quantity = 9, ImagePath = "images/security.jpg", Description = "Những kỹ thuật bảo mật mạng và phòng chống hacker." },
                new Book { BookID = 40, Title = "Phát Triển Ứng Dụng Di Động", Author = "Trần Quang Hải", Publisher = "NXB CNTT", YearPublished = 2022, CategoryID = 8, Quantity = 13, ImagePath = "images/mobile.jpg", Description = "Hướng dẫn phát triển ứng dụng di động Android." },

                new Book { BookID = 41, Title = "Lịch Sử Việt Nam Tập 1", Author = "Trần Quốc Vượng", Publisher = "NXB Giáo Dục", YearPublished = 2010, CategoryID = 9, Quantity = 10, ImagePath = "images/lsvn1.jpg", Description = "Khái quát lịch sử dân tộc Việt Nam thời kỳ đầu." },
                new Book { BookID = 42, Title = "Địa Lý Việt Nam", Author = "Nguyễn Văn Cường", Publisher = "NXB Giáo Dục", YearPublished = 2015, CategoryID = 9, Quantity = 8, ImagePath = "images/dialy.jpg", Description = "Tổng quan về địa lý, vùng miền, khí hậu Việt Nam." },
                new Book { BookID = 43, Title = "Thế Chiến Thứ Hai", Author = "Winston Churchill", Publisher = "NXB Thế Giới", YearPublished = 2018, CategoryID = 9, Quantity = 7, ImagePath = "images/worldwar2.jpg", Description = "Tổng hợp diễn biến Thế chiến II qua lời kể nhân chứng." },
                new Book { BookID = 44, Title = "Bản Đồ Thế Giới", Author = "National Geographic", Publisher = "NXB Tri Thức", YearPublished = 2020, CategoryID = 9, Quantity = 10, ImagePath = "images/map.jpg", Description = "Bản đồ chi tiết của các quốc gia trên thế giới." },
                new Book { BookID = 45, Title = "Những Nền Văn Minh Cổ Đại", Author = "Will Durant", Publisher = "NXB Văn Học", YearPublished = 2016, CategoryID = 9, Quantity = 9, ImagePath = "images/codai.jpg", Description = "Khám phá các nền văn minh rực rỡ trong lịch sử nhân loại." },

                new Book { BookID = 46, Title = "Nhiếp Ảnh Cơ Bản", Author = "Phạm Đức Lợi", Publisher = "NXB Lao Động", YearPublished = 2019, CategoryID = 10, Quantity = 9, ImagePath = "images/nhiepanh.jpg", Description = "Giới thiệu các kỹ thuật nhiếp ảnh và cách sử dụng ánh sáng." },
                new Book { BookID = 47, Title = "Thiết Kế Đồ Họa Bằng Canva", Author = "Trần Mỹ Duyên", Publisher = "NXB Thông Tin", YearPublished = 2021, CategoryID = 10, Quantity = 7, ImagePath = "images/canva.jpg", Description = "Hướng dẫn thiết kế nhanh với công cụ Canva cho người mới bắt đầu." },
                new Book { BookID = 48, Title = "Mỹ Thuật Hiện Đại", Author = "Ngô Bảo Duy", Publisher = "NXB Mỹ Thuật", YearPublished = 2018, CategoryID = 10, Quantity = 6, ImagePath = "images/mythuat.jpg", Description = "Phân tích các trào lưu nghệ thuật hiện đại và các họa sĩ nổi bật." },
                new Book { BookID = 49, Title = "Thiết Kế Nội Thất Ứng Dụng", Author = "Hoàng Tấn Đạt", Publisher = "NXB Kiến Trúc", YearPublished = 2022, CategoryID = 10, Quantity = 5, ImagePath = "images/noithat.jpg", Description = "Giới thiệu nguyên lý thiết kế nội thất hiện đại và ứng dụng thực tế." },
                new Book { BookID = 50, Title = "Lịch Sử Nghệ Thuật Thế Giới", Author = "Trịnh Văn Lâm", Publisher = "NXB Văn Hóa", YearPublished = 2017, CategoryID = 10, Quantity = 8, ImagePath = "images/lichsunghethuat.jpg", Description = "Khám phá sự phát triển của nghệ thuật từ cổ đại đến hiện đại." }
);
            // ----- BookCopies -----
            var bookCopies = new List<BookCopy>();
            int copyId = 1;

            var bookQuantities = new Dictionary<int, int>
{
    { 1, 10 }, { 2, 12 }, { 3, 8 }, { 4, 6 }, { 5, 9 },
    { 6, 10 }, { 7, 20 }, { 8, 15 }, { 9, 18 }, { 10, 12 },
    { 11, 25 }, { 12, 15 }, { 13, 10 }, { 14, 14 }, { 15, 13 },
    { 16, 8 }, { 17, 9 }, { 18, 7 }, { 19, 6 }, { 20, 12 },
    { 21, 15 }, { 22, 10 }, { 23, 11 }, { 24, 13 }, { 25, 14 },
    { 26, 10 }, { 27, 9 }, { 28, 11 }, { 29, 20 }, { 30, 10 },
    { 31, 25 }, { 32, 18 }, { 33, 10 }, { 34, 16 }, { 35, 14 },
    { 36, 12 }, { 37, 10 }, { 38, 8 }, { 39, 9 }, { 40, 13 },
    { 41, 10 }, { 42, 8 }, { 43, 7 }, { 44, 10 }, { 45, 9 },
    { 46, 9 }, { 47, 7 }, { 48, 6 }, { 49, 5 }, { 50, 8 }
};

            foreach (var kvp in bookQuantities)
            {
                int bookId = kvp.Key;
                int quantity = kvp.Value;

                for (int i = 1; i <= quantity; i++)
                {
                    // Thay Random bằng công thức cố định
                    int shelf = (bookId + i) % 10 + 1;

                    bookCopies.Add(new BookCopy
                    {
                        CopyID = copyId++,
                        BookID = bookId,
                        Barcode = $"BC-{bookId:D2}-{i:D3}",
                        Status = "Available",
                        Location = $"Shelf {shelf}",
                        CreatedAt = new DateTime(2025, 1, 1)
                    });
                }
            }

            // Gán dữ liệu vào model
            modelBuilder.Entity<BookCopy>().HasData(bookCopies);


            // Cards
            modelBuilder.Entity<Card>().HasData(
                new Card { CardID = 1, UserID = 5, IssueDate = new DateTime(2025, 1, 5), ExpiryDate = new DateTime(2026, 1, 5), Status = "Active" },
                new Card { CardID = 2, UserID = 6, IssueDate = new DateTime(2025, 1, 6), ExpiryDate = new DateTime(2026, 1, 6), Status = "Active" },
                new Card { CardID = 3, UserID = 7, IssueDate = new DateTime(2025, 1, 7), ExpiryDate = new DateTime(2026, 1, 7), Status = "Active" },
                new Card { CardID = 4, UserID = 8, IssueDate = new DateTime(2025, 1, 8), ExpiryDate = new DateTime(2026, 1, 8), Status = "Active" },
                new Card { CardID = 5, UserID = 9, IssueDate = new DateTime(2025, 1, 9), ExpiryDate = new DateTime(2026, 1, 9), Status = "Active" },
                new Card { CardID = 6, UserID = 10, IssueDate = new DateTime(2025, 1, 10), ExpiryDate = new DateTime(2026, 1, 10), Status = "Active" },
                new Card { CardID = 7, UserID = 11, IssueDate = new DateTime(2025, 1, 11), ExpiryDate = new DateTime(2026, 1, 11), Status = "Active" },
                new Card { CardID = 8, UserID = 12, IssueDate = new DateTime(2025, 1, 12), ExpiryDate = new DateTime(2026, 1, 12), Status = "Active" },
                new Card { CardID = 9, UserID = 13, IssueDate = new DateTime(2025, 1, 13), ExpiryDate = new DateTime(2026, 1, 13), Status = "Active" },
                new Card { CardID = 10, UserID = 14, IssueDate = new DateTime(2025, 1, 14), ExpiryDate = new DateTime(2026, 1, 14), Status = "Active" },
                new Card { CardID = 11, UserID = 15, IssueDate = new DateTime(2025, 1, 15), ExpiryDate = new DateTime(2026, 1, 15), Status = "Active" },
                new Card { CardID = 12, UserID = 16, IssueDate = new DateTime(2025, 1, 16), ExpiryDate = new DateTime(2026, 1, 16), Status = "Active" },
                new Card { CardID = 13, UserID = 17, IssueDate = new DateTime(2025, 1, 17), ExpiryDate = new DateTime(2026, 1, 17), Status = "Active" },
                new Card { CardID = 14, UserID = 18, IssueDate = new DateTime(2025, 1, 18), ExpiryDate = new DateTime(2026, 1, 18), Status = "Active" },
                new Card { CardID = 15, UserID = 19, IssueDate = new DateTime(2025, 1, 19), ExpiryDate = new DateTime(2026, 1, 19), Status = "Active" },
                new Card { CardID = 16, UserID = 20, IssueDate = new DateTime(2025, 1, 20), ExpiryDate = new DateTime(2026, 1, 20), Status = "Active" },
                new Card { CardID = 17, UserID = 21, IssueDate = new DateTime(2025, 1, 21), ExpiryDate = new DateTime(2026, 1, 21), Status = "Active" },
                new Card { CardID = 18, UserID = 22, IssueDate = new DateTime(2025, 1, 22), ExpiryDate = new DateTime(2026, 1, 22), Status = "Active" },
                new Card { CardID = 19, UserID = 23, IssueDate = new DateTime(2025, 1, 23), ExpiryDate = new DateTime(2026, 1, 23), Status = "Active" },
                new Card { CardID = 20, UserID = 24, IssueDate = new DateTime(2025, 1, 24), ExpiryDate = new DateTime(2026, 1, 24), Status = "Active" },
                new Card { CardID = 21, UserID = 25, IssueDate = new DateTime(2025, 1, 25), ExpiryDate = new DateTime(2026, 1, 25), Status = "Active" },
                new Card { CardID = 22, UserID = 26, IssueDate = new DateTime(2025, 1, 26), ExpiryDate = new DateTime(2026, 1, 26), Status = "Active" },
                new Card { CardID = 23, UserID = 27, IssueDate = new DateTime(2025, 1, 27), ExpiryDate = new DateTime(2026, 1, 27), Status = "Active" },
                new Card { CardID = 24, UserID = 28, IssueDate = new DateTime(2025, 1, 28), ExpiryDate = new DateTime(2026, 1, 28), Status = "Active" },
                new Card { CardID = 25, UserID = 29, IssueDate = new DateTime(2025, 1, 29), ExpiryDate = new DateTime(2026, 1, 29), Status = "Active" },
                new Card { CardID = 26, UserID = 30, IssueDate = new DateTime(2025, 1, 30), ExpiryDate = new DateTime(2026, 1, 30), Status = "Active" },
                new Card { CardID = 27, UserID = 31, IssueDate = new DateTime(2025, 2, 1), ExpiryDate = new DateTime(2026, 2, 1), Status = "Active" },
                new Card { CardID = 28, UserID = 32, IssueDate = new DateTime(2025, 2, 2), ExpiryDate = new DateTime(2026, 2, 2), Status = "Active" },
                new Card { CardID = 29, UserID = 33, IssueDate = new DateTime(2025, 2, 3), ExpiryDate = new DateTime(2026, 2, 3), Status = "Active" },
                new Card { CardID = 30, UserID = 34, IssueDate = new DateTime(2025, 2, 4), ExpiryDate = new DateTime(2026, 2, 4), Status = "Active" },
                new Card { CardID = 31, UserID = 35, IssueDate = new DateTime(2025, 2, 5), ExpiryDate = new DateTime(2026, 2, 5), Status = "Active" },
                new Card { CardID = 32, UserID = 36, IssueDate = new DateTime(2025, 2, 6), ExpiryDate = new DateTime(2026, 2, 6), Status = "Active" },
                new Card { CardID = 33, UserID = 37, IssueDate = new DateTime(2025, 2, 7), ExpiryDate = new DateTime(2026, 2, 7), Status = "Active" },
                new Card { CardID = 34, UserID = 38, IssueDate = new DateTime(2025, 2, 8), ExpiryDate = new DateTime(2026, 2, 8), Status = "Active" },
                new Card { CardID = 35, UserID = 39, IssueDate = new DateTime(2025, 2, 9), ExpiryDate = new DateTime(2026, 2, 9), Status = "Active" },
                new Card { CardID = 36, UserID = 40, IssueDate = new DateTime(2025, 2, 10), ExpiryDate = new DateTime(2026, 2, 10), Status = "Active" },
                new Card { CardID = 37, UserID = 41, IssueDate = new DateTime(2025, 2, 11), ExpiryDate = new DateTime(2026, 2, 11), Status = "Active" },
                new Card { CardID = 38, UserID = 42, IssueDate = new DateTime(2025, 2, 12), ExpiryDate = new DateTime(2026, 2, 12), Status = "Active" },
                new Card { CardID = 39, UserID = 43, IssueDate = new DateTime(2025, 2, 13), ExpiryDate = new DateTime(2026, 2, 13), Status = "Active" },
                new Card { CardID = 40, UserID = 44, IssueDate = new DateTime(2025, 2, 14), ExpiryDate = new DateTime(2026, 2, 14), Status = "Active" },
                new Card { CardID = 41, UserID = 45, IssueDate = new DateTime(2025, 2, 15), ExpiryDate = new DateTime(2026, 2, 15), Status = "Active" },
                new Card { CardID = 42, UserID = 46, IssueDate = new DateTime(2025, 2, 16), ExpiryDate = new DateTime(2026, 2, 16), Status = "Active" },
                new Card { CardID = 43, UserID = 47, IssueDate = new DateTime(2025, 2, 17), ExpiryDate = new DateTime(2026, 2, 17), Status = "Active" },
                new Card { CardID = 44, UserID = 48, IssueDate = new DateTime(2025, 2, 18), ExpiryDate = new DateTime(2026, 2, 18), Status = "Active" },
                new Card { CardID = 45, UserID = 49, IssueDate = new DateTime(2025, 2, 19), ExpiryDate = new DateTime(2026, 2, 19), Status = "Active" },
                new Card { CardID = 46, UserID = 50, IssueDate = new DateTime(2025, 2, 20), ExpiryDate = new DateTime(2026, 2, 20), Status = "Active" }
            );



            // ----- BorrowCard -----
            modelBuilder.Entity<BorrowCard>().HasData(
                // --- Borrowed ---
                new BorrowCard { BorrowID = 1, CardID = 1, BookID = 1, CopyID = 1, BorrowDate = new DateTime(2025, 1, 1), DueDate = new DateTime(2025, 1, 15), ReturnDate = null, Status = "Borrowed" },
                new BorrowCard { BorrowID = 2, CardID = 2, BookID = 2, CopyID = 2, BorrowDate = new DateTime(2025, 1, 2), DueDate = new DateTime(2025, 1, 16), ReturnDate = null, Status = "Borrowed" },
                new BorrowCard { BorrowID = 3, CardID = 3, BookID = 3, CopyID = 3, BorrowDate = new DateTime(2025, 1, 3), DueDate = new DateTime(2025, 1, 17), ReturnDate = null, Status = "Borrowed" },
                new BorrowCard { BorrowID = 4, CardID = 4, BookID = 4, CopyID = 4, BorrowDate = new DateTime(2025, 1, 4), DueDate = new DateTime(2025, 1, 18), ReturnDate = null, Status = "Borrowed" },
                new BorrowCard { BorrowID = 5, CardID = 5, BookID = 5, CopyID = 5, BorrowDate = new DateTime(2025, 1, 5), DueDate = new DateTime(2025, 1, 19), ReturnDate = null, Status = "Borrowed" },
                new BorrowCard { BorrowID = 6, CardID = 6, BookID = 6, CopyID = 6, BorrowDate = new DateTime(2025, 1, 6), DueDate = new DateTime(2025, 1, 20), ReturnDate = null, Status = "Borrowed" },
                new BorrowCard { BorrowID = 7, CardID = 7, BookID = 7, CopyID = 7, BorrowDate = new DateTime(2025, 1, 7), DueDate = new DateTime(2025, 1, 21), ReturnDate = null, Status = "Borrowed" },
                new BorrowCard { BorrowID = 8, CardID = 8, BookID = 8, CopyID = 8, BorrowDate = new DateTime(2025, 1, 8), DueDate = new DateTime(2025, 1, 22), ReturnDate = null, Status = "Borrowed" },
                new BorrowCard { BorrowID = 9, CardID = 9, BookID = 9, CopyID = 9, BorrowDate = new DateTime(2025, 1, 9), DueDate = new DateTime(2025, 1, 23), ReturnDate = null, Status = "Borrowed" },
                new BorrowCard { BorrowID = 10, CardID = 10, BookID = 10, CopyID = 10, BorrowDate = new DateTime(2025, 1, 10), DueDate = new DateTime(2025, 1, 24), ReturnDate = null, Status = "Borrowed" },

                // --- Returned ---
                new BorrowCard { BorrowID = 11, CardID = 1, BookID = 11, CopyID = 11, BorrowDate = new DateTime(2025, 1, 11), DueDate = new DateTime(2025, 1, 25), ReturnDate = new DateTime(2025, 1, 20), Status = "Returned" },
                new BorrowCard { BorrowID = 12, CardID = 2, BookID = 12, CopyID = 12, BorrowDate = new DateTime(2025, 1, 12), DueDate = new DateTime(2025, 1, 26), ReturnDate = new DateTime(2025, 1, 24), Status = "Returned" },
                new BorrowCard { BorrowID = 13, CardID = 3, BookID = 13, CopyID = 13, BorrowDate = new DateTime(2025, 1, 13), DueDate = new DateTime(2025, 1, 27), ReturnDate = new DateTime(2025, 1, 25), Status = "Returned" },
                new BorrowCard { BorrowID = 14, CardID = 4, BookID = 14, CopyID = 14, BorrowDate = new DateTime(2025, 1, 14), DueDate = new DateTime(2025, 1, 28), ReturnDate = new DateTime(2025, 1, 26), Status = "Returned" },
                new BorrowCard { BorrowID = 15, CardID = 5, BookID = 15, CopyID = 15, BorrowDate = new DateTime(2025, 1, 15), DueDate = new DateTime(2025, 1, 29), ReturnDate = new DateTime(2025, 1, 27), Status = "Returned" },
                new BorrowCard { BorrowID = 16, CardID = 6, BookID = 16, CopyID = 16, BorrowDate = new DateTime(2025, 1, 16), DueDate = new DateTime(2025, 1, 30), ReturnDate = new DateTime(2025, 1, 28), Status = "Returned" },
                new BorrowCard { BorrowID = 17, CardID = 7, BookID = 17, CopyID = 17, BorrowDate = new DateTime(2025, 1, 17), DueDate = new DateTime(2025, 1, 31), ReturnDate = new DateTime(2025, 1, 29), Status = "Returned" },
                new BorrowCard { BorrowID = 18, CardID = 8, BookID = 18, CopyID = 18, BorrowDate = new DateTime(2025, 1, 18), DueDate = new DateTime(2025, 2, 1), ReturnDate = new DateTime(2025, 1, 30), Status = "Returned" },
                new BorrowCard { BorrowID = 19, CardID = 9, BookID = 19, CopyID = 19, BorrowDate = new DateTime(2025, 1, 19), DueDate = new DateTime(2025, 2, 2), ReturnDate = new DateTime(2025, 1, 31), Status = "Returned" },
                new BorrowCard { BorrowID = 20, CardID = 10, BookID = 20, CopyID = 20, BorrowDate = new DateTime(2025, 1, 20), DueDate = new DateTime(2025, 2, 3), ReturnDate = new DateTime(2025, 2, 2), Status = "Returned" },

                // --- Overdue ---
                new BorrowCard { BorrowID = 21, CardID = 11, BookID = 21, CopyID = 21, BorrowDate = new DateTime(2024, 12, 20), DueDate = new DateTime(2025, 1, 3), ReturnDate = null, Status = "Overdue" },
                new BorrowCard { BorrowID = 22, CardID = 12, BookID = 22, CopyID = 22, BorrowDate = new DateTime(2024, 12, 21), DueDate = new DateTime(2025, 1, 4), ReturnDate = null, Status = "Overdue" },
                new BorrowCard { BorrowID = 23, CardID = 13, BookID = 23, CopyID = 23, BorrowDate = new DateTime(2024, 12, 22), DueDate = new DateTime(2025, 1, 5), ReturnDate = null, Status = "Overdue" },
                new BorrowCard { BorrowID = 24, CardID = 14, BookID = 24, CopyID = 24, BorrowDate = new DateTime(2024, 12, 23), DueDate = new DateTime(2025, 1, 6), ReturnDate = null, Status = "Overdue" },
                new BorrowCard { BorrowID = 25, CardID = 15, BookID = 25, CopyID = 25, BorrowDate = new DateTime(2024, 12, 24), DueDate = new DateTime(2025, 1, 7), ReturnDate = null, Status = "Overdue" },
                new BorrowCard { BorrowID = 26, CardID = 16, BookID = 26, CopyID = 26, BorrowDate = new DateTime(2024, 12, 25), DueDate = new DateTime(2025, 1, 8), ReturnDate = null, Status = "Overdue" },
                new BorrowCard { BorrowID = 27, CardID = 17, BookID = 27, CopyID = 27, BorrowDate = new DateTime(2024, 12, 26), DueDate = new DateTime(2025, 1, 9), ReturnDate = null, Status = "Overdue" },
                new BorrowCard { BorrowID = 28, CardID = 18, BookID = 28, CopyID = 28, BorrowDate = new DateTime(2024, 12, 27), DueDate = new DateTime(2025, 1, 10), ReturnDate = null, Status = "Overdue" },
                new BorrowCard { BorrowID = 29, CardID = 19, BookID = 29, CopyID = 29, BorrowDate = new DateTime(2024, 12, 28), DueDate = new DateTime(2025, 1, 11), ReturnDate = null, Status = "Overdue" },
                new BorrowCard { BorrowID = 30, CardID = 20, BookID = 30, CopyID = 30, BorrowDate = new DateTime(2024, 12, 29), DueDate = new DateTime(2025, 1, 12), ReturnDate = null, Status = "Overdue" },

                // --- Borrowed tiếp tục ---
                new BorrowCard { BorrowID = 31, CardID = 21, BookID = 31, CopyID = 31, BorrowDate = new DateTime(2025, 2, 1), DueDate = new DateTime(2025, 2, 15), ReturnDate = null, Status = "Borrowed" },
                new BorrowCard { BorrowID = 32, CardID = 22, BookID = 32, CopyID = 32, BorrowDate = new DateTime(2025, 2, 2), DueDate = new DateTime(2025, 2, 16), ReturnDate = null, Status = "Borrowed" },
                new BorrowCard { BorrowID = 33, CardID = 23, BookID = 33, CopyID = 33, BorrowDate = new DateTime(2025, 2, 3), DueDate = new DateTime(2025, 2, 17), ReturnDate = null, Status = "Borrowed" },
                new BorrowCard { BorrowID = 34, CardID = 24, BookID = 34, CopyID = 34, BorrowDate = new DateTime(2025, 2, 4), DueDate = new DateTime(2025, 2, 18), ReturnDate = null, Status = "Borrowed" },
                new BorrowCard { BorrowID = 35, CardID = 25, BookID = 35, CopyID = 35, BorrowDate = new DateTime(2025, 2, 5), DueDate = new DateTime(2025, 2, 19), ReturnDate = null, Status = "Borrowed" },
                new BorrowCard { BorrowID = 36, CardID = 26, BookID = 36, CopyID = 36, BorrowDate = new DateTime(2025, 2, 6), DueDate = new DateTime(2025, 2, 20), ReturnDate = null, Status = "Borrowed" },
                new BorrowCard { BorrowID = 37, CardID = 27, BookID = 37, CopyID = 37, BorrowDate = new DateTime(2025, 2, 7), DueDate = new DateTime(2025, 2, 21), ReturnDate = null, Status = "Borrowed" },
                new BorrowCard { BorrowID = 38, CardID = 28, BookID = 38, CopyID = 38, BorrowDate = new DateTime(2025, 2, 8), DueDate = new DateTime(2025, 2, 22), ReturnDate = null, Status = "Borrowed" },
                new BorrowCard { BorrowID = 39, CardID = 29, BookID = 39, CopyID = 39, BorrowDate = new DateTime(2025, 2, 9), DueDate = new DateTime(2025, 2, 23), ReturnDate = null, Status = "Borrowed" },
                new BorrowCard { BorrowID = 40, CardID = 30, BookID = 40, CopyID = 40, BorrowDate = new DateTime(2025, 2, 10), DueDate = new DateTime(2025, 2, 24), ReturnDate = null, Status = "Borrowed" },

                // --- Returned thêm ---
                new BorrowCard { BorrowID = 41, CardID = 31, BookID = 41, CopyID = 41, BorrowDate = new DateTime(2025, 2, 11), DueDate = new DateTime(2025, 2, 25), ReturnDate = new DateTime(2025, 2, 20), Status = "Returned" },
                new BorrowCard { BorrowID = 42, CardID = 32, BookID = 42, CopyID = 42, BorrowDate = new DateTime(2025, 2, 12), DueDate = new DateTime(2025, 2, 26), ReturnDate = new DateTime(2025, 2, 22), Status = "Returned" },
                new BorrowCard { BorrowID = 43, CardID = 33, BookID = 43, CopyID = 43, BorrowDate = new DateTime(2025, 2, 13), DueDate = new DateTime(2025, 2, 27), ReturnDate = new DateTime(2025, 2, 24), Status = "Returned" },
                new BorrowCard { BorrowID = 44, CardID = 34, BookID = 44, CopyID = 44, BorrowDate = new DateTime(2025, 2, 14), DueDate = new DateTime(2025, 2, 28), ReturnDate = new DateTime(2025, 2, 26), Status = "Returned" },
                new BorrowCard { BorrowID = 45, CardID = 35, BookID = 45, CopyID = 45, BorrowDate = new DateTime(2025, 2, 15), DueDate = new DateTime(2025, 3, 1), ReturnDate = new DateTime(2025, 2, 27), Status = "Returned" },
                new BorrowCard { BorrowID = 46, CardID = 36, BookID = 46, CopyID = 46, BorrowDate = new DateTime(2025, 2, 16), DueDate = new DateTime(2025, 3, 2), ReturnDate = new DateTime(2025, 2, 28), Status = "Returned" },
                new BorrowCard { BorrowID = 47, CardID = 37, BookID = 47, CopyID = 47, BorrowDate = new DateTime(2025, 2, 17), DueDate = new DateTime(2025, 3, 3), ReturnDate = new DateTime(2025, 3, 1), Status = "Returned" },
                new BorrowCard { BorrowID = 48, CardID = 38, BookID = 48, CopyID = 48, BorrowDate = new DateTime(2025, 2, 18), DueDate = new DateTime(2025, 3, 4), ReturnDate = new DateTime(2025, 3, 2), Status = "Returned" },
                new BorrowCard { BorrowID = 49, CardID = 39, BookID = 49, CopyID = 49, BorrowDate = new DateTime(2025, 2, 19), DueDate = new DateTime(2025, 3, 5), ReturnDate = new DateTime(2025, 3, 3), Status = "Returned" },
                new BorrowCard { BorrowID = 50, CardID = 40, BookID = 50, CopyID = 50, BorrowDate = new DateTime(2025, 2, 20), DueDate = new DateTime(2025, 3, 6), ReturnDate = new DateTime(2025, 3, 4), Status = "Returned" },

                // --- Overdue thêm (51–60) ---
                new BorrowCard { BorrowID = 51, CardID = 41, BookID = 1, CopyID = 51, BorrowDate = new DateTime(2025, 1, 1), DueDate = new DateTime(2025, 1, 15), ReturnDate = null, Status = "Overdue" },
                new BorrowCard { BorrowID = 52, CardID = 42, BookID = 2, CopyID = 52, BorrowDate = new DateTime(2025, 1, 2), DueDate = new DateTime(2025, 1, 16), ReturnDate = null, Status = "Overdue" },
                new BorrowCard { BorrowID = 53, CardID = 43, BookID = 3, CopyID = 53, BorrowDate = new DateTime(2025, 1, 3), DueDate = new DateTime(2025, 1, 17), ReturnDate = null, Status = "Overdue" },
                new BorrowCard { BorrowID = 54, CardID = 44, BookID = 4, CopyID = 54, BorrowDate = new DateTime(2025, 1, 4), DueDate = new DateTime(2025, 1, 18), ReturnDate = null, Status = "Overdue" },
                new BorrowCard { BorrowID = 55, CardID = 45, BookID = 5, CopyID = 55, BorrowDate = new DateTime(2025, 1, 5), DueDate = new DateTime(2025, 1, 19), ReturnDate = null, Status = "Overdue" },
                new BorrowCard { BorrowID = 56, CardID = 46, BookID = 6, CopyID = 56, BorrowDate = new DateTime(2025, 1, 6), DueDate = new DateTime(2025, 1, 20), ReturnDate = null, Status = "Overdue" }
            );


            // Carts
            modelBuilder.Entity<Cart>().HasData(
                new Cart { CartID = 1, UserID = 5, CreatedAt = new DateTime(2025, 1, 1) },
                new Cart { CartID = 2, UserID = 6, CreatedAt = new DateTime(2025, 1, 2) },
                new Cart { CartID = 3, UserID = 7, CreatedAt = new DateTime(2025, 1, 3) },
                new Cart { CartID = 4, UserID = 8, CreatedAt = new DateTime(2025, 1, 4) },
                new Cart { CartID = 5, UserID = 9, CreatedAt = new DateTime(2025, 1, 5) },
                new Cart { CartID = 6, UserID = 10, CreatedAt = new DateTime(2025, 1, 6) },
                new Cart { CartID = 7, UserID = 11, CreatedAt = new DateTime(2025, 1, 7) },
                new Cart { CartID = 8, UserID = 12, CreatedAt = new DateTime(2025, 1, 8) },
                new Cart { CartID = 9, UserID = 13, CreatedAt = new DateTime(2025, 1, 9) },
                new Cart { CartID = 10, UserID = 14, CreatedAt = new DateTime(2025, 1, 10) },
                new Cart { CartID = 11, UserID = 15, CreatedAt = new DateTime(2025, 1, 11) },
                new Cart { CartID = 12, UserID = 16, CreatedAt = new DateTime(2025, 1, 12) },
                new Cart { CartID = 13, UserID = 17, CreatedAt = new DateTime(2025, 1, 13) },
                new Cart { CartID = 14, UserID = 18, CreatedAt = new DateTime(2025, 1, 14) },
                new Cart { CartID = 15, UserID = 19, CreatedAt = new DateTime(2025, 1, 15) },
                new Cart { CartID = 16, UserID = 20, CreatedAt = new DateTime(2025, 1, 16) },
                new Cart { CartID = 17, UserID = 5, CreatedAt = new DateTime(2025, 1, 17) },
                new Cart { CartID = 18, UserID = 6, CreatedAt = new DateTime(2025, 1, 18) },
                new Cart { CartID = 19, UserID = 7, CreatedAt = new DateTime(2025, 1, 19) },
                new Cart { CartID = 20, UserID = 8, CreatedAt = new DateTime(2025, 1, 20) }
            );

            // CartItems
            modelBuilder.Entity<CartItem>().HasData(
                new CartItem { CartItemID = 1, CartID = 1, BookID = 1, Quantity = 1 },
                new CartItem { CartItemID = 2, CartID = 1, BookID = 2, Quantity = 2 },
                new CartItem { CartItemID = 3, CartID = 2, BookID = 3, Quantity = 1 },
                new CartItem { CartItemID = 4, CartID = 2, BookID = 4, Quantity = 1 },
                new CartItem { CartItemID = 5, CartID = 2, BookID = 5, Quantity = 1 },
                new CartItem { CartItemID = 6, CartID = 3, BookID = 6, Quantity = 1 },
                new CartItem { CartItemID = 7, CartID = 3, BookID = 7, Quantity = 2 },
                new CartItem { CartItemID = 8, CartID = 4, BookID = 8, Quantity = 1 },
                new CartItem { CartItemID = 9, CartID = 4, BookID = 9, Quantity = 1 },
                new CartItem { CartItemID = 10, CartID = 5, BookID = 10, Quantity = 2 },
                new CartItem { CartItemID = 11, CartID = 5, BookID = 11, Quantity = 1 },
                new CartItem { CartItemID = 12, CartID = 6, BookID = 12, Quantity = 1 },
                new CartItem { CartItemID = 13, CartID = 6, BookID = 13, Quantity = 1 },
                new CartItem { CartItemID = 14, CartID = 7, BookID = 14, Quantity = 2 },
                new CartItem { CartItemID = 15, CartID = 8, BookID = 15, Quantity = 1 },
                new CartItem { CartItemID = 16, CartID = 8, BookID = 16, Quantity = 1 },
                new CartItem { CartItemID = 17, CartID = 9, BookID = 17, Quantity = 1 },
                new CartItem { CartItemID = 18, CartID = 10, BookID = 18, Quantity = 1 },
                new CartItem { CartItemID = 19, CartID = 10, BookID = 19, Quantity = 2 },
                new CartItem { CartItemID = 20, CartID = 11, BookID = 20, Quantity = 1 },
                new CartItem { CartItemID = 21, CartID = 12, BookID = 1, Quantity = 2 },
                new CartItem { CartItemID = 22, CartID = 13, BookID = 2, Quantity = 1 },
                new CartItem { CartItemID = 23, CartID = 14, BookID = 3, Quantity = 1 },
                new CartItem { CartItemID = 24, CartID = 14, BookID = 4, Quantity = 2 },
                new CartItem { CartItemID = 25, CartID = 15, BookID = 5, Quantity = 1 },
                new CartItem { CartItemID = 26, CartID = 16, BookID = 6, Quantity = 2 },
                new CartItem { CartItemID = 27, CartID = 16, BookID = 7, Quantity = 1 },
                new CartItem { CartItemID = 28, CartID = 17, BookID = 8, Quantity = 1 },
                new CartItem { CartItemID = 29, CartID = 17, BookID = 9, Quantity = 1 },
                new CartItem { CartItemID = 30, CartID = 18, BookID = 10, Quantity = 2 },
                new CartItem { CartItemID = 31, CartID = 19, BookID = 11, Quantity = 1 },
                new CartItem { CartItemID = 32, CartID = 19, BookID = 12, Quantity = 1 },
                new CartItem { CartItemID = 33, CartID = 20, BookID = 13, Quantity = 2 },
                new CartItem { CartItemID = 34, CartID = 20, BookID = 14, Quantity = 1 }
            );
>>>>>>> 04a192a9da84c0a101cbca7c09f16aa4f16e9526


        }
    }
}
