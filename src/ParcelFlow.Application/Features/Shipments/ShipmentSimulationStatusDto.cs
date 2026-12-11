namespace ParcelFlow.Application.Features.Shipments;

public sealed record ShipmentSimulationStatusDto(
    Guid Id,
    string Mode,
    string Status,
    bool IsEnabled,
    DateTimeOffset? RangeFromUtc,
    DateTimeOffset? RangeToUtc,
    DateTimeOffset? CurrentVirtualDateUtc,
    long TurnNumber,
    long Seed,
    double SpeedMultiplier,
    int MaxShipmentsPerTick,
    long StepsCompleted,
    int DeliveredCount,
    int ReturnedCount,
    int ExceptionCount,
    int EligibleShipmentCount,
    string? LastError,
    string? LastCompletedTurnId,
    IReadOnlyList<ShipmentSimulationDecisionLogDto> RecentDecisions);
