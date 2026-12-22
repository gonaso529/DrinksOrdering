using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DrinksOrdering.Migrations
{
    /// <inheritdoc />
    public partial class AddDatabaseConstraintsAndIndexes1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Orders_CustomerSessionId",
                table: "Orders");

            migrationBuilder.AlterColumn<Guid>(
                name: "PublicId",
                table: "Orders",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldDefaultValueSql: "NEWID()");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Guid>(
                name: "PublicId",
                table: "Orders",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()",
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerSessionId",
                table: "Orders",
                column: "CustomerSessionId");
        }
    }
}
