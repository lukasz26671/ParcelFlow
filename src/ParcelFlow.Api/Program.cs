using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using ParcelFlow.Api.Auth;
using ParcelFlow.Api.Configuration;
using ParcelFlow.Api.Endpoints;
using ParcelFlow.Api.ErrorHandling;
using ParcelFlow.Api.Realtime;
using ParcelFlow.Application;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Paging;
using ParcelFlow.Application.Configuration;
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
    .AddOptions<ExceptionSlaOptions>()
    .Bind(builder.Configuration.GetSection(ExceptionSlaOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services
    .AddOptions<PagingOptions>()
    .Bind(builder.Configuration.GetSection(PagingOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration);
builder.Services.AddParcelFlowAuth(builder.Environment);
builder.Services.AddParcelFlowApiPlatform(builder.Configuration);
builder.Services.AddSignalR();
builder.Services.RemoveAll<IOperationsNotifier>();
builder.Services.AddSingleton<IOperationsNotifier, SignalROperationsNotifier>();

var app = builder.Build();
ListQueryParams.Configure(app.Services.GetRequiredService<IOptions<PagingOptions>>().Value);

if (app.Configuration.GetValue("Database:MigrateOnStartup", defaultValue: app.Environment.IsDevelopment()))
{
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<ParcelFlowDbContext>();
    await db.Database.MigrateAsync();
    var referenceSeeder = scope.ServiceProvider.GetRequiredService<ReferenceDataSeeder>();
    await referenceSeeder.SeedAsync();
    var demoSeeder = scope.ServiceProvider.GetRequiredService<DemoDataSeeder>();
    await demoSeeder.SeedAsync();
}

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseCors(CorsOptions.PolicyName);
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapDefaultEndpoints();
app.MapParcelFlowApi();
app.MapHub<OperationsHub>(OperationsHub.HubPath).RequireAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(ApiRouteConstants.OpenApiDocumentName);
}

app.Run();

public partial class Program;
