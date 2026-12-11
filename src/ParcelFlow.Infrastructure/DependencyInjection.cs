using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Numbering;
using ParcelFlow.Application.Configuration;
using ParcelFlow.Infrastructure.Auditing;
using ParcelFlow.Infrastructure.Auth;
using ParcelFlow.Infrastructure.Documents;
using ParcelFlow.Infrastructure.Numbering;
using ParcelFlow.Infrastructure.Persistence;
using ParcelFlow.Infrastructure.Simulation;

namespace ParcelFlow.Infrastructure;

public static class DependencyInjection
{
    public const string ConnectionStringName = "ParcelFlow";

    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(ConnectionStringName);
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"Connection string '{ConnectionStringName}' was not found. " +
                "Provide it via Aspire, User Secrets, or environment variable ConnectionStrings__ParcelFlow.");
        }

        // Fallback for seeders/workers/tests; API replaces with HttpCurrentUser.
        services.TryAddScoped<ICurrentUser, SystemCurrentUser>();

        services.AddDbContext<ParcelFlowDbContext>(options =>
            options.UseSqlServer(connectionString));
        services.AddScoped<IParcelFlowDbContext>(sp => sp.GetRequiredService<ParcelFlowDbContext>());
        services.AddScoped<IDocumentNumberGenerator, DocumentNumberGenerator>();
        services.AddScoped<IAuditWriter, EfAuditWriter>();
        services.AddSingleton<IPackageLabelGenerator, PackageLabelPdfGenerator>();

        services.AddScoped<ReferenceDataSeeder>();
        services.AddScoped<DemoDataSeeder>();

        var workerEnabledRaw = configuration[$"{ShipmentSimulationOptions.SectionName}:WorkerEnabled"];
        var workerEnabled = !string.Equals(workerEnabledRaw, "false", StringComparison.OrdinalIgnoreCase);
        if (workerEnabled)
        {
            services.AddHostedService<ShipmentSimulationWorker>();
        }

        services.AddHealthChecks()
            .AddCheck<ParcelFlowDbContextHealthCheck>("sqlserver", tags: ["ready", "db"]);

        return services;
    }
}

