using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParcelFlow.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261225190721_AddSaleTypeAndItemVat : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "SaleType",
            table: "Orders",
            type: "nvarchar(32)",
            maxLength: 32,
            nullable: false,
            defaultValue: "Receipt");

        migrationBuilder.AddColumn<int>(
            name: "VatPercent",
            table: "OrderItems",
            type: "int",
            nullable: false,
            defaultValue: 0);

        // The product form never sent a VAT rate, so 0% on existing rows is the column default, not a choice.
        migrationBuilder.Sql("UPDATE [Products] SET [VatPercent] = 23 WHERE [VatPercent] = 0;");
        migrationBuilder.Sql(
            "UPDATE i SET i.[VatPercent] = p.[VatPercent] " +
            "FROM [OrderItems] i INNER JOIN [Products] p ON p.[Id] = i.[ProductId];");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "SaleType",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "VatPercent",
            table: "OrderItems");
    }
}
