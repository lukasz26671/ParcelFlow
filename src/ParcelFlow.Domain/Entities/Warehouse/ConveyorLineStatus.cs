using System.ComponentModel;

namespace ParcelFlow.Domain.Entities.Warehouse;

public enum ConveyorLineStatus
{
    [Description("Wyłączona")]
    Offline = 0,

    [Description("Bezczynna")]
    Idle = 1,

    [Description("Pracuje")]
    Running = 2,

    [Description("Awaria")]
    Faulted = 3
}
