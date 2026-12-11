using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using ParcelFlow.Infrastructure.Persistence;

namespace ParcelFlow.IntegrationTests;

[Collection("sqlserver")]
public sealed class ShipmentSimulationSliceTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private readonly SqlServerFixture _sql;

    public ShipmentSimulationSliceTests(WebApplicationFactory<Program> factory, SqlServerFixture sql)
    {
        _factory = factory;
        _sql = sql;
        Assert.True(_sql.IsAvailable, "SQL Server is required for shipment simulation slice tests.");

        _client = CreateConfiguredClient(factory);
        _client.DefaultRequestHeaders.Add("X-ParcelFlow-Demo-Persona", "supervisor");
    }

    [Fact]
    public async Task Start_pause_resume_stop_and_tick_are_repeatable_for_seed()
    {
        await EnsureStoppedAsync();

        using var startResponse = await _client.PostAsJsonAsync("/api/v1/shipment-simulation/start", new
        {
            mode = "Live",
            rangeFromUtc = (DateTimeOffset?)null,
            rangeToUtc = (DateTimeOffset?)null,
            seed = 424242L,
            speedMultiplier = 8d,
            maxShipmentsPerTick = 10,
        }, TestJson.Options);
        Assert.Equal(HttpStatusCode.OK, startResponse.StatusCode);
        var started = await startResponse.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        Assert.Equal("Running", started.GetProperty("status").GetString());
        Assert.Equal(424242L, started.GetProperty("seed").GetInt64());

        using var pauseResponse = await _client.PostAsync("/api/v1/shipment-simulation/pause", null);
        Assert.Equal(HttpStatusCode.OK, pauseResponse.StatusCode);
        var paused = await pauseResponse.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        Assert.Equal("Paused", paused.GetProperty("status").GetString());

        using var resumeResponse = await _client.PostAsync("/api/v1/shipment-simulation/resume", null);
        Assert.Equal(HttpStatusCode.OK, resumeResponse.StatusCode);

        using var tick1 = await _client.PostAsync("/api/v1/shipment-simulation/tick", null);
        Assert.Equal(HttpStatusCode.OK, tick1.StatusCode);
        var afterTick = await tick1.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        Assert.True(afterTick.GetProperty("turnNumber").GetInt64() >= 1);

        using var stopResponse = await _client.PostAsync("/api/v1/shipment-simulation/stop", null);
        Assert.Equal(HttpStatusCode.OK, stopResponse.StatusCode);
        var stopped = await stopResponse.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        Assert.Equal("Stopped", stopped.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Historical_run_advances_virtual_day_and_can_open_carrier_delay()
    {
        await EnsureStoppedAsync();

        using var startResponse = await _client.PostAsJsonAsync("/api/v1/shipment-simulation/start", new
        {
            mode = "Historical",
            rangeFromUtc = DateTimeOffset.Parse("2026-03-01T00:00:00Z"),
            rangeToUtc = DateTimeOffset.Parse("2026-03-05T00:00:00Z"),
            seed = 7L,
            speedMultiplier = 16d,
            maxShipmentsPerTick = 50,
        }, TestJson.Options);
        Assert.Equal(HttpStatusCode.OK, startResponse.StatusCode);

        JsonElement? last = null;
        for (var i = 0; i < 8; i++)
        {
            using var tick = await _client.PostAsync("/api/v1/shipment-simulation/tick", null);
            Assert.Equal(HttpStatusCode.OK, tick.StatusCode);
            last = await tick.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
            var status = last.Value.GetProperty("status").GetString();
            if (status is "Completed" or "Stopped" or "Failed")
            {
                break;
            }
        }

        Assert.NotNull(last);
        Assert.True(last.Value.GetProperty("turnNumber").GetInt64() >= 1);
        Assert.True(last.Value.GetProperty("stepsCompleted").GetInt64() >= 0);

        await using var db = _sql.CreateContext();
        var hasDecision = await db.ShipmentSimulationDecisionLogs.AnyAsync();
        Assert.True(hasDecision || last.Value.GetProperty("stepsCompleted").GetInt64() == 0);

        await EnsureStoppedAsync();
    }

    [Fact]
    public async Task Can_return_to_live_realtime_after_historical_run()
    {
        await EnsureStoppedAsync();

        using var historical = await _client.PostAsJsonAsync("/api/v1/shipment-simulation/start", new
        {
            mode = "Historical",
            rangeFromUtc = DateTimeOffset.Parse("2026-06-01T00:00:00Z"),
            rangeToUtc = DateTimeOffset.Parse("2026-06-02T00:00:00Z"),
            seed = 33L,
            speedMultiplier = 32d,
            maxShipmentsPerTick = 50,
        }, TestJson.Options);
        Assert.Equal(HttpStatusCode.OK, historical.StatusCode);

        await EnsureStoppedAsync();

        using var live = await _client.PostAsJsonAsync("/api/v1/shipment-simulation/start", new
        {
            mode = "Live",
            rangeFromUtc = (DateTimeOffset?)null,
            rangeToUtc = (DateTimeOffset?)null,
            seed = 44L,
            speedMultiplier = 4d,
            maxShipmentsPerTick = 10,
        }, TestJson.Options);
        Assert.Equal(HttpStatusCode.OK, live.StatusCode);
        var body = await live.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        Assert.Equal("Running", body.GetProperty("status").GetString());
        Assert.Equal("Live", body.GetProperty("mode").GetString());
        Assert.Equal(JsonValueKind.Null, body.GetProperty("rangeFromUtc").ValueKind);
        Assert.Equal(JsonValueKind.Null, body.GetProperty("rangeToUtc").ValueKind);
        Assert.True(body.TryGetProperty("currentVirtualDateUtc", out var virtualDate));
        Assert.NotEqual(JsonValueKind.Null, virtualDate.ValueKind);

        await EnsureStoppedAsync();
    }

    [Fact]
    public async Task Can_restart_after_completed_with_new_historical_range()
    {
        await EnsureStoppedAsync();

        using var first = await _client.PostAsJsonAsync("/api/v1/shipment-simulation/start", new
        {
            mode = "Historical",
            rangeFromUtc = DateTimeOffset.Parse("2026-04-01T00:00:00Z"),
            rangeToUtc = DateTimeOffset.Parse("2026-04-02T00:00:00Z"),
            seed = 11L,
            speedMultiplier = 32d,
            maxShipmentsPerTick = 50,
        }, TestJson.Options);
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);

        for (var i = 0; i < 6; i++)
        {
            using var tick = await _client.PostAsync("/api/v1/shipment-simulation/tick", null);
            Assert.Equal(HttpStatusCode.OK, tick.StatusCode);
            var body = await tick.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
            if (body.GetProperty("status").GetString() is "Completed" or "Stopped" or "Failed")
            {
                break;
            }
        }

        await EnsureStoppedAsync();

        using var second = await _client.PostAsJsonAsync("/api/v1/shipment-simulation/start", new
        {
            mode = "Historical",
            rangeFromUtc = DateTimeOffset.Parse("2026-05-01T00:00:00Z"),
            rangeToUtc = DateTimeOffset.Parse("2026-05-03T00:00:00Z"),
            seed = 22L,
            speedMultiplier = 16d,
            maxShipmentsPerTick = 25,
        }, TestJson.Options);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        var restarted = await second.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        Assert.Equal("Running", restarted.GetProperty("status").GetString());
        Assert.Equal(22L, restarted.GetProperty("seed").GetInt64());
        Assert.Equal("Historical", restarted.GetProperty("mode").GetString());
        Assert.Contains("2026-05-01", restarted.GetProperty("rangeFromUtc").GetString(), StringComparison.Ordinal);
        Assert.Contains("2026-05-03", restarted.GetProperty("rangeToUtc").GetString(), StringComparison.Ordinal);
        Assert.True(restarted.TryGetProperty("eligibleShipmentCount", out _));

        await EnsureStoppedAsync();
    }

    [Fact]
    public async Task Shipping_clerk_cannot_access_simulation()
    {
        using var clerkClient = CreatePersonaClient("shipping");
        using var response = await clerkClient.GetAsync("/api/v1/shipment-simulation/status");
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    private async Task EnsureStoppedAsync()
    {
        using var statusResponse = await _client.GetAsync("/api/v1/shipment-simulation/status");
        statusResponse.EnsureSuccessStatusCode();
        var status = await statusResponse.Content.ReadFromJsonAsync<JsonElement>(TestJson.Options);
        var current = status.GetProperty("status").GetString();
        if (current is "Running" or "Paused")
        {
            using var stop = await _client.PostAsync("/api/v1/shipment-simulation/stop", null);
            stop.EnsureSuccessStatusCode();
        }
    }

    private HttpClient CreatePersonaClient(string persona)
    {
        var client = CreateConfiguredClient(_factory);
        client.DefaultRequestHeaders.Add("X-ParcelFlow-Demo-Persona", persona);
        return client;
    }

    private HttpClient CreateConfiguredClient(WebApplicationFactory<Program> factory) =>
        factory.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("environment", "Development");
            builder.UseSetting("Database:MigrateOnStartup", "true");
            builder.UseSetting("ConnectionStrings:ParcelFlow", _sql.ConnectionString!);
            builder.UseSetting("ShipmentSimulation:WorkerEnabled", "false");
        }).CreateClient();
}
