using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParcelFlow.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261211183453_AddEntityAuditColumns : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "CreatedAtUtc",
            table: "SortingZones",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "CreatedBy",
            table: "SortingZones",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "UpdatedAtUtc",
            table: "SortingZones",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "UpdatedBy",
            table: "SortingZones",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "CreatedAtUtc",
            table: "Shipments",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "CreatedBy",
            table: "Shipments",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "UpdatedAtUtc",
            table: "Shipments",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "UpdatedBy",
            table: "Shipments",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "CreatedAtUtc",
            table: "Products",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "CreatedBy",
            table: "Products",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "UpdatedAtUtc",
            table: "Products",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "UpdatedBy",
            table: "Products",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "CreatedAtUtc",
            table: "ProductCategories",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "CreatedBy",
            table: "ProductCategories",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "UpdatedAtUtc",
            table: "ProductCategories",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "UpdatedBy",
            table: "ProductCategories",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "CreatedAtUtc",
            table: "PackingStations",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "CreatedBy",
            table: "PackingStations",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "UpdatedAtUtc",
            table: "PackingStations",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "UpdatedBy",
            table: "PackingStations",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "CreatedAtUtc",
            table: "PackageTypes",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "CreatedBy",
            table: "PackageTypes",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "UpdatedAtUtc",
            table: "PackageTypes",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "UpdatedBy",
            table: "PackageTypes",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "CreatedAtUtc",
            table: "Packages",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "CreatedBy",
            table: "Packages",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "UpdatedAtUtc",
            table: "Packages",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "UpdatedBy",
            table: "Packages",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "CreatedAtUtc",
            table: "Orders",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "CreatedBy",
            table: "Orders",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "UpdatedAtUtc",
            table: "Orders",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "UpdatedBy",
            table: "Orders",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "CreatedAtUtc",
            table: "ExceptionReasonCodes",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "CreatedBy",
            table: "ExceptionReasonCodes",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "UpdatedAtUtc",
            table: "ExceptionReasonCodes",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "UpdatedBy",
            table: "ExceptionReasonCodes",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "CreatedAtUtc",
            table: "ExceptionCases",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "CreatedBy",
            table: "ExceptionCases",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "UpdatedAtUtc",
            table: "ExceptionCases",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "UpdatedBy",
            table: "ExceptionCases",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "CreatedAtUtc",
            table: "Employees",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "CreatedBy",
            table: "Employees",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "UpdatedAtUtc",
            table: "Employees",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "UpdatedBy",
            table: "Employees",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "CreatedBy",
            table: "Customers",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "UpdatedAtUtc",
            table: "Customers",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "UpdatedBy",
            table: "Customers",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "CreatedAtUtc",
            table: "ConveyorLines",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "CreatedBy",
            table: "ConveyorLines",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "UpdatedAtUtc",
            table: "ConveyorLines",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "UpdatedBy",
            table: "ConveyorLines",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "CreatedAtUtc",
            table: "Carriers",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "CreatedBy",
            table: "Carriers",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "UpdatedAtUtc",
            table: "Carriers",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "UpdatedBy",
            table: "Carriers",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "CreatedAtUtc",
            table: "SortingZones");

        migrationBuilder.DropColumn(
            name: "CreatedBy",
            table: "SortingZones");

        migrationBuilder.DropColumn(
            name: "UpdatedAtUtc",
            table: "SortingZones");

        migrationBuilder.DropColumn(
            name: "UpdatedBy",
            table: "SortingZones");

        migrationBuilder.DropColumn(
            name: "CreatedAtUtc",
            table: "Shipments");

        migrationBuilder.DropColumn(
            name: "CreatedBy",
            table: "Shipments");

        migrationBuilder.DropColumn(
            name: "UpdatedAtUtc",
            table: "Shipments");

        migrationBuilder.DropColumn(
            name: "UpdatedBy",
            table: "Shipments");

        migrationBuilder.DropColumn(
            name: "CreatedAtUtc",
            table: "Products");

        migrationBuilder.DropColumn(
            name: "CreatedBy",
            table: "Products");

        migrationBuilder.DropColumn(
            name: "UpdatedAtUtc",
            table: "Products");

        migrationBuilder.DropColumn(
            name: "UpdatedBy",
            table: "Products");

        migrationBuilder.DropColumn(
            name: "CreatedAtUtc",
            table: "ProductCategories");

        migrationBuilder.DropColumn(
            name: "CreatedBy",
            table: "ProductCategories");

        migrationBuilder.DropColumn(
            name: "UpdatedAtUtc",
            table: "ProductCategories");

        migrationBuilder.DropColumn(
            name: "UpdatedBy",
            table: "ProductCategories");

        migrationBuilder.DropColumn(
            name: "CreatedAtUtc",
            table: "PackingStations");

        migrationBuilder.DropColumn(
            name: "CreatedBy",
            table: "PackingStations");

        migrationBuilder.DropColumn(
            name: "UpdatedAtUtc",
            table: "PackingStations");

        migrationBuilder.DropColumn(
            name: "UpdatedBy",
            table: "PackingStations");

        migrationBuilder.DropColumn(
            name: "CreatedAtUtc",
            table: "PackageTypes");

        migrationBuilder.DropColumn(
            name: "CreatedBy",
            table: "PackageTypes");

        migrationBuilder.DropColumn(
            name: "UpdatedAtUtc",
            table: "PackageTypes");

        migrationBuilder.DropColumn(
            name: "UpdatedBy",
            table: "PackageTypes");

        migrationBuilder.DropColumn(
            name: "CreatedAtUtc",
            table: "Packages");

        migrationBuilder.DropColumn(
            name: "CreatedBy",
            table: "Packages");

        migrationBuilder.DropColumn(
            name: "UpdatedAtUtc",
            table: "Packages");

        migrationBuilder.DropColumn(
            name: "UpdatedBy",
            table: "Packages");

        migrationBuilder.DropColumn(
            name: "CreatedAtUtc",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "CreatedBy",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "UpdatedAtUtc",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "UpdatedBy",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "CreatedAtUtc",
            table: "ExceptionReasonCodes");

        migrationBuilder.DropColumn(
            name: "CreatedBy",
            table: "ExceptionReasonCodes");

        migrationBuilder.DropColumn(
            name: "UpdatedAtUtc",
            table: "ExceptionReasonCodes");

        migrationBuilder.DropColumn(
            name: "UpdatedBy",
            table: "ExceptionReasonCodes");

        migrationBuilder.DropColumn(
            name: "CreatedAtUtc",
            table: "ExceptionCases");

        migrationBuilder.DropColumn(
            name: "CreatedBy",
            table: "ExceptionCases");

        migrationBuilder.DropColumn(
            name: "UpdatedAtUtc",
            table: "ExceptionCases");

        migrationBuilder.DropColumn(
            name: "UpdatedBy",
            table: "ExceptionCases");

        migrationBuilder.DropColumn(
            name: "CreatedAtUtc",
            table: "Employees");

        migrationBuilder.DropColumn(
            name: "CreatedBy",
            table: "Employees");

        migrationBuilder.DropColumn(
            name: "UpdatedAtUtc",
            table: "Employees");

        migrationBuilder.DropColumn(
            name: "UpdatedBy",
            table: "Employees");

        migrationBuilder.DropColumn(
            name: "CreatedBy",
            table: "Customers");

        migrationBuilder.DropColumn(
            name: "UpdatedAtUtc",
            table: "Customers");

        migrationBuilder.DropColumn(
            name: "UpdatedBy",
            table: "Customers");

        migrationBuilder.DropColumn(
            name: "CreatedAtUtc",
            table: "ConveyorLines");

        migrationBuilder.DropColumn(
            name: "CreatedBy",
            table: "ConveyorLines");

        migrationBuilder.DropColumn(
            name: "UpdatedAtUtc",
            table: "ConveyorLines");

        migrationBuilder.DropColumn(
            name: "UpdatedBy",
            table: "ConveyorLines");

        migrationBuilder.DropColumn(
            name: "CreatedAtUtc",
            table: "Carriers");

        migrationBuilder.DropColumn(
            name: "CreatedBy",
            table: "Carriers");

        migrationBuilder.DropColumn(
            name: "UpdatedAtUtc",
            table: "Carriers");

        migrationBuilder.DropColumn(
            name: "UpdatedBy",
            table: "Carriers");
    }
}
