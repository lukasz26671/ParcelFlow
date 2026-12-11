using ParcelFlow.Domain.Ids;
namespace ParcelFlow.Application.Features.Packages;

public sealed record PackingStationLookupDto(PackingStationId Id, string Code, string Name);
