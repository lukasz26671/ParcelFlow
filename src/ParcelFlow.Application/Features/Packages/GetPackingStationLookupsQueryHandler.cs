using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Application.Features.Packages;

public sealed class GetPackingStationLookupsQueryHandler(IParcelFlowDbContext db)
    : IQueryHandler<GetPackingStationLookupsQuery, IReadOnlyList<PackingStationLookupDto>>
{
    public async Task<Result<IReadOnlyList<PackingStationLookupDto>>> HandleAsync(
        GetPackingStationLookupsQuery query,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var stations = await db.PackingStations
            .AsNoTracking()
            .Where(s => s.IsActive)
            .OrderBy(s => s.Code)
            .Select(s => new PackingStationLookupDto(s.Id, s.Code, s.Name))
            .ToListAsync(cancellationToken);

        return stations;
    }
}
