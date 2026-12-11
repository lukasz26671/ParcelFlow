using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ParcelFlow.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261211184522_AddDictionaryItemsAndStatusIds : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "DictionaryItems",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                DictionaryType = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                Code = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                SortOrder = table.Column<int>(type: "int", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                UpdatedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DictionaryItems", x => x.Id);
            });

        migrationBuilder.InsertData(
            table: "DictionaryItems",
            columns: new[] { "Id", "Code", "CreatedAtUtc", "CreatedBy", "DictionaryType", "IsActive", "Name", "SortOrder", "UpdatedAtUtc", "UpdatedBy" },
            values: new object[,]
            {
                { new Guid("a1000001-0001-4000-8000-000000000001"), "Received", null, null, "OrderStatus", true, "Przyjęte", 0, null, null },
                { new Guid("a1000001-0001-4000-8000-000000000002"), "Packing", null, null, "OrderStatus", true, "W pakowaniu", 1, null, null },
                { new Guid("a1000001-0001-4000-8000-000000000003"), "Packed", null, null, "OrderStatus", true, "Spakowane", 2, null, null },
                { new Guid("a1000001-0001-4000-8000-000000000004"), "Shipped", null, null, "OrderStatus", true, "Wysłane", 3, null, null },
                { new Guid("a1000001-0001-4000-8000-000000000005"), "Cancelled", null, null, "OrderStatus", true, "Anulowane", 4, null, null },
                { new Guid("a1000002-0001-4000-8000-000000000001"), "Created", null, null, "PackageStatus", true, "Utworzona", 0, null, null },
                { new Guid("a1000002-0001-4000-8000-000000000002"), "Packed", null, null, "PackageStatus", true, "Spakowana", 1, null, null },
                { new Guid("a1000002-0001-4000-8000-000000000003"), "Sorting", null, null, "PackageStatus", true, "Sortowanie", 2, null, null },
                { new Guid("a1000002-0001-4000-8000-000000000004"), "ReadyForHandover", null, null, "PackageStatus", true, "Gotowa do przekazania", 3, null, null },
                { new Guid("a1000002-0001-4000-8000-000000000005"), "Shipped", null, null, "PackageStatus", true, "Wysłana", 4, null, null },
                { new Guid("a1000002-0001-4000-8000-000000000006"), "Exception", null, null, "PackageStatus", true, "Wyjątek", 5, null, null },
                { new Guid("a1000003-0001-4000-8000-000000000001"), "Created", null, null, "ShipmentStatus", true, "Utworzona", 0, null, null },
                { new Guid("a1000003-0001-4000-8000-000000000002"), "HandedOver", null, null, "ShipmentStatus", true, "Przekazana", 1, null, null },
                { new Guid("a1000003-0001-4000-8000-000000000003"), "InTransit", null, null, "ShipmentStatus", true, "W drodze", 2, null, null },
                { new Guid("a1000003-0001-4000-8000-000000000004"), "Delivered", null, null, "ShipmentStatus", true, "Dostarczona", 3, null, null },
                { new Guid("a1000003-0001-4000-8000-000000000005"), "Returned", null, null, "ShipmentStatus", true, "Zwrócona", 4, null, null },
                { new Guid("a1000003-0001-4000-8000-000000000006"), "Cancelled", null, null, "ShipmentStatus", true, "Anulowana", 5, null, null },
                { new Guid("a1000004-0001-4000-8000-000000000001"), "Open", null, null, "ExceptionCaseStatus", true, "Otwarty", 0, null, null },
                { new Guid("a1000004-0001-4000-8000-000000000002"), "InProgress", null, null, "ExceptionCaseStatus", true, "W toku", 1, null, null },
                { new Guid("a1000004-0001-4000-8000-000000000003"), "Resolved", null, null, "ExceptionCaseStatus", true, "Rozwiązany", 2, null, null },
                { new Guid("a1000004-0001-4000-8000-000000000004"), "Cancelled", null, null, "ExceptionCaseStatus", true, "Anulowany", 3, null, null },
                { new Guid("a1000005-0001-4000-8000-000000000001"), "Offline", null, null, "ConveyorLineStatus", true, "Wyłączona", 0, null, null },
                { new Guid("a1000005-0001-4000-8000-000000000002"), "Idle", null, null, "ConveyorLineStatus", true, "Bezczynna", 1, null, null },
                { new Guid("a1000005-0001-4000-8000-000000000003"), "Running", null, null, "ConveyorLineStatus", true, "Pracuje", 2, null, null },
                { new Guid("a1000005-0001-4000-8000-000000000004"), "Faulted", null, null, "ConveyorLineStatus", true, "Awaria", 3, null, null }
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

        ReplaceStatusWithStatusId(migrationBuilder, "Orders", "OrderStatus");
        ReplaceStatusWithStatusId(migrationBuilder, "Packages", "PackageStatus");
        ReplaceStatusWithStatusId(migrationBuilder, "ExceptionCases", "ExceptionCaseStatus");
        ReplaceStatusWithStatusId(migrationBuilder, "ConveyorLines", "ConveyorLineStatus");

        migrationBuilder.DropIndex(
            name: "IX_Shipments_PackageId",
            table: "Shipments");

        ReplaceStatusWithStatusId(migrationBuilder, "Shipments", "ShipmentStatus");

        migrationBuilder.CreateIndex(
            name: "IX_Shipments_PackageId",
            table: "Shipments",
            column: "PackageId",
            unique: true,
            filter: "[StatusId] IN ('a1000003-0001-4000-8000-000000000001', 'a1000003-0001-4000-8000-000000000002', 'a1000003-0001-4000-8000-000000000003')");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Shipments_PackageId",
            table: "Shipments");

        RestoreStatusFromStatusId(migrationBuilder, "Orders", "OrderStatus");
        RestoreStatusFromStatusId(migrationBuilder, "Packages", "PackageStatus");
        RestoreStatusFromStatusId(migrationBuilder, "Shipments", "ShipmentStatus");
        RestoreStatusFromStatusId(migrationBuilder, "ExceptionCases", "ExceptionCaseStatus");
        RestoreStatusFromStatusId(migrationBuilder, "ConveyorLines", "ConveyorLineStatus");

        migrationBuilder.CreateIndex(
            name: "IX_Shipments_PackageId",
            table: "Shipments",
            column: "PackageId",
            unique: true,
            filter: "[Status] IN (N'Created', N'HandedOver', N'InTransit')");

        migrationBuilder.DropTable(name: "DictionaryItems");
    }

    private static void ReplaceStatusWithStatusId(
        MigrationBuilder migrationBuilder,
        string table,
        string dictionaryType)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "StatusId",
            table: table,
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.Sql($"""
            UPDATE t
            SET t.StatusId = d.Id
            FROM [{table}] AS t
            INNER JOIN [DictionaryItems] AS d
                ON d.DictionaryType = N'{dictionaryType}' AND d.Code = t.[Status];
            """);

        migrationBuilder.Sql($"""
            IF EXISTS (SELECT 1 FROM [{table}] WHERE [StatusId] IS NULL)
            BEGIN
                THROW 51000, 'Dictionary status backfill failed for {table}: unmatched Status values.', 1;
            END
            """);

        migrationBuilder.AlterColumn<Guid>(
            name: "StatusId",
            table: table,
            type: "uniqueidentifier",
            nullable: false,
            oldClrType: typeof(Guid),
            oldType: "uniqueidentifier",
            oldNullable: true);

        migrationBuilder.DropColumn(name: "Status", table: table);

        migrationBuilder.AddForeignKey(
            name: $"FK_{table}_DictionaryItems_StatusId",
            table: table,
            column: "StatusId",
            principalTable: "DictionaryItems",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    private static void RestoreStatusFromStatusId(
        MigrationBuilder migrationBuilder,
        string table,
        string dictionaryType)
    {
        migrationBuilder.DropForeignKey(
            name: $"FK_{table}_DictionaryItems_StatusId",
            table: table);

        migrationBuilder.AddColumn<string>(
            name: "Status",
            table: table,
            type: "nvarchar(32)",
            maxLength: 32,
            nullable: true);

        migrationBuilder.Sql($"""
            UPDATE t
            SET t.Status = d.Code
            FROM [{table}] AS t
            INNER JOIN [DictionaryItems] AS d
                ON d.Id = t.StatusId AND d.DictionaryType = N'{dictionaryType}';
            """);

        migrationBuilder.AlterColumn<string>(
            name: "Status",
            table: table,
            type: "nvarchar(32)",
            maxLength: 32,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(32)",
            oldMaxLength: 32,
            oldNullable: true);

        migrationBuilder.DropColumn(name: "StatusId", table: table);
    }
}
