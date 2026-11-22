using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using ParcelFlow.Infrastructure.Persistence;

namespace ParcelFlow.IntegrationTests;

[Collection("sqlserver")]
public sealed class CustomerSliceTests : IClassFixture<WebApplicationFactory<Program>>
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    private readonly HttpClient _client;
    private readonly SqlServerFixture _sql;

    public CustomerSliceTests(WebApplicationFactory<Program> factory, SqlServerFixture sql)
    {
        _sql = sql;
        Assert.True(_sql.IsAvailable, "SQL Server is required for customer slice tests.");

        _client = factory.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("environment", "Development");
            builder.UseSetting("Database:MigrateOnStartup", "true");
            builder.UseSetting("ConnectionStrings:ParcelFlow", _sql.ConnectionString!);
        }).CreateClient();
    }

    [Fact]
    public async Task List_customers_includes_seeded_demo()
    {
        using var response = await _client.GetAsync("/api/customers");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var page = await response.Content.ReadFromJsonAsync<JsonElement>(JsonOptions);
        var customers = page.GetProperty("items").EnumerateArray().ToArray();
        Assert.Contains(customers, c => c.GetProperty("code").GetString() == "K00001");
    }

    [Fact]
    public async Task Create_customer_persists_row()
    {
        var code = $"CUST-{Guid.NewGuid():N}"[..12].ToUpperInvariant();
        var payload = new
        {
            code,
            name = "Phase 9 Customer",
            email = "phase9@parcelflow.local",
            city = "Kraków",
            country = "PL",
            isActive = true,
        };

        using var response = await _client.PostAsJsonAsync("/api/customers", payload);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<JsonElement>(JsonOptions);
        Assert.Equal(code, created.GetProperty("code").GetString());

        await using var db = _sql.CreateContext();
        Assert.True(db.Customers.Any(c => c.Code == code));
    }

    [Fact]
    public async Task Create_customer_duplicate_code_returns_conflict()
    {
        var payload = new
        {
            code = "K00001",
            name = "Dup",
            isActive = true,
        };

        using var response = await _client.PostAsJsonAsync("/api/customers", payload);
        var problem = await ReadProblem(response);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("customer.code_conflict", problem.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Dashboard_summary_returns_counts()
    {
        using var response = await _client.GetAsync("/api/dashboard/summary");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var summary = await response.Content.ReadFromJsonAsync<JsonElement>(JsonOptions);
        Assert.True(summary.GetProperty("customerCount").GetInt32() >= 1);
        Assert.True(summary.GetProperty("orderCount").GetInt32() >= 1);
        Assert.True(summary.GetProperty("productCount").GetInt32() >= 1);
    }

    private static async Task<JsonElement> ReadProblem(HttpResponseMessage response)
    {
        using var document = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        return document.RootElement.Clone();
    }
}
