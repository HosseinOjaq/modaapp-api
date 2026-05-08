using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ModaApp.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DiscountProductSizeColorScope : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Discount_Target_Product_Active",
                table: "Discount");

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "Discount",
                type: "bit",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AddColumn<int>(
                name: "ProductColorId",
                table: "Discount",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProductSizeId",
                table: "Discount",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Discount_ProductColorId",
                table: "Discount",
                column: "ProductColorId");

            migrationBuilder.CreateIndex(
                name: "IX_Discount_ProductSizeId",
                table: "Discount",
                column: "ProductSizeId");

            migrationBuilder.CreateIndex(
                name: "IX_Discount_Target_Product_Size_Color_Active",
                table: "Discount",
                columns: new[] { "TargetType", "ProductId", "ProductSizeId", "ProductColorId", "IsActive" });

            migrationBuilder.AddForeignKey(
                name: "FK_Discount_ProductColor_ProductColorId",
                table: "Discount",
                column: "ProductColorId",
                principalTable: "ProductColor",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Discount_ProductSize_ProductSizeId",
                table: "Discount",
                column: "ProductSizeId",
                principalTable: "ProductSize",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Discount_ProductColor_ProductColorId",
                table: "Discount");

            migrationBuilder.DropForeignKey(
                name: "FK_Discount_ProductSize_ProductSizeId",
                table: "Discount");

            migrationBuilder.DropIndex(
                name: "IX_Discount_ProductColorId",
                table: "Discount");

            migrationBuilder.DropIndex(
                name: "IX_Discount_ProductSizeId",
                table: "Discount");

            migrationBuilder.DropIndex(
                name: "IX_Discount_Target_Product_Size_Color_Active",
                table: "Discount");

            migrationBuilder.DropColumn(
                name: "ProductColorId",
                table: "Discount");

            migrationBuilder.DropColumn(
                name: "ProductSizeId",
                table: "Discount");

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "Discount",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: true);

            migrationBuilder.CreateIndex(
                name: "IX_Discount_Target_Product_Active",
                table: "Discount",
                columns: new[] { "TargetType", "ProductId", "IsActive" });
        }
    }
}
