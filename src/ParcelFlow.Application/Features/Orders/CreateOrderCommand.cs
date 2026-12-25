using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Common.Numbering;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Application.Common.Auditing;
using ParcelFlow.Domain.Entities.Orders;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Application.Features.Orders;

public sealed record CreateOrderCommand(
    CustomerId CustomerId,
    string? OrderNumber,
    string? Notes,
    IReadOnlyList<CreateOrderItemDto> Items,
    OrderPriority Priority = OrderPriority.Normal,
    DateOnly? RequestedDeliveryDate = null,
    string? RecipientName = null,
    string? RecipientPhone = null,
    string? DeliveryAddressLine1 = null,
    string? DeliveryCity = null,
    string? DeliveryPostalCode = null,
    string? DeliveryCountry = null,
    DiscountType? DiscountType = null,
    decimal? DiscountValue = null,
    SaleType SaleType = SaleType.Receipt) : ICommand<OrderDetailDto>;
