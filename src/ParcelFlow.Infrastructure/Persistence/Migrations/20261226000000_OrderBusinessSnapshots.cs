using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using ParcelFlow.Infrastructure.Persistence;

#nullable disable

namespace ParcelFlow.Infrastructure.Persistence.Migrations;

[DbContext(typeof(ParcelFlowDbContext))]
[Migration("20261226000000_OrderBusinessSnapshots")]
public sealed class OrderBusinessSnapshots : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "CustomerCodeSnapshot", table: "Orders", type: "nvarchar(32)", maxLength: 32, nullable: true);
        migrationBuilder.AddColumn<string>(
            name: "CustomerNameSnapshot", table: "Orders", type: "nvarchar(200)", maxLength: 200, nullable: true);
        migrationBuilder.AddColumn<string>(
            name: "CustomerEmailSnapshot", table: "Orders", type: "nvarchar(256)", maxLength: 256, nullable: true);
        migrationBuilder.AddColumn<string>(
            name: "CustomerPhoneSnapshot", table: "Orders", type: "nvarchar(64)", maxLength: 64, nullable: true);
        migrationBuilder.AddColumn<string>(
            name: "CustomerAddressLine1Snapshot", table: "Orders", type: "nvarchar(256)", maxLength: 256, nullable: true);
        migrationBuilder.AddColumn<string>(
            name: "CustomerCitySnapshot", table: "Orders", type: "nvarchar(128)", maxLength: 128, nullable: true);
        migrationBuilder.AddColumn<string>(
            name: "CustomerPostalCodeSnapshot", table: "Orders", type: "nvarchar(32)", maxLength: 32, nullable: true);
        migrationBuilder.AddColumn<string>(
            name: "CustomerCountrySnapshot", table: "Orders", type: "nvarchar(64)", maxLength: 64, nullable: true);
        migrationBuilder.AddColumn<string>(
            name: "CustomerNipSnapshot", table: "Orders", type: "nvarchar(128)", maxLength: 128, nullable: true);
        migrationBuilder.AddColumn<string>(
            name: "CustomerContactPersonSnapshot", table: "Orders", type: "nvarchar(200)", maxLength: 200, nullable: true);
        migrationBuilder.AddColumn<string>(
            name: "ProductSkuSnapshot", table: "OrderItems", type: "nvarchar(64)", maxLength: 64, nullable: true);
        migrationBuilder.AddColumn<string>(
            name: "ProductNameSnapshot", table: "OrderItems", type: "nvarchar(200)", maxLength: 200, nullable: true);

        migrationBuilder.Sql(
            "UPDATE o SET " +
            "o.[CustomerCodeSnapshot] = c.[Code], " +
            "o.[CustomerNameSnapshot] = c.[Name], " +
            "o.[CustomerEmailSnapshot] = c.[Email], " +
            "o.[CustomerPhoneSnapshot] = c.[Phone], " +
            "o.[CustomerAddressLine1Snapshot] = c.[AddressLine1], " +
            "o.[CustomerCitySnapshot] = c.[City], " +
            "o.[CustomerPostalCodeSnapshot] = c.[PostalCode], " +
            "o.[CustomerCountrySnapshot] = c.[Country], " +
            "o.[CustomerNipSnapshot] = c.[Nip], " +
            "o.[CustomerContactPersonSnapshot] = c.[ContactPerson], " +
            "o.[RecipientName] = COALESCE(NULLIF(LTRIM(RTRIM(o.[RecipientName])), N''), NULLIF(LTRIM(RTRIM(c.[ContactPerson])), N''), c.[Name]), " +
            "o.[RecipientPhone] = COALESCE(NULLIF(LTRIM(RTRIM(o.[RecipientPhone])), N''), c.[Phone]), " +
            "o.[DeliveryAddressLine1] = COALESCE(NULLIF(LTRIM(RTRIM(o.[DeliveryAddressLine1])), N''), c.[AddressLine1]), " +
            "o.[DeliveryCity] = COALESCE(NULLIF(LTRIM(RTRIM(o.[DeliveryCity])), N''), c.[City]), " +
            "o.[DeliveryPostalCode] = COALESCE(NULLIF(LTRIM(RTRIM(o.[DeliveryPostalCode])), N''), c.[PostalCode]), " +
            "o.[DeliveryCountry] = COALESCE(NULLIF(LTRIM(RTRIM(o.[DeliveryCountry])), N''), c.[Country]) " +
            "FROM [Orders] o INNER JOIN [Customers] c ON c.[Id] = o.[CustomerId];");
        migrationBuilder.Sql(
            "UPDATE i SET i.[ProductSkuSnapshot] = p.[Sku], i.[ProductNameSnapshot] = p.[Name] " +
            "FROM [OrderItems] i INNER JOIN [Products] p ON p.[Id] = i.[ProductId];");

        migrationBuilder.AlterColumn<string>(
            name: "CustomerCodeSnapshot", table: "Orders", type: "nvarchar(32)", maxLength: 32, nullable: false,
            oldClrType: typeof(string), oldType: "nvarchar(32)", oldMaxLength: 32, oldNullable: true);
        migrationBuilder.AlterColumn<string>(
            name: "CustomerNameSnapshot", table: "Orders", type: "nvarchar(200)", maxLength: 200, nullable: false,
            oldClrType: typeof(string), oldType: "nvarchar(200)", oldMaxLength: 200, oldNullable: true);
        migrationBuilder.AlterColumn<string>(
            name: "ProductSkuSnapshot", table: "OrderItems", type: "nvarchar(64)", maxLength: 64, nullable: false,
            oldClrType: typeof(string), oldType: "nvarchar(64)", oldMaxLength: 64, oldNullable: true);
        migrationBuilder.AlterColumn<string>(
            name: "ProductNameSnapshot", table: "OrderItems", type: "nvarchar(200)", maxLength: 200, nullable: false,
            oldClrType: typeof(string), oldType: "nvarchar(200)", oldMaxLength: 200, oldNullable: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "CustomerCodeSnapshot", table: "Orders");
        migrationBuilder.DropColumn(name: "CustomerNameSnapshot", table: "Orders");
        migrationBuilder.DropColumn(name: "CustomerEmailSnapshot", table: "Orders");
        migrationBuilder.DropColumn(name: "CustomerPhoneSnapshot", table: "Orders");
        migrationBuilder.DropColumn(name: "CustomerAddressLine1Snapshot", table: "Orders");
        migrationBuilder.DropColumn(name: "CustomerCitySnapshot", table: "Orders");
        migrationBuilder.DropColumn(name: "CustomerPostalCodeSnapshot", table: "Orders");
        migrationBuilder.DropColumn(name: "CustomerCountrySnapshot", table: "Orders");
        migrationBuilder.DropColumn(name: "CustomerNipSnapshot", table: "Orders");
        migrationBuilder.DropColumn(name: "CustomerContactPersonSnapshot", table: "Orders");
        migrationBuilder.DropColumn(name: "ProductSkuSnapshot", table: "OrderItems");
        migrationBuilder.DropColumn(name: "ProductNameSnapshot", table: "OrderItems");
    }
}
