using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ywmina.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCompanyRequestFK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CompanyId",
                table: "CompanyRequests",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CompanyRequests_CompanyId",
                table: "CompanyRequests",
                column: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyRequests_Companies_CompanyId",
                table: "CompanyRequests",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CompanyRequests_Companies_CompanyId",
                table: "CompanyRequests");

            migrationBuilder.DropIndex(
                name: "IX_CompanyRequests_CompanyId",
                table: "CompanyRequests");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "CompanyRequests");
        }
    }
}
