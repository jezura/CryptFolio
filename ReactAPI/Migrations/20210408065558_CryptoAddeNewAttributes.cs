using Microsoft.EntityFrameworkCore.Migrations;

namespace ReactAPI.Migrations
{
    public partial class CryptoAddeNewAttributes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<float>(
                name: "circulating_supply",
                table: "Cryptos",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<long>(
                name: "market_cap",
                table: "Cryptos",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<float>(
                name: "total_supply",
                table: "Cryptos",
                nullable: false,
                defaultValue: 0f);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "circulating_supply",
                table: "Cryptos");

            migrationBuilder.DropColumn(
                name: "market_cap",
                table: "Cryptos");

            migrationBuilder.DropColumn(
                name: "total_supply",
                table: "Cryptos");
        }
    }
}
