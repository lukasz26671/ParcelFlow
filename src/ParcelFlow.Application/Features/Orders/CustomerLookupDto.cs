using ParcelFlow.Domain.Ids;
namespace ParcelFlow.Application.Features.Orders;

public sealed record CustomerLookupDto(CustomerId Id, string Code, string Name, string? Email);
