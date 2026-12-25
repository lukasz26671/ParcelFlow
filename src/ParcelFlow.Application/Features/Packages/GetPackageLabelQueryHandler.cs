using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Application.Features.Packages;

public sealed class GetPackageLabelQueryHandler(
    IParcelFlowDbContext db,
    IPackageLabelGenerator labelGenerator)
    : IQueryHandler<GetPackageLabelQuery, PackageLabelFileDto>
{
    public async Task<Result<PackageLabelFileDto>> HandleAsync(
        GetPackageLabelQuery query,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var package = await db.Packages
            .AsNoTracking()
            .Where(p => p.Id == query.PackageId)
            .Select(p => new
            {
                p.PackageNumber,
                p.Status,
                p.WeightKg,
                OrderNumber = p.Order.OrderNumber,
                CustomerName = p.Order.CustomerNameSnapshot,
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (package is null)
        {
            return Error.NotFound(
                $"Paczka '{query.PackageId}' nie została znaleziona.",
                ErrorCodes.PackageNotFound);
        }

        var bytes = labelGenerator.Generate(new PackageLabelModel(
            package.PackageNumber,
            package.OrderNumber,
            package.CustomerName,
            package.Status.ToString(),
            package.WeightKg));

        return new PackageLabelFileDto(
            bytes,
            $"{package.PackageNumber}-label.pdf",
            "application/pdf");
    }
}
