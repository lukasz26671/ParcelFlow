using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Infrastructure.Persistence;

/// <summary>
/// Seeds required catalogue / dictionary rows independent of demo narrative data.
/// Exception reasons are upserted by stable <see cref="ExceptionReasonCode.Code"/>.
/// </summary>
public sealed class ReferenceDataSeeder(
    ParcelFlowDbContext dbContext,
    ILogger<ReferenceDataSeeder> logger)
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        await EnsureExceptionReasonsAsync(cancellationToken);
        logger.LogInformation("Reference data ensured.");
    }

    private async Task EnsureExceptionReasonsAsync(CancellationToken cancellationToken)
    {
        var required = new (string Code, string Name)[]
        {
            ("DAMAGED_OUTER", "Uszkodzone opakowanie zewnętrzne"),
            ("MISSING_ITEM", "Brakujący towar"),
            ("WRONG_ADDRESS", "Błędny adres"),
            ("CARRIER_DELAY", "Opóźnienie przewoźnika"),
            ("OTHER", "Inne"),
        };

        foreach (var (code, name) in required)
        {
            var exists = await dbContext.ExceptionReasonCodes
                .AnyAsync(r => r.Code == code, cancellationToken);
            if (exists)
            {
                continue;
            }

            // Insert-only: do not overwrite Name/IsActive on existing catalogue rows.
            dbContext.ExceptionReasonCodes.Add(new ExceptionReasonCode
            {
                Id = ExceptionReasonCodeId.New(),
                Code = code,
                Name = name,
                IsActive = true,
            });
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
