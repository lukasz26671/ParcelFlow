using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using ParcelFlow.Infrastructure.Persistence;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.IntegrationTests;

[Collection("sqlserver")]
public sealed class PackageSliceTests : IClassFixture<WebApplicationFactory<Program>>
{
    

    private readonly HttpClient _client;
    private readonly SqlServerFixture _sql;

    public PackageSliceTests(WebApplicationFactory<Program> factory, SqlServerFixture sql)
    {
        _sql = sql;
        Assert.True(_sql.IsAvailable, "SQL Server is required for package slice tests.");

        _client = factory.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("environment", "Development");
            builder.UseSetting("Database:MigrateOnStartup", "true");
            builder.UseSetting("ConnectionStrings:ParcelFlow", _sql.ConnectionString!);
        }).CreateClient();
        _client.DefaultRequestHeaders.Add("X-ParcelFlow-Demo-Persona", "supervisor");
    }

    [Fact]
    public async Task Create_package_persists_with_items()
    {
        var (orderId, orderItemId) = await CreateOpenOrderAsync();
        var packageNumber = $"PKG-{Guid.NewGuid():N}"[..16].ToUpperInvariant();
        var payload = new
        {
            packageNumber,
            orderId,
            packageTypeId = DemoDataSeeder.PackageTypeId,
            packingStationId = DemoDataSeeder.PackingStationId,
            packedByEmployeeId = DemoDataSeeder.EmployeeId,
            weightKg = 1.25m,
            items = new[]
            {
                new { orderItemId, quantity = 1 },
            },
        };

        using var response = await _client.PostAsJsonAsync("/api/v1/packages", payload, TestJson.Options);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        Assert.Equal(packageNumber, created.GetProperty("packageNumber").GetString());
        Assert.Equal(1, created.GetProperty("items").GetArrayLength());
        Assert.Equal(
            $"/api/v1/packages/{created.GetProperty("id").GetGuid()}",
            response.Headers.Location?.ToString());

        await using var db = _sql.CreateContext();
        Assert.True(db.Packages.Any(p => p.PackageNumber == packageNumber));
        Assert.True(db.PackageItems.Any(i => i.Package.PackageNumber == packageNumber));
    }

    [Fact]
    public async Task Create_package_duplicate_number_returns_conflict()
    {
        var (orderId, orderItemId) = await CreateOpenOrderAsync();
        var payload = new
        {
            packageNumber = "PAC-2026-000001",
            orderId,
            packageTypeId = DemoDataSeeder.PackageTypeId,
            packingStationId = DemoDataSeeder.PackingStationId,
            packedByEmployeeId = DemoDataSeeder.EmployeeId,
            weightKg = 1m,
            items = new[]
            {
                new { orderItemId, quantity = 1 },
            },
        };

        using var response = await _client.PostAsJsonAsync("/api/v1/packages", payload, TestJson.Options);
        var problem = await ReadProblem(response);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("package.number_conflict", problem.GetProperty("code").GetString());
    }

    private async Task<(OrderId OrderId, OrderItemId OrderItemId)> CreateOpenOrderAsync()
    {
        using var response = await _client.PostAsJsonAsync("/api/v1/orders", new
        {
            customerId = DemoDataSeeder.CustomerId,
            notes = "package-slice",
            items = new[]
            {
                new { productId = DemoDataSeeder.ProductId, quantity = 2 },
            },
        }, TestJson.Options);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        return (
            OrderId.From(created.GetProperty("id").GetGuid()),
            OrderItemId.From(created.GetProperty("items")[0].GetProperty("id").GetGuid()));
    }

    private static async Task<JsonElement> ReadProblem(HttpResponseMessage response)
    {
        using var document = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        return document.RootElement.Clone();
    }
}
