using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;

namespace ParcelFlow.Application.Features.Shipments;

public sealed class GetSortingZoneLookupsQueryHandler(IParcelFlowDbContext db)
    : IQueryHandler<GetSortingZoneLookupsQuery, IReadOnlyList<SortingZoneLookupDto>>
{
    public async Task<Result<IReadOnlyList<SortingZoneLookupDto>>> HandleAsync(
        GetSortingZoneLookupsQuery query,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var zones = await db.SortingZones
            .AsNoTracking()
            .OrderBy(z => z.Code)
            .Select(z => new SortingZoneLookupDto(z.Id, z.Code, z.Name))
            .ToListAsync(cancellationToken);

        return zones;
    }
}
