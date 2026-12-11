namespace ParcelFlow.Application.Configuration;

public sealed class ShipmentSimulationOptions
{
    public const string SectionName = "ShipmentSimulation";

    public bool WorkerEnabled { get; set; } = true;

    public int IdlePollMilliseconds { get; set; } = 3_000;
}
