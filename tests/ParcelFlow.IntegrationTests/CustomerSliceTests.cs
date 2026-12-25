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
        using var response = await _client.GetAsync("/api/v1/customers?search=K00001");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var page = await response.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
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

        using var response = await _client.PostAsJsonAsync("/api/v1/customers", payload, TestJson.Options);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        Assert.Equal(code, created.GetProperty("code").GetString());

        await using var db = _sql.CreateContext();
        Assert.True(db.Customers.Any(c => c.Code == code));
    }

    [Fact]
    public async Task Customer_business_fields_round_trip_through_create_update_and_reads()
    {
        var code = $"BIZ-{Guid.NewGuid():N}"[..12].ToUpperInvariant();
        var payload = new
        {
            code,
            name = "Business Customer",
            email = "business@parcelflow.local",
            phone = "+48 500 123 456",
            city = "Warszawa",
            country = "PL",
            nip = "  856 734 621-5  ",
            contactPerson = "  Alex Doe  ",
            isActive = true,
        };

        using var createResponse = await _client.PostAsJsonAsync("/api/v1/customers", payload, TestJson.Options);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var created = await createResponse.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        var customerId = created.GetProperty("id").GetString();
        Assert.Equal("8567346215", created.GetProperty("nip").GetString());
        Assert.Equal("+48500123456", created.GetProperty("phone").GetString());
        Assert.Equal("Alex Doe", created.GetProperty("contactPerson").GetString());

        var updatePayload = new
        {
            code,
            name = "Business Customer Updated",
            email = "business@parcelflow.local",
            addressLine1 = (string?)null,
            city = "Warszawa",
            postalCode = (string?)null,
            country = "PL",
            phone = "+48 500 987 654",
            nip = "  123-456-32-18 ",
            contactPerson = "  Jamie Doe  ",
            isActive = true,
        };

        using var updateResponse = await _client.PutAsJsonAsync(
            $"/api/v1/customers/{customerId}", updatePayload, TestJson.Options);
        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);
        var updated = await updateResponse.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        Assert.Equal("1234563218", updated.GetProperty("nip").GetString());
        Assert.Equal("+48500987654", updated.GetProperty("phone").GetString());
        Assert.Equal("Jamie Doe", updated.GetProperty("contactPerson").GetString());
        Assert.Equal("business@parcelflow.local", updated.GetProperty("email").GetString());

        using var detailResponse = await _client.GetAsync($"/api/v1/customers/{customerId}");
        Assert.Equal(HttpStatusCode.OK, detailResponse.StatusCode);
        var detail = await detailResponse.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        Assert.Equal("1234563218", detail.GetProperty("nip").GetString());
        Assert.Equal("Jamie Doe", detail.GetProperty("contactPerson").GetString());

        using var listResponse = await _client.GetAsync($"/api/v1/customers?search={Uri.EscapeDataString(code)}");
        Assert.Equal(HttpStatusCode.OK, listResponse.StatusCode);
        var page = await listResponse.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        var listed = page.GetProperty("items").EnumerateArray().Single();
        Assert.Equal("1234563218", listed.GetProperty("nip").GetString());
        Assert.Equal("Jamie Doe", listed.GetProperty("contactPerson").GetString());

        await using var db = _sql.CreateContext();
        var customer = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.SingleAsync(
            db.Customers, c => c.Code == code);
        Assert.Equal("1234563218", customer.Nip);
        Assert.Equal("+48500987654", customer.Phone);
        Assert.Equal("Jamie Doe", customer.ContactPerson);
        Assert.Equal("business@parcelflow.local", customer.Email);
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

        using var response = await _client.PostAsJsonAsync("/api/v1/customers", payload, TestJson.Options);
        var problem = await ReadProblem(response);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("customer.code_conflict", problem.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Dashboard_summary_returns_counts()
    {
        using var response = await _client.GetAsync("/api/v1/dashboard/summary");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var summary = await response.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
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
