using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;

namespace ParcelFlow.Application.Features.Shipments;

public sealed record GetCarrierLookupsQuery : IQuery<IReadOnlyList<CarrierLookupDto>>;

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

public sealed record GetSortingZoneLookupsQuery : IQuery<IReadOnlyList<SortingZoneLookupDto>>;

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

public sealed record GetPackageLookupsQuery : IQuery<IReadOnlyList<PackageLookupDto>>;

public sealed class GetPackageLookupsQueryHandler(IParcelFlowDbContext db)
    : IQueryHandler<GetPackageLookupsQuery, IReadOnlyList<PackageLookupDto>>
{
    private static readonly ShipmentStatus[] ActiveStatuses =
    [
        ShipmentStatus.Created,
        ShipmentStatus.HandedOver,
        ShipmentStatus.InTransit,
    ];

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
                p.Shipments.Any(s => ActiveStatuses.Contains(s.Status))))
            .ToListAsync(cancellationToken);

        return packages;
    }
}
