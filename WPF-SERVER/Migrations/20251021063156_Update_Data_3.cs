using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WPF_SERVER.Migrations
{
    /// <inheritdoc />
    public partial class Update_Data_3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryID",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryID",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryID",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryID",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryID",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryID",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryID",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryID",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryID",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryID",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryID",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryID",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryID",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryID",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryID",
                keyValue: 20);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookID",
                keyValue: 3,
                column: "CategoryID",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookID",
                keyValue: 4,
                column: "CategoryID",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookID",
                keyValue: 5,
                column: "CategoryID",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryID",
                keyValue: 1,
                column: "CategoryName",
                value: "Tiểu thuyết");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryID",
                keyValue: 2,
                columns: new[] { "CategoryName", "ImagePath" },
                values: new object[] { "Lập trình", "Static/img/category/Laptrinh.jpg" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookID",
                keyValue: 3,
                column: "CategoryID",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookID",
                keyValue: 4,
                column: "CategoryID",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookID",
                keyValue: 5,
                column: "CategoryID",
                value: 4);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryID",
                keyValue: 1,
                column: "CategoryName",
                value: "Category 1");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryID",
                keyValue: 2,
                columns: new[] { "CategoryName", "ImagePath" },
                values: new object[] { "Category 2", "Static/img/category/Tieuthuyet.jpg" });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryID", "CategoryName", "ImagePath" },
                values: new object[,]
                {
                    { 3, "Category 3", "Static/img/category/Tieuthuyet.jpg" },
                    { 4, "Category 4", "Static/img/category/Tieuthuyet.jpg" },
                    { 5, "Category 5", "Static/img/category/Tieuthuyet.jpg" },
                    { 6, "Category 6", "Static/img/category/Tieuthuyet.jpg" },
                    { 7, "Category 7", "Static/img/category/Tieuthuyet.jpg" },
                    { 8, "Category 8", "Static/img/category/Tieuthuyet.jpg" },
                    { 9, "Category 9", "Static/img/category/Tieuthuyet.jpg" },
                    { 10, "Category 10", "Static/img/category/Tieuthuyet.jpg" },
                    { 11, "Category 11", "Static/img/category/Tieuthuyet.jpg" },
                    { 12, "Category 12", "Static/img/category/Tieuthuyet.jpg" },
                    { 13, "Category 13", "Static/img/category/Tieuthuyet.jpg" },
                    { 14, "Category 14", "Static/img/category/Tieuthuyet.jpg" },
                    { 15, "Category 15", "Static/img/category/Tieuthuyet.jpg" },
                    { 16, "Category 16", "Static/img/category/Tieuthuyet.jpg" },
                    { 17, "Category 17", "Static/img/category/Tieuthuyet.jpg" },
                    { 18, "Category 18", "Static/img/category/Tieuthuyet.jpg" },
                    { 19, "Category 19", "Static/img/category/Tieuthuyet.jpg" },
                    { 20, "Category 20", "Static/img/category/Tieuthuyet.jpg" }
                });
        }
    }
}
