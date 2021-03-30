using Microsoft.EntityFrameworkCore.Migrations;

namespace ReactAPI.Migrations
{
    public partial class HistoryPriceCryptoIdRequired : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HistoryPrices_Cryptos_CryptoId",
                table: "HistoryPrices");

            migrationBuilder.AlterColumn<string>(
                name: "CryptoId",
                table: "HistoryPrices",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_HistoryPrices_Cryptos_CryptoId",
                table: "HistoryPrices",
                column: "CryptoId",
                principalTable: "Cryptos",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HistoryPrices_Cryptos_CryptoId",
                table: "HistoryPrices");

            migrationBuilder.AlterColumn<string>(
                name: "CryptoId",
                table: "HistoryPrices",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string));

            migrationBuilder.AddForeignKey(
                name: "FK_HistoryPrices_Cryptos_CryptoId",
                table: "HistoryPrices",
                column: "CryptoId",
                principalTable: "Cryptos",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
