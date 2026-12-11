using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ParcelFlow.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261211184953_ConvertDictionaryItemsToIntIds : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            IF OBJECT_ID(N'[FK_Orders_DictionaryItems_StatusId]', N'F') IS NOT NULL
                ALTER TABLE [Orders] DROP CONSTRAINT [FK_Orders_DictionaryItems_StatusId];
            IF OBJECT_ID(N'[FK_Packages_DictionaryItems_StatusId]', N'F') IS NOT NULL
                ALTER TABLE [Packages] DROP CONSTRAINT [FK_Packages_DictionaryItems_StatusId];
            IF OBJECT_ID(N'[FK_Shipments_DictionaryItems_StatusId]', N'F') IS NOT NULL
                ALTER TABLE [Shipments] DROP CONSTRAINT [FK_Shipments_DictionaryItems_StatusId];
            IF OBJECT_ID(N'[FK_ExceptionCases_DictionaryItems_StatusId]', N'F') IS NOT NULL
                ALTER TABLE [ExceptionCases] DROP CONSTRAINT [FK_ExceptionCases_DictionaryItems_StatusId];
            IF OBJECT_ID(N'[FK_ConveyorLines_DictionaryItems_StatusId]', N'F') IS NOT NULL
                ALTER TABLE [ConveyorLines] DROP CONSTRAINT [FK_ConveyorLines_DictionaryItems_StatusId];
            """);

        migrationBuilder.DropIndex(
            name: "IX_Shipments_PackageId",
            table: "Shipments");

        CaptureStatusCode(migrationBuilder, "Orders", "OrderStatus");
        CaptureStatusCode(migrationBuilder, "Packages", "PackageStatus");
        CaptureStatusCode(migrationBuilder, "Shipments", "ShipmentStatus");
        CaptureStatusCode(migrationBuilder, "ExceptionCases", "ExceptionCaseStatus");
        CaptureStatusCode(migrationBuilder, "ConveyorLines", "ConveyorLineStatus");

        migrationBuilder.DropColumn(name: "StatusId", table: "Orders");
        migrationBuilder.DropColumn(name: "StatusId", table: "Packages");
        migrationBuilder.DropColumn(name: "StatusId", table: "Shipments");
        migrationBuilder.DropColumn(name: "StatusId", table: "ExceptionCases");
        migrationBuilder.DropColumn(name: "StatusId", table: "ConveyorLines");

        migrationBuilder.DropTable(name: "DictionaryItems");

        migrationBuilder.CreateTable(
            name: "DictionaryItems",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false),
                DictionaryType = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                Code = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                SortOrder = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DictionaryItems", x => x.Id);
            });

        migrationBuilder.InsertData(
            table: "DictionaryItems",
            columns: new[] { "Id", "Code", "DictionaryType", "Name", "SortOrder" },
            values: new object[,]
            {
                { 1000, "Received", "OrderStatus", "Przyjęte", 0 },
                { 1001, "Packing", "OrderStatus", "W pakowaniu", 1 },
                { 1002, "Packed", "OrderStatus", "Spakowane", 2 },
                { 1003, "Shipped", "OrderStatus", "Wysłane", 3 },
                { 1004, "Cancelled", "OrderStatus", "Anulowane", 4 },
                { 2000, "Created", "PackageStatus", "Utworzona", 0 },
                { 2001, "Packed", "PackageStatus", "Spakowana", 1 },
                { 2002, "Sorting", "PackageStatus", "Sortowanie", 2 },
                { 2003, "ReadyForHandover", "PackageStatus", "Gotowa do przekazania", 3 },
                { 2004, "Shipped", "PackageStatus", "Wysłana", 4 },
                { 2005, "Exception", "PackageStatus", "Wyjątek", 5 },
                { 3000, "Created", "ShipmentStatus", "Utworzona", 0 },
                { 3001, "HandedOver", "ShipmentStatus", "Przekazana", 1 },
                { 3002, "InTransit", "ShipmentStatus", "W drodze", 2 },
                { 3003, "Delivered", "ShipmentStatus", "Dostarczona", 3 },
                { 3004, "Returned", "ShipmentStatus", "Zwrócona", 4 },
                { 3005, "Cancelled", "ShipmentStatus", "Anulowana", 5 },
                { 4000, "Open", "ExceptionCaseStatus", "Otwarty", 0 },
                { 4001, "InProgress", "ExceptionCaseStatus", "W toku", 1 },
                { 4002, "Resolved", "ExceptionCaseStatus", "Rozwiązany", 2 },
                { 4003, "Cancelled", "ExceptionCaseStatus", "Anulowany", 3 },
                { 5000, "Offline", "ConveyorLineStatus", "Wyłączona", 0 },
                { 5001, "Idle", "ConveyorLineStatus", "Bezczynna", 1 },
                { 5002, "Running", "ConveyorLineStatus", "Pracuje", 2 },
                { 5003, "Faulted", "ConveyorLineStatus", "Awaria", 3 }
            });

        migrationBuilder.CreateIndex(
            name: "IX_DictionaryItems_DictionaryType_Code",
            table: "DictionaryItems",
            columns: new[] { "DictionaryType", "Code" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_DictionaryItems_DictionaryType_SortOrder",
            table: "DictionaryItems",
            columns: new[] { "DictionaryType", "SortOrder" });

        RestoreStatusId(migrationBuilder, "Orders", "OrderStatus");
        RestoreStatusId(migrationBuilder, "Packages", "PackageStatus");
        RestoreStatusId(migrationBuilder, "Shipments", "ShipmentStatus");
        RestoreStatusId(migrationBuilder, "ExceptionCases", "ExceptionCaseStatus");
        RestoreStatusId(migrationBuilder, "ConveyorLines", "ConveyorLineStatus");

        migrationBuilder.CreateIndex(
            name: "IX_Shipments_PackageId",
            table: "Shipments",
            column: "PackageId",
            unique: true,
            filter: "[StatusId] IN (3000, 3001, 3002)");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        throw new NotSupportedException(
            "ConvertDictionaryItemsToIntIds cannot be reverted automatically. Restore from backup if needed.");
    }

    private static void CaptureStatusCode(
        MigrationBuilder migrationBuilder,
        string table,
        string dictionaryType)
    {
        migrationBuilder.AddColumn<string>(
            name: "StatusCodeTmp",
            table: table,
            type: "nvarchar(64)",
            maxLength: 64,
            nullable: true);

        migrationBuilder.Sql($"""
            UPDATE t
            SET t.StatusCodeTmp = d.Code
            FROM [{table}] AS t
            INNER JOIN [DictionaryItems] AS d ON d.Id = t.StatusId AND d.DictionaryType = N'{dictionaryType}';
            """);

        migrationBuilder.Sql($"""
            IF EXISTS (SELECT 1 FROM [{table}] WHERE [StatusCodeTmp] IS NULL)
            BEGIN
                THROW 51000, 'Status code capture failed for {table}.', 1;
            END
            """);
    }

    private static void RestoreStatusId(
        MigrationBuilder migrationBuilder,
        string table,
        string dictionaryType)
    {
        migrationBuilder.AddColumn<int>(
            name: "StatusId",
            table: table,
            type: "int",
            nullable: true);

        migrationBuilder.Sql($"""
            UPDATE t
            SET t.StatusId = d.Id
            FROM [{table}] AS t
            INNER JOIN [DictionaryItems] AS d
                ON d.DictionaryType = N'{dictionaryType}' AND d.Code = t.StatusCodeTmp;
            """);

        migrationBuilder.Sql($"""
            IF EXISTS (SELECT 1 FROM [{table}] WHERE [StatusId] IS NULL)
            BEGIN
                THROW 51000, 'StatusId int backfill failed for {table}.', 1;
            END
            """);

        migrationBuilder.AlterColumn<int>(
            name: "StatusId",
            table: table,
            type: "int",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "int",
            oldNullable: true);

        migrationBuilder.DropColumn(name: "StatusCodeTmp", table: table);

        migrationBuilder.AddForeignKey(
            name: $"FK_{table}_DictionaryItems_StatusId",
            table: table,
            column: "StatusId",
            principalTable: "DictionaryItems",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }
}
