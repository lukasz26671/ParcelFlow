using ParcelFlow.Domain.Ids;
namespace ParcelFlow.Api.Endpoints.Contracts;

public sealed record CreateShipmentRequest(
    string? TrackingNumber,
    PackageId PackageId,
    CarrierId CarrierId,
    SortingZoneId? SortingZoneId,
    EmployeeId? EmployeeId,
    string? EventNotes);
