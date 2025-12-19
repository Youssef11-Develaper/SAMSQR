using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SAMSQR.Migrations
{
    /// <inheritdoc />
    public partial class update3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "classId",
                table: "Students",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "classId",
                table: "Courses",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Students_classId",
                table: "Students",
                column: "classId");

            migrationBuilder.CreateIndex(
                name: "IX_Courses_classId",
                table: "Courses",
                column: "classId");

            migrationBuilder.AddForeignKey(
                name: "FK_Courses_Classes_classId",
                table: "Courses",
                column: "classId",
                principalTable: "Classes",
                principalColumn: "ClassId");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Classes_classId",
                table: "Students",
                column: "classId",
                principalTable: "Classes",
                principalColumn: "ClassId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Courses_Classes_classId",
                table: "Courses");

            migrationBuilder.DropForeignKey(
                name: "FK_Students_Classes_classId",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_Students_classId",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_Courses_classId",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "classId",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "classId",
                table: "Courses");
        }
    }
}
