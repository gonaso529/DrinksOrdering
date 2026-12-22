using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DrinksOrdering.Migrations
{
    /// <inheritdoc />
    public partial class AddOrderClientRequestId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Orders_CustomerSessionId",
                table: "Orders");

            migrationBuilder.AddColumn<Guid>(
                name: "ClientRequestId",
                table: "Orders",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerSessionId_ClientRequestId",
                table: "Orders",
                columns: new[] { "CustomerSessionId", "ClientRequestId" },
                unique: true,
                filter: "[ClientRequestId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Orders_CustomerSessionId_ClientRequestId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "ClientRequestId",
                table: "Orders");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerSessionId",
                table: "Orders",
                column: "CustomerSessionId");
        }
    }
}
