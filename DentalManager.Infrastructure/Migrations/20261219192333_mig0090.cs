using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DentalManager.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class mig0090 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DiscountPresets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "percent"),
                    Value = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Color = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false, defaultValue: "#0ea5b7"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiscountPresets", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "DiscountPresets",
                columns: new[] { "Id", "Color", "CreatedAt", "IsActive", "SortOrder", "Title", "Type", "UpdatedAt", "Value" },
                values: new object[,]
                {
                    { 1, "#ec4899", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 1, "تخفیف روز دختر", "percent", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 10m },
                    { 2, "#db2777", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 2, "تخفیف روز زن", "percent", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 15m },
                    { 3, "#2563eb", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 3, "تخفیف روز مرد", "percent", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 15m },
                    { 4, "#e11d48", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 4, "تخفیف روز مادر", "percent", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 20m },
                    { 5, "#0284c7", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 5, "تخفیف روز پدر", "percent", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 20m },
                    { 6, "#16a34a", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 6, "تخفیف نوروز", "percent", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 15m },
                    { 7, "#dc2626", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 7, "تخفیف یلدا", "percent", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 10m },
                    { 8, "#0d9488", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 8, "تخفیف ماه رمضان", "percent", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 10m },
                    { 9, "#f59e0b", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 9, "تخفیف دانش‌آموزی", "percent", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 10m },
                    { 10, "#6366f1", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 10, "تخفیف دانشجویی", "percent", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 10m },
                    { 11, "#8b5cf6", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 11, "تخفیف سالمندان", "percent", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 15m },
                    { 12, "#0ea5b7", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 12, "تخفیف معرفی دوستان", "percent", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 10m },
                    { 13, "#059669", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 13, "تخفیف وفاداری", "percent", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 15m },
                    { 14, "#ea580c", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 14, "تخفیف جشنواره", "percent", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 20m },
                    { 15, "#475569", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, 15, "تخفیف سازمانی", "percent", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 15m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_DiscountPresets_IsActive_SortOrder",
                table: "DiscountPresets",
                columns: new[] { "IsActive", "SortOrder" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DiscountPresets");
        }
    }
}
