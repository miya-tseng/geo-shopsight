using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShopSight.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddShopIsDemo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDemo",
                table: "shops",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "shops",
                keyColumn: "Id",
                keyValue: new Guid("8f6f1a4e-2b8c-4d3e-9a1f-0c5d7e3b2a11"),
                column: "IsDemo",
                value: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDemo",
                table: "shops");
        }
    }
}
