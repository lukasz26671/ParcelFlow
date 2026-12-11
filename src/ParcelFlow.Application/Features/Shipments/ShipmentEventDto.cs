using ParcelFlow.Domain.Ids;
namespace ParcelFlow.Application.Features.Shipments;

public sealed record ShipmentEventDto(
    ShipmentEventId Id,
    string EventType,
    DateTimeOffset OccurredAtUtc,
    string? Notes,
    string? EmployeeName);
