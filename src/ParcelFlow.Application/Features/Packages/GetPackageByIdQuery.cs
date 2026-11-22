using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Application.Features.Packages;

public sealed record GetPackageByIdQuery(Guid PackageId) : IQuery<PackageDetailDto>;

public sealed class GetPackageByIdQueryHandler(IParcelFlowDbContext db)
    : IQueryHandler<GetPackageByIdQuery, PackageDetailDto>
{
    public async Task<Result<PackageDetailDto>> HandleAsync(
        GetPackageByIdQuery query,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var package = await db.Packages
            .AsNoTracking()
            .Where(p => p.Id == query.PackageId)
            .Select(p => new PackageDetailDto(
                p.Id,
                p.PackageNumber,
                p.OrderId,
                p.Order.OrderNumber,
                p.PackageTypeId,
                p.PackageType.Name,
                p.PackingStationId,
                p.PackingStation.Name,
                p.PackedByEmployeeId,
                p.PackedByEmployee.FirstName + " " + p.PackedByEmployee.LastName,
                p.Status.ToString(),
                p.WeightKg,
                p.PackedAtUtc,
                p.Items.Select(i => new PackageItemDto(
                    i.Id,
                    i.OrderItemId,
                    i.OrderItem.Product.Sku,
                    i.OrderItem.Product.Name,
                    i.Quantity)).ToList()))
            .FirstOrDefaultAsync(cancellationToken);

        if (package is null)
        {
            return Error.NotFound(
                $"Package '{query.PackageId}' was not found.",
                "package.not_found");
        }

        return package;
    }
}
