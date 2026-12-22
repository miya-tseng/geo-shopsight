using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShopSight.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class RemoveSecondDemoShop : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "shops",
                keyColumn: "Id",
                keyValue: new Guid("3c2b9d7a-6e4f-4a1b-8c5d-1e9f0a2b3c44"));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "shops",
                columns: new[] { "Id", "Address", "Category", "City", "CloseTime", "ClosedDays", "District", "Name", "OpenTime", "PriceRange", "Reservation", "Telephone", "TimeLimitMinutes" },
                values: new object[] { new Guid("3c2b9d7a-6e4f-4a1b-8c5d-1e9f0a2b3c44"), "汀州路三段 30 號", "日式定食", "臺北市", new TimeOnly(20, 30, 0), new[] { 3 }, "中正區", "木白食堂", new TimeOnly(11, 0, 0), "600_1000", "online", "02-0000-0002", null });
        }
    }
}
