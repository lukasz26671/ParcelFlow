using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using ParcelFlow.Domain.Entities.Shipments;
using ParcelFlow.Domain.Ids;
using ParcelFlow.Infrastructure.Persistence;

namespace ParcelFlow.IntegrationTests;

[Collection("sqlserver")]
public sealed class ShipmentSliceTests : IClassFixture<WebApplicationFactory<Program>>
{
    

    private readonly HttpClient _client;
    private readonly SqlServerFixture _sql;

    public ShipmentSliceTests(WebApplicationFactory<Program> factory, SqlServerFixture sql)
    {
        _sql = sql;
        Assert.True(_sql.IsAvailable, "SQL Server is required for shipment slice tests.");

        _client = factory.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("environment", "Development");
            builder.UseSetting("Database:MigrateOnStartup", "true");
            builder.UseSetting("ConnectionStrings:ParcelFlow", _sql.ConnectionString!);
        }).CreateClient();
        _client.DefaultRequestHeaders.Add("X-ParcelFlow-Demo-Persona", "supervisor");
    }

    [Fact]
    public async Task Create_shipment_persists_with_created_event()
    {
        var packageId = await CreateSortedPackageAsync();

        var tracking = $"TRK-{Guid.NewGuid():N}"[..16].ToUpperInvariant();
        using var response = await _client.PostAsJsonAsync("/api/v1/shipments", new
        {
            trackingNumber = tracking,
            packageId,
            carrierId = DemoDataSeeder.CarrierId,
            sortingZoneId = DemoDataSeeder.SortingZoneId,
            employeeId = DemoDataSeeder.EmployeeId,
            eventNotes = "Phase 10 create",
        }, TestJson.Options);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        Assert.Equal(tracking, created.GetProperty("trackingNumber").GetString());
        Assert.Equal(1, created.GetProperty("events").GetArrayLength());
        Assert.Equal("Created", created.GetProperty("events")[0].GetProperty("eventType").GetString());
        Assert.Contains("/api/v1/shipments/", response.Headers.Location?.ToString() ?? string.Empty);

        await using var db = _sql.CreateContext();
        Assert.True(db.Shipments.Any(s => s.TrackingNumber == tracking));
        Assert.True(db.ShipmentEvents.Any(e => e.Shipment.TrackingNumber == tracking));
    }

    [Fact]
    public async Task Create_shipment_on_package_with_active_shipment_returns_conflict()
    {
        var packageId = await CreateSortedPackageAsync();
        await using (var db = _sql.CreateContext())
        {
            db.Shipments.Add(Shipment.Create(
                $"TRK-{Guid.NewGuid():N}"[..16].ToUpperInvariant(),
                PackageId.From(packageId),
                DemoDataSeeder.CarrierId,
                null));
            await db.SaveChangesAsync();
        }

        using var response = await _client.PostAsJsonAsync("/api/v1/shipments", new
        {
            trackingNumber = $"TRK-{Guid.NewGuid():N}"[..16].ToUpperInvariant(),
            packageId,
            carrierId = DemoDataSeeder.CarrierId,
            sortingZoneId = (SortingZoneId?)null,
            employeeId = (EmployeeId?)null,
            eventNotes = (string?)null,
        }, TestJson.Options);

        var problem = await ReadProblem(response);
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("shipment.package_active_conflict", problem.GetProperty("code").GetString());
    }

    private async Task<Guid> CreateSortedPackageAsync()
    {
        using var orderResponse = await _client.PostAsJsonAsync("/api/v1/orders", new
        {
            customerId = DemoDataSeeder.CustomerId,
            notes = "shipment-slice",
            items = new[]
            {
                new { productId = DemoDataSeeder.ProductId, quantity = 1 },
            },
        }, TestJson.Options);
        Assert.Equal(HttpStatusCode.Created, orderResponse.StatusCode);
        var order = await orderResponse.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        var orderId = order.GetProperty("id").GetGuid();
        var orderItemId = order.GetProperty("items")[0].GetProperty("id").GetGuid();

        using var packageResponse = await _client.PostAsJsonAsync("/api/v1/packages", new
        {
            orderId,
            packageTypeId = DemoDataSeeder.PackageTypeId,
            packingStationId = DemoDataSeeder.PackingStationId,
            packedByEmployeeId = DemoDataSeeder.EmployeeId,
            weightKg = 1.1m,
            items = new[]
            {
                new { orderItemId, quantity = 1 },
            },
        }, TestJson.Options);
        Assert.Equal(HttpStatusCode.Created, packageResponse.StatusCode);
        var package = await packageResponse.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        var packageId = package.GetProperty("id").GetGuid();

        using var sortResponse = await _client.PostAsJsonAsync("/api/v1/conveyors/simulate/sort", new
        {
            packageId,
            sortingZoneId = DemoDataSeeder.SortingZoneId,
        }, TestJson.Options);
        Assert.Equal(HttpStatusCode.OK, sortResponse.StatusCode);
        return packageId;
    }

    private static async Task<JsonElement> ReadProblem(HttpResponseMessage response)
    {
        using var document = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        return document.RootElement.Clone();
    }
}
