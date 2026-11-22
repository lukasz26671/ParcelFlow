using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using ParcelFlow.Infrastructure.Persistence;

namespace ParcelFlow.IntegrationTests;

[Collection("sqlserver")]
public sealed class ProductSliceTests : IClassFixture<WebApplicationFactory<Program>>
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    private readonly HttpClient _client;
    private readonly SqlServerFixture _sql;

    public ProductSliceTests(WebApplicationFactory<Program> factory, SqlServerFixture sql)
    {
        _sql = sql;
        Assert.True(_sql.IsAvailable, "SQL Server is required for product slice tests.");

        _client = factory.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("environment", "Development");
            builder.UseSetting("Database:MigrateOnStartup", "true");
            builder.UseSetting("ConnectionStrings:ParcelFlow", _sql.ConnectionString!);
        }).CreateClient();
    }

    [Fact]
    public async Task Create_product_persists_row()
    {
        var sku = $"SKU-{Guid.NewGuid():N}"[..12].ToUpperInvariant();
        var payload = new
        {
            sku,
            name = "Phase 10 Switch",
            productCategoryId = DemoDataSeeder.CategoryId,
            unitPrice = 199.50m,
            weightKg = 0.75m,
            isActive = true,
        };

        using var response = await _client.PostAsJsonAsync("/api/products", payload);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<JsonElement>(JsonOptions);
        Assert.Equal(sku, created.GetProperty("sku").GetString());

        await using var db = _sql.CreateContext();
        Assert.True(db.Products.Any(p => p.Sku == sku));
    }

    [Fact]
    public async Task Create_product_duplicate_sku_returns_conflict()
    {
        var payload = new
        {
            sku = "RTR-AX1800",
            name = "Dup",
            productCategoryId = DemoDataSeeder.CategoryId,
            unitPrice = 10m,
            weightKg = 0.1m,
            isActive = true,
        };

        using var response = await _client.PostAsJsonAsync("/api/products", payload);
        var problem = await ReadProblem(response);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("product.sku_conflict", problem.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Create_product_category_persists_and_appears_in_lookups()
    {
        var code = $"CAT{Guid.NewGuid():N}"[..8].ToUpperInvariant();
        var payload = new
        {
            code,
            name = "Akcesoria",
            description = "Kable i uchwyty",
        };

        using var response = await _client.PostAsJsonAsync("/api/product-categories", payload);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<JsonElement>(JsonOptions);
        Assert.Equal(code, created.GetProperty("code").GetString());
        Assert.Equal("Akcesoria", created.GetProperty("name").GetString());

        using var lookups = await _client.GetAsync("/api/lookups/product-categories");
        Assert.Equal(HttpStatusCode.OK, lookups.StatusCode);
        var list = await lookups.Content.ReadFromJsonAsync<JsonElement>(JsonOptions);
        Assert.Contains(
            list.EnumerateArray().Select(c => c.GetProperty("code").GetString()),
            c => c == code);
    }

    private static async Task<JsonElement> ReadProblem(HttpResponseMessage response)
    {
        using var document = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        return document.RootElement.Clone();
    }
}
