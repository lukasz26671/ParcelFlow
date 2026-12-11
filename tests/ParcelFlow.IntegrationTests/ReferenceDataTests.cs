using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using ParcelFlow.Infrastructure.Persistence;

namespace ParcelFlow.IntegrationTests;

[Collection("sqlserver")]
public sealed class ReferenceDataTests(SqlServerFixture fixture)
{
    [Fact]
    public async Task Reference_seeder_is_idempotent_and_keeps_exception_reasons()
    {
        Assert.True(fixture.IsAvailable, "SQL Server is required for reference data tests.");

        await using var db = fixture.CreateContext();
        var seeder = new ReferenceDataSeeder(db, NullLogger<ReferenceDataSeeder>.Instance);
        await seeder.SeedAsync();
        await seeder.SeedAsync();

        var reasons = await db.ExceptionReasonCodes.AsNoTracking().OrderBy(r => r.Code).ToListAsync();
        Assert.Equal(5, reasons.Count);
        Assert.Contains(reasons, r => r.Code == "DAMAGED_OUTER");
        Assert.Contains(reasons, r => r.Code == "OTHER");
        Assert.All(reasons, r => Assert.True(r.IsActive));
    }
}
