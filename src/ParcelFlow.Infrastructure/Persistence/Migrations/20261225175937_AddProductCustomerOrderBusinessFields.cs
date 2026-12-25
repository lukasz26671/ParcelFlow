using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParcelFlow.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261225175937_AddProductCustomerOrderBusinessFields : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Barcode",
            table: "Products",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Description",
            table: "Products",
            type: "nvarchar(2000)",
            maxLength: 2000,
            nullable: true);

        migrationBuilder.AddColumn<decimal>(
            name: "HeightCm",
            table: "Products",
            type: "decimal(10,2)",
            precision: 10,
            scale: 2,
            nullable: true);

        migrationBuilder.AddColumn<decimal>(
            name: "LengthCm",
            table: "Products",
            type: "decimal(10,2)",
            precision: 10,
            scale: 2,
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "VatPercent",
            table: "Products",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<decimal>(
            name: "WidthCm",
            table: "Products",
            type: "decimal(10,2)",
            precision: 10,
            scale: 2,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "DeliveryAddressLine1",
            table: "Orders",
            type: "nvarchar(256)",
            maxLength: 256,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "DeliveryAddressLine2",
            table: "Orders",
            type: "nvarchar(256)",
            maxLength: 256,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "DeliveryCity",
            table: "Orders",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "DeliveryCountry",
            table: "Orders",
            type: "nvarchar(64)",
            maxLength: 64,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "DeliveryPostalCode",
            table: "Orders",
            type: "nvarchar(32)",
            maxLength: 32,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Priority",
            table: "Orders",
            type: "nvarchar(32)",
            maxLength: 32,
            nullable: false,
            defaultValue: "Normal");

        migrationBuilder.AddColumn<string>(
            name: "RecipientName",
            table: "Orders",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "RecipientPhone",
            table: "Orders",
            type: "nvarchar(64)",
            maxLength: 64,
            nullable: true);

        migrationBuilder.AddColumn<DateOnly>(
            name: "RequestedDeliveryDate",
            table: "Orders",
            type: "date",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "ContactPerson",
            table: "Customers",
            type: "nvarchar(200)",
            maxLength: 200,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "TaxIdentifier",
            table: "Customers",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Barcode",
            table: "Products");

        migrationBuilder.DropColumn(
            name: "Description",
            table: "Products");

        migrationBuilder.DropColumn(
            name: "HeightCm",
            table: "Products");

        migrationBuilder.DropColumn(
            name: "LengthCm",
            table: "Products");

        migrationBuilder.DropColumn(
            name: "VatPercent",
            table: "Products");

        migrationBuilder.DropColumn(
            name: "WidthCm",
            table: "Products");

        migrationBuilder.DropColumn(
            name: "DeliveryAddressLine1",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "DeliveryAddressLine2",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "DeliveryCity",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "DeliveryCountry",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "DeliveryPostalCode",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "Priority",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "RecipientName",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "RecipientPhone",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "RequestedDeliveryDate",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "ContactPerson",
            table: "Customers");

        migrationBuilder.DropColumn(
            name: "TaxIdentifier",
            table: "Customers");
    }
}
