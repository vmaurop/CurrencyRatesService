using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CurrencyRatesService.Data.Migrations
{
    /// <inheritdoc />
    public partial class ChangeCurrencyRateIdToLong : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_CurrencyRates",
                table: "CurrencyRates");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "CurrencyRates");

            migrationBuilder.AddColumn<long>(
                name: "Id",
                table: "CurrencyRates",
                type: "bigint",
                nullable: false)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CurrencyRates",
                table: "CurrencyRates",
                column: "Id");
        }


        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_CurrencyRates",
                table: "CurrencyRates");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "CurrencyRates");

            migrationBuilder.AddColumn<Guid>(
                name: "Id",
                table: "CurrencyRates",
                type: "uniqueidentifier",
                nullable: false);

            migrationBuilder.AddPrimaryKey(
                name: "PK_CurrencyRates",
                table: "CurrencyRates",
                column: "Id");
        }

    }
}
