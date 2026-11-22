using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Application.Features.Orders;

public sealed record GetProductLookupsQuery : IQuery<IReadOnlyList<ProductLookupDto>>;

public sealed class GetProductLookupsQueryHandler(IParcelFlowDbContext db)
    : IQueryHandler<GetProductLookupsQuery, IReadOnlyList<ProductLookupDto>>
{
    public async Task<Result<IReadOnlyList<ProductLookupDto>>> HandleAsync(
        GetProductLookupsQuery query,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var products = await db.Products
            .AsNoTracking()
            .Where(p => p.IsActive)
            .OrderBy(p => p.Sku)
            .Select(p => new ProductLookupDto(p.Id, p.Sku, p.Name, p.UnitPrice, p.IsActive))
            .ToListAsync(cancellationToken);

        return products;
    }
}
