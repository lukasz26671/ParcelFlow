using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Customers;
using ParcelFlow.Domain.Entities.Exceptions;
using ParcelFlow.Domain.Entities.Orders;
using ParcelFlow.Infrastructure.Persistence;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.IntegrationTests;

[Collection("sqlserver")]
public sealed class SchemaTests(SqlServerFixture fixture)
{
    private static readonly string[] ExpectedTables =
    [
        "Customers",
        "Employees",
        "ProductCategories",
        "Carriers",
        "PackageTypes",
        "ConveyorLines",
        "Products",
        "Orders",
        "OrderItems",
        "PackingStations",
        "Packages",
        "PackageItems",
        "SortingZones",
        "Shipments",
        "ShipmentEvents",
        "ExceptionCases",
        "AuditEntries",
        "DocumentNumberSeries",
    ];

    [Fact]
    public async Task Schema_contains_all_sixteen_tables_and_foreign_keys()
    {
        Assert.True(fixture.IsAvailable, "Set ConnectionStrings__ParcelFlow for schema tests.");

        await using var connection = new SqlConnection(fixture.ConnectionString);
        await connection.OpenAsync();

        await using var tablesCmd = new SqlCommand(
            """
            SELECT TABLE_NAME
            FROM INFORMATION_SCHEMA.TABLES
            WHERE TABLE_TYPE = 'BASE TABLE' AND TABLE_SCHEMA = 'dbo'
            """,
            connection);
        var tables = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        await using (var reader = await tablesCmd.ExecuteReaderAsync())
        {
            while (await reader.ReadAsync())
            {
                tables.Add(reader.GetString(0));
            }
        }

        foreach (var expected in ExpectedTables)
        {
            Assert.Contains(expected, tables);
        }

        Assert.True(tables.Count >= 16);

        await using var fkCmd = new SqlCommand(
            """
            SELECT COUNT(*)
            FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS
            """,
            connection);
        var fkCount = (int)(await fkCmd.ExecuteScalarAsync())!;
        Assert.True(fkCount >= 10, $"Expected at least 10 FK constraints, found {fkCount}.");
    }

    [Fact]
    public async Task Seed_is_idempotent_and_unique_indexes_are_enforced()
    {
        Assert.True(fixture.IsAvailable, "Set ConnectionStrings__ParcelFlow for schema tests.");

        await using var db = fixture.CreateContext();
        var before = await db.Customers.CountAsync();
        await new DemoDataSeeder(db, Microsoft.Extensions.Logging.Abstractions.NullLogger<DemoDataSeeder>.Instance)
            .SeedAsync();
        var after = await db.Customers.CountAsync();
        Assert.Equal(before, after);

        db.Customers.Add(Customer.Create(
            "K00001",
            "Duplicate code",
            null,
            null,
            null,
            null,
            null,
            null,
            true,
            DateTimeOffset.UtcNow));

        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    [Fact]
    public async Task Restrict_delete_blocks_removing_referenced_customer()
    {
        Assert.True(fixture.IsAvailable, "Set ConnectionStrings__ParcelFlow for schema tests.");

        await using var db = fixture.CreateContext();
        var customer = await db.Customers.SingleAsync(x => x.Id == DemoDataSeeder.CustomerId);
        db.Customers.Remove(customer);
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    [Fact]
    public async Task Cascade_delete_removes_order_items_with_order()
    {
        Assert.True(fixture.IsAvailable, "Set ConnectionStrings__ParcelFlow for schema tests.");

        await using var db = fixture.CreateContext();
        var orderId = OrderId.New();
        var itemId = OrderItemId.New();

        db.Orders.Add(Order.Create(
            DemoDataSeeder.CustomerId,
            $"ORD-TEST-{orderId.Value:N}"[..20],
            DateTimeOffset.UtcNow,
            null,
            id: orderId));
        db.OrderItems.Add(OrderItem.Create(orderId, DemoDataSeeder.ProductId, 1, 10m, itemId));
        await db.SaveChangesAsync();

        var order = await db.Orders.SingleAsync(x => x.Id == orderId);
        db.Orders.Remove(order);
        await db.SaveChangesAsync();

        Assert.False(await db.OrderItems.AnyAsync(x => x.Id == itemId));
    }

    [Fact]
    public async Task Exception_case_requires_package_or_shipment()
    {
        Assert.True(fixture.IsAvailable, "Set ConnectionStrings__ParcelFlow for schema tests.");

        await using var db = fixture.CreateContext();
        var otherReasonId = await db.ExceptionReasonCodes
            .Where(r => r.Code == "OTHER")
            .Select(r => r.Id)
            .SingleAsync();
        db.ExceptionCases.Add(ExceptionCase.Open(
            $"EXC-{Guid.NewGuid():N}"[..20],
            otherReasonId,
            "Missing target",
            DateTimeOffset.UtcNow,
            null,
            null,
            null,
            null));

        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    [Fact]
    public async Task Ef_materializes_entities_with_private_constructors_and_setters()
    {
        Assert.True(fixture.IsAvailable, "Set ConnectionStrings__ParcelFlow for schema tests.");

        await using var db = fixture.CreateContext();

        var customer = await db.Customers.AsNoTracking()
            .SingleAsync(x => x.Id == DemoDataSeeder.CustomerId);
        Assert.Equal("K00001", customer.Code);
        Assert.False(string.IsNullOrWhiteSpace(customer.Name));

        var order = await db.Orders.AsNoTracking()
            .Include(o => o.Items)
            .SingleAsync(x => x.Id == DemoDataSeeder.OrderId);
        Assert.Equal("ZAM-2026-000001", order.OrderNumber);
        Assert.NotEmpty(order.Items);

        var package = await db.Packages.AsNoTracking()
            .SingleAsync(x => x.Id == DemoDataSeeder.PackageId);
        Assert.Equal("PAC-2026-000001", package.PackageNumber);

        var shipment = await db.Shipments.AsNoTracking()
            .Include(s => s.Events)
            .SingleAsync(x => x.Id == DemoDataSeeder.ShipmentId);
        Assert.Equal("152600000001", shipment.TrackingNumber);
        Assert.NotEmpty(shipment.Events);

        var exceptionCase = await db.ExceptionCases.AsNoTracking()
            .SingleAsync(x => x.Id == DemoDataSeeder.ExceptionCaseId);
        Assert.Equal("WYJ-2026-000001", exceptionCase.CaseNumber);
        Assert.Equal(ExceptionCaseStatus.Open, exceptionCase.Status);
    }
}
