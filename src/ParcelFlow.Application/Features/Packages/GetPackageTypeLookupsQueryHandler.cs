using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Application.Features.Packages;

public sealed class GetPackageTypeLookupsQueryHandler(IParcelFlowDbContext db)
    : IQueryHandler<GetPackageTypeLookupsQuery, IReadOnlyList<PackageTypeLookupDto>>
{
    public async Task<Result<IReadOnlyList<PackageTypeLookupDto>>> HandleAsync(
        GetPackageTypeLookupsQuery query,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var types = await db.PackageTypes
            .AsNoTracking()
            .Where(t => t.IsActive)
            .OrderBy(t => t.Code)
            .Select(t => new PackageTypeLookupDto(t.Id, t.Code, t.Name))
            .ToListAsync(cancellationToken);

        return types;
    }
}
