using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SAMSQR.Migrations
{
    /// <inheritdoc />
    public partial class update4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Classes_Departments_DepartmentID",
                table: "Classes");

            migrationBuilder.DropIndex(
                name: "IX_Classes_DepartmentID",
                table: "Classes");

            migrationBuilder.DropColumn(
                name: "DepartmentID",
                table: "Classes");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DepartmentID",
                table: "Classes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Classes_DepartmentID",
                table: "Classes",
                column: "DepartmentID");

            migrationBuilder.AddForeignKey(
                name: "FK_Classes_Departments_DepartmentID",
                table: "Classes",
                column: "DepartmentID",
                principalTable: "Departments",
                principalColumn: "DepartmentId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
