using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;

namespace ParcelFlow.Application.Features.Shipments;

public sealed class GetCarrierLookupsQueryHandler(IParcelFlowDbContext db)
    : IQueryHandler<GetCarrierLookupsQuery, IReadOnlyList<CarrierLookupDto>>
{
    public async Task<Result<IReadOnlyList<CarrierLookupDto>>> HandleAsync(
        GetCarrierLookupsQuery query,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var carriers = await db.Carriers
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.Code)
            .Select(c => new CarrierLookupDto(c.Id, c.Code, c.Name))
            .ToListAsync(cancellationToken);

        return carriers;
    }
}
