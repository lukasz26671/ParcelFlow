using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Common.Paging;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;

namespace ParcelFlow.Application.Features.Shipments;

public sealed record GetShipmentsQuery(
    string? Search = null,
    string? Status = null,
    string? SortBy = null,
    string? SortDir = null,
    int Page = 1,
    int PageSize = 20) : IQuery<PagedResult<ShipmentListItemDto>>;

public sealed class GetShipmentsQueryHandler(IParcelFlowDbContext db)
    : IQueryHandler<GetShipmentsQuery, PagedResult<ShipmentListItemDto>>
{
    private static readonly HashSet<string> AllowedSorts = new(StringComparer.OrdinalIgnoreCase)
    {
        "trackingNumber", "packageNumber", "carrierName", "status",
    };

    public async Task<Result<PagedResult<ShipmentListItemDto>>> HandleAsync(
        GetShipmentsQuery query,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var paging = new ListQueryParams(query.Search, query.SortBy, query.SortDir, query.Page, query.PageSize);
        if (!string.IsNullOrWhiteSpace(query.SortBy) && !AllowedSorts.Contains(query.SortBy))
        {
            return Error.Validation(new Dictionary<string, string[]>
            {
                ["sortBy"] = [$"Sort key '{query.SortBy}' is not allowed."],
            });
        }

        var source = db.Shipments.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(query.Status) &&
            Enum.TryParse<ShipmentStatus>(query.Status, ignoreCase: true, out var status))
        {
            source = source.Where(s => s.Status == status);
        }

        var search = paging.NormalizedSearch;
        if (search.Length > 0)
        {
            source = source.Where(s =>
                s.TrackingNumber.Contains(search) ||
                s.Package.PackageNumber.Contains(search) ||
                s.Carrier.Name.Contains(search));
        }

        source = (query.SortBy?.ToLowerInvariant()) switch
        {
            "packagenumber" => paging.Descending
                ? source.OrderByDescending(s => s.Package.PackageNumber)
                : source.OrderBy(s => s.Package.PackageNumber),
            "carriername" => paging.Descending
                ? source.OrderByDescending(s => s.Carrier.Name)
                : source.OrderBy(s => s.Carrier.Name),
            "status" => paging.Descending
                ? source.OrderByDescending(s => s.Status)
                : source.OrderBy(s => s.Status),
            _ => paging.Descending
                ? source.OrderByDescending(s => s.TrackingNumber)
                : source.OrderBy(s => s.TrackingNumber),
        };

        var total = await source.CountAsync(cancellationToken);
        var items = await source
            .Skip((paging.SafePage - 1) * paging.SafePageSize)
            .Take(paging.SafePageSize)
            .Select(s => new ShipmentListItemDto(
                s.Id,
                s.TrackingNumber,
                s.PackageId,
                s.Package.PackageNumber,
                s.CarrierId,
                s.Carrier.Name,
                s.Status.ToString(),
                s.ShippedAtUtc,
                s.DeliveredAtUtc,
                s.Events.Count))
            .ToListAsync(cancellationToken);

        return new PagedResult<ShipmentListItemDto>(items, total, paging.SafePage, paging.SafePageSize);
    }
}
