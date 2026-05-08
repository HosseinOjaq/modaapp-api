using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ModaApp.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RefactorDiscountTargets_RemoveProductDiscountFk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Product_Discount_DiscountId",
                table: "Product");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductLike_Product_ProductId1",
                table: "ProductLike");

            migrationBuilder.DropIndex(
                name: "IX_ProductLike_ProductId1",
                table: "ProductLike");

            migrationBuilder.DropIndex(
                name: "IX_Product_DiscountId",
                table: "Product");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Discount_Amount",
                table: "Discount");

            migrationBuilder.DropColumn(
                name: "ProductId1",
                table: "ProductLike");

            migrationBuilder.DropColumn(
                name: "DiscountId",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "Amount",
                table: "Discount");

            migrationBuilder.DropColumn(
                name: "Percent",
                table: "Discount");

            migrationBuilder.RenameColumn(
                name: "title",
                table: "ProductSize",
                newName: "Title");

            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "Discount",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Discount",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<decimal>(
                name: "MaxDiscountAmount",
                table: "Discount",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "MinDiscountAmount",
                table: "Discount",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProductId",
                table: "Discount",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "TargetType",
                table: "Discount",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "Discount",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Value",
                table: "Discount",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<byte>(
                name: "ValueType",
                table: "Discount",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.CreateIndex(
                name: "IX_Discount_CategoryId",
                table: "Discount",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Discount_ProductId",
                table: "Discount",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Discount_Target_Category_Active",
                table: "Discount",
                columns: new[] { "TargetType", "CategoryId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_Discount_Target_Product_Active",
                table: "Discount",
                columns: new[] { "TargetType", "ProductId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_Discount_Target_User_Active",
                table: "Discount",
                columns: new[] { "TargetType", "UserId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_Discount_UserId",
                table: "Discount",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Discount_Categories_CategoryId",
                table: "Discount",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Discount_Product_ProductId",
                table: "Discount",
                column: "ProductId",
                principalTable: "Product",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Discount_User_UserId",
                table: "Discount",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.Sql("DELETE FROM [Discount];");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Discount_Categories_CategoryId",
                table: "Discount");

            migrationBuilder.DropForeignKey(
                name: "FK_Discount_Product_ProductId",
                table: "Discount");

            migrationBuilder.DropForeignKey(
                name: "FK_Discount_User_UserId",
                table: "Discount");

            migrationBuilder.DropIndex(
                name: "IX_Discount_CategoryId",
                table: "Discount");

            migrationBuilder.DropIndex(
                name: "IX_Discount_ProductId",
                table: "Discount");

            migrationBuilder.DropIndex(
                name: "IX_Discount_Target_Category_Active",
                table: "Discount");

            migrationBuilder.DropIndex(
                name: "IX_Discount_Target_Product_Active",
                table: "Discount");

            migrationBuilder.DropIndex(
                name: "IX_Discount_Target_User_Active",
                table: "Discount");

            migrationBuilder.DropIndex(
                name: "IX_Discount_UserId",
                table: "Discount");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "Discount");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Discount");

            migrationBuilder.DropColumn(
                name: "MaxDiscountAmount",
                table: "Discount");

            migrationBuilder.DropColumn(
                name: "MinDiscountAmount",
                table: "Discount");

            migrationBuilder.DropColumn(
                name: "ProductId",
                table: "Discount");

            migrationBuilder.DropColumn(
                name: "TargetType",
                table: "Discount");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Discount");

            migrationBuilder.DropColumn(
                name: "Value",
                table: "Discount");

            migrationBuilder.DropColumn(
                name: "ValueType",
                table: "Discount");

            migrationBuilder.RenameColumn(
                name: "Title",
                table: "ProductSize",
                newName: "title");

            migrationBuilder.AddColumn<int>(
                name: "ProductId1",
                table: "ProductLike",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DiscountId",
                table: "Product",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "Amount",
                table: "Discount",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "Percent",
                table: "Discount",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ProductLike_ProductId1",
                table: "ProductLike",
                column: "ProductId1");

            migrationBuilder.CreateIndex(
                name: "IX_Product_DiscountId",
                table: "Product",
                column: "DiscountId");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Discount_Amount",
                table: "Discount",
                sql: "Amount >= 0 AND Amount <= 100");

            migrationBuilder.AddForeignKey(
                name: "FK_Product_Discount_DiscountId",
                table: "Product",
                column: "DiscountId",
                principalTable: "Discount",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductLike_Product_ProductId1",
                table: "ProductLike",
                column: "ProductId1",
                principalTable: "Product",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
