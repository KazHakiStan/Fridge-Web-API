using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fridge_Web_API.Migrations
{
    /// <inheritdoc />
    public partial class NamingFixes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FridgeProducts_Products_productId",
                table: "FridgeProducts");

            migrationBuilder.RenameColumn(
                name: "DefaulQuantity",
                table: "Products",
                newName: "DefaultQuantity");

            migrationBuilder.RenameColumn(
                name: "productId",
                table: "FridgeProducts",
                newName: "ProductId");

            migrationBuilder.RenameIndex(
                name: "IX_FridgeProducts_productId",
                table: "FridgeProducts",
                newName: "IX_FridgeProducts_ProductId");

            migrationBuilder.AddForeignKey(
                name: "FK_FridgeProducts_Products_ProductId",
                table: "FridgeProducts",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FridgeProducts_Products_ProductId",
                table: "FridgeProducts");

            migrationBuilder.RenameColumn(
                name: "DefaultQuantity",
                table: "Products",
                newName: "DefaulQuantity");

            migrationBuilder.RenameColumn(
                name: "ProductId",
                table: "FridgeProducts",
                newName: "productId");

            migrationBuilder.RenameIndex(
                name: "IX_FridgeProducts_ProductId",
                table: "FridgeProducts",
                newName: "IX_FridgeProducts_productId");

            migrationBuilder.AddForeignKey(
                name: "FK_FridgeProducts_Products_productId",
                table: "FridgeProducts",
                column: "productId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
