using ParcelFlow.Domain.Ids;
namespace ParcelFlow.Application.Features.Shipments;

public sealed record CarrierLookupDto(CarrierId Id, string Code, string Name);
