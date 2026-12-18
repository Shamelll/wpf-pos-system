using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PosSystem.Api.Migrations
{
    /// <inheritdoc />
    public partial class FixSaleItemForeignKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SaleItems_Sales_SaleEntityId",
                table: "SaleItems");

            migrationBuilder.DropIndex(
                name: "IX_SaleItems_SaleEntityId",
                table: "SaleItems");

            migrationBuilder.DropColumn(
                name: "SaleEntityId",
                table: "SaleItems");

            migrationBuilder.CreateIndex(
                name: "IX_SaleItems_SaleId",
                table: "SaleItems",
                column: "SaleId");

            migrationBuilder.AddForeignKey(
                name: "FK_SaleItems_Sales_SaleId",
                table: "SaleItems",
                column: "SaleId",
                principalTable: "Sales",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SaleItems_Sales_SaleId",
                table: "SaleItems");

            migrationBuilder.DropIndex(
                name: "IX_SaleItems_SaleId",
                table: "SaleItems");

            migrationBuilder.AddColumn<int>(
                name: "SaleEntityId",
                table: "SaleItems",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SaleItems_SaleEntityId",
                table: "SaleItems",
                column: "SaleEntityId");

            migrationBuilder.AddForeignKey(
                name: "FK_SaleItems_Sales_SaleEntityId",
                table: "SaleItems",
                column: "SaleEntityId",
                principalTable: "Sales",
                principalColumn: "Id");
        }
    }
}
