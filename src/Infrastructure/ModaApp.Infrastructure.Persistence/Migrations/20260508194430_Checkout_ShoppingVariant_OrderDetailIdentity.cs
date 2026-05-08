using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ModaApp.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Checkout_ShoppingVariant_OrderDetailIdentity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // PK و ستون‌های جدید با دادهٔ قدیمی ناسازگارند؛ برای مهاجرت تمیز، تراکنش‌های وابسته پاک می‌شوند.
            migrationBuilder.Sql(
                """
                DELETE FROM Payment;
                DELETE FROM OrderDetail;
                DELETE FROM [Order];
                DELETE FROM ShoppingItem;
                """);

            migrationBuilder.DropIndex(
                name: "IX_ShoppingItem_UserId",
                table: "ShoppingItem");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OrderDetail",
                table: "OrderDetail");

            migrationBuilder.AddColumn<int>(
                name: "ProductVariantId",
                table: "ShoppingItem",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "ShoppingItem",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "OrderDetail",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<int>(
                name: "ProductVariantId",
                table: "OrderDetail",
                type: "int",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrderDetail",
                table: "OrderDetail",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingItem_ProductVariantId",
                table: "ShoppingItem",
                column: "ProductVariantId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingItem_UserId_ProductVariantId",
                table: "ShoppingItem",
                columns: new[] { "UserId", "ProductVariantId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetail_OrderId",
                table: "OrderDetail",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetail_ProductVariantId",
                table: "OrderDetail",
                column: "ProductVariantId");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderDetail_ProductVariant_ProductVariantId",
                table: "OrderDetail",
                column: "ProductVariantId",
                principalTable: "ProductVariant",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingItem_ProductVariant_ProductVariantId",
                table: "ShoppingItem",
                column: "ProductVariantId",
                principalTable: "ProductVariant",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderDetail_ProductVariant_ProductVariantId",
                table: "OrderDetail");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingItem_ProductVariant_ProductVariantId",
                table: "ShoppingItem");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingItem_ProductVariantId",
                table: "ShoppingItem");

            migrationBuilder.DropIndex(
                name: "IX_ShoppingItem_UserId_ProductVariantId",
                table: "ShoppingItem");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OrderDetail",
                table: "OrderDetail");

            migrationBuilder.DropIndex(
                name: "IX_OrderDetail_OrderId",
                table: "OrderDetail");

            migrationBuilder.DropIndex(
                name: "IX_OrderDetail_ProductVariantId",
                table: "OrderDetail");

            migrationBuilder.DropColumn(
                name: "ProductVariantId",
                table: "ShoppingItem");

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "ShoppingItem");

            migrationBuilder.DropColumn(
                name: "ProductVariantId",
                table: "OrderDetail");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "OrderDetail",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrderDetail",
                table: "OrderDetail",
                columns: new[] { "OrderId", "ProductId" });

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingItem_UserId",
                table: "ShoppingItem",
                column: "UserId");
        }
    }
}
