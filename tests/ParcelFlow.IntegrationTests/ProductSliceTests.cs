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
        var barcode = $"BC-{Guid.NewGuid():N}"[..16].ToUpperInvariant();
        var payload = new
        {
            sku,
            name = "Phase 10 Switch",
            description = "  Compact parcel item  ",
            barcode = $" {barcode} ",
            productCategoryIds = new[] { DemoDataSeeder.CategoryId },
            unitPrice = 199.50m,
            weightKg = 0.75m,
            lengthCm = 12.5m,
            widthCm = 7.25m,
            heightCm = 4m,
            isActive = true,
        };

        using var response = await _client.PostAsJsonAsync("/api/v1/products", payload, TestJson.Options);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        Assert.Equal(sku, created.GetProperty("sku").GetString());
        Assert.Equal("Compact parcel item", created.GetProperty("description").GetString());
        Assert.Equal(barcode, created.GetProperty("barcode").GetString());
        Assert.Equal(12.5m, created.GetProperty("lengthCm").GetDecimal());
        Assert.Equal(7.25m, created.GetProperty("widthCm").GetDecimal());
        Assert.Equal(4m, created.GetProperty("heightCm").GetDecimal());

        using var listResponse = await _client.GetAsync($"/api/v1/products?search={Uri.EscapeDataString(barcode)}");
        Assert.Equal(HttpStatusCode.OK, listResponse.StatusCode);
        var productList = await listResponse.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        var productListItem = productList.GetProperty("items").EnumerateArray()
            .Single(item => item.GetProperty("sku").GetString() == sku);
        Assert.Equal("Compact parcel item", productListItem.GetProperty("description").GetString());
        Assert.Equal(barcode, productListItem.GetProperty("barcode").GetString());
        Assert.Equal(12.5m, productListItem.GetProperty("lengthCm").GetDecimal());

        await using var db = _sql.CreateContext();
        var product = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.SingleAsync(
            db.Products, p => p.Sku == sku);
        Assert.Equal("Compact parcel item", product.Description);
        Assert.Equal(barcode, product.Barcode);
        Assert.Equal(12.5m, product.LengthCm);
        Assert.Equal(7.25m, product.WidthCm);
        Assert.Equal(4m, product.HeightCm);
    }

    [Fact]
    public async Task Create_product_duplicate_sku_returns_conflict()
    {
        var payload = new
        {
            sku = "RTR-AX1800",
            name = "Dup",
            productCategoryIds = new[] { DemoDataSeeder.CategoryId },
            unitPrice = 10m,
            weightKg = 0.1m,
            isActive = true,
        };

        using var response = await _client.PostAsJsonAsync("/api/v1/products", payload, TestJson.Options);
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

        using var response = await _client.PostAsJsonAsync("/api/v1/product-categories", payload, TestJson.Options);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        Assert.Equal(code, created.GetProperty("code").GetString());
        Assert.Equal("Akcesoria", created.GetProperty("name").GetString());

        using var lookups = await _client.GetAsync("/api/v1/lookups/product-categories");
        Assert.Equal(HttpStatusCode.OK, lookups.StatusCode);
        var list = await lookups.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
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
