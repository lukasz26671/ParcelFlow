using ParcelFlow.Domain.Ids;
namespace ParcelFlow.Application.Features.Shipments;

public sealed record SortingZoneLookupDto(SortingZoneId Id, string Code, string Name);
