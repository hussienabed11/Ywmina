using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ywmina.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCompanyAgentRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CompanyId",
                table: "AgentProfiles",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AgentProfiles_CompanyId",
                table: "AgentProfiles",
                column: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_AgentProfiles_Companies_CompanyId",
                table: "AgentProfiles",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AgentProfiles_Companies_CompanyId",
                table: "AgentProfiles");

            migrationBuilder.DropIndex(
                name: "IX_AgentProfiles_CompanyId",
                table: "AgentProfiles");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "AgentProfiles");
        }
    }
}
