using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LabelStock.Core.Migrations
{
    /// <inheritdoc />
    public partial class LabelIdAndBarcodeCanBeNull : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LabelName",
                table: "StockEntries");

            migrationBuilder.AlterColumn<string>(
                name: "Barcode",
                table: "StockEntries",
                type: "TEXT",
                maxLength: 120,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AddColumn<int>(
                name: "BoxUnits",
                table: "StockEntries",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Customer",
                table: "StockEntries",
                type: "TEXT",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "StockEntries",
                type: "TEXT",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LabelId",
                table: "StockEntries",
                type: "TEXT",
                maxLength: 50,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BoxUnits",
                table: "StockEntries");

            migrationBuilder.DropColumn(
                name: "Customer",
                table: "StockEntries");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "StockEntries");

            migrationBuilder.DropColumn(
                name: "LabelId",
                table: "StockEntries");

            migrationBuilder.AlterColumn<string>(
                name: "Barcode",
                table: "StockEntries",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 120,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LabelName",
                table: "StockEntries",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }
    }
}
