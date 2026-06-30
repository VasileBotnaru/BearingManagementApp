using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BearingManagementApp.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "dbo",
                table: "Bearings",
                columns: new[] { "Id", "CreatedAt", "Manufacturer", "Name", "Size", "Type", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("24ce4f64-9a37-4c47-aa15-aef76bdf3be2"), new DateTime(2026, 6, 29, 10, 26, 30, 528, DateTimeKind.Utc), "LTU", "Item 1", 10.5, 1, new DateTime(2026, 6, 29, 11, 26, 30, 528, DateTimeKind.Utc) },
                    { new Guid("6eb8a7f3-b502-4608-8d40-b253312ba7ba"), new DateTime(2026, 6, 29, 10, 26, 30, 527, DateTimeKind.Utc), "NDL", "Item 2", 25.0, 2, new DateTime(2026, 6, 29, 10, 26, 30, 527, DateTimeKind.Utc) },
                    { new Guid("9d2e95db-5038-4b3e-a099-0a20526fef28"), new DateTime(2026, 6, 29, 10, 26, 30, 528, DateTimeKind.Utc), "VPJ", "Item 3", 35.0, 3, new DateTime(2026, 6, 29, 10, 26, 30, 528, DateTimeKind.Utc) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "Bearings",
                keyColumn: "Id",
                keyValue: new Guid("24ce4f64-9a37-4c47-aa15-aef76bdf3be2"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "Bearings",
                keyColumn: "Id",
                keyValue: new Guid("6eb8a7f3-b502-4608-8d40-b253312ba7ba"));

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "Bearings",
                keyColumn: "Id",
                keyValue: new Guid("9d2e95db-5038-4b3e-a099-0a20526fef28"));
        }
    }
}
