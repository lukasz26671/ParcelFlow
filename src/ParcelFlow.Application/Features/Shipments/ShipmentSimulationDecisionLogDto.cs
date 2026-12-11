namespace ParcelFlow.Application.Features.Shipments;

public sealed record ShipmentSimulationDecisionLogDto(
    Guid Id,
    long TurnNumber,
    string TurnId,
    Guid ShipmentId,
    string TrackingNumber,
    string StatusBefore,
    string StatusAfter,
    string Action,
    string? Scenario,
    DateTimeOffset VirtualTimeUtc,
    Guid? ExceptionCaseId,
    DateTimeOffset CreatedAtUtc);
