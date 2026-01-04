using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IPS.Migrations
{
    /// <inheritdoc />
    public partial class AddNotesAndLinkToScheduleCourses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Notes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<string>(type: "varchar(255)", nullable: false, defaultValue: "Normal"),
                    Value = table.Column<string>(type: "varchar(255)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notes", x => x.Id);
                    table.CheckConstraint("CK_Notes_Type", "\"Type\" IN ('Normal','Warning')");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ScheduleCourses_NoteId",
                table: "ScheduleCourses",
                column: "NoteId");

            migrationBuilder.AddForeignKey(
                name: "FK_ScheduleCourses_Notes_NoteId",
                table: "ScheduleCourses",
                column: "NoteId",
                principalTable: "Notes",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ScheduleCourses_Notes_NoteId",
                table: "ScheduleCourses");

            migrationBuilder.DropTable(
                name: "Notes");

            migrationBuilder.DropIndex(
                name: "IX_ScheduleCourses_NoteId",
                table: "ScheduleCourses");
        }
    }
}
