using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DrinksOrdering.Migrations
{
    /// <inheritdoc />
    public partial class EstablishmentAuthenticationUserRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EstablishmentId",
                table: "Products",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "EstablishmentId",
                table: "Orders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "EstablishmentId",
                table: "CustomerSessions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "EstablishmentId",
                table: "Categories",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Establishments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Establishments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EstablishmentId = table.Column<int>(type: "int", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NormalizedUsername = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Role = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Users_Establishments_EstablishmentId",
                        column: x => x.EstablishmentId,
                        principalTable: "Establishments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_EstablishmentId",
                table: "Products",
                column: "EstablishmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_EstablishmentId",
                table: "Orders",
                column: "EstablishmentId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerSessions_EstablishmentId",
                table: "CustomerSessions",
                column: "EstablishmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_EstablishmentId",
                table: "Categories",
                column: "EstablishmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_EstablishmentId_NormalizedUsername",
                table: "Users",
                columns: new[] { "EstablishmentId", "NormalizedUsername" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Categories_Establishments_EstablishmentId",
                table: "Categories",
                column: "EstablishmentId",
                principalTable: "Establishments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerSessions_Establishments_EstablishmentId",
                table: "CustomerSessions",
                column: "EstablishmentId",
                principalTable: "Establishments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Establishments_EstablishmentId",
                table: "Orders",
                column: "EstablishmentId",
                principalTable: "Establishments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Establishments_EstablishmentId",
                table: "Products",
                column: "EstablishmentId",
                principalTable: "Establishments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Categories_Establishments_EstablishmentId",
                table: "Categories");

            migrationBuilder.DropForeignKey(
                name: "FK_CustomerSessions_Establishments_EstablishmentId",
                table: "CustomerSessions");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Establishments_EstablishmentId",
                table: "Orders");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_Establishments_EstablishmentId",
                table: "Products");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Establishments");

            migrationBuilder.DropIndex(
                name: "IX_Products_EstablishmentId",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Orders_EstablishmentId",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_CustomerSessions_EstablishmentId",
                table: "CustomerSessions");

            migrationBuilder.DropIndex(
                name: "IX_Categories_EstablishmentId",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "EstablishmentId",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "EstablishmentId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "EstablishmentId",
                table: "CustomerSessions");

            migrationBuilder.DropColumn(
                name: "EstablishmentId",
                table: "Categories");
        }
    }
}
