using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WPF_SERVER.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate02 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BorrowCards_Books_BookID",
                table: "BorrowCards");

            migrationBuilder.DropIndex(
                name: "IX_BorrowCards_BookID",
                table: "BorrowCards");

            migrationBuilder.DropColumn(
                name: "BookID",
                table: "BorrowCards");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BookID",
                table: "BorrowCards",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "BorrowCards",
                keyColumn: "BorrowID",
                keyValue: 1,
                column: "BookID",
                value: null);

            migrationBuilder.UpdateData(
                table: "BorrowCards",
                keyColumn: "BorrowID",
                keyValue: 2,
                column: "BookID",
                value: null);

            migrationBuilder.UpdateData(
                table: "BorrowCards",
                keyColumn: "BorrowID",
                keyValue: 3,
                column: "BookID",
                value: null);

            migrationBuilder.UpdateData(
                table: "BorrowCards",
                keyColumn: "BorrowID",
                keyValue: 4,
                column: "BookID",
                value: null);

            migrationBuilder.UpdateData(
                table: "BorrowCards",
                keyColumn: "BorrowID",
                keyValue: 5,
                column: "BookID",
                value: null);

            migrationBuilder.UpdateData(
                table: "BorrowCards",
                keyColumn: "BorrowID",
                keyValue: 6,
                column: "BookID",
                value: null);

            migrationBuilder.UpdateData(
                table: "BorrowCards",
                keyColumn: "BorrowID",
                keyValue: 7,
                column: "BookID",
                value: null);

            migrationBuilder.UpdateData(
                table: "BorrowCards",
                keyColumn: "BorrowID",
                keyValue: 8,
                column: "BookID",
                value: null);

            migrationBuilder.UpdateData(
                table: "BorrowCards",
                keyColumn: "BorrowID",
                keyValue: 9,
                column: "BookID",
                value: null);

            migrationBuilder.UpdateData(
                table: "BorrowCards",
                keyColumn: "BorrowID",
                keyValue: 10,
                column: "BookID",
                value: null);

            migrationBuilder.UpdateData(
                table: "BorrowCards",
                keyColumn: "BorrowID",
                keyValue: 11,
                column: "BookID",
                value: null);

            migrationBuilder.UpdateData(
                table: "BorrowCards",
                keyColumn: "BorrowID",
                keyValue: 12,
                column: "BookID",
                value: null);

            migrationBuilder.UpdateData(
                table: "BorrowCards",
                keyColumn: "BorrowID",
                keyValue: 13,
                column: "BookID",
                value: null);

            migrationBuilder.UpdateData(
                table: "BorrowCards",
                keyColumn: "BorrowID",
                keyValue: 14,
                column: "BookID",
                value: null);

            migrationBuilder.UpdateData(
                table: "BorrowCards",
                keyColumn: "BorrowID",
                keyValue: 15,
                column: "BookID",
                value: null);

            migrationBuilder.UpdateData(
                table: "BorrowCards",
                keyColumn: "BorrowID",
                keyValue: 16,
                column: "BookID",
                value: null);

            migrationBuilder.UpdateData(
                table: "BorrowCards",
                keyColumn: "BorrowID",
                keyValue: 17,
                column: "BookID",
                value: null);

            migrationBuilder.UpdateData(
                table: "BorrowCards",
                keyColumn: "BorrowID",
                keyValue: 18,
                column: "BookID",
                value: null);

            migrationBuilder.UpdateData(
                table: "BorrowCards",
                keyColumn: "BorrowID",
                keyValue: 19,
                column: "BookID",
                value: null);

            migrationBuilder.UpdateData(
                table: "BorrowCards",
                keyColumn: "BorrowID",
                keyValue: 20,
                column: "BookID",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_BorrowCards_BookID",
                table: "BorrowCards",
                column: "BookID");

            migrationBuilder.AddForeignKey(
                name: "FK_BorrowCards_Books_BookID",
                table: "BorrowCards",
                column: "BookID",
                principalTable: "Books",
                principalColumn: "BookID");
        }
    }
}
