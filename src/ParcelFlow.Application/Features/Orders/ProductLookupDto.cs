using ParcelFlow.Domain.Entities.Orders;
using ParcelFlow.Domain.Ids;
namespace ParcelFlow.Application.Features.Orders;

public sealed record ProductLookupDto(ProductId Id, string Sku, string Name, string? Barcode, decimal UnitPrice, bool IsActive, Vat Vat);
