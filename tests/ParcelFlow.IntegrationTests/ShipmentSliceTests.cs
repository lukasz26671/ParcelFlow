using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using ParcelFlow.Infrastructure.Persistence;

namespace ParcelFlow.IntegrationTests;

[Collection("sqlserver")]
public sealed class ShipmentSliceTests : IClassFixture<WebApplicationFactory<Program>>
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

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
    }

    [Fact]
    public async Task Create_shipment_persists_with_created_event()
    {
        var packageNumber = $"PKG-{Guid.NewGuid():N}"[..16].ToUpperInvariant();
        using var packageResponse = await _client.PostAsJsonAsync("/api/packages", new
        {
            packageNumber,
            orderId = DemoDataSeeder.OrderId,
            packageTypeId = DemoDataSeeder.PackageTypeId,
            packingStationId = DemoDataSeeder.PackingStationId,
            packedByEmployeeId = DemoDataSeeder.EmployeeId,
            weightKg = 1.1m,
            items = new[]
            {
                new { orderItemId = DemoDataSeeder.OrderItemId, quantity = 1 },
            },
        });
        Assert.Equal(HttpStatusCode.Created, packageResponse.StatusCode);
        var package = await packageResponse.Content.ReadFromJsonAsync<JsonElement>(JsonOptions);
        var packageId = package.GetProperty("id").GetGuid();

        var tracking = $"TRK-{Guid.NewGuid():N}"[..16].ToUpperInvariant();
        using var response = await _client.PostAsJsonAsync("/api/shipments", new
        {
            trackingNumber = tracking,
            packageId,
            carrierId = DemoDataSeeder.CarrierId,
            sortingZoneId = DemoDataSeeder.SortingZoneId,
            employeeId = DemoDataSeeder.EmployeeId,
            eventNotes = "Phase 10 create",
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<JsonElement>(JsonOptions);
        Assert.Equal(tracking, created.GetProperty("trackingNumber").GetString());
        Assert.Equal(1, created.GetProperty("events").GetArrayLength());
        Assert.Equal("Created", created.GetProperty("events")[0].GetProperty("eventType").GetString());

        await using var db = _sql.CreateContext();
        Assert.True(db.Shipments.Any(s => s.TrackingNumber == tracking));
        Assert.True(db.ShipmentEvents.Any(e => e.Shipment.TrackingNumber == tracking));
    }

    [Fact]
    public async Task Create_shipment_on_package_with_active_shipment_returns_conflict()
    {
        using var response = await _client.PostAsJsonAsync("/api/shipments", new
        {
            trackingNumber = $"TRK-{Guid.NewGuid():N}"[..16].ToUpperInvariant(),
            packageId = DemoDataSeeder.PackageId,
            carrierId = DemoDataSeeder.CarrierId,
            sortingZoneId = (Guid?)null,
            employeeId = (Guid?)null,
            eventNotes = (string?)null,
        });

        var problem = await ReadProblem(response);
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("shipment.package_active_conflict", problem.GetProperty("code").GetString());
    }

    private static async Task<JsonElement> ReadProblem(HttpResponseMessage response)
    {
        using var document = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        return document.RootElement.Clone();
    }
}
