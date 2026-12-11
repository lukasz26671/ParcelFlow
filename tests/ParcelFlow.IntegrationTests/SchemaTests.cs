using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ParcelFlow.Domain.Entities;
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

        db.Customers.Add(new Customer
        {
            Id = CustomerId.New(),
            Code = "K00001",
            Name = "Duplicate code",
            CreatedAtUtc = DateTimeOffset.UtcNow,
        });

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

        db.Orders.Add(new Order
        {
            Id = orderId,
            OrderNumber = $"ORD-TEST-{orderId.Value:N}"[..20],
            CustomerId = DemoDataSeeder.CustomerId,
            Status = OrderStatus.Received,
            OrderedAtUtc = DateTimeOffset.UtcNow,
        });
        db.OrderItems.Add(new OrderItem
        {
            Id = itemId,
            OrderId = orderId,
            ProductId = DemoDataSeeder.ProductId,
            Quantity = 1,
            UnitPrice = 10m,
        });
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
        db.ExceptionCases.Add(new ExceptionCase
        {
            Id = ExceptionCaseId.New(),
            CaseNumber = $"EXC-{Guid.NewGuid():N}"[..20],
            ExceptionReasonCodeId = otherReasonId,
            Reason = "Missing target",
            OpenedAtUtc = DateTimeOffset.UtcNow,
        });

        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }
}
