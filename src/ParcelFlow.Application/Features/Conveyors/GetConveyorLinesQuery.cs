using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Application.Features.Conveyors;

public sealed record GetConveyorLinesQuery : IQuery<IReadOnlyList<ConveyorLineListItemDto>>;

public sealed class GetConveyorLinesQueryHandler(IParcelFlowDbContext db)
    : IQueryHandler<GetConveyorLinesQuery, IReadOnlyList<ConveyorLineListItemDto>>
{
    public async Task<Result<IReadOnlyList<ConveyorLineListItemDto>>> HandleAsync(
        GetConveyorLinesQuery query,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var lines = await db.ConveyorLines.AsNoTracking()
            .OrderBy(l => l.Code)
            .Select(l => new ConveyorLineListItemDto(
                l.Id,
                l.Code,
                l.Name,
                l.Status.ToString(),
                l.IsActive,
                l.SortingZones.Count))
            .ToListAsync(cancellationToken);

        return lines;
    }
}
