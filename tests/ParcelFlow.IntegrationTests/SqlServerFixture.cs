using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using ParcelFlow.Infrastructure.Persistence;

namespace ParcelFlow.IntegrationTests;

public sealed class SqlServerFixture : IAsyncLifetime
{
    public string? ConnectionString { get; private set; }

    public bool IsAvailable => !string.IsNullOrWhiteSpace(ConnectionString);

    public async Task InitializeAsync()
    {
        ConnectionString = ResolveConnectionString();
        if (!IsAvailable)
        {
            return;
        }

        await using var db = CreateContext();
        await db.Database.MigrateAsync();
        await new DemoDataSeeder(db, NullLogger<DemoDataSeeder>.Instance).SeedAsync();
    }

    public Task DisposeAsync() => Task.CompletedTask;

    public ParcelFlowDbContext CreateContext()
    {
        if (!IsAvailable)
        {
            throw new InvalidOperationException(
                "Set ConnectionStrings__ParcelFlow or PARCELFLOW_SQL_* for schema tests.");
        }

        var options = new DbContextOptionsBuilder<ParcelFlowDbContext>()
            .UseSqlServer(ConnectionString)
            .Options;
        return new ParcelFlowDbContext(options);
    }

    private static string? ResolveConnectionString()
    {
        var configured = Environment.GetEnvironmentVariable("ConnectionStrings__ParcelFlow");
        if (!string.IsNullOrWhiteSpace(configured))
        {
            return configured;
        }

        var server = Environment.GetEnvironmentVariable("PARCELFLOW_SQL_SERVER");
        var password = Environment.GetEnvironmentVariable("PARCELFLOW_SQL_PASSWORD");
        var database = Environment.GetEnvironmentVariable("PARCELFLOW_SQL_DATABASE") ?? "ParcelFlow";
        var user = Environment.GetEnvironmentVariable("PARCELFLOW_SQL_USER") ?? "sa";
        if (!string.IsNullOrWhiteSpace(server) && !string.IsNullOrWhiteSpace(password))
        {
            var builder = new SqlConnectionStringBuilder
            {
                DataSource = server,
                InitialCatalog = database,
                UserID = user,
                Password = password,
                TrustServerCertificate = true,
                Encrypt = true,
            };
            return builder.ConnectionString;
        }

        // Local lab default (SQL Express Windows auth), same as design-time factory.
        return @"Server=.\SQLEXPRESS;Database=ParcelFlow;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=True";
    }
}

[CollectionDefinition("sqlserver")]
public sealed class SqlServerCollection : ICollectionFixture<SqlServerFixture>;
