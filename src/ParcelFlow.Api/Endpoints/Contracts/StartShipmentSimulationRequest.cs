namespace ParcelFlow.Api.Endpoints.Contracts;

public sealed record StartShipmentSimulationRequest(
    string Mode,
    DateTimeOffset? RangeFromUtc,
    DateTimeOffset? RangeToUtc,
    long? Seed,
    double? SpeedMultiplier,
    int? MaxShipmentsPerTick);
