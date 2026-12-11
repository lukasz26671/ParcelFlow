using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Application.Features.Shipments;

public sealed class GetShipmentSimulationStatusQueryHandler(IParcelFlowDbContext db)
    : IQueryHandler<GetShipmentSimulationStatusQuery, ShipmentSimulationStatusDto>
{
    public async Task<Result<ShipmentSimulationStatusDto>> HandleAsync(
        GetShipmentSimulationStatusQuery query,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var now = DateTimeOffset.UtcNow;
        var run = await ShipmentSimulationRunStore.GetOrCreateAsync(db, now, cancellationToken);
        return await ShipmentSimulationRunStore.ToStatusDtoAsync(db, run, cancellationToken);
    }
}
