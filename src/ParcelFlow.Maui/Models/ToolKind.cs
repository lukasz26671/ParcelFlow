using System.ComponentModel;

namespace ParcelFlow.Maui.Models;

public enum ToolKind
{
    [Description("work")]
    Workspaces,

    [Description("packing-workstation")]
    PackingWorkstation,

    [Description("sorting-workstation")]
    SortingWorkstation,

    [Description("shipping-workstation")]
    ShippingWorkstation,

    [Description("supervisor")]
    Supervisor,

    [Description("simulator")]
    Simulator,

    [Description("reports")]
    Reports,

    [Description("system")]
    System,

    [Description("reference-data")]
    ReferenceData,

    [Description("settings")]
    Settings,
}
