using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Application.Features.Dictionaries;

public sealed class GetDictionaryItemLookupsQueryHandler(IParcelFlowDbContext db)
    : IQueryHandler<GetDictionaryItemLookupsQuery, IReadOnlyList<DictionaryItemLookupDto>>
{
    public async Task<Result<IReadOnlyList<DictionaryItemLookupDto>>> HandleAsync(
        GetDictionaryItemLookupsQuery query,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var source = db.DictionaryItems.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(query.Type))
        {
            var type = query.Type.Trim();
            source = source.Where(item => item.DictionaryType == type);
        }

        var items = await source
            .OrderBy(item => item.DictionaryType)
            .ThenBy(item => item.Id)
            .Select(item => new DictionaryItemLookupDto(
                item.Id,
                item.DictionaryType,
                item.Code,
                item.Name))
            .ToListAsync(cancellationToken);

        return items;
    }
}
