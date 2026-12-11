using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParcelFlow.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261211185957_AuditActorEmployeeFk : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "CreatedBy",
            table: "SortingZones");

        migrationBuilder.DropColumn(
            name: "UpdatedBy",
            table: "SortingZones");

        migrationBuilder.DropColumn(
            name: "CreatedBy",
            table: "Shipments");

        migrationBuilder.DropColumn(
            name: "UpdatedBy",
            table: "Shipments");

        migrationBuilder.DropColumn(
            name: "CreatedBy",
            table: "Products");

        migrationBuilder.DropColumn(
            name: "UpdatedBy",
            table: "Products");

        migrationBuilder.DropColumn(
            name: "CreatedBy",
            table: "ProductCategories");

        migrationBuilder.DropColumn(
            name: "UpdatedBy",
            table: "ProductCategories");

        migrationBuilder.DropColumn(
            name: "CreatedBy",
            table: "PackingStations");

        migrationBuilder.DropColumn(
            name: "UpdatedBy",
            table: "PackingStations");

        migrationBuilder.DropColumn(
            name: "CreatedBy",
            table: "PackageTypes");

        migrationBuilder.DropColumn(
            name: "UpdatedBy",
            table: "PackageTypes");

        migrationBuilder.DropColumn(
            name: "CreatedBy",
            table: "Packages");

        migrationBuilder.DropColumn(
            name: "UpdatedBy",
            table: "Packages");

        migrationBuilder.DropColumn(
            name: "CreatedBy",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "UpdatedBy",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "CreatedBy",
            table: "ExceptionReasonCodes");

        migrationBuilder.DropColumn(
            name: "UpdatedBy",
            table: "ExceptionReasonCodes");

        migrationBuilder.DropColumn(
            name: "CreatedBy",
            table: "ExceptionCases");

        migrationBuilder.DropColumn(
            name: "UpdatedBy",
            table: "ExceptionCases");

        migrationBuilder.DropColumn(
            name: "CreatedBy",
            table: "Employees");

        migrationBuilder.DropColumn(
            name: "UpdatedBy",
            table: "Employees");

        migrationBuilder.DropColumn(
            name: "CreatedBy",
            table: "Customers");

        migrationBuilder.DropColumn(
            name: "UpdatedBy",
            table: "Customers");

        migrationBuilder.DropColumn(
            name: "CreatedBy",
            table: "ConveyorLines");

        migrationBuilder.DropColumn(
            name: "UpdatedBy",
            table: "ConveyorLines");

        migrationBuilder.DropColumn(
            name: "CreatedBy",
            table: "Carriers");

        migrationBuilder.DropColumn(
            name: "UpdatedBy",
            table: "Carriers");

        migrationBuilder.AddColumn<Guid>(
            name: "CreatedById",
            table: "SortingZones",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "UpdatedById",
            table: "SortingZones",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "CreatedById",
            table: "Shipments",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "UpdatedById",
            table: "Shipments",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "CreatedById",
            table: "Products",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "UpdatedById",
            table: "Products",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "CreatedById",
            table: "ProductCategories",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "UpdatedById",
            table: "ProductCategories",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "CreatedById",
            table: "PackingStations",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "UpdatedById",
            table: "PackingStations",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "CreatedById",
            table: "PackageTypes",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "UpdatedById",
            table: "PackageTypes",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "CreatedById",
            table: "Packages",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "UpdatedById",
            table: "Packages",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "CreatedById",
            table: "Orders",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "UpdatedById",
            table: "Orders",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "CreatedById",
            table: "ExceptionReasonCodes",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "UpdatedById",
            table: "ExceptionReasonCodes",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "CreatedById",
            table: "ExceptionCases",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "UpdatedById",
            table: "ExceptionCases",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "CreatedById",
            table: "Employees",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "UpdatedById",
            table: "Employees",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "CreatedById",
            table: "Customers",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "UpdatedById",
            table: "Customers",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "CreatedById",
            table: "ConveyorLines",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "UpdatedById",
            table: "ConveyorLines",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "CreatedById",
            table: "Carriers",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "UpdatedById",
            table: "Carriers",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_SortingZones_CreatedById",
            table: "SortingZones",
            column: "CreatedById");

        migrationBuilder.CreateIndex(
            name: "IX_SortingZones_UpdatedById",
            table: "SortingZones",
            column: "UpdatedById");

        migrationBuilder.CreateIndex(
            name: "IX_Shipments_CreatedById",
            table: "Shipments",
            column: "CreatedById");

        migrationBuilder.CreateIndex(
            name: "IX_Shipments_UpdatedById",
            table: "Shipments",
            column: "UpdatedById");

        migrationBuilder.CreateIndex(
            name: "IX_Products_CreatedById",
            table: "Products",
            column: "CreatedById");

        migrationBuilder.CreateIndex(
            name: "IX_Products_UpdatedById",
            table: "Products",
            column: "UpdatedById");

        migrationBuilder.CreateIndex(
            name: "IX_ProductCategories_CreatedById",
            table: "ProductCategories",
            column: "CreatedById");

        migrationBuilder.CreateIndex(
            name: "IX_ProductCategories_UpdatedById",
            table: "ProductCategories",
            column: "UpdatedById");

        migrationBuilder.CreateIndex(
            name: "IX_PackingStations_CreatedById",
            table: "PackingStations",
            column: "CreatedById");

        migrationBuilder.CreateIndex(
            name: "IX_PackingStations_UpdatedById",
            table: "PackingStations",
            column: "UpdatedById");

        migrationBuilder.CreateIndex(
            name: "IX_PackageTypes_CreatedById",
            table: "PackageTypes",
            column: "CreatedById");

        migrationBuilder.CreateIndex(
            name: "IX_PackageTypes_UpdatedById",
            table: "PackageTypes",
            column: "UpdatedById");

        migrationBuilder.CreateIndex(
            name: "IX_Packages_CreatedById",
            table: "Packages",
            column: "CreatedById");

        migrationBuilder.CreateIndex(
            name: "IX_Packages_UpdatedById",
            table: "Packages",
            column: "UpdatedById");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_CreatedById",
            table: "Orders",
            column: "CreatedById");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_UpdatedById",
            table: "Orders",
            column: "UpdatedById");

        migrationBuilder.CreateIndex(
            name: "IX_ExceptionReasonCodes_CreatedById",
            table: "ExceptionReasonCodes",
            column: "CreatedById");

        migrationBuilder.CreateIndex(
            name: "IX_ExceptionReasonCodes_UpdatedById",
            table: "ExceptionReasonCodes",
            column: "UpdatedById");

        migrationBuilder.CreateIndex(
            name: "IX_ExceptionCases_CreatedById",
            table: "ExceptionCases",
            column: "CreatedById");

        migrationBuilder.CreateIndex(
            name: "IX_ExceptionCases_UpdatedById",
            table: "ExceptionCases",
            column: "UpdatedById");

        migrationBuilder.CreateIndex(
            name: "IX_Employees_CreatedById",
            table: "Employees",
            column: "CreatedById");

        migrationBuilder.CreateIndex(
            name: "IX_Employees_UpdatedById",
            table: "Employees",
            column: "UpdatedById");

        migrationBuilder.CreateIndex(
            name: "IX_Customers_CreatedById",
            table: "Customers",
            column: "CreatedById");

        migrationBuilder.CreateIndex(
            name: "IX_Customers_UpdatedById",
            table: "Customers",
            column: "UpdatedById");

        migrationBuilder.CreateIndex(
            name: "IX_ConveyorLines_CreatedById",
            table: "ConveyorLines",
            column: "CreatedById");

        migrationBuilder.CreateIndex(
            name: "IX_ConveyorLines_UpdatedById",
            table: "ConveyorLines",
            column: "UpdatedById");

        migrationBuilder.CreateIndex(
            name: "IX_Carriers_CreatedById",
            table: "Carriers",
            column: "CreatedById");

        migrationBuilder.CreateIndex(
            name: "IX_Carriers_UpdatedById",
            table: "Carriers",
            column: "UpdatedById");

        migrationBuilder.AddForeignKey(
            name: "FK_Carriers_Employees_CreatedById",
            table: "Carriers",
            column: "CreatedById",
            principalTable: "Employees",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Carriers_Employees_UpdatedById",
            table: "Carriers",
            column: "UpdatedById",
            principalTable: "Employees",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_ConveyorLines_Employees_CreatedById",
            table: "ConveyorLines",
            column: "CreatedById",
            principalTable: "Employees",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_ConveyorLines_Employees_UpdatedById",
            table: "ConveyorLines",
            column: "UpdatedById",
            principalTable: "Employees",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Customers_Employees_CreatedById",
            table: "Customers",
            column: "CreatedById",
            principalTable: "Employees",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Customers_Employees_UpdatedById",
            table: "Customers",
            column: "UpdatedById",
            principalTable: "Employees",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Employees_Employees_CreatedById",
            table: "Employees",
            column: "CreatedById",
            principalTable: "Employees",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Employees_Employees_UpdatedById",
            table: "Employees",
            column: "UpdatedById",
            principalTable: "Employees",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_ExceptionCases_Employees_CreatedById",
            table: "ExceptionCases",
            column: "CreatedById",
            principalTable: "Employees",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_ExceptionCases_Employees_UpdatedById",
            table: "ExceptionCases",
            column: "UpdatedById",
            principalTable: "Employees",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_ExceptionReasonCodes_Employees_CreatedById",
            table: "ExceptionReasonCodes",
            column: "CreatedById",
            principalTable: "Employees",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_ExceptionReasonCodes_Employees_UpdatedById",
            table: "ExceptionReasonCodes",
            column: "UpdatedById",
            principalTable: "Employees",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Orders_Employees_CreatedById",
            table: "Orders",
            column: "CreatedById",
            principalTable: "Employees",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Orders_Employees_UpdatedById",
            table: "Orders",
            column: "UpdatedById",
            principalTable: "Employees",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Packages_Employees_CreatedById",
            table: "Packages",
            column: "CreatedById",
            principalTable: "Employees",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Packages_Employees_UpdatedById",
            table: "Packages",
            column: "UpdatedById",
            principalTable: "Employees",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_PackageTypes_Employees_CreatedById",
            table: "PackageTypes",
            column: "CreatedById",
            principalTable: "Employees",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_PackageTypes_Employees_UpdatedById",
            table: "PackageTypes",
            column: "UpdatedById",
            principalTable: "Employees",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_PackingStations_Employees_CreatedById",
            table: "PackingStations",
            column: "CreatedById",
            principalTable: "Employees",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_PackingStations_Employees_UpdatedById",
            table: "PackingStations",
            column: "UpdatedById",
            principalTable: "Employees",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_ProductCategories_Employees_CreatedById",
            table: "ProductCategories",
            column: "CreatedById",
            principalTable: "Employees",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_ProductCategories_Employees_UpdatedById",
            table: "ProductCategories",
            column: "UpdatedById",
            principalTable: "Employees",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Products_Employees_CreatedById",
            table: "Products",
            column: "CreatedById",
            principalTable: "Employees",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Products_Employees_UpdatedById",
            table: "Products",
            column: "UpdatedById",
            principalTable: "Employees",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Shipments_Employees_CreatedById",
            table: "Shipments",
            column: "CreatedById",
            principalTable: "Employees",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Shipments_Employees_UpdatedById",
            table: "Shipments",
            column: "UpdatedById",
            principalTable: "Employees",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_SortingZones_Employees_CreatedById",
            table: "SortingZones",
            column: "CreatedById",
            principalTable: "Employees",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_SortingZones_Employees_UpdatedById",
            table: "SortingZones",
            column: "UpdatedById",
            principalTable: "Employees",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Carriers_Employees_CreatedById",
            table: "Carriers");

        migrationBuilder.DropForeignKey(
            name: "FK_Carriers_Employees_UpdatedById",
            table: "Carriers");

        migrationBuilder.DropForeignKey(
            name: "FK_ConveyorLines_Employees_CreatedById",
            table: "ConveyorLines");

        migrationBuilder.DropForeignKey(
            name: "FK_ConveyorLines_Employees_UpdatedById",
            table: "ConveyorLines");

        migrationBuilder.DropForeignKey(
            name: "FK_Customers_Employees_CreatedById",
            table: "Customers");

        migrationBuilder.DropForeignKey(
            name: "FK_Customers_Employees_UpdatedById",
            table: "Customers");

        migrationBuilder.DropForeignKey(
            name: "FK_Employees_Employees_CreatedById",
            table: "Employees");

        migrationBuilder.DropForeignKey(
            name: "FK_Employees_Employees_UpdatedById",
            table: "Employees");

        migrationBuilder.DropForeignKey(
            name: "FK_ExceptionCases_Employees_CreatedById",
            table: "ExceptionCases");

        migrationBuilder.DropForeignKey(
            name: "FK_ExceptionCases_Employees_UpdatedById",
            table: "ExceptionCases");

        migrationBuilder.DropForeignKey(
            name: "FK_ExceptionReasonCodes_Employees_CreatedById",
            table: "ExceptionReasonCodes");

        migrationBuilder.DropForeignKey(
            name: "FK_ExceptionReasonCodes_Employees_UpdatedById",
            table: "ExceptionReasonCodes");

        migrationBuilder.DropForeignKey(
            name: "FK_Orders_Employees_CreatedById",
            table: "Orders");

        migrationBuilder.DropForeignKey(
            name: "FK_Orders_Employees_UpdatedById",
            table: "Orders");

        migrationBuilder.DropForeignKey(
            name: "FK_Packages_Employees_CreatedById",
            table: "Packages");

        migrationBuilder.DropForeignKey(
            name: "FK_Packages_Employees_UpdatedById",
            table: "Packages");

        migrationBuilder.DropForeignKey(
            name: "FK_PackageTypes_Employees_CreatedById",
            table: "PackageTypes");

        migrationBuilder.DropForeignKey(
            name: "FK_PackageTypes_Employees_UpdatedById",
            table: "PackageTypes");

        migrationBuilder.DropForeignKey(
            name: "FK_PackingStations_Employees_CreatedById",
            table: "PackingStations");

        migrationBuilder.DropForeignKey(
            name: "FK_PackingStations_Employees_UpdatedById",
            table: "PackingStations");

        migrationBuilder.DropForeignKey(
            name: "FK_ProductCategories_Employees_CreatedById",
            table: "ProductCategories");

        migrationBuilder.DropForeignKey(
            name: "FK_ProductCategories_Employees_UpdatedById",
            table: "ProductCategories");

        migrationBuilder.DropForeignKey(
            name: "FK_Products_Employees_CreatedById",
            table: "Products");

        migrationBuilder.DropForeignKey(
            name: "FK_Products_Employees_UpdatedById",
            table: "Products");

        migrationBuilder.DropForeignKey(
            name: "FK_Shipments_Employees_CreatedById",
            table: "Shipments");

        migrationBuilder.DropForeignKey(
            name: "FK_Shipments_Employees_UpdatedById",
            table: "Shipments");

        migrationBuilder.DropForeignKey(
            name: "FK_SortingZones_Employees_CreatedById",
            table: "SortingZones");

        migrationBuilder.DropForeignKey(
            name: "FK_SortingZones_Employees_UpdatedById",
            table: "SortingZones");

        migrationBuilder.DropIndex(
            name: "IX_SortingZones_CreatedById",
            table: "SortingZones");

        migrationBuilder.DropIndex(
            name: "IX_SortingZones_UpdatedById",
            table: "SortingZones");

        migrationBuilder.DropIndex(
            name: "IX_Shipments_CreatedById",
            table: "Shipments");

        migrationBuilder.DropIndex(
            name: "IX_Shipments_UpdatedById",
            table: "Shipments");

        migrationBuilder.DropIndex(
            name: "IX_Products_CreatedById",
            table: "Products");

        migrationBuilder.DropIndex(
            name: "IX_Products_UpdatedById",
            table: "Products");

        migrationBuilder.DropIndex(
            name: "IX_ProductCategories_CreatedById",
            table: "ProductCategories");

        migrationBuilder.DropIndex(
            name: "IX_ProductCategories_UpdatedById",
            table: "ProductCategories");

        migrationBuilder.DropIndex(
            name: "IX_PackingStations_CreatedById",
            table: "PackingStations");

        migrationBuilder.DropIndex(
            name: "IX_PackingStations_UpdatedById",
            table: "PackingStations");

        migrationBuilder.DropIndex(
            name: "IX_PackageTypes_CreatedById",
            table: "PackageTypes");

        migrationBuilder.DropIndex(
            name: "IX_PackageTypes_UpdatedById",
            table: "PackageTypes");

        migrationBuilder.DropIndex(
            name: "IX_Packages_CreatedById",
            table: "Packages");

        migrationBuilder.DropIndex(
            name: "IX_Packages_UpdatedById",
            table: "Packages");

        migrationBuilder.DropIndex(
            name: "IX_Orders_CreatedById",
            table: "Orders");

        migrationBuilder.DropIndex(
            name: "IX_Orders_UpdatedById",
            table: "Orders");

        migrationBuilder.DropIndex(
            name: "IX_ExceptionReasonCodes_CreatedById",
            table: "ExceptionReasonCodes");

        migrationBuilder.DropIndex(
            name: "IX_ExceptionReasonCodes_UpdatedById",
            table: "ExceptionReasonCodes");

        migrationBuilder.DropIndex(
            name: "IX_ExceptionCases_CreatedById",
            table: "ExceptionCases");

        migrationBuilder.DropIndex(
            name: "IX_ExceptionCases_UpdatedById",
            table: "ExceptionCases");

        migrationBuilder.DropIndex(
            name: "IX_Employees_CreatedById",
            table: "Employees");

        migrationBuilder.DropIndex(
            name: "IX_Employees_UpdatedById",
            table: "Employees");

        migrationBuilder.DropIndex(
            name: "IX_Customers_CreatedById",
            table: "Customers");

        migrationBuilder.DropIndex(
            name: "IX_Customers_UpdatedById",
            table: "Customers");

        migrationBuilder.DropIndex(
            name: "IX_ConveyorLines_CreatedById",
            table: "ConveyorLines");

        migrationBuilder.DropIndex(
            name: "IX_ConveyorLines_UpdatedById",
            table: "ConveyorLines");

        migrationBuilder.DropIndex(
            name: "IX_Carriers_CreatedById",
            table: "Carriers");

        migrationBuilder.DropIndex(
            name: "IX_Carriers_UpdatedById",
            table: "Carriers");

        migrationBuilder.DropColumn(
            name: "CreatedById",
            table: "SortingZones");

        migrationBuilder.DropColumn(
            name: "UpdatedById",
            table: "SortingZones");

        migrationBuilder.DropColumn(
            name: "CreatedById",
            table: "Shipments");

        migrationBuilder.DropColumn(
            name: "UpdatedById",
            table: "Shipments");

        migrationBuilder.DropColumn(
            name: "CreatedById",
            table: "Products");

        migrationBuilder.DropColumn(
            name: "UpdatedById",
            table: "Products");

        migrationBuilder.DropColumn(
            name: "CreatedById",
            table: "ProductCategories");

        migrationBuilder.DropColumn(
            name: "UpdatedById",
            table: "ProductCategories");

        migrationBuilder.DropColumn(
            name: "CreatedById",
            table: "PackingStations");

        migrationBuilder.DropColumn(
            name: "UpdatedById",
            table: "PackingStations");

        migrationBuilder.DropColumn(
            name: "CreatedById",
            table: "PackageTypes");

        migrationBuilder.DropColumn(
            name: "UpdatedById",
            table: "PackageTypes");

        migrationBuilder.DropColumn(
            name: "CreatedById",
            table: "Packages");

        migrationBuilder.DropColumn(
            name: "UpdatedById",
            table: "Packages");

        migrationBuilder.DropColumn(
            name: "CreatedById",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "UpdatedById",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "CreatedById",
            table: "ExceptionReasonCodes");

        migrationBuilder.DropColumn(
            name: "UpdatedById",
            table: "ExceptionReasonCodes");

        migrationBuilder.DropColumn(
            name: "CreatedById",
            table: "ExceptionCases");

        migrationBuilder.DropColumn(
            name: "UpdatedById",
            table: "ExceptionCases");

        migrationBuilder.DropColumn(
            name: "CreatedById",
            table: "Employees");

        migrationBuilder.DropColumn(
            name: "UpdatedById",
            table: "Employees");

        migrationBuilder.DropColumn(
            name: "CreatedById",
            table: "Customers");

        migrationBuilder.DropColumn(
            name: "UpdatedById",
            table: "Customers");

        migrationBuilder.DropColumn(
            name: "CreatedById",
            table: "ConveyorLines");

        migrationBuilder.DropColumn(
            name: "UpdatedById",
            table: "ConveyorLines");

        migrationBuilder.DropColumn(
            name: "CreatedById",
            table: "Carriers");

        migrationBuilder.DropColumn(
            name: "UpdatedById",
            table: "Carriers");

        migrationBuilder.AddColumn<string>(
            name: "CreatedBy",
            table: "SortingZones",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "UpdatedBy",
            table: "SortingZones",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "CreatedBy",
            table: "Shipments",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "UpdatedBy",
            table: "Shipments",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "CreatedBy",
            table: "Products",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "UpdatedBy",
            table: "Products",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "CreatedBy",
            table: "ProductCategories",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "UpdatedBy",
            table: "ProductCategories",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "CreatedBy",
            table: "PackingStations",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "UpdatedBy",
            table: "PackingStations",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "CreatedBy",
            table: "PackageTypes",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "UpdatedBy",
            table: "PackageTypes",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "CreatedBy",
            table: "Packages",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "UpdatedBy",
            table: "Packages",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "CreatedBy",
            table: "Orders",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "UpdatedBy",
            table: "Orders",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "CreatedBy",
            table: "ExceptionReasonCodes",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "UpdatedBy",
            table: "ExceptionReasonCodes",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "CreatedBy",
            table: "ExceptionCases",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "UpdatedBy",
            table: "ExceptionCases",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "CreatedBy",
            table: "Employees",
            type: "nvarchar(128)",
            maxLength: 128,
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

        migrationBuilder.AddColumn<string>(
            name: "UpdatedBy",
            table: "Customers",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "CreatedBy",
            table: "ConveyorLines",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "UpdatedBy",
            table: "ConveyorLines",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "CreatedBy",
            table: "Carriers",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "UpdatedBy",
            table: "Carriers",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);
    }
}
