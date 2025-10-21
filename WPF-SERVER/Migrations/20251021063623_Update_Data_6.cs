using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WPF_SERVER.Migrations
{
    /// <inheritdoc />
    public partial class Update_Data_6 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookID",
                keyValue: 1,
                column: "ImagePath",
                value: "Static/img/book/DNT.png");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "BookID",
                keyValue: 1,
                column: "ImagePath",
                value: "Static/img/book/DNT.jpg");
        }
    }
}
