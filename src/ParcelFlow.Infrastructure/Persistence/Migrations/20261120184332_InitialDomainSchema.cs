using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParcelFlow.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261120184332_InitialDomainSchema : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Carriers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Code = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                TrackingUrlTemplate = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Carriers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ConveyorLines",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Code = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                Status = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConveyorLines", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Customers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Code = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                Phone = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                AddressLine1 = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                City = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                PostalCode = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true),
                Country = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Customers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Employees",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                EmployeeNumber = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                HiredOn = table.Column<DateOnly>(type: "date", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Employees", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "PackageTypes",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Code = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                LengthCm = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                WidthCm = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                HeightCm = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                MaxWeightKg = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PackageTypes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ProductCategories",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Code = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                Description = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProductCategories", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "SortingZones",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Code = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                ConveyorLineId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SortOrder = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SortingZones", x => x.Id);
                table.ForeignKey(
                    name: "FK_SortingZones_ConveyorLines_ConveyorLineId",
                    column: x => x.ConveyorLineId,
                    principalTable: "ConveyorLines",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Orders",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                OrderNumber = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                CustomerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Status = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                OrderedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                Notes = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true),
                RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Orders", x => x.Id);
                table.ForeignKey(
                    name: "FK_Orders_Customers_CustomerId",
                    column: x => x.CustomerId,
                    principalTable: "Customers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "PackingStations",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Code = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                AssignedEmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PackingStations", x => x.Id);
                table.ForeignKey(
                    name: "FK_PackingStations_Employees_AssignedEmployeeId",
                    column: x => x.AssignedEmployeeId,
                    principalTable: "Employees",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateTable(
            name: "Products",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Sku = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                ProductCategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                WeightKg = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Products", x => x.Id);
                table.ForeignKey(
                    name: "FK_Products_ProductCategories_ProductCategoryId",
                    column: x => x.ProductCategoryId,
                    principalTable: "ProductCategories",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Packages",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                PackageNumber = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                PackageTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                PackingStationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                PackedByEmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Status = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                WeightKg = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: true),
                PackedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Packages", x => x.Id);
                table.ForeignKey(
                    name: "FK_Packages_Employees_PackedByEmployeeId",
                    column: x => x.PackedByEmployeeId,
                    principalTable: "Employees",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Packages_Orders_OrderId",
                    column: x => x.OrderId,
                    principalTable: "Orders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Packages_PackageTypes_PackageTypeId",
                    column: x => x.PackageTypeId,
                    principalTable: "PackageTypes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Packages_PackingStations_PackingStationId",
                    column: x => x.PackingStationId,
                    principalTable: "PackingStations",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "OrderItems",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Quantity = table.Column<int>(type: "int", nullable: false),
                UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OrderItems", x => x.Id);
                table.CheckConstraint("CK_OrderItems_QuantityPositive", "[Quantity] > 0");
                table.ForeignKey(
                    name: "FK_OrderItems_Orders_OrderId",
                    column: x => x.OrderId,
                    principalTable: "Orders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_OrderItems_Products_ProductId",
                    column: x => x.ProductId,
                    principalTable: "Products",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Shipments",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                TrackingNumber = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                PackageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CarrierId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SortingZoneId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Status = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                ShippedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                DeliveredAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Shipments", x => x.Id);
                table.ForeignKey(
                    name: "FK_Shipments_Carriers_CarrierId",
                    column: x => x.CarrierId,
                    principalTable: "Carriers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Shipments_Packages_PackageId",
                    column: x => x.PackageId,
                    principalTable: "Packages",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Shipments_SortingZones_SortingZoneId",
                    column: x => x.SortingZoneId,
                    principalTable: "SortingZones",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateTable(
            name: "PackageItems",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                PackageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                OrderItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Quantity = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PackageItems", x => x.Id);
                table.CheckConstraint("CK_PackageItems_QuantityPositive", "[Quantity] > 0");
                table.ForeignKey(
                    name: "FK_PackageItems_OrderItems_OrderItemId",
                    column: x => x.OrderItemId,
                    principalTable: "OrderItems",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PackageItems_Packages_PackageId",
                    column: x => x.PackageId,
                    principalTable: "Packages",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ExceptionCases",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CaseNumber = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                PackageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                ShipmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                AssignedEmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Status = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                Reason = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false),
                OpenedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                ResolvedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ExceptionCases", x => x.Id);
                table.CheckConstraint("CK_ExceptionCases_PackageOrShipment", "[PackageId] IS NOT NULL OR [ShipmentId] IS NOT NULL");
                table.ForeignKey(
                    name: "FK_ExceptionCases_Employees_AssignedEmployeeId",
                    column: x => x.AssignedEmployeeId,
                    principalTable: "Employees",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_ExceptionCases_Packages_PackageId",
                    column: x => x.PackageId,
                    principalTable: "Packages",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ExceptionCases_Shipments_ShipmentId",
                    column: x => x.ShipmentId,
                    principalTable: "Shipments",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ShipmentEvents",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ShipmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                EventType = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                OccurredAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                Notes = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ShipmentEvents", x => x.Id);
                table.ForeignKey(
                    name: "FK_ShipmentEvents_Employees_EmployeeId",
                    column: x => x.EmployeeId,
                    principalTable: "Employees",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_ShipmentEvents_Shipments_ShipmentId",
                    column: x => x.ShipmentId,
                    principalTable: "Shipments",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Carriers_Code",
            table: "Carriers",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ConveyorLines_Code",
            table: "ConveyorLines",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Customers_Code",
            table: "Customers",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Employees_EmployeeNumber",
            table: "Employees",
            column: "EmployeeNumber",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ExceptionCases_AssignedEmployeeId",
            table: "ExceptionCases",
            column: "AssignedEmployeeId");

        migrationBuilder.CreateIndex(
            name: "IX_ExceptionCases_CaseNumber",
            table: "ExceptionCases",
            column: "CaseNumber",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ExceptionCases_PackageId",
            table: "ExceptionCases",
            column: "PackageId");

        migrationBuilder.CreateIndex(
            name: "IX_ExceptionCases_ShipmentId",
            table: "ExceptionCases",
            column: "ShipmentId");

        migrationBuilder.CreateIndex(
            name: "IX_OrderItems_OrderId_ProductId",
            table: "OrderItems",
            columns: new[] { "OrderId", "ProductId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_OrderItems_ProductId",
            table: "OrderItems",
            column: "ProductId");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_CustomerId",
            table: "Orders",
            column: "CustomerId");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_OrderNumber",
            table: "Orders",
            column: "OrderNumber",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PackageItems_OrderItemId",
            table: "PackageItems",
            column: "OrderItemId");

        migrationBuilder.CreateIndex(
            name: "IX_PackageItems_PackageId_OrderItemId",
            table: "PackageItems",
            columns: new[] { "PackageId", "OrderItemId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Packages_OrderId",
            table: "Packages",
            column: "OrderId");

        migrationBuilder.CreateIndex(
            name: "IX_Packages_PackageNumber",
            table: "Packages",
            column: "PackageNumber",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Packages_PackageTypeId",
            table: "Packages",
            column: "PackageTypeId");

        migrationBuilder.CreateIndex(
            name: "IX_Packages_PackedByEmployeeId",
            table: "Packages",
            column: "PackedByEmployeeId");

        migrationBuilder.CreateIndex(
            name: "IX_Packages_PackingStationId",
            table: "Packages",
            column: "PackingStationId");

        migrationBuilder.CreateIndex(
            name: "IX_PackageTypes_Code",
            table: "PackageTypes",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PackingStations_AssignedEmployeeId",
            table: "PackingStations",
            column: "AssignedEmployeeId");

        migrationBuilder.CreateIndex(
            name: "IX_PackingStations_Code",
            table: "PackingStations",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ProductCategories_Code",
            table: "ProductCategories",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Products_ProductCategoryId",
            table: "Products",
            column: "ProductCategoryId");

        migrationBuilder.CreateIndex(
            name: "IX_Products_Sku",
            table: "Products",
            column: "Sku",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ShipmentEvents_EmployeeId",
            table: "ShipmentEvents",
            column: "EmployeeId");

        migrationBuilder.CreateIndex(
            name: "IX_ShipmentEvents_ShipmentId_OccurredAtUtc",
            table: "ShipmentEvents",
            columns: new[] { "ShipmentId", "OccurredAtUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_Shipments_CarrierId",
            table: "Shipments",
            column: "CarrierId");

        migrationBuilder.CreateIndex(
            name: "IX_Shipments_PackageId",
            table: "Shipments",
            column: "PackageId",
            unique: true,
            filter: "[Status] IN (N'Created', N'HandedOver', N'InTransit')");

        migrationBuilder.CreateIndex(
            name: "IX_Shipments_SortingZoneId",
            table: "Shipments",
            column: "SortingZoneId");

        migrationBuilder.CreateIndex(
            name: "IX_Shipments_TrackingNumber",
            table: "Shipments",
            column: "TrackingNumber",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SortingZones_ConveyorLineId_Code",
            table: "SortingZones",
            columns: new[] { "ConveyorLineId", "Code" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ExceptionCases");

        migrationBuilder.DropTable(
            name: "PackageItems");

        migrationBuilder.DropTable(
            name: "ShipmentEvents");

        migrationBuilder.DropTable(
            name: "OrderItems");

        migrationBuilder.DropTable(
            name: "Shipments");

        migrationBuilder.DropTable(
            name: "Products");

        migrationBuilder.DropTable(
            name: "Carriers");

        migrationBuilder.DropTable(
            name: "Packages");

        migrationBuilder.DropTable(
            name: "SortingZones");

        migrationBuilder.DropTable(
            name: "ProductCategories");

        migrationBuilder.DropTable(
            name: "Orders");

        migrationBuilder.DropTable(
            name: "PackageTypes");

        migrationBuilder.DropTable(
            name: "PackingStations");

        migrationBuilder.DropTable(
            name: "ConveyorLines");

        migrationBuilder.DropTable(
            name: "Customers");

        migrationBuilder.DropTable(
            name: "Employees");
    }
}
