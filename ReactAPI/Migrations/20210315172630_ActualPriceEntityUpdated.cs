using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ReactAPI.Migrations
{
    public partial class ActualPriceEntityUpdated : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PriceBuy",
                table: "ActualPrices");

            migrationBuilder.DropColumn(
                name: "PriceSell",
                table: "ActualPrices");

            migrationBuilder.AddColumn<DateTime>(
                name: "LastUpdated",
                table: "ActualPrices",
                type: "Date",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<float>(
                name: "Price",
                table: "ActualPrices",
                nullable: false,
                defaultValue: 0f);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LastUpdated",
                table: "ActualPrices");

            migrationBuilder.DropColumn(
                name: "Price",
                table: "ActualPrices");

            migrationBuilder.AddColumn<float>(
                name: "PriceBuy",
                table: "ActualPrices",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "PriceSell",
                table: "ActualPrices",
                type: "real",
                nullable: false,
                defaultValue: 0f);
        }
    }
}
