using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

namespace ParcelFlow.IntegrationTests;

public sealed class ProblemDetailsTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ProblemDetailsTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("environment", "Development");
            builder.UseSetting("Database:MigrateOnStartup", "false");
            builder.UseSetting("ConnectionStrings:ParcelFlow", "Server=localhost;Database=ParcelFlowTests;User Id=test;Password=test;TrustServerCertificate=True");
        }).CreateClient();
    }

    [Fact]
    public async Task Successful_result_uses_endpoint_selected_status_and_body()
    {
        using var response = await _client.GetAsync("/api/v1/smoke/world");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("\"hello:world\"", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Not_found_result_returns_problem_details_with_trace_id()
    {
        using var response = await _client.GetAsync("/api/v1/smoke/missing");
        var problem = await ReadProblem(response);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(404, problem.GetProperty("status").GetInt32());
        Assert.Equal("resource.not_found", problem.GetProperty("code").GetString());
        Assert.False(string.IsNullOrWhiteSpace(problem.GetProperty("traceId").GetString()));
    }

    [Theory]
    [InlineData("conflict", HttpStatusCode.Conflict, "resource.conflict")]
    [InlineData("validation", HttpStatusCode.UnprocessableEntity, "validation.failed")]
    public async Task Expected_errors_map_to_problem_details(string kind, HttpStatusCode status, string code)
    {
        using var response = await _client.GetAsync($"/api/v1/diagnostics/problems/{kind}");
        var problem = await ReadProblem(response);

        Assert.Equal(status, response.StatusCode);
        Assert.Equal(code, problem.GetProperty("code").GetString());
        Assert.False(string.IsNullOrWhiteSpace(problem.GetProperty("traceId").GetString()));
        if (kind == "validation")
        {
            Assert.Equal("Nazwa jest wymagana.", problem.GetProperty("errors").GetProperty("name")[0].GetString());
        }
    }

    [Fact]
    public async Task Unexpected_exception_returns_safe_problem_details()
    {
        using var response = await _client.GetAsync("/api/v1/diagnostics/problems/exception");
        var raw = await response.Content.ReadAsStringAsync();
        var problem = JsonDocument.Parse(raw).RootElement;

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("system.unexpected_error", problem.GetProperty("code").GetString());
        Assert.False(string.IsNullOrWhiteSpace(problem.GetProperty("traceId").GetString()));
        Assert.DoesNotContain("Do not expose this internal diagnostic message", raw, StringComparison.Ordinal);
        Assert.DoesNotContain("InvalidOperationException", raw, StringComparison.Ordinal);
    }

    private static async Task<JsonElement> ReadProblem(HttpResponseMessage response)
    {
        using var document = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        return document.RootElement.Clone();
    }
}
