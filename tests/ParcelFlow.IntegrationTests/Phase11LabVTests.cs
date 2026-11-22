using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using ParcelFlow.Infrastructure.Persistence;

namespace ParcelFlow.IntegrationTests;

[Collection("sqlserver")]
public sealed class Phase11LabVTests : IClassFixture<WebApplicationFactory<Program>>
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    private readonly HttpClient _client;
    private readonly SqlServerFixture _sql;

    public Phase11LabVTests(WebApplicationFactory<Program> factory, SqlServerFixture sql)
    {
        _sql = sql;
        Assert.True(_sql.IsAvailable, "SQL Server is required for Phase 11 tests.");

        _client = factory.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("environment", "Development");
            builder.UseSetting("Database:MigrateOnStartup", "true");
            builder.UseSetting("ConnectionStrings:ParcelFlow", _sql.ConnectionString!);
        }).CreateClient();
    }

    [Fact]
    public async Task Orders_list_supports_paging_and_rejects_bad_sort()
    {
        using var ok = await _client.GetAsync("/api/orders?page=1&pageSize=5&sortBy=orderNumber&sortDir=asc");
        Assert.Equal(HttpStatusCode.OK, ok.StatusCode);
        var page = await ok.Content.ReadFromJsonAsync<JsonElement>(JsonOptions);
        Assert.True(page.GetProperty("totalCount").GetInt32() >= 1);
        Assert.True(page.GetProperty("items").GetArrayLength() >= 1);

        using var bad = await _client.GetAsync("/api/orders?sortBy=hacked");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, bad.StatusCode);
    }

    [Fact]
    public async Task Fulfillment_report_uses_persisted_data()
    {
        using var response = await _client.GetAsync("/api/reports/fulfillment?from=2026-01-01&to=2026-12-31");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var report = await response.Content.ReadFromJsonAsync<JsonElement>(JsonOptions);
        Assert.True(report.GetProperty("ordersReceived").GetInt32() >= 1);
        Assert.True(report.GetProperty("throughputByDay").GetArrayLength() >= 1);
    }

    [Fact]
    public async Task Package_label_pdf_returns_bytes()
    {
        using var response = await _client.GetAsync($"/api/packages/{DemoDataSeeder.PackageId}/label.pdf");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/pdf", response.Content.Headers.ContentType?.MediaType);
        var bytes = await response.Content.ReadAsByteArrayAsync();
        Assert.True(bytes.Length > 100);
        Assert.Equal(0x25, bytes[0]); // %
        Assert.Equal(0x50, bytes[1]); // P
    }

    [Fact]
    public async Task Orders_csv_and_fulfillment_csv_export()
    {
        using var ordersCsv = await _client.GetAsync("/api/orders/export.csv");
        Assert.Equal(HttpStatusCode.OK, ordersCsv.StatusCode);
        var ordersBody = await ordersCsv.Content.ReadAsStringAsync();
        Assert.Contains("orderNumber", ordersBody);
        Assert.Contains("ZAM-2026-000001", ordersBody);

        using var reportCsv = await _client.GetAsync("/api/reports/fulfillment/export.csv?from=2026-01-01&to=2026-12-31");
        Assert.Equal(HttpStatusCode.OK, reportCsv.StatusCode);
        var reportBody = await reportCsv.Content.ReadAsStringAsync();
        Assert.Contains("ordersReceived", reportBody);
    }

    [Fact]
    public async Task Conveyor_simulator_sort_and_audit_trail()
    {
        using var statusResponse = await _client.PostAsJsonAsync(
            $"/api/conveyors/{DemoDataSeeder.ConveyorLineId}/status",
            new { status = "Running" });
        Assert.Equal(HttpStatusCode.OK, statusResponse.StatusCode);

        using var sortResponse = await _client.PostAsJsonAsync("/api/conveyors/simulate/sort", new
        {
            packageId = DemoDataSeeder.PackageId,
            sortingZoneId = DemoDataSeeder.SortingZoneId,
        });
        Assert.Equal(HttpStatusCode.OK, sortResponse.StatusCode);

        using var auditResponse = await _client.GetAsync("/api/audit?pageSize=20");
        Assert.Equal(HttpStatusCode.OK, auditResponse.StatusCode);
        var audit = await auditResponse.Content.ReadFromJsonAsync<JsonElement>(JsonOptions);
        Assert.True(audit.GetProperty("totalCount").GetInt32() >= 1);
    }
}
