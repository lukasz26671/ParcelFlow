using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Application.Features.Shipments;

public sealed record CreateShipmentCommand(
    string? TrackingNumber,
    PackageId PackageId,
    CarrierId CarrierId,
    SortingZoneId? SortingZoneId,
    EmployeeId? EmployeeId,
    string? EventNotes) : ICommand<ShipmentDetailDto>;
