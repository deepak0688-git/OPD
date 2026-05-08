using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OPD.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAdminUserType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "Email", "FirstName", "LastName", "Password", "UserType" },
                values: new object[] { 6, "admin@opd.com", "System", "Admin", "Pass@1234", "Admin" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 6);
        }
    }
}
