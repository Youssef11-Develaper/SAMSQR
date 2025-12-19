using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SAMSQR.Migrations
{
    /// <inheritdoc />
    public partial class eeditSession : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "AllowedLat",
                table: "Sessions",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "AllowedLng",
                table: "Sessions",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "AllowedRadius",
                table: "Sessions",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<string>(
                name: "CurrentToken",
                table: "Sessions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "TokenExpiry",
                table: "Sessions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AllowedLat",
                table: "Sessions");

            migrationBuilder.DropColumn(
                name: "AllowedLng",
                table: "Sessions");

            migrationBuilder.DropColumn(
                name: "AllowedRadius",
                table: "Sessions");

            migrationBuilder.DropColumn(
                name: "CurrentToken",
                table: "Sessions");

            migrationBuilder.DropColumn(
                name: "TokenExpiry",
                table: "Sessions");
        }
    }
}
