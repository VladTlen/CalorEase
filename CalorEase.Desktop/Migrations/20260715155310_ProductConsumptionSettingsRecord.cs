using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CalorEase.Desktop.Migrations
{
    /// <inheritdoc />
    public partial class ProductConsumptionSettingsRecord : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ConsumptionSettings",
                columns: table => new
                {
                    ProductId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Mode = table.Column<int>(type: "INTEGER", nullable: false),
                    Quantity = table.Column<double>(type: "REAL", nullable: false),
                    Unit = table.Column<string>(type: "TEXT", maxLength: 10, nullable: false),
                    ActiveForAllDays = table.Column<bool>(type: "INTEGER", nullable: false),
                    DaysOfWeekCsv = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    ApplyOnPurchase = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsumptionSettings", x => x.ProductId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ConsumptionSettings");
        }
    }
}
