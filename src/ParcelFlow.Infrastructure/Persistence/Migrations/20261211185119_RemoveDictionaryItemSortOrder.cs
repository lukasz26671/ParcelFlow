using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParcelFlow.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261211185119_RemoveDictionaryItemSortOrder : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_DictionaryItems_DictionaryType_SortOrder",
            table: "DictionaryItems");

        migrationBuilder.DropColumn(
            name: "SortOrder",
            table: "DictionaryItems");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "SortOrder",
            table: "DictionaryItems",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.UpdateData(
            table: "DictionaryItems",
            keyColumn: "Id",
            keyValue: 1000,
            column: "SortOrder",
            value: 0);

        migrationBuilder.UpdateData(
            table: "DictionaryItems",
            keyColumn: "Id",
            keyValue: 1001,
            column: "SortOrder",
            value: 1);

        migrationBuilder.UpdateData(
            table: "DictionaryItems",
            keyColumn: "Id",
            keyValue: 1002,
            column: "SortOrder",
            value: 2);

        migrationBuilder.UpdateData(
            table: "DictionaryItems",
            keyColumn: "Id",
            keyValue: 1003,
            column: "SortOrder",
            value: 3);

        migrationBuilder.UpdateData(
            table: "DictionaryItems",
            keyColumn: "Id",
            keyValue: 1004,
            column: "SortOrder",
            value: 4);

        migrationBuilder.UpdateData(
            table: "DictionaryItems",
            keyColumn: "Id",
            keyValue: 2000,
            column: "SortOrder",
            value: 0);

        migrationBuilder.UpdateData(
            table: "DictionaryItems",
            keyColumn: "Id",
            keyValue: 2001,
            column: "SortOrder",
            value: 1);

        migrationBuilder.UpdateData(
            table: "DictionaryItems",
            keyColumn: "Id",
            keyValue: 2002,
            column: "SortOrder",
            value: 2);

        migrationBuilder.UpdateData(
            table: "DictionaryItems",
            keyColumn: "Id",
            keyValue: 2003,
            column: "SortOrder",
            value: 3);

        migrationBuilder.UpdateData(
            table: "DictionaryItems",
            keyColumn: "Id",
            keyValue: 2004,
            column: "SortOrder",
            value: 4);

        migrationBuilder.UpdateData(
            table: "DictionaryItems",
            keyColumn: "Id",
            keyValue: 2005,
            column: "SortOrder",
            value: 5);

        migrationBuilder.UpdateData(
            table: "DictionaryItems",
            keyColumn: "Id",
            keyValue: 3000,
            column: "SortOrder",
            value: 0);

        migrationBuilder.UpdateData(
            table: "DictionaryItems",
            keyColumn: "Id",
            keyValue: 3001,
            column: "SortOrder",
            value: 1);

        migrationBuilder.UpdateData(
            table: "DictionaryItems",
            keyColumn: "Id",
            keyValue: 3002,
            column: "SortOrder",
            value: 2);

        migrationBuilder.UpdateData(
            table: "DictionaryItems",
            keyColumn: "Id",
            keyValue: 3003,
            column: "SortOrder",
            value: 3);

        migrationBuilder.UpdateData(
            table: "DictionaryItems",
            keyColumn: "Id",
            keyValue: 3004,
            column: "SortOrder",
            value: 4);

        migrationBuilder.UpdateData(
            table: "DictionaryItems",
            keyColumn: "Id",
            keyValue: 3005,
            column: "SortOrder",
            value: 5);

        migrationBuilder.UpdateData(
            table: "DictionaryItems",
            keyColumn: "Id",
            keyValue: 4000,
            column: "SortOrder",
            value: 0);

        migrationBuilder.UpdateData(
            table: "DictionaryItems",
            keyColumn: "Id",
            keyValue: 4001,
            column: "SortOrder",
            value: 1);

        migrationBuilder.UpdateData(
            table: "DictionaryItems",
            keyColumn: "Id",
            keyValue: 4002,
            column: "SortOrder",
            value: 2);

        migrationBuilder.UpdateData(
            table: "DictionaryItems",
            keyColumn: "Id",
            keyValue: 4003,
            column: "SortOrder",
            value: 3);

        migrationBuilder.UpdateData(
            table: "DictionaryItems",
            keyColumn: "Id",
            keyValue: 5000,
            column: "SortOrder",
            value: 0);

        migrationBuilder.UpdateData(
            table: "DictionaryItems",
            keyColumn: "Id",
            keyValue: 5001,
            column: "SortOrder",
            value: 1);

        migrationBuilder.UpdateData(
            table: "DictionaryItems",
            keyColumn: "Id",
            keyValue: 5002,
            column: "SortOrder",
            value: 2);

        migrationBuilder.UpdateData(
            table: "DictionaryItems",
            keyColumn: "Id",
            keyValue: 5003,
            column: "SortOrder",
            value: 3);

        migrationBuilder.CreateIndex(
            name: "IX_DictionaryItems_DictionaryType_SortOrder",
            table: "DictionaryItems",
            columns: new[] { "DictionaryType", "SortOrder" });
    }
}
