using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class Init2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CalculatedAmount",
                table: "WorkEntries");

            migrationBuilder.AddColumn<double>(
                name: "Hours100",
                table: "WorkEntries",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "Hours150",
                table: "WorkEntries",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "Hours200",
                table: "WorkEntries",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<TimeSpan>(
                name: "StandardBreakTime",
                table: "WorkEntries",
                type: "time",
                nullable: false,
                defaultValue: new TimeSpan(0, 0, 0, 0, 0));

            migrationBuilder.AddColumn<TimeSpan>(
                name: "TotalBreakTime",
                table: "WorkEntries",
                type: "time",
                nullable: false,
                defaultValue: new TimeSpan(0, 0, 0, 0, 0));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Hours100",
                table: "WorkEntries");

            migrationBuilder.DropColumn(
                name: "Hours150",
                table: "WorkEntries");

            migrationBuilder.DropColumn(
                name: "Hours200",
                table: "WorkEntries");

            migrationBuilder.DropColumn(
                name: "StandardBreakTime",
                table: "WorkEntries");

            migrationBuilder.DropColumn(
                name: "TotalBreakTime",
                table: "WorkEntries");

            migrationBuilder.AddColumn<decimal>(
                name: "CalculatedAmount",
                table: "WorkEntries",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
