using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DrinksOrdering.Migrations
{
    /// <inheritdoc />
    public partial class ConfigureCascadeDeleteRules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_CustomerSessions_CustomerSessionId",
                table: "Orders");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_CustomerSessions_CustomerSessionId",
                table: "Orders",
                column: "CustomerSessionId",
                principalTable: "CustomerSessions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_CustomerSessions_CustomerSessionId",
                table: "Orders");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_CustomerSessions_CustomerSessionId",
                table: "Orders",
                column: "CustomerSessionId",
                principalTable: "CustomerSessions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
