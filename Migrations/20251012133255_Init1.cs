using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class Init1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SalaryScaleEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ScaleCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Step = table.Column<int>(type: "int", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    WeeklySalary = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FourWeeklySalary = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MonthlySalary = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    HourlyWage100 = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    HourlyWage130 = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    HourlyWage150 = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalaryScaleEntries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HourlyWage = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RefreshToken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RefreshTokenExpiryTime = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TruckStaySegments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SegmentType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DepartureBefore17 = table.Column<bool>(type: "bit", nullable: false),
                    ArrivalAfter12 = table.Column<bool>(type: "bit", nullable: false),
                    GeneralHours = table.Column<double>(type: "float", nullable: false),
                    EveningHours = table.Column<double>(type: "float", nullable: false),
                    NightHours = table.Column<double>(type: "float", nullable: false),
                    GeneralToeslag = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    EveningToeslag = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NightToeslag = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FixedToeslag = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalToeslag = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TruckStaySegments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TruckStaySegments_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WorkEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StartTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    EndTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    ExtraBreakTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    NetHours = table.Column<double>(type: "float", nullable: false),
                    CalculatedAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsHoliday = table.Column<bool>(type: "bit", nullable: false),
                    DayType = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkEntries_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WorkInfos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ScaleCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Step = table.Column<int>(type: "int", nullable: false),
                    WeeklyDays = table.Column<int>(type: "int", nullable: false),
                    DailyHours = table.Column<double>(type: "float", nullable: false),
                    DailyTravelCost = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkInfos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkInfos_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ExtraDeductions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkInfoId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExtraDeductions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExtraDeductions_WorkInfos_WorkInfoId",
                        column: x => x.WorkInfoId,
                        principalTable: "WorkInfos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ExtraDeductions_WorkInfoId",
                table: "ExtraDeductions",
                column: "WorkInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_TruckStaySegments_UserId",
                table: "TruckStaySegments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkEntries_UserId",
                table: "WorkEntries",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkInfos_UserId",
                table: "WorkInfos",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ExtraDeductions");

            migrationBuilder.DropTable(
                name: "SalaryScaleEntries");

            migrationBuilder.DropTable(
                name: "TruckStaySegments");

            migrationBuilder.DropTable(
                name: "WorkEntries");

            migrationBuilder.DropTable(
                name: "WorkInfos");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
