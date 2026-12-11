using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Shipments;

namespace ParcelFlow.Application.Features.Shipments;

public sealed class GetPackageLookupsQueryHandler(IParcelFlowDbContext db)
    : IQueryHandler<GetPackageLookupsQuery, IReadOnlyList<PackageLookupDto>>
{
    public async Task<Result<IReadOnlyList<PackageLookupDto>>> HandleAsync(
        GetPackageLookupsQuery query,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var packages = await db.Packages
            .AsNoTracking()
            .OrderBy(p => p.PackageNumber)
            .Select(p => new PackageLookupDto(
                p.Id,
                p.PackageNumber,
                p.Order.OrderNumber,
                p.Status.ToString(),
                p.Shipments.Any(s => ShipmentStatuses.Active.Contains(s.Status))))
            .ToListAsync(cancellationToken);

        return packages;
    }
}
