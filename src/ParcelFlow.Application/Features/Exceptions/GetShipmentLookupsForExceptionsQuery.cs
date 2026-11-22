using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Application.Features.Exceptions;

public sealed record GetShipmentLookupsForExceptionsQuery : IQuery<IReadOnlyList<ShipmentLookupDto>>;

public sealed class GetShipmentLookupsForExceptionsQueryHandler(IParcelFlowDbContext db)
    : IQueryHandler<GetShipmentLookupsForExceptionsQuery, IReadOnlyList<ShipmentLookupDto>>
{
    public async Task<Result<IReadOnlyList<ShipmentLookupDto>>> HandleAsync(
        GetShipmentLookupsForExceptionsQuery query,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var shipments = await db.Shipments
            .AsNoTracking()
            .OrderBy(s => s.TrackingNumber)
            .Select(s => new ShipmentLookupDto(s.Id, s.TrackingNumber, s.Package.PackageNumber))
            .ToListAsync(cancellationToken);

        return shipments;
    }
}
