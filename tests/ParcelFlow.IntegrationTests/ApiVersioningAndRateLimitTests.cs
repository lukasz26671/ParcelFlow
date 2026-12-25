using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using ParcelFlow.Api.Auth;
using ParcelFlow.Infrastructure.Persistence;

namespace ParcelFlow.IntegrationTests;

[Collection("sqlserver")]
public sealed class ApiVersioningAndRateLimitTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly SqlServerFixture _sql;

    public ApiVersioningAndRateLimitTests(WebApplicationFactory<Program> factory, SqlServerFixture sql)
    {
        _factory = factory;
        _sql = sql;
        Assert.True(_sql.IsAvailable, "SQL Server is required for API versioning tests.");
    }

    [Fact]
    public async Task Versioned_orders_route_returns_ok_and_reports_api_versions()
    {
        using var client = CreateClient();
        client.DefaultRequestHeaders.Add(AuthenticationDefaults.PersonaHeader, "supervisor");

        using var response = await client.GetAsync("/api/v1/orders");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(
            response.Headers.Contains("api-supported-versions") ||
            response.Headers.Contains("api-version"),
            "Expected Asp.Versioning to report supported/version headers.");
    }

    [Fact]
    public async Task Unsupported_api_version_is_rejected()
    {
        using var client = CreateClient();
        client.DefaultRequestHeaders.Add(AuthenticationDefaults.PersonaHeader, "supervisor");

        using var response = await client.GetAsync("/api/v99/orders");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Unversioned_api_orders_route_is_gone()
    {
        using var client = CreateClient();
        client.DefaultRequestHeaders.Add(AuthenticationDefaults.PersonaHeader, "supervisor");

        using var response = await client.GetAsync("/api/orders");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Create_order_returns_versioned_location_header()
    {
        using var client = CreateClient();
        client.DefaultRequestHeaders.Add(AuthenticationDefaults.PersonaHeader, "supervisor");

        using var response = await client.PostAsJsonAsync("/api/v1/customers", new
        {
            name = $"Loc Customer {Guid.NewGuid():N}"[..24],
            country = "PL",
            isActive = true,
        }, TestJson.Options);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        Assert.Contains("/api/v1/customers/", response.Headers.Location!.ToString(), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Aggressive_mutation_rate_limit_returns_problem_details_429()
    {
        using var client = CreateClient(rateLimitOverrides: true);
        client.DefaultRequestHeaders.Add(AuthenticationDefaults.PersonaHeader, "supervisor");
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/problem+json"));

        HttpResponseMessage? last = null;
        for (var i = 0; i < 5; i++)
        {
            last?.Dispose();
            last = await client.PostAsJsonAsync("/api/v1/customers", new
            {
                name = $"RL {i} {Guid.NewGuid():N}"[..20],
                country = "PL",
                isActive = true,
            }, TestJson.Options);
            if (last.StatusCode == HttpStatusCode.TooManyRequests)
            {
                break;
            }
        }

        Assert.NotNull(last);
        Assert.Equal(HttpStatusCode.TooManyRequests, last!.StatusCode);
        Assert.Equal("application/problem+json", last.Content.Headers.ContentType?.MediaType);
        var body = await last.Content.ReadAsStringAsync();
        Assert.Contains("rate-limit-exceeded", body, StringComparison.Ordinal);
        last.Dispose();
    }

    private HttpClient CreateClient(bool rateLimitOverrides = false)
    {
        return _factory.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("environment", "Development");
            builder.UseSetting("Database:MigrateOnStartup", "true");
            builder.UseSetting("ConnectionStrings:ParcelFlow", _sql.ConnectionString!);
            if (rateLimitOverrides)
            {
                builder.UseSetting("RateLimiting:MutationPermitLimit", "1");
                builder.UseSetting("RateLimiting:MutationWindowSeconds", "60");
                builder.UseSetting("RateLimiting:QueueLimit", "0");
                builder.UseSetting("RateLimiting:ApiPermitLimit", "1000");
            }
        }).CreateClient();
    }
}
