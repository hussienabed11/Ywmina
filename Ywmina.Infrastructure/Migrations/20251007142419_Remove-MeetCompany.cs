using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ywmina.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveMeetCompany : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MeetingDate",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "MeetingLink",
                table: "Companies");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "MeetingDate",
                table: "Companies",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MeetingLink",
                table: "Companies",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
