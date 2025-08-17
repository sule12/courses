using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Courses.Migrations
{
    /// <inheritdoc />
    public partial class first_migration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Courses",
                columns: table => new
                {
                    CourseId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Instructor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RoomNumber = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses", x => x.CourseId);
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    StudentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CourseId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.StudentId);
                    table.ForeignKey(
                        name: "FK_Students_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "CourseId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "CourseId", "Instructor", "Name", "RoomNumber", "StartDate" },
                values: new object[,]
                {
                    { 1, "Bogart", "Humphrey", "4B11", new DateTime(2025, 3, 18, 2, 0, 42, 849, DateTimeKind.Utc).AddTicks(7098) },
                    { 2, "Bergman", "Ingrid", "2B11", new DateTime(2025, 3, 18, 2, 0, 42, 849, DateTimeKind.Utc).AddTicks(7105) },
                    { 3, "Reeves", "Keanu", "3B11", new DateTime(2025, 3, 18, 2, 0, 42, 849, DateTimeKind.Utc).AddTicks(7106) },
                    { 4, "Moss", "Carrie-Anne", "5B11", new DateTime(2025, 3, 18, 2, 0, 42, 849, DateTimeKind.Utc).AddTicks(7108) },
                    { 5, "Travolta", "John", "6B11", new DateTime(2025, 3, 18, 2, 0, 42, 849, DateTimeKind.Utc).AddTicks(7109) },
                    { 6, "Thurman", "Uma", "7B11", new DateTime(2025, 3, 18, 2, 0, 42, 849, DateTimeKind.Utc).AddTicks(7111) }
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "StudentId", "CourseId", "Email", "Status", "StudentName" },
                values: new object[,]
                {
                    { 1, 1, "suleiman@gmail.com", "ConfirmationMessageNotSent", "Suleiman" },
                    { 2, 2, "mohammed@gmail.com", "ConfirmationMessageNotSent", "Mohammed" },
                    { 3, 3, "bashiru@gmail.com", "ConfirmationMessageNotSent", "Bashiru" },
                    { 4, 4, "ibrahim@gmail.com", "ConfirmationMessageNotSent", "Ibrahim" },
                    { 5, 5, "alonge@gmail.com", "ConfirmationMessageNotSent", "Alonge" },
                    { 6, 6, "busoye@gmail.com", "ConfirmationMessageNotSent", "Busoye" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Students_CourseId",
                table: "Students",
                column: "CourseId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Students");

            migrationBuilder.DropTable(
                name: "Courses");
        }
    }
}
