using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ModaApp.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class OrderCancellation_Columns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CancelReason",
                table: "Order",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CancelledAtUtc",
                table: "Order",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsCancelled",
                table: "Order",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CancelReason",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "CancelledAtUtc",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "IsCancelled",
                table: "Order");
        }
    }
}
