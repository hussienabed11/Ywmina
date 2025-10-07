using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ywmina.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addMeetCompany : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MeetingDate",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "MeetingLink",
                table: "Companies");
        }
    }
}
