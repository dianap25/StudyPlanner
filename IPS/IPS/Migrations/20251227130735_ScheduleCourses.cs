using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IPS.Migrations
{
    /// <inheritdoc />
    public partial class ScheduleCourses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Schedules_AspNetUsers_UserId",
                table: "Schedules");

            migrationBuilder.DropIndex(
                name: "IX_Users_UserAuthId",
                table: "Users");

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                table: "Schedules",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.CreateTable(
                name: "ScheduleCourses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ScheduleId = table.Column<int>(type: "int", nullable: false),
                    CourseId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CourseGroupId = table.Column<int>(type: "int", nullable: true),
                    NoteId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScheduleCourses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScheduleCourses_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ScheduleCourses_Schedules_ScheduleId",
                        column: x => x.ScheduleId,
                        principalTable: "Schedules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "LocalizedName",
                columns: new[] { "Id", "En", "Pl" },
                values: new object[,]
                {
                    { 10, "Computer Architecture", "Architektura komputerów" },
                    { 11, "Calculus", "Analiza matematyczna" }
                });

            migrationBuilder.InsertData(
                table: "Terms",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 5, "2025Z" },
                    { 6, "2025L" }
                });

            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Id", "Active", "ECTS", "FacultyId", "NameId" },
                values: new object[,]
                {
                    { "CS101", true, 6f, "1", 10 },
                    { "CS102", true, 5f, "1", 11 }
                });

            migrationBuilder.InsertData(
                table: "CourseTerms",
                columns: new[] { "CourseId", "TermId" },
                values: new object[,]
                {
                    { "CS101", 5 },
                    { "CS102", 5 },
                    { "CS102", 6 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Users_UserAuthId",
                table: "Users",
                column: "UserAuthId",
                unique: true,
                filter: "[UserAuthId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ScheduleCourses_CourseId",
                table: "ScheduleCourses",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_ScheduleCourses_ScheduleId",
                table: "ScheduleCourses",
                column: "ScheduleId");

            migrationBuilder.AddForeignKey(
                name: "FK_Schedules_Users_UserId",
                table: "Schedules",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Schedules_Users_UserId",
                table: "Schedules");

            migrationBuilder.DropTable(
                name: "ScheduleCourses");

            migrationBuilder.DropIndex(
                name: "IX_Users_UserAuthId",
                table: "Users");

            migrationBuilder.DeleteData(
                table: "CourseTerms",
                keyColumns: new[] { "CourseId", "TermId" },
                keyValues: new object[] { "CS101", 5 });

            migrationBuilder.DeleteData(
                table: "CourseTerms",
                keyColumns: new[] { "CourseId", "TermId" },
                keyValues: new object[] { "CS102", 5 });

            migrationBuilder.DeleteData(
                table: "CourseTerms",
                keyColumns: new[] { "CourseId", "TermId" },
                keyValues: new object[] { "CS102", 6 });

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: "CS101");

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: "CS102");

            migrationBuilder.DeleteData(
                table: "Terms",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Terms",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "LocalizedName",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "LocalizedName",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "Schedules",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_Users_UserAuthId",
                table: "Users",
                column: "UserAuthId");

            migrationBuilder.AddForeignKey(
                name: "FK_Schedules_AspNetUsers_UserId",
                table: "Schedules",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
