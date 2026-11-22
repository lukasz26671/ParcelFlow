using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using ParcelFlow.Api.Auth;
using ParcelFlow.Application.Authorization;

namespace ParcelFlow.IntegrationTests;

[Collection("sqlserver")]
public sealed class AuthAuthorizationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    private readonly WebApplicationFactory<Program> _factory;
    private readonly SqlServerFixture _sql;

    public AuthAuthorizationTests(WebApplicationFactory<Program> factory, SqlServerFixture sql)
    {
        _factory = factory;
        _sql = sql;
        Assert.True(_sql.IsAvailable, "SQL Server is required for auth tests.");
    }

    private HttpClient CreateClient() =>
        _factory.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("environment", "Development");
            builder.UseSetting("Database:MigrateOnStartup", "true");
            builder.UseSetting("ConnectionStrings:ParcelFlow", _sql.ConnectionString!);
        }).CreateClient();

    [Fact]
    public async Task Anonymous_persona_receives_401_problem_details()
    {
        using var client = CreateClient();
        client.DefaultRequestHeaders.Add(
            DemoAuthenticationDefaults.PersonaHeader,
            DemoAuthenticationDefaults.AnonymousPersona);

        using var response = await client.GetAsync("/api/orders");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

        using var doc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        Assert.Equal("auth.unauthorized", doc.RootElement.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Packer_is_forbidden_from_reports()
    {
        using var client = CreateClient();
        client.DefaultRequestHeaders.Add(DemoAuthenticationDefaults.PersonaHeader, "packer");

        using var response = await client.GetAsync("/api/reports/fulfillment?from=2026-01-01&to=2026-12-31");
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);

        using var doc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        Assert.Equal("auth.forbidden", doc.RootElement.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Packer_can_read_orders()
    {
        using var client = CreateClient();
        client.DefaultRequestHeaders.Add(DemoAuthenticationDefaults.PersonaHeader, "packer");

        using var response = await client.GetAsync("/api/orders");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Default_development_persona_is_administrator()
    {
        using var client = CreateClient();
        using var response = await client.GetAsync("/api/session");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var session = await response.Content.ReadFromJsonAsync<JsonElement>(JsonOptions);
        Assert.True(session.GetProperty("isAuthenticated").GetBoolean());
        Assert.Equal("development-demo", session.GetProperty("authMode").GetString());
        Assert.Equal("Ewa Adamska", session.GetProperty("displayName").GetString());
        Assert.Equal("admin", session.GetProperty("personaKey").GetString());
        Assert.Contains(
            session.GetProperty("roles").EnumerateArray().Select(r => r.GetString()),
            r => r == ParcelFlowRoles.Administrator);
        Assert.Contains(
            session.GetProperty("permissions").EnumerateArray().Select(p => p.GetString()),
            p => p == Permissions.UsersManage);
        Assert.Contains(
            session.GetProperty("availableWorkspaces").EnumerateArray().Select(w => w.GetString()),
            w => w == Workspaces.Packing);
    }

    [Fact]
    public async Task Demo_personas_catalogue_lists_seeded_operators()
    {
        using var client = CreateClient();
        client.DefaultRequestHeaders.Add(DemoAuthenticationDefaults.PersonaHeader, "admin");
        using var response = await client.GetAsync("/api/session/demo-personas");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var personas = await response.Content.ReadFromJsonAsync<JsonElement>(JsonOptions);
        Assert.True(personas.GetArrayLength() >= 5);
        Assert.Contains(
            personas.EnumerateArray().Select(p => p.GetProperty("displayName").GetString()),
            n => n == "Anna Kowalska");
        Assert.Contains(
            personas.EnumerateArray().Select(p => p.GetProperty("key").GetString()),
            k => k == "packer");
    }

    [Fact]
    public async Task Supervisor_can_list_demo_personas_catalogue()
    {
        using var client = CreateClient();
        client.DefaultRequestHeaders.Add(DemoAuthenticationDefaults.PersonaHeader, "supervisor");
        using var response = await client.GetAsync("/api/session/demo-personas");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var personas = await response.Content.ReadFromJsonAsync<JsonElement>(JsonOptions);
        Assert.Contains(
            personas.EnumerateArray().Select(p => p.GetProperty("key").GetString()),
            k => k == "admin");
    }

    [Fact]
    public async Task Smoke_remains_anonymous()
    {
        using var client = CreateClient();
        client.DefaultRequestHeaders.Add(
            DemoAuthenticationDefaults.PersonaHeader,
            DemoAuthenticationDefaults.AnonymousPersona);

        using var response = await client.GetAsync("/api/smoke/world");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Admin_impersonating_packer_gets_packer_permissions()
    {
        using var client = CreateClient();
        client.DefaultRequestHeaders.Add(DemoAuthenticationDefaults.PersonaHeader, "admin");
        client.DefaultRequestHeaders.Add(DemoAuthenticationDefaults.ImpersonateHeader, "packer");

        using var sessionResponse = await client.GetAsync("/api/session");
        Assert.Equal(HttpStatusCode.OK, sessionResponse.StatusCode);
        var session = await sessionResponse.Content.ReadFromJsonAsync<JsonElement>(JsonOptions);
        Assert.True(session.GetProperty("isImpersonating").GetBoolean());
        Assert.Equal("packer", session.GetProperty("personaKey").GetString());
        Assert.Equal("Anna Kowalska", session.GetProperty("displayName").GetString());
        Assert.Equal("Ewa Adamska", session.GetProperty("impersonatorDisplayName").GetString());
        Assert.Equal("admin", session.GetProperty("impersonatorPersonaKey").GetString());
        Assert.Contains(
            session.GetProperty("roles").EnumerateArray().Select(r => r.GetString()),
            r => r == ParcelFlowRoles.Packer);
        Assert.DoesNotContain(
            session.GetProperty("permissions").EnumerateArray().Select(p => p.GetString()),
            p => p == Permissions.UsersManage);
        Assert.Contains(
            session.GetProperty("permissions").EnumerateArray().Select(p => p.GetString()),
            p => p == Permissions.PackagesPack);

        using var reports = await client.GetAsync("/api/reports/fulfillment?from=2026-01-01&to=2026-12-31");
        Assert.Equal(HttpStatusCode.Forbidden, reports.StatusCode);

        using var orders = await client.GetAsync("/api/orders");
        Assert.Equal(HttpStatusCode.OK, orders.StatusCode);
    }

    [Fact]
    public async Task Packer_impersonate_header_is_ignored()
    {
        using var client = CreateClient();
        client.DefaultRequestHeaders.Add(DemoAuthenticationDefaults.PersonaHeader, "packer");
        client.DefaultRequestHeaders.Add(DemoAuthenticationDefaults.ImpersonateHeader, "admin");

        using var response = await client.GetAsync("/api/session");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var session = await response.Content.ReadFromJsonAsync<JsonElement>(JsonOptions);
        Assert.False(session.GetProperty("isImpersonating").GetBoolean());
        Assert.Equal("packer", session.GetProperty("personaKey").GetString());
        Assert.Equal("Anna Kowalska", session.GetProperty("displayName").GetString());
        Assert.DoesNotContain(
            session.GetProperty("permissions").EnumerateArray().Select(p => p.GetString()),
            p => p == Permissions.UsersManage);
    }

    [Fact]
    public async Task Packer_is_forbidden_from_conveyors()
    {
        using var client = CreateClient();
        client.DefaultRequestHeaders.Add(DemoAuthenticationDefaults.PersonaHeader, "packer");

        using var response = await client.GetAsync("/api/conveyors");
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Sorter_can_read_conveyors_and_session_lists_sorting_workspace()
    {
        using var client = CreateClient();
        client.DefaultRequestHeaders.Add(DemoAuthenticationDefaults.PersonaHeader, "sorter");

        using var conveyors = await client.GetAsync("/api/conveyors");
        Assert.Equal(HttpStatusCode.OK, conveyors.StatusCode);

        using var sessionResponse = await client.GetAsync("/api/session");
        var session = await sessionResponse.Content.ReadFromJsonAsync<JsonElement>(JsonOptions);
        Assert.Contains(
            session.GetProperty("availableWorkspaces").EnumerateArray().Select(w => w.GetString()),
            w => w == Workspaces.Sorting);
        Assert.DoesNotContain(
            session.GetProperty("availableWorkspaces").EnumerateArray().Select(w => w.GetString()),
            w => w == Workspaces.Shipping);
    }

    [Fact]
    public async Task Shipping_clerk_can_list_shipments_and_is_forbidden_from_sort_assign()
    {
        using var client = CreateClient();
        client.DefaultRequestHeaders.Add(DemoAuthenticationDefaults.PersonaHeader, "shipping");

        using var shipments = await client.GetAsync("/api/shipments");
        Assert.Equal(HttpStatusCode.OK, shipments.StatusCode);

        using var sort = await client.PostAsJsonAsync(
            "/api/conveyors/simulate/sort",
            new { packageId = Guid.NewGuid(), sortingZoneId = Guid.NewGuid() });
        Assert.Equal(HttpStatusCode.Forbidden, sort.StatusCode);

        using var sessionResponse = await client.GetAsync("/api/session");
        var session = await sessionResponse.Content.ReadFromJsonAsync<JsonElement>(JsonOptions);
        Assert.Contains(
            session.GetProperty("availableWorkspaces").EnumerateArray().Select(w => w.GetString()),
            w => w == Workspaces.Shipping);
    }

    [Fact]
    public async Task Supervisor_session_includes_supervisor_workspace_and_can_read_reports()
    {
        using var client = CreateClient();
        client.DefaultRequestHeaders.Add(DemoAuthenticationDefaults.PersonaHeader, "supervisor");

        using var sessionResponse = await client.GetAsync("/api/session");
        var session = await sessionResponse.Content.ReadFromJsonAsync<JsonElement>(JsonOptions);
        Assert.Contains(
            session.GetProperty("availableWorkspaces").EnumerateArray().Select(w => w.GetString()),
            w => w == Workspaces.Supervisor);
        Assert.Contains(
            session.GetProperty("permissions").EnumerateArray().Select(p => p.GetString()),
            p => p == Permissions.IncidentsResolve);
        Assert.DoesNotContain(
            session.GetProperty("permissions").EnumerateArray().Select(p => p.GetString()),
            p => p == Permissions.UsersManage);

        using var reports = await client.GetAsync("/api/reports/fulfillment?from=2026-01-01&to=2026-12-31");
        Assert.Equal(HttpStatusCode.OK, reports.StatusCode);
    }

    [Fact]
    public async Task Viewer_has_reports_but_not_supervisor_workspace_or_user_manage()
    {
        using var client = CreateClient();
        client.DefaultRequestHeaders.Add(DemoAuthenticationDefaults.PersonaHeader, "viewer");

        using var sessionResponse = await client.GetAsync("/api/session");
        var session = await sessionResponse.Content.ReadFromJsonAsync<JsonElement>(JsonOptions);
        Assert.Contains(
            session.GetProperty("permissions").EnumerateArray().Select(p => p.GetString()),
            p => p == Permissions.ReportsRead);
        Assert.DoesNotContain(
            session.GetProperty("availableWorkspaces").EnumerateArray().Select(w => w.GetString()),
            w => w == Workspaces.Supervisor);
        Assert.DoesNotContain(
            session.GetProperty("permissions").EnumerateArray().Select(p => p.GetString()),
            p => p == Permissions.UsersManage);

        using var resolve = await client.PostAsync($"/api/exceptions/{Guid.NewGuid()}/resolve", null);
        Assert.Equal(HttpStatusCode.Forbidden, resolve.StatusCode);
    }
}
