using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ReactAPI.Migrations
{
    public partial class NewCryptoAndHistoryPrice : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ActualPrices");

            migrationBuilder.DropColumn(
                name: "CurrencyType",
                table: "HistoryPrices");

            migrationBuilder.DropColumn(
                name: "Source",
                table: "HistoryPrices");

            migrationBuilder.RenameColumn(
                name: "Price",
                table: "HistoryPrices",
                newName: "price");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "HistoryPrices",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "CaptureDate",
                table: "HistoryPrices",
                newName: "capture_date");

            migrationBuilder.AddColumn<string>(
                name: "CryptoId",
                table: "HistoryPrices",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Cryptos",
                columns: table => new
                {
                    id = table.Column<string>(nullable: false),
                    market_cap_rank = table.Column<int>(nullable: false),
                    image = table.Column<string>(type: "nvarchar(200)", nullable: true),
                    name = table.Column<string>(type: "nvarchar(30)", nullable: true),
                    symbol = table.Column<string>(type: "nvarchar(10)", nullable: true),
                    price_change_24h = table.Column<float>(nullable: false),
                    price_change_percentage_24h = table.Column<float>(nullable: false),
                    ath = table.Column<float>(nullable: false),
                    current_price = table.Column<float>(nullable: false),
                    last_updated = table.Column<DateTime>(type: "DateTime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cryptos", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HistoryPrices_CryptoId",
                table: "HistoryPrices",
                column: "CryptoId");

            migrationBuilder.CreateIndex(
                name: "IX_Cryptos_id",
                table: "Cryptos",
                column: "id",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_HistoryPrices_Cryptos_CryptoId",
                table: "HistoryPrices",
                column: "CryptoId",
                principalTable: "Cryptos",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HistoryPrices_Cryptos_CryptoId",
                table: "HistoryPrices");

            migrationBuilder.DropTable(
                name: "Cryptos");

            migrationBuilder.DropIndex(
                name: "IX_HistoryPrices_CryptoId",
                table: "HistoryPrices");

            migrationBuilder.DropColumn(
                name: "CryptoId",
                table: "HistoryPrices");

            migrationBuilder.RenameColumn(
                name: "price",
                table: "HistoryPrices",
                newName: "Price");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "HistoryPrices",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "capture_date",
                table: "HistoryPrices",
                newName: "CaptureDate");

            migrationBuilder.AddColumn<string>(
                name: "CurrencyType",
                table: "HistoryPrices",
                type: "nvarchar(30)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Source",
                table: "HistoryPrices",
                type: "nvarchar(30)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ActualPrices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CurrencyType = table.Column<string>(type: "nvarchar(30)", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "DateTime", nullable: false),
                    Price = table.Column<float>(type: "real", nullable: false),
                    Source = table.Column<string>(type: "nvarchar(30)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActualPrices", x => x.Id);
                });
        }
    }
}
