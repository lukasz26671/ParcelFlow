using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ParcelFlow.Domain.Entities.Dictionaries;
using ParcelFlow.Domain.Entities.Exceptions;

namespace ParcelFlow.Infrastructure.Persistence;

/// <summary>
/// Seeds required catalogue / dictionary rows independent of demo narrative data.
/// Exception reasons and dictionary items are insert-only by stable codes.
/// </summary>
public sealed class ReferenceDataSeeder(
    ParcelFlowDbContext dbContext,
    ILogger<ReferenceDataSeeder> logger)
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        var hasDictionaries = await dbContext.DictionaryItems.AnyAsync(cancellationToken);
        var hasReasons = await dbContext.ExceptionReasonCodes.AnyAsync(cancellationToken);
        if (hasDictionaries && hasReasons)
        {
            logger.LogInformation("Reference data already present; seed skipped.");
            return;
        }

        await EnsureDictionaryItemsAsync(cancellationToken);
        await EnsureExceptionReasonsAsync(cancellationToken);
        logger.LogInformation("Reference data ensured.");
    }

    private async Task EnsureDictionaryItemsAsync(CancellationToken cancellationToken)
    {
        foreach (var seed in DictionaryCatalog.All)
        {
            var exists = await dbContext.DictionaryItems.AnyAsync(
                item => item.DictionaryType == seed.DictionaryType && item.Code == seed.Code,
                cancellationToken);
            if (exists)
            {
                continue;
            }

            // Insert-only: do not overwrite Name on existing rows.
            dbContext.DictionaryItems.Add(DictionaryItem.Create(
                seed.DictionaryType,
                seed.Code,
                seed.Name,
                seed.Id));
        }

        await dbContext.SaveChangesAsync(cancellationToken);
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
            dbContext.ExceptionReasonCodes.Add(ExceptionReasonCode.Create(code, name));
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
