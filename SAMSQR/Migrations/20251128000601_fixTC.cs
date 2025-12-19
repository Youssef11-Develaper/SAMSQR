using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SAMSQR.Migrations
{
    /// <inheritdoc />
    public partial class fixTC : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Id",
                table: "TeacherCourse");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "TeacherCourse",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
