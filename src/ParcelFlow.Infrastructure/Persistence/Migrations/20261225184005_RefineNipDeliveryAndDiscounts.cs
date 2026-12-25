using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParcelFlow.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261225184005_RefineNipDeliveryAndDiscounts : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "TaxIdentifier",
            table: "Customers",
            newName: "Nip");

        migrationBuilder.AlterColumn<string>(
            name: "DeliveryAddressLine1",
            table: "Orders",
            type: "nvarchar(520)",
            maxLength: 520,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(256)",
            oldMaxLength: 256,
            oldNullable: true);

        migrationBuilder.Sql(
            """
            UPDATE [Orders]
            SET [DeliveryAddressLine1] = CASE
                WHEN NULLIF(LTRIM(RTRIM([DeliveryAddressLine1])), N'') IS NULL
                    THEN [DeliveryAddressLine2]
                ELSE CONCAT([DeliveryAddressLine1], N', ', [DeliveryAddressLine2])
            END
            WHERE NULLIF(LTRIM(RTRIM([DeliveryAddressLine2])), N'') IS NOT NULL;
            """);

        migrationBuilder.DropColumn(
            name: "DeliveryAddressLine2",
            table: "Orders");

        migrationBuilder.AddColumn<string>(
            name: "DiscountType",
            table: "Orders",
            type: "nvarchar(32)",
            maxLength: 32,
            nullable: true);

        migrationBuilder.AddColumn<decimal>(
            name: "DiscountValue",
            table: "Orders",
            type: "decimal(18,2)",
            precision: 18,
            scale: 2,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "DiscountType",
            table: "OrderItems",
            type: "nvarchar(32)",
            maxLength: 32,
            nullable: true);

        migrationBuilder.AddColumn<decimal>(
            name: "DiscountValue",
            table: "OrderItems",
            type: "decimal(18,2)",
            precision: 18,
            scale: 2,
            nullable: true);

        migrationBuilder.AddCheckConstraint(
            name: "CK_Orders_DiscountConfiguration",
            table: "Orders",
            sql: "([DiscountType] IS NULL AND [DiscountValue] IS NULL) OR ([DiscountType] IS NOT NULL AND [DiscountType] = N'FixedAmount' AND [DiscountValue] IS NOT NULL AND [DiscountValue] >= 0) OR ([DiscountType] IS NOT NULL AND [DiscountType] = N'Percentage' AND [DiscountValue] IS NOT NULL AND [DiscountValue] BETWEEN 0 AND 100)");

        migrationBuilder.AddCheckConstraint(
            name: "CK_OrderItems_DiscountConfiguration",
            table: "OrderItems",
            sql: "([DiscountType] IS NULL AND [DiscountValue] IS NULL) OR ([DiscountType] IS NOT NULL AND [DiscountType] = N'FixedAmount' AND [DiscountValue] IS NOT NULL AND [DiscountValue] >= 0) OR ([DiscountType] IS NOT NULL AND [DiscountType] = N'Percentage' AND [DiscountValue] IS NOT NULL AND [DiscountValue] BETWEEN 0 AND 100)");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropCheckConstraint(
            name: "CK_Orders_DiscountConfiguration",
            table: "Orders");

        migrationBuilder.DropCheckConstraint(
            name: "CK_OrderItems_DiscountConfiguration",
            table: "OrderItems");

        migrationBuilder.DropColumn(
            name: "DiscountType",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "DiscountValue",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "DiscountType",
            table: "OrderItems");

        migrationBuilder.DropColumn(
            name: "DiscountValue",
            table: "OrderItems");

        migrationBuilder.RenameColumn(
            name: "Nip",
            table: "Customers",
            newName: "TaxIdentifier");

        migrationBuilder.AddColumn<string>(
            name: "DeliveryAddressLine2",
            table: "Orders",
            type: "nvarchar(256)",
            maxLength: 256,
            nullable: true);
    }
}
