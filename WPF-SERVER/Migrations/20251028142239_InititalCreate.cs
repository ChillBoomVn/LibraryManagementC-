using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WPF_SERVER.Migrations
{
    /// <inheritdoc />
    public partial class InititalCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImagePath = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryID);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    RoleID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.RoleID);
                });

            migrationBuilder.CreateTable(
                name: "Books",
                columns: table => new
                {
                    BookID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Author = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Publisher = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    YearPublished = table.Column<int>(type: "int", nullable: true),
                    CategoryID = table.Column<int>(type: "int", nullable: true),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Desctiption = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImagePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Books", x => x.BookID);
                    table.ForeignKey(
                        name: "FK_Books_Categories_CategoryID",
                        column: x => x.CategoryID,
                        principalTable: "Categories",
                        principalColumn: "CategoryID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RoleID = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserID);
                    table.ForeignKey(
                        name: "FK_Users_Roles_RoleID",
                        column: x => x.RoleID,
                        principalTable: "Roles",
                        principalColumn: "RoleID");
                });

            migrationBuilder.CreateTable(
                name: "BookCopies",
                columns: table => new
                {
                    CopyID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookID = table.Column<int>(type: "int", nullable: false),
                    Barcode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Location = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookCopies", x => x.CopyID);
                    table.ForeignKey(
                        name: "FK_BookCopies_Books_BookID",
                        column: x => x.BookID,
                        principalTable: "Books",
                        principalColumn: "BookID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Cards",
                columns: table => new
                {
                    CardID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    IssueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cards", x => x.CardID);
                    table.ForeignKey(
                        name: "FK_Cards_Users_UserID",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Carts",
                columns: table => new
                {
                    CartID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Carts", x => x.CartID);
                    table.ForeignKey(
                        name: "FK_Carts_Users_UserID",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BorrowCards",
                columns: table => new
                {
                    BorrowID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CardID = table.Column<int>(type: "int", nullable: false),
                    BookID = table.Column<int>(type: "int", nullable: false),
                    CopyID = table.Column<int>(type: "int", nullable: true),
                    BorrowDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReturnDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    BookID1 = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BorrowCards", x => x.BorrowID);
                    table.ForeignKey(
                        name: "FK_BorrowCards_BookCopies_CopyID",
                        column: x => x.CopyID,
                        principalTable: "BookCopies",
                        principalColumn: "CopyID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_BorrowCards_Books_BookID",
                        column: x => x.BookID,
                        principalTable: "Books",
                        principalColumn: "BookID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BorrowCards_Books_BookID1",
                        column: x => x.BookID1,
                        principalTable: "Books",
                        principalColumn: "BookID");
                    table.ForeignKey(
                        name: "FK_BorrowCards_Cards_CardID",
                        column: x => x.CardID,
                        principalTable: "Cards",
                        principalColumn: "CardID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CartItems",
                columns: table => new
                {
                    CartItemID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CartID = table.Column<int>(type: "int", nullable: false),
                    BookID = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CartItems", x => x.CartItemID);
                    table.ForeignKey(
                        name: "FK_CartItems_Books_BookID",
                        column: x => x.BookID,
                        principalTable: "Books",
                        principalColumn: "BookID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CartItems_Carts_CartID",
                        column: x => x.CartID,
                        principalTable: "Carts",
                        principalColumn: "CartID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryID", "CategoryName", "ImagePath" },
                values: new object[,]
                {
                    { 1, "Lập trình", null },
                    { 2, "Tiểu thuyết", null },
                    { 3, "Kinh tế", null },
                    { 4, "Khoa học", null },
                    { 5, "Tâm lý - Kỹ năng sống", null },
                    { 6, "Giáo dục - Học tập", null },
                    { 7, "Thiếu nhi", null },
                    { 8, "Công nghệ thông tin", null },
                    { 9, "Lịch sử - Địa lý", null },
                    { 10, "Nghệ thuật - Thiết kế", null }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "RoleID", "RoleName" },
                values: new object[,]
                {
                    { 1, "Admin" },
                    { 2, "Manager" },
                    { 3, "Librarian" },
                    { 4, "Accountant" },
                    { 5, "User" }
                });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "BookID", "Author", "CategoryID", "Description", "Desctiption", "ImagePath", "Publisher", "Quantity", "Title", "YearPublished" },
                values: new object[,]
                {
                    { 1, "Nguyễn Văn An", 1, "Hướng dẫn lập trình C# từ cơ bản đến nâng cao.", null, "images/csharp.jpg", "NXB Trẻ", 10, "Lập Trình C# Cơ Bản", 2020 },
                    { 2, "Trần Minh Bảo", 1, "Nhập môn lập trình Java cho sinh viên CNTT.", null, "images/java.jpg", "NXB Giáo Dục", 12, "Java Cho Người Mới Bắt Đầu", 2019 },
                    { 3, "Lê Thị Cúc", 1, "Khám phá ngôn ngữ Python qua ví dụ thực tế.", null, "images/python.jpg", "NXB Lao Động", 8, "Python Toàn Tập", 2021 },
                    { 4, "Phạm Quốc Dũng", 1, "Cẩm nang thuật toán và cấu trúc dữ liệu cho lập trình viên.", null, "images/datastructure.jpg", "NXB Bách Khoa", 6, "Cấu Trúc Dữ Liệu & Giải Thuật", 2022 },
                    { 5, "Đỗ Văn Em", 1, "Xây dựng website động bằng ASP.NET Core MVC.", null, "images/aspnet.jpg", "NXB CNTT", 9, "Lập Trình Web Với ASP.NET", 2023 },
                    { 6, "J.K. Rowling", 2, "Tập đầu tiên trong series huyền thoại Harry Potter.", null, "images/harrypotter1.jpg", "Bloomsbury", 10, "Harry Potter và Hòn Đá Phù Thủy", 2001 },
                    { 7, "Dale Carnegie", 2, "Cẩm nang ứng xử và nghệ thuật giao tiếp trong cuộc sống.", null, "images/dacnhantam.jpg", "NXB Tổng Hợp", 20, "Đắc Nhân Tâm", 2018 },
                    { 8, "Nguyễn Nhật Ánh", 2, "Câu chuyện tuổi thơ trong sáng và cảm động.", null, "images/hoavang.jpg", "NXB Trẻ", 15, "Tôi Thấy Hoa Vàng Trên Cỏ Xanh", 2015 },
                    { 9, "Paulo Coelho", 2, "Hành trình đi tìm ước mơ và ý nghĩa cuộc sống.", null, "images/nhagiakim.jpg", "NXB Văn Học", 18, "Nhà Giả Kim", 2010 },
                    { 10, "Arthur Conan Doyle", 2, "Những vụ án trinh thám nổi tiếng của Sherlock Holmes.", null, "images/sherlock.jpg", "NXB Văn Học", 12, "Sherlock Holmes Toàn Tập", 2016 },
                    { 11, "Robert Kiyosaki", 3, "Bài học tài chính cá nhân từ góc nhìn thực tế.", null, "images/chagiau.jpg", "NXB Trẻ", 25, "Cha Giàu Cha Nghèo", 2019 },
                    { 12, "T. Harv Eker", 3, "Tư duy và thói quen của những người thành công.", null, "images/trieuphu.jpg", "NXB Lao Động", 15, "Bí Mật Tư Duy Triệu Phú", 2017 },
                    { 13, "Dan Senor", 3, "Bí quyết thành công của nền kinh tế Israel.", null, "images/startupnation.jpg", "NXB Thế Giới", 10, "Quốc Gia Khởi Nghiệp", 2014 },
                    { 14, "Daniel Kahneman", 3, "Khám phá hai hệ thống tư duy của con người.", null, "images/tuduy.jpg", "NXB Tri Thức", 14, "Tư Duy Nhanh Và Chậm", 2020 },
                    { 15, "W. Chan Kim", 3, "Cách tạo ra thị trường mới không có đối thủ.", null, "images/blueocean.jpg", "NXB Kinh Tế", 13, "Chiến Lược Đại Dương Xanh", 2018 },
                    { 16, "Stephen Hawking", 4, "Giải thích những bí ẩn lớn của vũ trụ.", null, "images/thoigian.jpg", "NXB Khoa Học", 8, "Lược Sử Thời Gian", 2015 },
                    { 17, "Stephen Hawking", 4, "Khám phá không gian, thời gian và lỗ đen.", null, "images/vutru.jpg", "NXB Khoa Học", 9, "Vũ Trụ Trong Vỏ Hạt Dẻ", 2016 },
                    { 18, "Charles Darwin", 4, "Công trình khoa học kinh điển về tiến hóa.", null, "images/darwin.jpg", "NXB Khoa Học", 7, "Nguồn Gốc Các Loài", 2012 },
                    { 19, "Brian Cox", 4, "Khám phá thế giới lượng tử và hạt cơ bản.", null, "images/particle.jpg", "NXB Tri Thức", 6, "Hạt Cơ Bản", 2020 },
                    { 20, "Stuart Russell", 4, "Giới thiệu về AI và tương lai của nhân loại.", null, "images/ai.jpg", "NXB Công Nghệ", 12, "Trí Tuệ Nhân Tạo", 2023 },
                    { 21, "Ichiro Kishimi", 5, "Khám phá triết lý sống tự do và hạnh phúc.", null, "images/dambighet.jpg", "NXB Trẻ", 15, "Dám Bị Ghét", 2021 },
                    { 22, "Charles Duhigg", 5, "Cách hình thành và thay đổi thói quen.", null, "images/habit.jpg", "NXB Lao Động", 10, "Sức Mạnh Của Thói Quen", 2020 },
                    { 23, "George Clason", 5, "Những nguyên tắc tài chính đơn giản mà hiệu quả.", null, "images/babylon.jpg", "NXB Kinh Tế", 11, "Người Giàu Có Nhất Thành Babylon", 2019 },
                    { 24, "Thích Nhật Từ", 5, "Sách hướng dẫn sống chậm, sống bình an.", null, "images/tinhtam.jpg", "NXB Tôn Giáo", 13, "Tĩnh Tâm Giữa Cuộc Sống Hối Hả", 2022 },
                    { 25, "Trác Nhã", 5, "Nghệ thuật giao tiếp và ứng xử thông minh.", null, "images/kheoanno.jpg", "NXB Trẻ", 14, "Khéo Ăn Nói Sẽ Có Được Thiên Hạ", 2018 },
                    { 26, "Tony Buzan", 6, "Cải thiện khả năng ghi nhớ và học nhanh.", null, "images/hoctap.jpg", "NXB Giáo Dục", 10, "Phương Pháp Học Tập Siêu Tốc", 2016 },
                    { 27, "Tony Buzan", 6, "Phương pháp tư duy trực quan giúp ghi nhớ hiệu quả.", null, "images/mindmap.jpg", "NXB Giáo Dục", 9, "Mind Map - Bản Đồ Tư Duy", 2015 },
                    { 28, "Nguyễn Thành Nhân", 6, "Bí quyết học tập hiệu quả cho học sinh.", null, "images/hocgioi.jpg", "NXB Trẻ", 11, "Học Giỏi Không Khó", 2021 },
                    { 29, "Raymond Murphy", 6, "Ngữ pháp tiếng Anh dễ hiểu và thực tế.", null, "images/grammar.jpg", "Cambridge", 20, "English Grammar in Use", 2020 },
                    { 30, "Nguyễn Văn Dũng", 6, "Cách tư duy phản biện và giải quyết vấn đề.", null, "images/logic.jpg", "NXB Tri Thức", 10, "Tư Duy Logic", 2019 },
                    { 31, "Fujiko F. Fujio", 7, "Truyện tranh kinh điển của Nhật Bản về chú mèo máy.", null, "images/doraemon1.jpg", "NXB Kim Đồng", 25, "Doraemon Tập 1", 1992 },
                    { 32, "Lê Linh", 7, "Truyện tranh Việt Nam nổi tiếng về tuổi thơ.", null, "images/thandong.jpg", "NXB Trẻ", 18, "Thần Đồng Đất Việt", 2005 },
                    { 33, "Tetsuko Kuroyanagi", 7, "Câu chuyện cảm động về cô bé Totto-Chan.", null, "images/tottochan.jpg", "NXB Trẻ", 10, "Totto-Chan Bên Cửa Sổ", 2018 },
                    { 34, "Nguyễn Nhật Ánh", 7, "Truyện dài hấp dẫn dành cho thiếu nhi Việt Nam.", null, "images/kinhvanhoa.jpg", "NXB Kim Đồng", 16, "Kính Vạn Hoa", 2012 },
                    { 35, "Nguyễn Minh Châu", 7, "Truyện ngắn nổi tiếng về tình người và nhân sinh.", null, "images/chiecvthuyen.jpg", "NXB Văn Học", 14, "Chiếc Thuyền Ngoài Xa", 1987 },
                    { 36, "Andrew Ng", 8, "Giới thiệu về học máy và các thuật toán cơ bản.", null, "images/ml.jpg", "NXB CNTT", 12, "Machine Learning Cơ Bản", 2020 },
                    { 37, "François Chollet", 8, "Ứng dụng deep learning trong thực tế.", null, "images/deeplearning.jpg", "O’Reilly", 10, "Deep Learning Với Python", 2021 },
                    { 38, "Nguyễn Thanh Tùng", 8, "Kiến thức nền tảng về thiết kế và truy vấn cơ sở dữ liệu.", null, "images/database.jpg", "NXB Giáo Dục", 8, "Cơ Sở Dữ Liệu", 2019 },
                    { 39, "Kevin Mitnick", 8, "Những kỹ thuật bảo mật mạng và phòng chống hacker.", null, "images/security.jpg", "NXB Công Nghệ", 9, "An Toàn Mạng", 2017 },
                    { 40, "Trần Quang Hải", 8, "Hướng dẫn phát triển ứng dụng di động Android.", null, "images/mobile.jpg", "NXB CNTT", 13, "Phát Triển Ứng Dụng Di Động", 2022 },
                    { 41, "Trần Quốc Vượng", 9, "Khái quát lịch sử dân tộc Việt Nam thời kỳ đầu.", null, "images/lsvn1.jpg", "NXB Giáo Dục", 10, "Lịch Sử Việt Nam Tập 1", 2010 },
                    { 42, "Nguyễn Văn Cường", 9, "Tổng quan về địa lý, vùng miền, khí hậu Việt Nam.", null, "images/dialy.jpg", "NXB Giáo Dục", 8, "Địa Lý Việt Nam", 2015 },
                    { 43, "Winston Churchill", 9, "Tổng hợp diễn biến Thế chiến II qua lời kể nhân chứng.", null, "images/worldwar2.jpg", "NXB Thế Giới", 7, "Thế Chiến Thứ Hai", 2018 },
                    { 44, "National Geographic", 9, "Bản đồ chi tiết của các quốc gia trên thế giới.", null, "images/map.jpg", "NXB Tri Thức", 10, "Bản Đồ Thế Giới", 2020 },
                    { 45, "Will Durant", 9, "Khám phá các nền văn minh rực rỡ trong lịch sử nhân loại.", null, "images/codai.jpg", "NXB Văn Học", 9, "Những Nền Văn Minh Cổ Đại", 2016 },
                    { 46, "Phạm Đức Lợi", 10, "Giới thiệu các kỹ thuật nhiếp ảnh và cách sử dụng ánh sáng.", null, "images/nhiepanh.jpg", "NXB Lao Động", 9, "Nhiếp Ảnh Cơ Bản", 2019 },
                    { 47, "Trần Mỹ Duyên", 10, "Hướng dẫn thiết kế nhanh với công cụ Canva cho người mới bắt đầu.", null, "images/canva.jpg", "NXB Thông Tin", 7, "Thiết Kế Đồ Họa Bằng Canva", 2021 },
                    { 48, "Ngô Bảo Duy", 10, "Phân tích các trào lưu nghệ thuật hiện đại và các họa sĩ nổi bật.", null, "images/mythuat.jpg", "NXB Mỹ Thuật", 6, "Mỹ Thuật Hiện Đại", 2018 },
                    { 49, "Hoàng Tấn Đạt", 10, "Giới thiệu nguyên lý thiết kế nội thất hiện đại và ứng dụng thực tế.", null, "images/noithat.jpg", "NXB Kiến Trúc", 5, "Thiết Kế Nội Thất Ứng Dụng", 2022 },
                    { 50, "Trịnh Văn Lâm", 10, "Khám phá sự phát triển của nghệ thuật từ cổ đại đến hiện đại.", null, "images/lichsunghethuat.jpg", "NXB Văn Hóa", 8, "Lịch Sử Nghệ Thuật Thế Giới", 2017 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserID", "Address", "CreatedAt", "Email", "FullName", "Password", "Phone", "RoleID" },
                values: new object[,]
                {
                    { 1, "Hà Nội", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "vana@example.com", "Nguyen Van A", "123456", "0901234567", 1 },
                    { 2, "TP. Hồ Chí Minh", new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "thib@example.com", "Tran Thi B", "123456", "0912345678", 2 },
                    { 3, "Đà Nẵng", new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "levanc@example.com", "Le Van C", "123456", "0923456789", 3 },
                    { 4, "Cần Thơ", new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "phamthid@example.com", "Pham Thi D", "123456", "0934567890", 4 },
                    { 5, "Hải Phòng", new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "hoange@example.com", "Hoang Van E", "123456", "0945678901", 5 },
                    { 6, "Huế", new DateTime(2025, 1, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "buithif@example.com", "Bui Thi F", "123456", "0956789012", 5 },
                    { 7, "Quảng Nam", new DateTime(2025, 1, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "dangvang@example.com", "Dang Van G", "123456", "0967890123", 5 },
                    { 8, "Nam Định", new DateTime(2025, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "dothih@example.com", "Do Thi H", "123456", "0978901234", 5 },
                    { 9, "Hà Nam", new DateTime(2025, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "nguyenvani@example.com", "Nguyen Van I", "123456", "0989012345", 5 },
                    { 10, "Ninh Bình", new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "tranthij@example.com", "Tran Thi J", "123456", "0990123456", 5 },
                    { 11, "Bắc Ninh", new DateTime(2025, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "levank@example.com", "Le Van K", "123456", "0901112233", 5 },
                    { 12, "Thanh Hóa", new DateTime(2025, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "phamthil@example.com", "Pham Thi L", "123456", "0911223344", 5 },
                    { 13, "Nghệ An", new DateTime(2025, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "hoangm@example.com", "Hoang Van M", "123456", "0922334455", 5 },
                    { 14, "Hà Tĩnh", new DateTime(2025, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "buithin@example.com", "Bui Thi N", "123456", "0933445566", 5 },
                    { 15, "Quảng Bình", new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "dangvano@example.com", "Dang Van O", "123456", "0944556677", 5 },
                    { 16, "Quảng Trị", new DateTime(2025, 1, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "dothip@example.com", "Do Thi P", "123456", "0955667788", 5 },
                    { 17, "Thừa Thiên Huế", new DateTime(2025, 1, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "nguyenvanq@example.com", "Nguyen Van Q", "123456", "0966778899", 5 },
                    { 18, "Quảng Ngãi", new DateTime(2025, 1, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "tranthir@example.com", "Tran Thi R", "123456", "0977889900", 5 },
                    { 19, "Bình Định", new DateTime(2025, 1, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "levans@example.com", "Le Van S", "123456", "0988990011", 5 },
                    { 20, "Phú Yên", new DateTime(2025, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "phamthit@example.com", "Pham Thi T", "123456", "0999001122", 5 },
                    { 21, "Khánh Hòa", new DateTime(2025, 1, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "hoangu@example.com", "Hoang Van U", "123456", "0902223344", 5 },
                    { 22, "Ninh Thuận", new DateTime(2025, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "buithiv@example.com", "Bui Thi V", "123456", "0913334455", 5 },
                    { 23, "Bình Thuận", new DateTime(2025, 1, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "dangvanw@example.com", "Dang Van W", "123456", "0924445566", 5 },
                    { 24, "Đắk Lắk", new DateTime(2025, 1, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "dothix@example.com", "Do Thi X", "123456", "0935556677", 5 },
                    { 25, "Lâm Đồng", new DateTime(2025, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "nguyenvany@example.com", "Nguyen Van Y", "123456", "0946667788", 5 },
                    { 26, "Gia Lai", new DateTime(2025, 1, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "tranthiz@example.com", "Tran Thi Z", "123456", "0957778899", 5 },
                    { 27, "Kon Tum", new DateTime(2025, 1, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "levanan@example.com", "Le Van An", "123456", "0968889900", 5 },
                    { 28, "Đắk Nông", new DateTime(2025, 1, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "phamthibinh@example.com", "Pham Thi Binh", "123456", "0979990011", 5 },
                    { 29, "Bình Dương", new DateTime(2025, 1, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "hoangcuong@example.com", "Hoang Van Cuong", "123456", "0980001122", 5 },
                    { 30, "Bà Rịa - Vũng Tàu", new DateTime(2025, 1, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "buithidung@example.com", "Bui Thi Dung", "123456", "0991112233", 5 },
                    { 31, "Đồng Nai", new DateTime(2025, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "dangvanem@example.com", "Dang Van Em", "123456", "0902223345", 5 },
                    { 32, "Long An", new DateTime(2025, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "dothigiang@example.com", "Do Thi Giang", "123456", "0913334456", 5 },
                    { 33, "Tiền Giang", new DateTime(2025, 2, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "nguyenhung@example.com", "Nguyen Van Hung", "123456", "0924445567", 5 },
                    { 34, "Vĩnh Long", new DateTime(2025, 2, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "tranthihien@example.com", "Tran Thi Hien", "123456", "0935556678", 5 },
                    { 35, "Bến Tre", new DateTime(2025, 2, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "levankhoa@example.com", "Le Van Khoa", "123456", "0946667789", 5 },
                    { 36, "Trà Vinh", new DateTime(2025, 2, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "phamthilan@example.com", "Pham Thi Lan", "123456", "0957778890", 5 },
                    { 37, "Sóc Trăng", new DateTime(2025, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "hoangminh@example.com", "Hoang Van Minh", "123456", "0968889901", 5 },
                    { 38, "Bạc Liêu", new DateTime(2025, 2, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "buithinga@example.com", "Bui Thi Nga", "123456", "0979990012", 5 },
                    { 39, "Cà Mau", new DateTime(2025, 2, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "dangphuc@example.com", "Dang Van Phuc", "123456", "0980001123", 5 },
                    { 40, "An Giang", new DateTime(2025, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "dothiquynh@example.com", "Do Thi Quynh", "123456", "0991112234", 5 },
                    { 41, "Kiên Giang", new DateTime(2025, 2, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "nguyenson@example.com", "Nguyen Van Son", "123456", "0902223346", 5 },
                    { 42, "Hậu Giang", new DateTime(2025, 2, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "tranthitrang@example.com", "Tran Thi Trang", "123456", "0913334457", 5 },
                    { 43, "Bắc Giang", new DateTime(2025, 2, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "levantuan@example.com", "Le Van Tuan", "123456", "0924445568", 5 },
                    { 44, "Hưng Yên", new DateTime(2025, 2, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "phamthiu@example.com", "Pham Thi Uyen", "123456", "0935556679", 5 },
                    { 45, "Thái Bình", new DateTime(2025, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "hoangviet@example.com", "Hoang Van Viet", "123456", "0946667780", 5 },
                    { 46, "Phú Thọ", new DateTime(2025, 2, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "buithixuan@example.com", "Bui Thi Xuan", "123456", "0957778891", 5 },
                    { 47, "Lào Cai", new DateTime(2025, 2, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "dangyen@example.com", "Dang Van Yen", "123456", "0968889902", 5 },
                    { 48, "Yên Bái", new DateTime(2025, 2, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "dothihuong@example.com", "Do Thi Huong", "123456", "0979990013", 5 },
                    { 49, "Tuyên Quang", new DateTime(2025, 2, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "nguyenphong@example.com", "Nguyen Van Phong", "123456", "0980001124", 5 },
                    { 50, "Hòa Bình", new DateTime(2025, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "tranthingan@example.com", "Tran Thi Ngan", "123456", "0991112235", 5 }
                });

            migrationBuilder.InsertData(
                table: "BookCopies",
                columns: new[] { "CopyID", "Barcode", "BookID", "CreatedAt", "Location", "Status" },
                values: new object[,]
                {
                    { 1, "BC-01-001", 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 2, "BC-01-002", 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 3, "BC-01-003", 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 4, "BC-01-004", 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 5, "BC-01-005", 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 6, "BC-01-006", 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 7, "BC-01-007", 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 8, "BC-01-008", 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 9, "BC-01-009", 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 10, "BC-01-010", 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 11, "BC-02-001", 2, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 12, "BC-02-002", 2, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 13, "BC-02-003", 2, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 14, "BC-02-004", 2, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 15, "BC-02-005", 2, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 16, "BC-02-006", 2, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 17, "BC-02-007", 2, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 18, "BC-02-008", 2, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 19, "BC-02-009", 2, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 20, "BC-02-010", 2, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 21, "BC-02-011", 2, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 22, "BC-02-012", 2, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 23, "BC-03-001", 3, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 24, "BC-03-002", 3, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 25, "BC-03-003", 3, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 26, "BC-03-004", 3, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 27, "BC-03-005", 3, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 28, "BC-03-006", 3, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 29, "BC-03-007", 3, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 30, "BC-03-008", 3, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 31, "BC-04-001", 4, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 32, "BC-04-002", 4, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 33, "BC-04-003", 4, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 34, "BC-04-004", 4, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 35, "BC-04-005", 4, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 36, "BC-04-006", 4, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 37, "BC-05-001", 5, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 38, "BC-05-002", 5, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 39, "BC-05-003", 5, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 40, "BC-05-004", 5, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 41, "BC-05-005", 5, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 42, "BC-05-006", 5, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 43, "BC-05-007", 5, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 44, "BC-05-008", 5, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 45, "BC-05-009", 5, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 46, "BC-06-001", 6, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 47, "BC-06-002", 6, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 48, "BC-06-003", 6, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 49, "BC-06-004", 6, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 50, "BC-06-005", 6, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 51, "BC-06-006", 6, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 52, "BC-06-007", 6, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 53, "BC-06-008", 6, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 54, "BC-06-009", 6, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 55, "BC-06-010", 6, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 56, "BC-07-001", 7, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 57, "BC-07-002", 7, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 58, "BC-07-003", 7, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 59, "BC-07-004", 7, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 60, "BC-07-005", 7, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 61, "BC-07-006", 7, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 62, "BC-07-007", 7, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 63, "BC-07-008", 7, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 64, "BC-07-009", 7, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 65, "BC-07-010", 7, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 66, "BC-07-011", 7, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 67, "BC-07-012", 7, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 68, "BC-07-013", 7, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 69, "BC-07-014", 7, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 70, "BC-07-015", 7, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 71, "BC-07-016", 7, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 72, "BC-07-017", 7, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 73, "BC-07-018", 7, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 74, "BC-07-019", 7, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 75, "BC-07-020", 7, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 76, "BC-08-001", 8, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 77, "BC-08-002", 8, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 78, "BC-08-003", 8, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 79, "BC-08-004", 8, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 80, "BC-08-005", 8, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 81, "BC-08-006", 8, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 82, "BC-08-007", 8, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 83, "BC-08-008", 8, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 84, "BC-08-009", 8, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 85, "BC-08-010", 8, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 86, "BC-08-011", 8, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 87, "BC-08-012", 8, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 88, "BC-08-013", 8, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 89, "BC-08-014", 8, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 90, "BC-08-015", 8, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 91, "BC-09-001", 9, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 92, "BC-09-002", 9, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 93, "BC-09-003", 9, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 94, "BC-09-004", 9, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 95, "BC-09-005", 9, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 96, "BC-09-006", 9, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 97, "BC-09-007", 9, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 98, "BC-09-008", 9, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 99, "BC-09-009", 9, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 100, "BC-09-010", 9, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 101, "BC-09-011", 9, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 102, "BC-09-012", 9, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 103, "BC-09-013", 9, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 104, "BC-09-014", 9, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 105, "BC-09-015", 9, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 106, "BC-09-016", 9, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 107, "BC-09-017", 9, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 108, "BC-09-018", 9, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 109, "BC-10-001", 10, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 110, "BC-10-002", 10, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 111, "BC-10-003", 10, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 112, "BC-10-004", 10, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 113, "BC-10-005", 10, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 114, "BC-10-006", 10, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 115, "BC-10-007", 10, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 116, "BC-10-008", 10, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 117, "BC-10-009", 10, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 118, "BC-10-010", 10, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 119, "BC-10-011", 10, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 120, "BC-10-012", 10, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 121, "BC-11-001", 11, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 122, "BC-11-002", 11, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 123, "BC-11-003", 11, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 124, "BC-11-004", 11, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 125, "BC-11-005", 11, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 126, "BC-11-006", 11, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 127, "BC-11-007", 11, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 128, "BC-11-008", 11, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 129, "BC-11-009", 11, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 130, "BC-11-010", 11, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 131, "BC-11-011", 11, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 132, "BC-11-012", 11, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 133, "BC-11-013", 11, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 134, "BC-11-014", 11, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 135, "BC-11-015", 11, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 136, "BC-11-016", 11, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 137, "BC-11-017", 11, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 138, "BC-11-018", 11, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 139, "BC-11-019", 11, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 140, "BC-11-020", 11, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 141, "BC-11-021", 11, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 142, "BC-11-022", 11, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 143, "BC-11-023", 11, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 144, "BC-11-024", 11, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 145, "BC-11-025", 11, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 146, "BC-12-001", 12, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 147, "BC-12-002", 12, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 148, "BC-12-003", 12, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 149, "BC-12-004", 12, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 150, "BC-12-005", 12, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 151, "BC-12-006", 12, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 152, "BC-12-007", 12, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 153, "BC-12-008", 12, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 154, "BC-12-009", 12, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 155, "BC-12-010", 12, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 156, "BC-12-011", 12, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 157, "BC-12-012", 12, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 158, "BC-12-013", 12, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 159, "BC-12-014", 12, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 160, "BC-12-015", 12, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 161, "BC-13-001", 13, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 162, "BC-13-002", 13, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 163, "BC-13-003", 13, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 164, "BC-13-004", 13, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 165, "BC-13-005", 13, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 166, "BC-13-006", 13, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 167, "BC-13-007", 13, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 168, "BC-13-008", 13, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 169, "BC-13-009", 13, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 170, "BC-13-010", 13, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 171, "BC-14-001", 14, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 172, "BC-14-002", 14, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 173, "BC-14-003", 14, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 174, "BC-14-004", 14, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 175, "BC-14-005", 14, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 176, "BC-14-006", 14, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 177, "BC-14-007", 14, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 178, "BC-14-008", 14, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 179, "BC-14-009", 14, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 180, "BC-14-010", 14, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 181, "BC-14-011", 14, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 182, "BC-14-012", 14, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 183, "BC-14-013", 14, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 184, "BC-14-014", 14, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 185, "BC-15-001", 15, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 186, "BC-15-002", 15, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 187, "BC-15-003", 15, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 188, "BC-15-004", 15, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 189, "BC-15-005", 15, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 190, "BC-15-006", 15, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 191, "BC-15-007", 15, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 192, "BC-15-008", 15, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 193, "BC-15-009", 15, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 194, "BC-15-010", 15, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 195, "BC-15-011", 15, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 196, "BC-15-012", 15, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 197, "BC-15-013", 15, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 198, "BC-16-001", 16, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 199, "BC-16-002", 16, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 200, "BC-16-003", 16, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 201, "BC-16-004", 16, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 202, "BC-16-005", 16, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 203, "BC-16-006", 16, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 204, "BC-16-007", 16, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 205, "BC-16-008", 16, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 206, "BC-17-001", 17, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 207, "BC-17-002", 17, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 208, "BC-17-003", 17, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 209, "BC-17-004", 17, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 210, "BC-17-005", 17, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 211, "BC-17-006", 17, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 212, "BC-17-007", 17, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 213, "BC-17-008", 17, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 214, "BC-17-009", 17, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 215, "BC-18-001", 18, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 216, "BC-18-002", 18, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 217, "BC-18-003", 18, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 218, "BC-18-004", 18, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 219, "BC-18-005", 18, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 220, "BC-18-006", 18, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 221, "BC-18-007", 18, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 222, "BC-19-001", 19, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 223, "BC-19-002", 19, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 224, "BC-19-003", 19, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 225, "BC-19-004", 19, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 226, "BC-19-005", 19, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 227, "BC-19-006", 19, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 228, "BC-20-001", 20, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 229, "BC-20-002", 20, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 230, "BC-20-003", 20, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 231, "BC-20-004", 20, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 232, "BC-20-005", 20, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 233, "BC-20-006", 20, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 234, "BC-20-007", 20, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 235, "BC-20-008", 20, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 236, "BC-20-009", 20, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 237, "BC-20-010", 20, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 238, "BC-20-011", 20, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 239, "BC-20-012", 20, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 240, "BC-21-001", 21, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 241, "BC-21-002", 21, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 242, "BC-21-003", 21, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 243, "BC-21-004", 21, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 244, "BC-21-005", 21, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 245, "BC-21-006", 21, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 246, "BC-21-007", 21, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 247, "BC-21-008", 21, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 248, "BC-21-009", 21, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 249, "BC-21-010", 21, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 250, "BC-21-011", 21, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 251, "BC-21-012", 21, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 252, "BC-21-013", 21, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 253, "BC-21-014", 21, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 254, "BC-21-015", 21, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 255, "BC-22-001", 22, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 256, "BC-22-002", 22, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 257, "BC-22-003", 22, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 258, "BC-22-004", 22, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 259, "BC-22-005", 22, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 260, "BC-22-006", 22, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 261, "BC-22-007", 22, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 262, "BC-22-008", 22, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 263, "BC-22-009", 22, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 264, "BC-22-010", 22, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 265, "BC-23-001", 23, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 266, "BC-23-002", 23, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 267, "BC-23-003", 23, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 268, "BC-23-004", 23, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 269, "BC-23-005", 23, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 270, "BC-23-006", 23, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 271, "BC-23-007", 23, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 272, "BC-23-008", 23, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 273, "BC-23-009", 23, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 274, "BC-23-010", 23, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 275, "BC-23-011", 23, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 276, "BC-24-001", 24, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 277, "BC-24-002", 24, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 278, "BC-24-003", 24, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 279, "BC-24-004", 24, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 280, "BC-24-005", 24, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 281, "BC-24-006", 24, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 282, "BC-24-007", 24, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 283, "BC-24-008", 24, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 284, "BC-24-009", 24, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 285, "BC-24-010", 24, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 286, "BC-24-011", 24, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 287, "BC-24-012", 24, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 288, "BC-24-013", 24, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 289, "BC-25-001", 25, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 290, "BC-25-002", 25, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 291, "BC-25-003", 25, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 292, "BC-25-004", 25, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 293, "BC-25-005", 25, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 294, "BC-25-006", 25, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 295, "BC-25-007", 25, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 296, "BC-25-008", 25, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 297, "BC-25-009", 25, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 298, "BC-25-010", 25, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 299, "BC-25-011", 25, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 300, "BC-25-012", 25, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 301, "BC-25-013", 25, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 302, "BC-25-014", 25, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 303, "BC-26-001", 26, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 304, "BC-26-002", 26, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 305, "BC-26-003", 26, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 306, "BC-26-004", 26, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 307, "BC-26-005", 26, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 308, "BC-26-006", 26, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 309, "BC-26-007", 26, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 310, "BC-26-008", 26, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 311, "BC-26-009", 26, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 312, "BC-26-010", 26, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 313, "BC-27-001", 27, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 314, "BC-27-002", 27, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 315, "BC-27-003", 27, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 316, "BC-27-004", 27, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 317, "BC-27-005", 27, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 318, "BC-27-006", 27, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 319, "BC-27-007", 27, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 320, "BC-27-008", 27, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 321, "BC-27-009", 27, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 322, "BC-28-001", 28, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 323, "BC-28-002", 28, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 324, "BC-28-003", 28, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 325, "BC-28-004", 28, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 326, "BC-28-005", 28, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 327, "BC-28-006", 28, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 328, "BC-28-007", 28, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 329, "BC-28-008", 28, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 330, "BC-28-009", 28, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 331, "BC-28-010", 28, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 332, "BC-28-011", 28, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 333, "BC-29-001", 29, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 334, "BC-29-002", 29, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 335, "BC-29-003", 29, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 336, "BC-29-004", 29, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 337, "BC-29-005", 29, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 338, "BC-29-006", 29, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 339, "BC-29-007", 29, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 340, "BC-29-008", 29, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 341, "BC-29-009", 29, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 342, "BC-29-010", 29, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 343, "BC-29-011", 29, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 344, "BC-29-012", 29, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 345, "BC-29-013", 29, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 346, "BC-29-014", 29, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 347, "BC-29-015", 29, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 348, "BC-29-016", 29, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 349, "BC-29-017", 29, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 350, "BC-29-018", 29, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 351, "BC-29-019", 29, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 352, "BC-29-020", 29, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 353, "BC-30-001", 30, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 354, "BC-30-002", 30, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 355, "BC-30-003", 30, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 356, "BC-30-004", 30, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 357, "BC-30-005", 30, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 358, "BC-30-006", 30, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 359, "BC-30-007", 30, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 360, "BC-30-008", 30, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 361, "BC-30-009", 30, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 362, "BC-30-010", 30, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 363, "BC-31-001", 31, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 364, "BC-31-002", 31, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 365, "BC-31-003", 31, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 366, "BC-31-004", 31, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 367, "BC-31-005", 31, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 368, "BC-31-006", 31, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 369, "BC-31-007", 31, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 370, "BC-31-008", 31, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 371, "BC-31-009", 31, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 372, "BC-31-010", 31, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 373, "BC-31-011", 31, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 374, "BC-31-012", 31, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 375, "BC-31-013", 31, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 376, "BC-31-014", 31, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 377, "BC-31-015", 31, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 378, "BC-31-016", 31, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 379, "BC-31-017", 31, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 380, "BC-31-018", 31, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 381, "BC-31-019", 31, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 382, "BC-31-020", 31, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 383, "BC-31-021", 31, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 384, "BC-31-022", 31, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 385, "BC-31-023", 31, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 386, "BC-31-024", 31, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 387, "BC-31-025", 31, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 388, "BC-32-001", 32, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 389, "BC-32-002", 32, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 390, "BC-32-003", 32, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 391, "BC-32-004", 32, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 392, "BC-32-005", 32, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 393, "BC-32-006", 32, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 394, "BC-32-007", 32, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 395, "BC-32-008", 32, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 396, "BC-32-009", 32, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 397, "BC-32-010", 32, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 398, "BC-32-011", 32, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 399, "BC-32-012", 32, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 400, "BC-32-013", 32, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 401, "BC-32-014", 32, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 402, "BC-32-015", 32, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 403, "BC-32-016", 32, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 404, "BC-32-017", 32, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 405, "BC-32-018", 32, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 406, "BC-33-001", 33, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 407, "BC-33-002", 33, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 408, "BC-33-003", 33, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 409, "BC-33-004", 33, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 410, "BC-33-005", 33, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 411, "BC-33-006", 33, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 412, "BC-33-007", 33, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 413, "BC-33-008", 33, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 414, "BC-33-009", 33, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 415, "BC-33-010", 33, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 416, "BC-34-001", 34, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 417, "BC-34-002", 34, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 418, "BC-34-003", 34, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 419, "BC-34-004", 34, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 420, "BC-34-005", 34, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 421, "BC-34-006", 34, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 422, "BC-34-007", 34, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 423, "BC-34-008", 34, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 424, "BC-34-009", 34, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 425, "BC-34-010", 34, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 426, "BC-34-011", 34, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 427, "BC-34-012", 34, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 428, "BC-34-013", 34, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 429, "BC-34-014", 34, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 430, "BC-34-015", 34, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 431, "BC-34-016", 34, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 432, "BC-35-001", 35, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 433, "BC-35-002", 35, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 434, "BC-35-003", 35, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 435, "BC-35-004", 35, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 436, "BC-35-005", 35, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 437, "BC-35-006", 35, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 438, "BC-35-007", 35, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 439, "BC-35-008", 35, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 440, "BC-35-009", 35, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 441, "BC-35-010", 35, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 442, "BC-35-011", 35, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 443, "BC-35-012", 35, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 444, "BC-35-013", 35, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 445, "BC-35-014", 35, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 446, "BC-36-001", 36, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 447, "BC-36-002", 36, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 448, "BC-36-003", 36, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 449, "BC-36-004", 36, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 450, "BC-36-005", 36, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 451, "BC-36-006", 36, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 452, "BC-36-007", 36, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 453, "BC-36-008", 36, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 454, "BC-36-009", 36, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 455, "BC-36-010", 36, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 456, "BC-36-011", 36, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 457, "BC-36-012", 36, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 458, "BC-37-001", 37, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 459, "BC-37-002", 37, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 460, "BC-37-003", 37, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 461, "BC-37-004", 37, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 462, "BC-37-005", 37, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 463, "BC-37-006", 37, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 464, "BC-37-007", 37, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 465, "BC-37-008", 37, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 466, "BC-37-009", 37, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 467, "BC-37-010", 37, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 468, "BC-38-001", 38, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 469, "BC-38-002", 38, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 470, "BC-38-003", 38, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 471, "BC-38-004", 38, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 472, "BC-38-005", 38, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 473, "BC-38-006", 38, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 474, "BC-38-007", 38, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 475, "BC-38-008", 38, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 476, "BC-39-001", 39, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 477, "BC-39-002", 39, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 478, "BC-39-003", 39, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 479, "BC-39-004", 39, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 480, "BC-39-005", 39, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 481, "BC-39-006", 39, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 482, "BC-39-007", 39, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 483, "BC-39-008", 39, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 484, "BC-39-009", 39, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 485, "BC-40-001", 40, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 486, "BC-40-002", 40, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 487, "BC-40-003", 40, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 488, "BC-40-004", 40, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 489, "BC-40-005", 40, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 490, "BC-40-006", 40, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 491, "BC-40-007", 40, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 492, "BC-40-008", 40, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 493, "BC-40-009", 40, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 494, "BC-40-010", 40, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 495, "BC-40-011", 40, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 496, "BC-40-012", 40, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 497, "BC-40-013", 40, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 498, "BC-41-001", 41, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 499, "BC-41-002", 41, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 500, "BC-41-003", 41, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 501, "BC-41-004", 41, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 502, "BC-41-005", 41, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 503, "BC-41-006", 41, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 504, "BC-41-007", 41, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 505, "BC-41-008", 41, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 506, "BC-41-009", 41, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 507, "BC-41-010", 41, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 508, "BC-42-001", 42, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 509, "BC-42-002", 42, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 510, "BC-42-003", 42, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 511, "BC-42-004", 42, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 512, "BC-42-005", 42, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 513, "BC-42-006", 42, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 514, "BC-42-007", 42, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 515, "BC-42-008", 42, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 516, "BC-43-001", 43, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 517, "BC-43-002", 43, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 518, "BC-43-003", 43, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 519, "BC-43-004", 43, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 520, "BC-43-005", 43, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 521, "BC-43-006", 43, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 522, "BC-43-007", 43, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 523, "BC-44-001", 44, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 524, "BC-44-002", 44, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 525, "BC-44-003", 44, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 526, "BC-44-004", 44, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 527, "BC-44-005", 44, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 528, "BC-44-006", 44, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 529, "BC-44-007", 44, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 530, "BC-44-008", 44, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 531, "BC-44-009", 44, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 532, "BC-44-010", 44, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 533, "BC-45-001", 45, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 534, "BC-45-002", 45, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 535, "BC-45-003", 45, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 536, "BC-45-004", 45, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 537, "BC-45-005", 45, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 538, "BC-45-006", 45, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 539, "BC-45-007", 45, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 540, "BC-45-008", 45, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 541, "BC-45-009", 45, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 542, "BC-46-001", 46, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 543, "BC-46-002", 46, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 544, "BC-46-003", 46, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 545, "BC-46-004", 46, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 546, "BC-46-005", 46, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 547, "BC-46-006", 46, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 548, "BC-46-007", 46, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 549, "BC-46-008", 46, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 550, "BC-46-009", 46, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 551, "BC-47-001", 47, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" },
                    { 552, "BC-47-002", 47, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 553, "BC-47-003", 47, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 554, "BC-47-004", 47, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 555, "BC-47-005", 47, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 556, "BC-47-006", 47, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 557, "BC-47-007", 47, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 558, "BC-48-001", 48, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 10", "Available" },
                    { 559, "BC-48-002", 48, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 560, "BC-48-003", 48, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 561, "BC-48-004", 48, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 562, "BC-48-005", 48, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 563, "BC-48-006", 48, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 564, "BC-49-001", 49, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 1", "Available" },
                    { 565, "BC-49-002", 49, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 566, "BC-49-003", 49, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 567, "BC-49-004", 49, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 568, "BC-49-005", 49, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 569, "BC-50-001", 50, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 2", "Available" },
                    { 570, "BC-50-002", 50, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 3", "Available" },
                    { 571, "BC-50-003", 50, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 4", "Available" },
                    { 572, "BC-50-004", 50, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 5", "Available" },
                    { 573, "BC-50-005", 50, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 6", "Available" },
                    { 574, "BC-50-006", 50, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 7", "Available" },
                    { 575, "BC-50-007", 50, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 8", "Available" },
                    { 576, "BC-50-008", 50, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf 9", "Available" }
                });

            migrationBuilder.InsertData(
                table: "Cards",
                columns: new[] { "CardID", "ExpiryDate", "IssueDate", "Status", "UserID" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 5 },
                    { 2, new DateTime(2026, 1, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 6 },
                    { 3, new DateTime(2026, 1, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 7 },
                    { 4, new DateTime(2026, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 8 },
                    { 5, new DateTime(2026, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 9 },
                    { 6, new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 10 },
                    { 7, new DateTime(2026, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 11 },
                    { 8, new DateTime(2026, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 12 },
                    { 9, new DateTime(2026, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 13 },
                    { 10, new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 14 },
                    { 11, new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 15 },
                    { 12, new DateTime(2026, 1, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 16 },
                    { 13, new DateTime(2026, 1, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 17 },
                    { 14, new DateTime(2026, 1, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 18 },
                    { 15, new DateTime(2026, 1, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 19 },
                    { 16, new DateTime(2026, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 20 },
                    { 17, new DateTime(2026, 1, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 21 },
                    { 18, new DateTime(2026, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 22 },
                    { 19, new DateTime(2026, 1, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 23 },
                    { 20, new DateTime(2026, 1, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 24 },
                    { 21, new DateTime(2026, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 25 },
                    { 22, new DateTime(2026, 1, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 26 },
                    { 23, new DateTime(2026, 1, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 27 },
                    { 24, new DateTime(2026, 1, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 28 },
                    { 25, new DateTime(2026, 1, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 29 },
                    { 26, new DateTime(2026, 1, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 30 },
                    { 27, new DateTime(2026, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 31 },
                    { 28, new DateTime(2026, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 32 },
                    { 29, new DateTime(2026, 2, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 2, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 33 },
                    { 30, new DateTime(2026, 2, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 2, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 34 },
                    { 31, new DateTime(2026, 2, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 2, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 35 },
                    { 32, new DateTime(2026, 2, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 2, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 36 },
                    { 33, new DateTime(2026, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 37 },
                    { 34, new DateTime(2026, 2, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 2, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 38 },
                    { 35, new DateTime(2026, 2, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 2, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 39 },
                    { 36, new DateTime(2026, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 40 },
                    { 37, new DateTime(2026, 2, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 2, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 41 },
                    { 38, new DateTime(2026, 2, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 2, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 42 },
                    { 39, new DateTime(2026, 2, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 2, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 43 },
                    { 40, new DateTime(2026, 2, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 2, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 44 },
                    { 41, new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 45 },
                    { 42, new DateTime(2026, 2, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 2, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 46 },
                    { 43, new DateTime(2026, 2, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 2, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 47 },
                    { 44, new DateTime(2026, 2, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 2, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 48 },
                    { 45, new DateTime(2026, 2, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 2, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 49 },
                    { 46, new DateTime(2026, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 50 }
                });

            migrationBuilder.InsertData(
                table: "Carts",
                columns: new[] { "CartID", "CreatedAt", "UserID" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5 },
                    { 2, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 6 },
                    { 3, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 7 },
                    { 4, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 8 },
                    { 5, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 9 },
                    { 6, new DateTime(2025, 1, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 10 },
                    { 7, new DateTime(2025, 1, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 11 },
                    { 8, new DateTime(2025, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 12 },
                    { 9, new DateTime(2025, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 13 },
                    { 10, new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 14 },
                    { 11, new DateTime(2025, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 15 },
                    { 12, new DateTime(2025, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 16 },
                    { 13, new DateTime(2025, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 17 },
                    { 14, new DateTime(2025, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 18 },
                    { 15, new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 19 },
                    { 16, new DateTime(2025, 1, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 20 },
                    { 17, new DateTime(2025, 1, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 5 },
                    { 18, new DateTime(2025, 1, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 6 },
                    { 19, new DateTime(2025, 1, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 7 },
                    { 20, new DateTime(2025, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 8 }
                });

            migrationBuilder.InsertData(
                table: "BorrowCards",
                columns: new[] { "BorrowID", "BookID", "BookID1", "BorrowDate", "CardID", "CopyID", "DueDate", "ReturnDate", "Status" },
                values: new object[,]
                {
                    { 1, 1, null, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Borrowed" },
                    { 2, 2, null, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 2, new DateTime(2025, 1, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Borrowed" },
                    { 3, 3, null, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 3, new DateTime(2025, 1, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Borrowed" },
                    { 4, 4, null, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 4, new DateTime(2025, 1, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Borrowed" },
                    { 5, 5, null, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 5, new DateTime(2025, 1, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Borrowed" },
                    { 6, 6, null, new DateTime(2025, 1, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 6, new DateTime(2025, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Borrowed" },
                    { 7, 7, null, new DateTime(2025, 1, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, 7, new DateTime(2025, 1, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Borrowed" },
                    { 8, 8, null, new DateTime(2025, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, 8, new DateTime(2025, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Borrowed" },
                    { 9, 9, null, new DateTime(2025, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 9, 9, new DateTime(2025, 1, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Borrowed" },
                    { 10, 10, null, new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 10, new DateTime(2025, 1, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Borrowed" },
                    { 11, 11, null, new DateTime(2025, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 11, new DateTime(2025, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Returned" },
                    { 12, 12, null, new DateTime(2025, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 12, new DateTime(2025, 1, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Returned" },
                    { 13, 13, null, new DateTime(2025, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 13, new DateTime(2025, 1, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Returned" },
                    { 14, 14, null, new DateTime(2025, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 14, new DateTime(2025, 1, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Returned" },
                    { 15, 15, null, new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 15, new DateTime(2025, 1, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Returned" },
                    { 16, 16, null, new DateTime(2025, 1, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 16, new DateTime(2025, 1, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Returned" },
                    { 17, 17, null, new DateTime(2025, 1, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, 17, new DateTime(2025, 1, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Returned" },
                    { 18, 18, null, new DateTime(2025, 1, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, 18, new DateTime(2025, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Returned" },
                    { 19, 19, null, new DateTime(2025, 1, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 9, 19, new DateTime(2025, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Returned" },
                    { 20, 20, null, new DateTime(2025, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 20, new DateTime(2025, 2, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Returned" },
                    { 21, 21, null, new DateTime(2024, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 21, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Overdue" },
                    { 22, 22, null, new DateTime(2024, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 22, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Overdue" },
                    { 23, 23, null, new DateTime(2024, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 23, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Overdue" },
                    { 24, 24, null, new DateTime(2024, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 24, new DateTime(2025, 1, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Overdue" },
                    { 25, 25, null, new DateTime(2024, 12, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 25, new DateTime(2025, 1, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Overdue" },
                    { 26, 26, null, new DateTime(2024, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 26, new DateTime(2025, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Overdue" },
                    { 27, 27, null, new DateTime(2024, 12, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 27, new DateTime(2025, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Overdue" },
                    { 28, 28, null, new DateTime(2024, 12, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 18, 28, new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Overdue" },
                    { 29, 29, null, new DateTime(2024, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 19, 29, new DateTime(2025, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Overdue" },
                    { 30, 30, null, new DateTime(2024, 12, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 20, 30, new DateTime(2025, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Overdue" },
                    { 31, 31, null, new DateTime(2025, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, 31, new DateTime(2025, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Borrowed" },
                    { 32, 32, null, new DateTime(2025, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 22, 32, new DateTime(2025, 2, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Borrowed" },
                    { 33, 33, null, new DateTime(2025, 2, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 23, 33, new DateTime(2025, 2, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Borrowed" },
                    { 34, 34, null, new DateTime(2025, 2, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 24, 34, new DateTime(2025, 2, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Borrowed" },
                    { 35, 35, null, new DateTime(2025, 2, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 25, 35, new DateTime(2025, 2, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Borrowed" },
                    { 36, 36, null, new DateTime(2025, 2, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 26, 36, new DateTime(2025, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Borrowed" },
                    { 37, 37, null, new DateTime(2025, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 27, 37, new DateTime(2025, 2, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Borrowed" },
                    { 38, 38, null, new DateTime(2025, 2, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, 38, new DateTime(2025, 2, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Borrowed" },
                    { 39, 39, null, new DateTime(2025, 2, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 29, 39, new DateTime(2025, 2, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Borrowed" },
                    { 40, 40, null, new DateTime(2025, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 30, 40, new DateTime(2025, 2, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Borrowed" },
                    { 41, 41, null, new DateTime(2025, 2, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 31, 41, new DateTime(2025, 2, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Returned" },
                    { 42, 42, null, new DateTime(2025, 2, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 32, 42, new DateTime(2025, 2, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 2, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Returned" },
                    { 43, 43, null, new DateTime(2025, 2, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 33, 43, new DateTime(2025, 2, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 2, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Returned" },
                    { 44, 44, null, new DateTime(2025, 2, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 34, 44, new DateTime(2025, 2, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 2, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Returned" },
                    { 45, 45, null, new DateTime(2025, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 35, 45, new DateTime(2025, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 2, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Returned" },
                    { 46, 46, null, new DateTime(2025, 2, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 36, 46, new DateTime(2025, 3, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 2, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Returned" },
                    { 47, 47, null, new DateTime(2025, 2, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 37, 47, new DateTime(2025, 3, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Returned" },
                    { 48, 48, null, new DateTime(2025, 2, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 38, 48, new DateTime(2025, 3, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 3, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Returned" },
                    { 49, 49, null, new DateTime(2025, 2, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 39, 49, new DateTime(2025, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 3, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Returned" },
                    { 50, 50, null, new DateTime(2025, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 40, 50, new DateTime(2025, 3, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 3, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Returned" },
                    { 51, 1, null, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 41, 51, new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Overdue" },
                    { 52, 2, null, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 42, 52, new DateTime(2025, 1, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Overdue" },
                    { 53, 3, null, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 43, 53, new DateTime(2025, 1, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Overdue" },
                    { 54, 4, null, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 44, 54, new DateTime(2025, 1, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Overdue" },
                    { 55, 5, null, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 45, 55, new DateTime(2025, 1, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Overdue" },
                    { 56, 6, null, new DateTime(2025, 1, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 46, 56, new DateTime(2025, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Overdue" }
                });

            migrationBuilder.InsertData(
                table: "CartItems",
                columns: new[] { "CartItemID", "BookID", "CartID", "Quantity" },
                values: new object[,]
                {
                    { 1, 1, 1, 1 },
                    { 2, 2, 1, 2 },
                    { 3, 3, 2, 1 },
                    { 4, 4, 2, 1 },
                    { 5, 5, 2, 1 },
                    { 6, 6, 3, 1 },
                    { 7, 7, 3, 2 },
                    { 8, 8, 4, 1 },
                    { 9, 9, 4, 1 },
                    { 10, 10, 5, 2 },
                    { 11, 11, 5, 1 },
                    { 12, 12, 6, 1 },
                    { 13, 13, 6, 1 },
                    { 14, 14, 7, 2 },
                    { 15, 15, 8, 1 },
                    { 16, 16, 8, 1 },
                    { 17, 17, 9, 1 },
                    { 18, 18, 10, 1 },
                    { 19, 19, 10, 2 },
                    { 20, 20, 11, 1 },
                    { 21, 1, 12, 2 },
                    { 22, 2, 13, 1 },
                    { 23, 3, 14, 1 },
                    { 24, 4, 14, 2 },
                    { 25, 5, 15, 1 },
                    { 26, 6, 16, 2 },
                    { 27, 7, 16, 1 },
                    { 28, 8, 17, 1 },
                    { 29, 9, 17, 1 },
                    { 30, 10, 18, 2 },
                    { 31, 11, 19, 1 },
                    { 32, 12, 19, 1 },
                    { 33, 13, 20, 2 },
                    { 34, 14, 20, 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_BookCopies_BookID",
                table: "BookCopies",
                column: "BookID");

            migrationBuilder.CreateIndex(
                name: "IX_Books_CategoryID",
                table: "Books",
                column: "CategoryID");

            migrationBuilder.CreateIndex(
                name: "IX_BorrowCards_BookID",
                table: "BorrowCards",
                column: "BookID");

            migrationBuilder.CreateIndex(
                name: "IX_BorrowCards_BookID1",
                table: "BorrowCards",
                column: "BookID1");

            migrationBuilder.CreateIndex(
                name: "IX_BorrowCards_CardID",
                table: "BorrowCards",
                column: "CardID");

            migrationBuilder.CreateIndex(
                name: "IX_BorrowCards_CopyID",
                table: "BorrowCards",
                column: "CopyID");

            migrationBuilder.CreateIndex(
                name: "IX_Cards_UserID",
                table: "Cards",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_BookID",
                table: "CartItems",
                column: "BookID");

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_CartID",
                table: "CartItems",
                column: "CartID");

            migrationBuilder.CreateIndex(
                name: "IX_Carts_UserID",
                table: "Carts",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_Users_RoleID",
                table: "Users",
                column: "RoleID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BorrowCards");

            migrationBuilder.DropTable(
                name: "CartItems");

            migrationBuilder.DropTable(
                name: "BookCopies");

            migrationBuilder.DropTable(
                name: "Cards");

            migrationBuilder.DropTable(
                name: "Carts");

            migrationBuilder.DropTable(
                name: "Books");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Roles");
        }
    }
}
