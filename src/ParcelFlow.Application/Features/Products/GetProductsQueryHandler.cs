using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Common.Paging;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Application.Features.Products;

public sealed class GetProductsQueryHandler(IParcelFlowDbContext db)
    : IQueryHandler<GetProductsQuery, PagedResult<ProductListItemDto>>
{
    private static readonly HashSet<string> AllowedSorts = new(StringComparer.OrdinalIgnoreCase)
    {
        "sku", "name", "unitPrice", "categoryName",
    };

    public async Task<Result<PagedResult<ProductListItemDto>>> HandleAsync(
        GetProductsQuery query,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var paging = new ListQueryParams(query.Search, query.SortBy, query.SortDir, query.Page, query.PageSize);
        if (!string.IsNullOrWhiteSpace(query.SortBy) && !AllowedSorts.Contains(query.SortBy))
        {
            return Error.Validation(new Dictionary<string, string[]>
            {
                ["sortBy"] = [$"Klucz sortowania '{query.SortBy}' nie jest dozwolony."],
            });
        }

        var source = db.Products.AsNoTracking().AsQueryable();
        if (query.IsActive is bool active)
        {
            source = source.Where(p => p.IsActive == active);
        }

        var search = paging.NormalizedSearch;
        if (search.Length > 0)
        {
            source = source.Where(p =>
                p.Sku.Contains(search) ||
                p.Name.Contains(search) ||
                (p.Barcode != null && p.Barcode.Contains(search)) ||
                p.CategoryLinks.Any(l => l.ProductCategory.Name.Contains(search)));
        }

        source = (query.SortBy?.ToLowerInvariant()) switch
        {
            "name" => paging.Descending
                ? source.OrderByDescending(p => p.Name)
                : source.OrderBy(p => p.Name),
            "unitprice" => paging.Descending
                ? source.OrderByDescending(p => p.UnitPrice)
                : source.OrderBy(p => p.UnitPrice),
            "categoryname" => paging.Descending
                ? source.OrderByDescending(p => p.CategoryLinks.Select(l => l.ProductCategory.Name).Min())
                : source.OrderBy(p => p.CategoryLinks.Select(l => l.ProductCategory.Name).Min()),
            _ => paging.Descending
                ? source.OrderByDescending(p => p.Sku)
                : source.OrderBy(p => p.Sku),
        };

        var total = await source.CountAsync(cancellationToken);
        var items = await source
            .Skip((paging.SafePage - 1) * paging.SafePageSize)
            .Take(paging.SafePageSize)
            .Select(p => new ProductListItemDto(
                p.Id,
                p.Sku,
                p.Name,
                p.CategoryLinks
                    .OrderBy(l => l.ProductCategory.Name)
                    .Select(l => new ProductCategoryDto(l.ProductCategoryId, l.ProductCategory.Name))
                    .ToList(),
                p.UnitPrice,
                p.WeightKg,
                p.IsActive,
                p.Description,
                p.Barcode,
                p.LengthCm,
                p.WidthCm,
                p.HeightCm,
                p.Vat))
            .ToListAsync(cancellationToken);

        return new PagedResult<ProductListItemDto>(items, total, paging.SafePage, paging.SafePageSize);
    }
}
