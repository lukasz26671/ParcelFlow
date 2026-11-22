using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Application.Features.Shipments;

public sealed record GetShipmentByIdQuery(Guid ShipmentId) : IQuery<ShipmentDetailDto>;

public sealed class GetShipmentByIdQueryHandler(IParcelFlowDbContext db)
    : IQueryHandler<GetShipmentByIdQuery, ShipmentDetailDto>
{
    public async Task<Result<ShipmentDetailDto>> HandleAsync(
        GetShipmentByIdQuery query,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var shipment = await db.Shipments
            .AsNoTracking()
            .Where(s => s.Id == query.ShipmentId)
            .Select(s => new ShipmentDetailDto(
                s.Id,
                s.TrackingNumber,
                s.PackageId,
                s.Package.PackageNumber,
                s.CarrierId,
                s.Carrier.Name,
                s.SortingZoneId,
                s.SortingZone != null ? s.SortingZone.Name : null,
                s.Status.ToString(),
                s.ShippedAtUtc,
                s.DeliveredAtUtc,
                s.Events
                    .OrderBy(e => e.OccurredAtUtc)
                    .Select(e => new ShipmentEventDto(
                        e.Id,
                        e.EventType.ToString(),
                        e.OccurredAtUtc,
                        e.Notes,
                        e.Employee != null
                            ? e.Employee.FirstName + " " + e.Employee.LastName
                            : null))
                    .ToList()))
            .FirstOrDefaultAsync(cancellationToken);

        if (shipment is null)
        {
            return Error.NotFound(
                $"Shipment '{query.ShipmentId}' was not found.",
                "shipment.not_found");
        }

        return shipment;
    }
}
