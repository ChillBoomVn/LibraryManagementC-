using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WPF_SERVER.Migrations
{
    /// <inheritdoc />
    public partial class Update_Data : Migration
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
                    ImagePath = table.Column<string>(type: "nvarchar(max)", nullable: true)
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
                name: "UserAccounts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    RoleID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserAccounts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserAccounts_Roles_RoleID",
                        column: x => x.RoleID,
                        principalTable: "Roles",
                        principalColumn: "RoleID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_UserAccounts_Users_UserId",
                        column: x => x.UserId,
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
                    CopyID = table.Column<int>(type: "int", nullable: false),
                    BorrowDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReturnDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    BookID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BorrowCards", x => x.BorrowID);
                    table.ForeignKey(
                        name: "FK_BorrowCards_BookCopies_CopyID",
                        column: x => x.CopyID,
                        principalTable: "BookCopies",
                        principalColumn: "CopyID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BorrowCards_Books_BookID",
                        column: x => x.BookID,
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
                    { 1, "Category 1", null },
                    { 2, "Category 2", null },
                    { 3, "Category 3", null },
                    { 4, "Category 4", null },
                    { 5, "Category 5", null },
                    { 6, "Category 6", null },
                    { 7, "Category 7", null },
                    { 8, "Category 8", null },
                    { 9, "Category 9", null },
                    { 10, "Category 10", null },
                    { 11, "Category 11", null },
                    { 12, "Category 12", null },
                    { 13, "Category 13", null },
                    { 14, "Category 14", null },
                    { 15, "Category 15", null },
                    { 16, "Category 16", null },
                    { 17, "Category 17", null },
                    { 18, "Category 18", null },
                    { 19, "Category 19", null },
                    { 20, "Category 20", null }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "RoleID", "RoleName" },
                values: new object[,]
                {
                    { 1, "User" },
                    { 2, "Librarian" },
                    { 3, "Secretary" },
                    { 4, "Manager" },
                    { 5, "Admin" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserID", "Address", "CreatedAt", "Email", "FullName", "Phone", "RoleID" },
                values: new object[,]
                {
                    { 1, "Address 1", new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "user1@fpt.edu.vn", "User 1", "0123456701", null },
                    { 2, "Address 2", new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "user2@fpt.edu.vn", "User 2", "0123456702", null },
                    { 3, "Address 3", new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "user3@fpt.edu.vn", "User 3", "0123456703", null },
                    { 4, "Address 4", new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "user4@fpt.edu.vn", "User 4", "0123456704", null },
                    { 5, "Address 5", new DateTime(2025, 1, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "user5@fpt.edu.vn", "User 5", "0123456705", null },
                    { 6, "Address 6", new DateTime(2025, 1, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "user6@fpt.edu.vn", "User 6", "0123456706", null },
                    { 7, "Address 7", new DateTime(2025, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "user7@fpt.edu.vn", "User 7", "0123456707", null },
                    { 8, "Address 8", new DateTime(2025, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "user8@fpt.edu.vn", "User 8", "0123456708", null },
                    { 9, "Address 9", new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "user9@fpt.edu.vn", "User 9", "0123456709", null },
                    { 10, "Address 10", new DateTime(2025, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "user10@fpt.edu.vn", "User 10", "0123456710", null },
                    { 11, "Address 11", new DateTime(2025, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "user11@fpt.edu.vn", "User 11", "0123456711", null },
                    { 12, "Address 12", new DateTime(2025, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "user12@fpt.edu.vn", "User 12", "0123456712", null },
                    { 13, "Address 13", new DateTime(2025, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "user13@fpt.edu.vn", "User 13", "0123456713", null },
                    { 14, "Address 14", new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "user14@fpt.edu.vn", "User 14", "0123456714", null },
                    { 15, "Address 15", new DateTime(2025, 1, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "user15@fpt.edu.vn", "User 15", "0123456715", null },
                    { 16, "Address 16", new DateTime(2025, 1, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "user16@fpt.edu.vn", "User 16", "0123456716", null },
                    { 17, "Address 17", new DateTime(2025, 1, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "user17@fpt.edu.vn", "User 17", "0123456717", null },
                    { 18, "Address 18", new DateTime(2025, 1, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "user18@fpt.edu.vn", "User 18", "0123456718", null },
                    { 19, "Address 19", new DateTime(2025, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "user19@fpt.edu.vn", "User 19", "0123456719", null },
                    { 20, "Address 20", new DateTime(2025, 1, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "user20@fpt.edu.vn", "User 20", "0123456720", null }
                });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "BookID", "Author", "CategoryID", "Desctiption", "ImagePath", "Publisher", "Quantity", "Title", "YearPublished" },
                values: new object[,]
                {
                    { 1, "Robert C. Martin", 1, "A handbook of agile software craftsmanship.", "Static/img/book/cleancode.jpg", "Prentice Hall", 10, "Clean Code", 2008 },
                    { 2, "Andrew Hunt, David Thomas", 1, "Practical advice for programmers.", "Static/img/book/pragmatic.jpg", "Addison-Wesley", 8, "The Pragmatic Programmer", 1999 },
                    { 3, "J.K. Rowling", 2, "The first book in the Harry Potter series.", "Static/img/book/harrypotter.jpg", "Bloomsbury", 15, "Harry Potter and the Sorcerer's Stone", 1997 },
                    { 4, "François Chollet", 3, "Guide to deep learning using Keras.", "Static/img/book/deeplearning.jpg", "Manning", 5, "Deep Learning with Python", 2017 },
                    { 5, "Sun Tzu", 4, "Ancient Chinese military treatise.", "Static/img/book/artofwar.jpg", "Unknown", 7, "The Art of War", -500 }
                });

            migrationBuilder.InsertData(
                table: "Cards",
                columns: new[] { "CardID", "ExpiryDate", "IssueDate", "Status", "UserID" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 1 },
                    { 2, new DateTime(2026, 1, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 2 },
                    { 3, new DateTime(2026, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 3 },
                    { 4, new DateTime(2026, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 4 },
                    { 5, new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 5 },
                    { 6, new DateTime(2026, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 6 },
                    { 7, new DateTime(2026, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 7 },
                    { 8, new DateTime(2026, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 8 },
                    { 9, new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 9 },
                    { 10, new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 10 },
                    { 11, new DateTime(2026, 1, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 11 },
                    { 12, new DateTime(2026, 1, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 12 },
                    { 13, new DateTime(2026, 1, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 13 },
                    { 14, new DateTime(2026, 1, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 14 },
                    { 15, new DateTime(2026, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 15 },
                    { 16, new DateTime(2026, 1, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 16 },
                    { 17, new DateTime(2026, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 17 },
                    { 18, new DateTime(2026, 1, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 18 },
                    { 19, new DateTime(2026, 1, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 19 },
                    { 20, new DateTime(2026, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", 20 }
                });

            migrationBuilder.InsertData(
                table: "Carts",
                columns: new[] { "CartID", "CreatedAt", "UserID" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 2, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 2 },
                    { 3, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 3 },
                    { 4, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 5, new DateTime(2025, 1, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 5 },
                    { 6, new DateTime(2025, 1, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 6 },
                    { 7, new DateTime(2025, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 7 },
                    { 8, new DateTime(2025, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 8 },
                    { 9, new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 9 },
                    { 10, new DateTime(2025, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 10 },
                    { 11, new DateTime(2025, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 11 },
                    { 12, new DateTime(2025, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 12 },
                    { 13, new DateTime(2025, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 13 },
                    { 14, new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 14 },
                    { 15, new DateTime(2025, 1, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 15 },
                    { 16, new DateTime(2025, 1, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 16 },
                    { 17, new DateTime(2025, 1, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 17 },
                    { 18, new DateTime(2025, 1, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 18 },
                    { 19, new DateTime(2025, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 19 },
                    { 20, new DateTime(2025, 1, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 20 }
                });

            migrationBuilder.InsertData(
                table: "BookCopies",
                columns: new[] { "CopyID", "Barcode", "BookID", "CreatedAt", "Location", "Status" },
                values: new object[,]
                {
                    { 1, "BC-001", 1, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf-2", "Available" },
                    { 2, "BC-002", 2, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf-3", "Available" },
                    { 3, "BC-003", 3, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf-4", "Borrowed" },
                    { 4, "BC-004", 4, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf-5", "Available" },
                    { 5, "BC-005", 5, new DateTime(2025, 1, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf-1", "Available" },
                    { 6, "BC-006", 1, new DateTime(2025, 1, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf-2", "Borrowed" },
                    { 7, "BC-007", 2, new DateTime(2025, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf-3", "Available" },
                    { 8, "BC-008", 3, new DateTime(2025, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf-4", "Available" },
                    { 9, "BC-009", 4, new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf-5", "Borrowed" },
                    { 10, "BC-010", 5, new DateTime(2025, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf-1", "Available" },
                    { 11, "BC-011", 1, new DateTime(2025, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf-2", "Available" },
                    { 12, "BC-012", 2, new DateTime(2025, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf-3", "Borrowed" },
                    { 13, "BC-013", 3, new DateTime(2025, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf-4", "Available" },
                    { 14, "BC-014", 4, new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf-5", "Available" },
                    { 15, "BC-015", 5, new DateTime(2025, 1, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf-1", "Borrowed" },
                    { 16, "BC-016", 1, new DateTime(2025, 1, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf-2", "Available" },
                    { 17, "BC-017", 2, new DateTime(2025, 1, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf-3", "Available" },
                    { 18, "BC-018", 3, new DateTime(2025, 1, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf-4", "Borrowed" },
                    { 19, "BC-019", 4, new DateTime(2025, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf-5", "Available" },
                    { 20, "BC-020", 5, new DateTime(2025, 1, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Shelf-1", "Available" }
                });

            migrationBuilder.InsertData(
                table: "CartItems",
                columns: new[] { "CartItemID", "BookID", "CartID", "Quantity" },
                values: new object[,]
                {
                    { 1, 1, 1, 2 },
                    { 2, 2, 2, 3 },
                    { 3, 3, 3, 1 },
                    { 4, 4, 4, 2 },
                    { 5, 5, 5, 3 },
                    { 6, 1, 6, 1 },
                    { 7, 2, 7, 2 },
                    { 8, 3, 8, 3 },
                    { 9, 4, 9, 1 },
                    { 10, 5, 10, 2 },
                    { 11, 1, 11, 3 },
                    { 12, 2, 12, 1 },
                    { 13, 3, 13, 2 },
                    { 14, 4, 14, 3 },
                    { 15, 5, 15, 1 },
                    { 16, 1, 16, 2 },
                    { 17, 2, 17, 3 },
                    { 18, 3, 18, 1 },
                    { 19, 4, 19, 2 },
                    { 20, 5, 20, 3 }
                });

            migrationBuilder.InsertData(
                table: "BorrowCards",
                columns: new[] { "BorrowID", "BookID", "BorrowDate", "CardID", "CopyID", "DueDate", "ReturnDate", "Status" },
                values: new object[,]
                {
                    { 1, null, new DateTime(2025, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, new DateTime(2025, 3, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Borrowed" },
                    { 2, null, new DateTime(2025, 2, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 2, new DateTime(2025, 3, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 3, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Returned" },
                    { 3, null, new DateTime(2025, 2, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 3, new DateTime(2025, 3, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Borrowed" },
                    { 4, null, new DateTime(2025, 2, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 4, new DateTime(2025, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Returned" },
                    { 5, null, new DateTime(2025, 2, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 5, new DateTime(2025, 3, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Borrowed" },
                    { 6, null, new DateTime(2025, 2, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 6, new DateTime(2025, 3, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 3, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Returned" },
                    { 7, null, new DateTime(2025, 2, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, 7, new DateTime(2025, 3, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Borrowed" },
                    { 8, null, new DateTime(2025, 2, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, 8, new DateTime(2025, 3, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 3, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Returned" },
                    { 9, null, new DateTime(2025, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 9, 9, new DateTime(2025, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Borrowed" },
                    { 10, null, new DateTime(2025, 2, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 10, new DateTime(2025, 3, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 3, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Returned" },
                    { 11, null, new DateTime(2025, 2, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 11, new DateTime(2025, 3, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Borrowed" },
                    { 12, null, new DateTime(2025, 2, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 12, new DateTime(2025, 3, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 3, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Returned" },
                    { 13, null, new DateTime(2025, 2, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 13, new DateTime(2025, 3, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Borrowed" },
                    { 14, null, new DateTime(2025, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 14, new DateTime(2025, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Returned" },
                    { 15, null, new DateTime(2025, 2, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 15, new DateTime(2025, 3, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Borrowed" },
                    { 16, null, new DateTime(2025, 2, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 16, new DateTime(2025, 3, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 3, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Returned" },
                    { 17, null, new DateTime(2025, 2, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 17, new DateTime(2025, 3, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Borrowed" },
                    { 18, null, new DateTime(2025, 2, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 18, 18, new DateTime(2025, 3, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 3, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Returned" },
                    { 19, null, new DateTime(2025, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 19, 19, new DateTime(2025, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Borrowed" },
                    { 20, null, new DateTime(2025, 2, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 20, 20, new DateTime(2025, 3, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 3, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Returned" }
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
                name: "IX_UserAccounts_RoleID",
                table: "UserAccounts",
                column: "RoleID");

            migrationBuilder.CreateIndex(
                name: "IX_UserAccounts_UserId",
                table: "UserAccounts",
                column: "UserId",
                unique: true);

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
                name: "UserAccounts");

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
