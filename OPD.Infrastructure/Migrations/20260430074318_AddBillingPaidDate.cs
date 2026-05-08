using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OPD.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddBillingPaidDate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "PaidDate",
                table: "Billings",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Timeslot",
                table: "Appointments",
                type: "int",
                nullable: false,
                defaultValue: 3,
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 1);

            migrationBuilder.UpdateData(
                table: "Billings",
                keyColumn: "BillingId",
                keyValue: 1,
                column: "PaidDate",
                value: null);

            migrationBuilder.UpdateData(
                table: "Billings",
                keyColumn: "BillingId",
                keyValue: 2,
                column: "PaidDate",
                value: null);

            migrationBuilder.UpdateData(
                table: "Billings",
                keyColumn: "BillingId",
                keyValue: 3,
                column: "PaidDate",
                value: null);

            migrationBuilder.UpdateData(
                table: "Billings",
                keyColumn: "BillingId",
                keyValue: 4,
                column: "PaidDate",
                value: null);

            migrationBuilder.UpdateData(
                table: "Billings",
                keyColumn: "BillingId",
                keyValue: 5,
                column: "PaidDate",
                value: null);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PaidDate",
                table: "Billings");

            migrationBuilder.AlterColumn<int>(
                name: "Timeslot",
                table: "Appointments",
                type: "int",
                nullable: false,
                defaultValue: 1,
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 3);
        }
    }
}
