using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;

namespace ParcelFlow.Application.Features.Orders;

public sealed record GetOrderByIdQuery(Guid OrderId) : IQuery<OrderDetailDto>;

public sealed class GetOrderByIdQueryHandler(IParcelFlowDbContext db)
    : IQueryHandler<GetOrderByIdQuery, OrderDetailDto>
{
    public async Task<Result<OrderDetailDto>> HandleAsync(
        GetOrderByIdQuery query,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var order = await db.Orders
            .AsNoTracking()
            .Where(o => o.Id == query.OrderId)
            .Select(o => new OrderDetailDto(
                o.Id,
                o.OrderNumber,
                o.CustomerId,
                o.Customer.Name,
                o.OrderedAtUtc,
                o.Status.ToString(),
                o.Notes,
                o.Items.Sum(i => i.UnitPrice * i.Quantity),
                o.Items
                    .OrderBy(i => i.Product.Sku)
                    .Select(i => new OrderItemDto(
                        i.Id,
                        i.ProductId,
                        i.Product.Sku,
                        i.Product.Name,
                        i.Quantity,
                        i.UnitPrice,
                        i.UnitPrice * i.Quantity))
                    .ToList(),
                o.Packages
                    .OrderBy(p => p.PackageNumber)
                    .Select(p => new OrderRelatedPackageDto(
                        p.Id,
                        p.PackageNumber,
                        p.Status.ToString(),
                        p.Shipments
                            .OrderByDescending(s => s.ShippedAtUtc)
                            .Select(s => (Guid?)s.Id)
                            .FirstOrDefault(),
                        p.Shipments
                            .OrderByDescending(s => s.ShippedAtUtc)
                            .Select(s => s.TrackingNumber)
                            .FirstOrDefault(),
                        p.ExceptionCases
                            .Where(e =>
                                e.Status != ExceptionCaseStatus.Resolved &&
                                e.Status != ExceptionCaseStatus.Cancelled)
                            .OrderByDescending(e => e.OpenedAtUtc)
                            .Select(e => (Guid?)e.Id)
                            .FirstOrDefault(),
                        p.ExceptionCases
                            .Where(e =>
                                e.Status != ExceptionCaseStatus.Resolved &&
                                e.Status != ExceptionCaseStatus.Cancelled)
                            .OrderByDescending(e => e.OpenedAtUtc)
                            .Select(e => e.CaseNumber)
                            .FirstOrDefault()))
                    .ToList()))
            .FirstOrDefaultAsync(cancellationToken);

        if (order is null)
        {
            return Error.NotFound(
                $"Order '{query.OrderId}' was not found.",
                "order.not_found");
        }

        return order;
    }
}
