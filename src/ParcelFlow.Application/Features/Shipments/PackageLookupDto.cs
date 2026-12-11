using ParcelFlow.Domain.Ids;
namespace ParcelFlow.Application.Features.Shipments;

public sealed record PackageLookupDto(
    PackageId Id,
    string PackageNumber,
    string OrderNumber,
    string Status,
    bool HasActiveShipment);
