using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ywmina.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class editcompagent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OwnerFullName",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "OwnerPhone",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "AgentProfiles");

            migrationBuilder.DropColumn(
                name: "InstitutionURL",
                table: "AgentProfiles");

            migrationBuilder.AddColumn<int>(
                name: "EndYears",
                table: "AgentProfiles",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "JopStatus",
                table: "AgentProfiles",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EndYears",
                table: "AgentProfiles");

            migrationBuilder.DropColumn(
                name: "JopStatus",
                table: "AgentProfiles");

            migrationBuilder.AddColumn<string>(
                name: "OwnerFullName",
                table: "Companies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OwnerPhone",
                table: "Companies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EndDate",
                table: "AgentProfiles",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InstitutionURL",
                table: "AgentProfiles",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
