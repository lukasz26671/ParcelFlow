using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using ParcelFlow.Infrastructure.Persistence;

namespace ParcelFlow.IntegrationTests;

[Collection("sqlserver")]
public sealed class ExceptionCaseSliceTests : IClassFixture<WebApplicationFactory<Program>>
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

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
        var caseNumber = $"EXC-{Guid.NewGuid():N}"[..16].ToUpperInvariant();
        using var createResponse = await _client.PostAsJsonAsync("/api/exceptions", new
        {
            caseNumber,
            packageId = DemoDataSeeder.PackageId,
            shipmentId = DemoDataSeeder.ShipmentId,
            assignedEmployeeId = DemoDataSeeder.EmployeeId,
            reason = "Phase 10 damaged outer carton",
        });

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var created = await createResponse.Content.ReadFromJsonAsync<JsonElement>(JsonOptions);
        var id = created.GetProperty("id").GetGuid();

        using var resolveResponse = await _client.PostAsync($"/api/exceptions/{id}/resolve", null);
        Assert.Equal(HttpStatusCode.OK, resolveResponse.StatusCode);

        var resolved = await resolveResponse.Content.ReadFromJsonAsync<JsonElement>(JsonOptions);
        Assert.Equal("Resolved", resolved.GetProperty("status").GetString());
        Assert.True(resolved.TryGetProperty("resolvedAtUtc", out var resolvedAt));
        Assert.NotEqual(JsonValueKind.Null, resolvedAt.ValueKind);

        await using var db = _sql.CreateContext();
        var entity = db.ExceptionCases.Single(c => c.CaseNumber == caseNumber);
        Assert.Equal(ParcelFlow.Domain.Entities.ExceptionCaseStatus.Resolved, entity.Status);
        Assert.NotNull(entity.ResolvedAtUtc);
    }

    [Fact]
    public async Task Create_exception_duplicate_number_returns_conflict()
    {
        using var response = await _client.PostAsJsonAsync("/api/exceptions", new
        {
            caseNumber = "WYJ-2026-000001",
            packageId = DemoDataSeeder.PackageId,
            shipmentId = (Guid?)null,
            assignedEmployeeId = (Guid?)null,
            reason = "Dup",
        });

        var problem = await ReadProblem(response);
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("exception_case.number_conflict", problem.GetProperty("code").GetString());
    }

    private static async Task<JsonElement> ReadProblem(HttpResponseMessage response)
    {
        using var document = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        return document.RootElement.Clone();
    }
}
