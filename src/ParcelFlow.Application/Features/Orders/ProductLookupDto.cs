using ParcelFlow.Domain.Ids;
namespace ParcelFlow.Application.Features.Orders;

public sealed record ProductLookupDto(ProductId Id, string Sku, string Name, decimal UnitPrice, bool IsActive);
