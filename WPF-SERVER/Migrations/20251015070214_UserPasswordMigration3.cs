using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WPF_SERVER.Migrations
{
    /// <inheritdoc />
    public partial class UserPasswordMigration3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserAccount_Roles_RoleID",
                table: "UserAccount");

            migrationBuilder.DropForeignKey(
                name: "FK_UserAccount_Users_UserId",
                table: "UserAccount");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserAccount",
                table: "UserAccount");

            migrationBuilder.RenameTable(
                name: "UserAccount",
                newName: "UserAccounts");

            migrationBuilder.RenameIndex(
                name: "IX_UserAccount_UserId",
                table: "UserAccounts",
                newName: "IX_UserAccounts_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_UserAccount_RoleID",
                table: "UserAccounts",
                newName: "IX_UserAccounts_RoleID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserAccounts",
                table: "UserAccounts",
                column: "Id");

            migrationBuilder.InsertData(
                table: "UserAccounts",
                columns: new[] { "Id", "Password", "RoleID", "UserId", "UserName" },
                values: new object[,]
                {
                    { 1, "123456", 1, 1, "admin" },
                    { 2, "password", 2, 2, "user" }
                });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserID",
                keyValue: 1,
                column: "RoleID",
                value: null);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserID",
                keyValue: 2,
                column: "RoleID",
                value: null);

            migrationBuilder.AddForeignKey(
                name: "FK_UserAccounts_Roles_RoleID",
                table: "UserAccounts",
                column: "RoleID",
                principalTable: "Roles",
                principalColumn: "RoleID",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_UserAccounts_Users_UserId",
                table: "UserAccounts",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserAccounts_Roles_RoleID",
                table: "UserAccounts");

            migrationBuilder.DropForeignKey(
                name: "FK_UserAccounts_Users_UserId",
                table: "UserAccounts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserAccounts",
                table: "UserAccounts");

            migrationBuilder.DeleteData(
                table: "UserAccounts",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "UserAccounts",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.RenameTable(
                name: "UserAccounts",
                newName: "UserAccount");

            migrationBuilder.RenameIndex(
                name: "IX_UserAccounts_UserId",
                table: "UserAccount",
                newName: "IX_UserAccount_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_UserAccounts_RoleID",
                table: "UserAccount",
                newName: "IX_UserAccount_RoleID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserAccount",
                table: "UserAccount",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserID",
                keyValue: 1,
                column: "RoleID",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserID",
                keyValue: 2,
                column: "RoleID",
                value: 2);

            migrationBuilder.AddForeignKey(
                name: "FK_UserAccount_Roles_RoleID",
                table: "UserAccount",
                column: "RoleID",
                principalTable: "Roles",
                principalColumn: "RoleID",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_UserAccount_Users_UserId",
                table: "UserAccount",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
