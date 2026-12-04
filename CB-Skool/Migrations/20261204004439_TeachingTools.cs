using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CB_Skool.Migrations
{
    /// <inheritdoc />
    public partial class TeachingTools : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "NotifiedUtc",
                table: "WorkItems",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CourseId",
                table: "CalendarEvents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastReminderFor",
                table: "CalendarEvents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReminderMinutes",
                table: "CalendarEvents",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "CourseReportSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CourseId = table.Column<int>(type: "int", nullable: false),
                    DayOfWeek = table.Column<int>(type: "int", nullable: false),
                    MinutesAfterMidnight = table.Column<int>(type: "int", nullable: false),
                    AutoSend = table.Column<bool>(type: "bit", nullable: false),
                    LastPreparedWeek = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseReportSettings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CourseReportSettings_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EventAttendances",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EventId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    OccurrenceUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Present = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventAttendances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EventAttendances_CalendarEvents_EventId",
                        column: x => x.EventId,
                        principalTable: "CalendarEvents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CourseReportSettings_CourseId",
                table: "CourseReportSettings",
                column: "CourseId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EventAttendances_EventId_UserId_OccurrenceUtc",
                table: "EventAttendances",
                columns: new[] { "EventId", "UserId", "OccurrenceUtc" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CourseReportSettings");

            migrationBuilder.DropTable(
                name: "EventAttendances");

            migrationBuilder.DropColumn(
                name: "NotifiedUtc",
                table: "WorkItems");

            migrationBuilder.DropColumn(
                name: "CourseId",
                table: "CalendarEvents");

            migrationBuilder.DropColumn(
                name: "LastReminderFor",
                table: "CalendarEvents");

            migrationBuilder.DropColumn(
                name: "ReminderMinutes",
                table: "CalendarEvents");
        }
    }
}
