using ParcelFlow.Application.Common.Numbering;
using ParcelFlow.Infrastructure.Numbering;
using ParcelFlow.Infrastructure.Persistence;

namespace ParcelFlow.IntegrationTests;

[Collection("sqlserver")]
public sealed class DocumentNumberConcurrencyTests(SqlServerFixture fixture)
{
    [Fact]
    public async Task Parallel_order_number_allocation_is_unique()
    {
        if (!fixture.IsAvailable)
        {
            return;
        }

        await using var warmup = fixture.CreateContext();
        await new DemoDataSeeder(warmup, Microsoft.Extensions.Logging.Abstractions.NullLogger<DemoDataSeeder>.Instance)
            .SeedAsync();

        const int parallel = 20;
        var numbers = new string[parallel];

        await Parallel.ForEachAsync(
            Enumerable.Range(0, parallel),
            new ParallelOptions { MaxDegreeOfParallelism = parallel },
            async (index, ct) =>
            {
                await using var db = fixture.CreateContext();
                IDocumentNumberGenerator generator = new DocumentNumberGenerator(db);
                numbers[index] = await generator.NextOrderNumberAsync(ct);
            });

        Assert.Equal(parallel, numbers.Distinct(StringComparer.Ordinal).Count());
        Assert.All(numbers, n => Assert.StartsWith($"ZAM-{DateTime.UtcNow.Year}-", n, StringComparison.Ordinal));
    }

    [Fact]
    public async Task Parallel_tracking_allocation_is_unique()
    {
        if (!fixture.IsAvailable)
        {
            return;
        }

        const int parallel = 16;
        var numbers = new string[parallel];

        await Parallel.ForEachAsync(
            Enumerable.Range(0, parallel),
            new ParallelOptions { MaxDegreeOfParallelism = parallel },
            async (index, ct) =>
            {
                await using var db = fixture.CreateContext();
                IDocumentNumberGenerator generator = new DocumentNumberGenerator(db);
                numbers[index] = await generator.NextTrackingNumberAsync(ct);
            });

        Assert.Equal(parallel, numbers.Distinct(StringComparer.Ordinal).Count());
        var prefix = $"15{DateTime.UtcNow.Year % 100:D2}";
        Assert.All(numbers, n =>
        {
            Assert.StartsWith(prefix, n, StringComparison.Ordinal);
            Assert.Equal(12, n.Length);
        });
    }
}
