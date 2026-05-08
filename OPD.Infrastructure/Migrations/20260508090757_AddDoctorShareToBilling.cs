using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OPD.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDoctorShareToBilling : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "DoctorShare",
                table: "Billings",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.UpdateData(
                table: "Billings",
                keyColumn: "BillingId",
                keyValue: 1,
                column: "DoctorShare",
                value: 0m);

            migrationBuilder.UpdateData(
                table: "Billings",
                keyColumn: "BillingId",
                keyValue: 2,
                column: "DoctorShare",
                value: 0m);

            migrationBuilder.UpdateData(
                table: "Billings",
                keyColumn: "BillingId",
                keyValue: 3,
                column: "DoctorShare",
                value: 0m);

            migrationBuilder.UpdateData(
                table: "Billings",
                keyColumn: "BillingId",
                keyValue: 4,
                column: "DoctorShare",
                value: 0m);

            migrationBuilder.UpdateData(
                table: "Billings",
                keyColumn: "BillingId",
                keyValue: 5,
                column: "DoctorShare",
                value: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DoctorShare",
                table: "Billings");
        }
    }
}
