using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Application.Features.Products;

public sealed record GetProductCategoryLookupsQuery : IQuery<IReadOnlyList<ProductCategoryLookupDto>>;

public sealed class GetProductCategoryLookupsQueryHandler(IParcelFlowDbContext db)
    : IQueryHandler<GetProductCategoryLookupsQuery, IReadOnlyList<ProductCategoryLookupDto>>
{
    public async Task<Result<IReadOnlyList<ProductCategoryLookupDto>>> HandleAsync(
        GetProductCategoryLookupsQuery query,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var categories = await db.ProductCategories
            .AsNoTracking()
            .OrderBy(c => c.Code)
            .Select(c => new ProductCategoryLookupDto(c.Id, c.Code, c.Name))
            .ToListAsync(cancellationToken);

        return categories;
    }
}
