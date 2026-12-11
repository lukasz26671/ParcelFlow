using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using ParcelFlow.Domain.Ids;
using ParcelFlow.Infrastructure.Persistence;

namespace ParcelFlow.IntegrationTests;

[Collection("sqlserver")]
public sealed class OrderSliceTests : IClassFixture<WebApplicationFactory<Program>>
{
    

    private readonly HttpClient _client;
    private readonly SqlServerFixture _sql;

    public OrderSliceTests(WebApplicationFactory<Program> factory, SqlServerFixture sql)
    {
        _sql = sql;
        Assert.True(_sql.IsAvailable, "SQL Server is required for order slice tests.");

        _client = factory.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("environment", "Development");
            builder.UseSetting("Database:MigrateOnStartup", "true");
            builder.UseSetting("ConnectionStrings:ParcelFlow", _sql.ConnectionString!);
        }).CreateClient();
    }

    [Fact]
    public async Task List_orders_returns_seeded_demo_order()
    {
        using var response = await _client.GetAsync("/api/v1/orders");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var page = await response.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        var orders = page.GetProperty("items").EnumerateArray().ToArray();
        Assert.Contains(orders, o =>
            o.GetProperty("orderNumber").GetString() == "ZAM-2026-000001");
    }

    [Fact]
    public async Task Create_order_persists_order_and_items()
    {
        var orderNumber = $"ORD-T-{Guid.NewGuid():N}"[..20].ToUpperInvariant();
        var payload = new
        {
            customerId = DemoDataSeeder.CustomerId,
            orderNumber,
            notes = "Phase 8 integration",
            items = new[]
            {
                new { productId = DemoDataSeeder.ProductId, quantity = 3 },
            },
        };

        using var createResponse = await _client.PostAsJsonAsync("/api/v1/orders", payload, TestJson.Options);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var created = await createResponse.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        Assert.Equal(orderNumber, created.GetProperty("orderNumber").GetString());
        Assert.Equal(3, created.GetProperty("items")[0].GetProperty("quantity").GetInt32());
        Assert.Equal(749.97m, created.GetProperty("totalAmount").GetDecimal());

        var orderId = OrderId.From(created.GetProperty("id").GetGuid());
        using var getResponse = await _client.GetAsync($"/api/v1/orders/{orderId}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        await using var db = _sql.CreateContext();
        var persisted = await db.Orders.FindAsync(orderId);
        Assert.NotNull(persisted);
        Assert.Equal(orderNumber, persisted.OrderNumber);
        Assert.Equal(1, db.OrderItems.Count(i => i.OrderId == orderId));
    }

    [Fact]
    public async Task Create_order_duplicate_number_returns_conflict()
    {
        var payload = new
        {
            customerId = DemoDataSeeder.CustomerId,
            orderNumber = "ZAM-2026-000001",
            items = new[]
            {
                new { productId = DemoDataSeeder.ProductId, quantity = 1 },
            },
        };

        using var response = await _client.PostAsJsonAsync("/api/v1/orders", payload, TestJson.Options);
        var problem = await ReadProblem(response);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("order.number_conflict", problem.GetProperty("code").GetString());
        Assert.False(string.IsNullOrWhiteSpace(problem.GetProperty("traceId").GetString()));
    }

    [Fact]
    public async Task Create_order_missing_customer_returns_not_found()
    {
        var payload = new
        {
            customerId = Guid.Parse("99999999-9999-9999-9999-999999999999"),
            orderNumber = $"ORD-T-{Guid.NewGuid():N}"[..20],
            items = new[]
            {
                new { productId = DemoDataSeeder.ProductId, quantity = 1 },
            },
        };

        using var response = await _client.PostAsJsonAsync("/api/v1/orders", payload, TestJson.Options);
        var problem = await ReadProblem(response);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("customer.not_found", problem.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Create_order_validation_returns_field_errors()
    {
        var payload = new
        {
            customerId = Guid.Empty,
            orderNumber = "",
            items = Array.Empty<object>(),
        };

        using var response = await _client.PostAsJsonAsync("/api/v1/orders", payload, TestJson.Options);
        var problem = await ReadProblem(response);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("validation.failed", problem.GetProperty("code").GetString());
        Assert.True(problem.TryGetProperty("errors", out var errors));
        Assert.True(errors.EnumerateObject().Any());
    }

    [Fact]
    public async Task Get_missing_order_returns_not_found()
    {
        using var response = await _client.GetAsync($"/api/v1/orders/{Guid.NewGuid()}");
        var problem = await ReadProblem(response);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("order.not_found", problem.GetProperty("code").GetString());
    }

    private static async Task<JsonElement> ReadProblem(HttpResponseMessage response)
    {
        using var document = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        return document.RootElement.Clone();
    }
}
