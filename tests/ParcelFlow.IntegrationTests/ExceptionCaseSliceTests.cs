using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using ParcelFlow.Domain.Entities.Exceptions;
using ParcelFlow.Domain.Ids;
using ParcelFlow.Infrastructure.Persistence;

namespace ParcelFlow.IntegrationTests;

[Collection("sqlserver")]
public sealed class ExceptionCaseSliceTests : IClassFixture<WebApplicationFactory<Program>>
{
    

    private readonly HttpClient _client;
    private readonly SqlServerFixture _sql;

    public ExceptionCaseSliceTests(WebApplicationFactory<Program> factory, SqlServerFixture sql)
    {
        _sql = sql;
        Assert.True(_sql.IsAvailable, "SQL Server is required for exception slice tests.");

        _client = factory.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("environment", "Development");
            builder.UseSetting("Database:MigrateOnStartup", "true");
            builder.UseSetting("ConnectionStrings:ParcelFlow", _sql.ConnectionString!);
        }).CreateClient();
    }

    [Fact]
    public async Task Create_and_resolve_exception_case()
    {
        var damagedOuterReasonId = await ResolveReasonIdAsync("DAMAGED_OUTER");
        var caseNumber = $"EXC-{Guid.NewGuid():N}"[..16].ToUpperInvariant();
        using var createResponse = await _client.PostAsJsonAsync("/api/v1/exceptions", new
        {
            caseNumber,
            packageId = DemoDataSeeder.PackageId,
            shipmentId = DemoDataSeeder.ShipmentId,
            assignedEmployeeId = DemoDataSeeder.EmployeeId,
            exceptionReasonCodeId = damagedOuterReasonId,
            notes = "Phase 10 damaged outer carton",
        }, TestJson.Options);

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var created = await createResponse.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        var id = created.GetProperty("id").GetGuid();

        using var resolveResponse = await _client.PostAsync($"/api/v1/exceptions/{id}/resolve", null);
        Assert.Equal(HttpStatusCode.OK, resolveResponse.StatusCode);

        var resolved = await resolveResponse.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        Assert.Equal("Resolved", resolved.GetProperty("status").GetString());
        Assert.True(resolved.TryGetProperty("resolvedAtUtc", out var resolvedAt));
        Assert.NotEqual(JsonValueKind.Null, resolvedAt.ValueKind);

        await using var db = _sql.CreateContext();
        var entity = db.ExceptionCases.Single(c => c.CaseNumber == caseNumber);
        Assert.Equal(ExceptionCaseStatus.Resolved, entity.Status);
        Assert.NotNull(entity.ResolvedAtUtc);
    }

    [Fact]
    public async Task Create_exception_duplicate_number_returns_conflict()
    {
        var damagedOuterReasonId = await ResolveReasonIdAsync("DAMAGED_OUTER");
        using var response = await _client.PostAsJsonAsync("/api/v1/exceptions", new
        {
            caseNumber = "WYJ-2026-000001",
            packageId = DemoDataSeeder.PackageId,
            shipmentId = (ShipmentId?)null,
            assignedEmployeeId = (EmployeeId?)null,
            exceptionReasonCodeId = damagedOuterReasonId,
            notes = "Dup",
        }, TestJson.Options);

        var problem = await ReadProblem(response);
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("exception_case.number_conflict", problem.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Create_exception_with_mismatched_package_and_shipment_returns_business_rule()
    {
        var damagedOuterReasonId = await ResolveReasonIdAsync("DAMAGED_OUTER");
        var otherPackageId = await CreatePackageAsync();

        using var response = await _client.PostAsJsonAsync("/api/v1/exceptions", new
        {
            packageId = otherPackageId,
            shipmentId = DemoDataSeeder.ShipmentId,
            exceptionReasonCodeId = damagedOuterReasonId,
            notes = "Mismatched links",
        }, TestJson.Options);

        var problem = await ReadProblem(response);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("exception_case.package_shipment_mismatch", problem.GetProperty("code").GetString());
    }

    private async Task<Guid> CreatePackageAsync()
    {
        using var orderResponse = await _client.PostAsJsonAsync("/api/v1/orders", new
        {
            customerId = DemoDataSeeder.CustomerId,
            notes = "exception-mismatch",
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
            weightKg = 1.0m,
            items = new[]
            {
                new { orderItemId, quantity = 1 },
            },
        }, TestJson.Options);
        Assert.Equal(HttpStatusCode.Created, packageResponse.StatusCode);
        var package = await packageResponse.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        return package.GetProperty("id").GetGuid();
    }

    private async Task<Guid> ResolveReasonIdAsync(string code)
    {
        await using var db = _sql.CreateContext();
        var id = await db.ExceptionReasonCodes
            .Where(r => r.Code == code)
            .Select(r => r.Id)
            .SingleAsync();
        return id.Value;
    }

    private static async Task<JsonElement> ReadProblem(HttpResponseMessage response)
    {
        using var document = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        return document.RootElement.Clone();
    }
}
