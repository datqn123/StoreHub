using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Managament.Migrations
{
    /// <inheritdoc />
    public partial class UpdateProduct : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_products_StoreId",
                table: "products",
                column: "StoreId");

            migrationBuilder.AddForeignKey(
                name: "FK_products_storeDetails_StoreId",
                table: "products",
                column: "StoreId",
                principalTable: "storeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_products_storeDetails_StoreId",
                table: "products");

            migrationBuilder.DropIndex(
                name: "IX_products_StoreId",
                table: "products");
        }
    }
}
