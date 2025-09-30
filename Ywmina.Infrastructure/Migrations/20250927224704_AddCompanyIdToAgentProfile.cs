using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ywmina.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCompanyIdToAgentProfile : Migration
    {
        /// <inheritdoc />
        // في ملف Migration
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CompanyName",
                table: "AspNetUsers");

            migrationBuilder.AddColumn<string>(
                name: "CompanyId",
                table: "AgentProfiles",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AgentProfiles_CompanyId",
                table: "AgentProfiles",
                column: "CompanyId");

            // ❌ غير SET NULL إلى NO ACTION
            migrationBuilder.AddForeignKey(
                name: "FK_AgentProfiles_Companies_CompanyId",
                table: "AgentProfiles",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict); // ← غيرها لـ Restrict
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

            migrationBuilder.AddColumn<string>(
                name: "CompanyName",
                table: "AspNetUsers",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }
    }
}
