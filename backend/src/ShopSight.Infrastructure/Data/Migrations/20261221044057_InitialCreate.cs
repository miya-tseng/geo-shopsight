using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ShopSight.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "shops",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Category = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    City = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    District = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Address = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Telephone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    OpenTime = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    CloseTime = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    ClosedDays = table.Column<int[]>(type: "integer[]", nullable: false),
                    Reservation = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    TimeLimitMinutes = table.Column<int>(type: "integer", nullable: true),
                    PriceRange = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_shops", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "shops",
                columns: new[] { "Id", "Address", "Category", "City", "CloseTime", "ClosedDays", "District", "Name", "OpenTime", "PriceRange", "Reservation", "Telephone", "TimeLimitMinutes" },
                values: new object[,]
                {
                    { new Guid("3c2b9d7a-6e4f-4a1b-8c5d-1e9f0a2b3c44"), "汀州路三段 30 號", "日式定食", "臺北市", new TimeOnly(20, 30, 0), new[] { 3 }, "中正區", "木白食堂", new TimeOnly(11, 0, 0), "600_1000", "online", "02-0000-0002", null },
                    { new Guid("8f6f1a4e-2b8c-4d3e-9a1f-0c5d7e3b2a11"), "復興南路一段 50 號", "台菜餐廳", "臺北市", new TimeOnly(21, 0, 0), new[] { 1 }, "大安區", "巷口小館", new TimeOnly(11, 30, 0), "300_600", "phone", "02-0000-0001", 90 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "shops");
        }
    }
}
