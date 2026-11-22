using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ParcelFlow.Api.Auth;
using ParcelFlow.Api.Endpoints;
using ParcelFlow.Api.ErrorHandling;
using ParcelFlow.Api.Realtime;
using ParcelFlow.Application;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Features.Smoke;
using ParcelFlow.Domain.Common;
using ParcelFlow.Infrastructure;
using ParcelFlow.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
    {
        var traceId = System.Diagnostics.Activity.Current?.TraceId.ToString() ?? context.HttpContext.TraceIdentifier;
        context.ProblemDetails.Extensions["traceId"] = traceId;
        context.ProblemDetails.Extensions.TryAdd("code", $"http.{context.ProblemDetails.Status ?? 500}");
        context.ProblemDetails.Type ??= $"urn:parcelflow:problem:http-{context.ProblemDetails.Status ?? 500}";
    };
});
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration);
builder.Services.AddParcelFlowAuth(builder.Environment);
builder.Services.AddSignalR();
builder.Services.RemoveAll<IOperationsNotifier>();
builder.Services.AddSingleton<IOperationsNotifier, SignalROperationsNotifier>();

// Observed HybridWebView origin (MAUI Windows): https://0.0.0.1
// Vite strictPort 5173 for local browser development.
builder.Services.AddCors(options =>
{
    options.AddPolicy("ParcelFlowUi", policy =>
        policy.WithOrigins(
                "http://localhost:5173",
                "http://127.0.0.1:5173",
                "https://0.0.0.1")
            .AllowAnyHeader()
            .AllowAnyMethod()
            // SignalR browser client sends credentials; required for cross-origin hub negotiate.
            .AllowCredentials());
});

var app = builder.Build();

if (app.Configuration.GetValue("Database:MigrateOnStartup", defaultValue: app.Environment.IsDevelopment()))
{
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<ParcelFlowDbContext>();
    await db.Database.MigrateAsync();
    var seeder = scope.ServiceProvider.GetRequiredService<DemoDataSeeder>();
    await seeder.SeedAsync();
}

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseCors("ParcelFlowUi");
app.UseAuthentication();
app.UseAuthorization();
app.MapDefaultEndpoints();

app.MapGet("/api/smoke/{name}", async (string name, IMediator mediator, HttpContext context, CancellationToken cancellationToken) =>
    ProblemDetailsMapper.Respond(context, await mediator.Query(new GetPingQuery(name), cancellationToken), Results.Ok))
    .AllowAnonymous();

app.MapEndpointMappers();
app.MapHub<OperationsHub>(OperationsHub.HubPath).RequireAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapGet("/api/diagnostics/problems/{kind}", (string kind, HttpContext context) => kind switch
    {
        "not-found" => ProblemDetailsMapper.Map(context, Error.NotFound("The requested resource could not be found.")),
        "conflict" => ProblemDetailsMapper.Map(context, Error.Conflict("The request conflicts with current state.")),
        "validation" => ProblemDetailsMapper.Map(context, Error.Validation(
            new Dictionary<string, string[]> { ["name"] = ["Name is required."] })),
        "exception" => throw new InvalidOperationException("Do not expose this internal diagnostic message."),
        _ => Results.NotFound()
    }).AllowAnonymous();
}

app.Run();

public partial class Program;
