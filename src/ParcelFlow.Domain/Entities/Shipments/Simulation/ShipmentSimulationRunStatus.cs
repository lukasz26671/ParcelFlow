namespace ParcelFlow.Domain.Entities.Shipments.Simulation;

public enum ShipmentSimulationRunStatus
{
    Idle = 0,
    Running = 1,
    Paused = 2,
    Completed = 3,
    Failed = 4,
    Stopped = 5,
}
