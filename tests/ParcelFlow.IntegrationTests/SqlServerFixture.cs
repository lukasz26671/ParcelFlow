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
        await db.Database.EnsureDeletedAsync();
        await db.Database.MigrateAsync();
        await new ReferenceDataSeeder(db, NullLogger<ReferenceDataSeeder>.Instance).SeedAsync();
        await new DemoDataSeeder(db, NullLogger<DemoDataSeeder>.Instance).SeedAsync();
    }

    public Task DisposeAsync() => Task.CompletedTask;

    public ParcelFlowDbContext CreateContext()
    {
        if (!IsAvailable)
        {
            throw new InvalidOperationException(
                "Set PARCELFLOW_TEST_CONNECTION_STRING or PARCELFLOW_SQL_* for integration tests.");
        }

        var options = new DbContextOptionsBuilder<ParcelFlowDbContext>()
            .UseSqlServer(ConnectionString)
            .Options;
        return new ParcelFlowDbContext(options);
    }

    private static string? ResolveConnectionString()
    {
        var configured = Environment.GetEnvironmentVariable("PARCELFLOW_TEST_CONNECTION_STRING");
        if (!string.IsNullOrWhiteSpace(configured))
        {
            return ValidateTestDatabase(configured);
        }

        var server = Environment.GetEnvironmentVariable("PARCELFLOW_SQL_SERVER");
        var password = Environment.GetEnvironmentVariable("PARCELFLOW_SQL_PASSWORD");
        var database = Environment.GetEnvironmentVariable("PARCELFLOW_SQL_DATABASE") ?? "ParcelFlow_IntegrationTests";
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
            return ValidateTestDatabase(builder.ConnectionString);
        }

        // Keep integration data out of the application database by default.
        return ValidateTestDatabase(
            @"Server=.\SQLEXPRESS;Database=ParcelFlow_IntegrationTests;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=True");
    }

    private static string ValidateTestDatabase(string connectionString)
    {
        var builder = new SqlConnectionStringBuilder(connectionString);
        if (!builder.InitialCatalog.EndsWith("IntegrationTests", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Integration tests require a dedicated database whose name ends with 'IntegrationTests'. " +
                "Use PARCELFLOW_TEST_CONNECTION_STRING or PARCELFLOW_SQL_DATABASE; application databases are rejected.");
        }

        return builder.ConnectionString;
    }
}
