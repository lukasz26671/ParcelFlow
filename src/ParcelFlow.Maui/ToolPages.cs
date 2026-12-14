namespace ParcelFlow.Maui;

public sealed class WorkspacesPage : NativeToolsPage { public WorkspacesPage(ParcelFlowApiClient api, NativeSessionService session) : base("work", api, session) { } }
public sealed class PackingWorkstationPage : NativeToolsPage { public PackingWorkstationPage(ParcelFlowApiClient api, NativeSessionService session) : base("packing-workstation", api, session) { } }
public sealed class SortingWorkstationPage : NativeToolsPage { public SortingWorkstationPage(ParcelFlowApiClient api, NativeSessionService session) : base("sorting-workstation", api, session) { } }
public sealed class ShippingWorkstationPage : NativeToolsPage { public ShippingWorkstationPage(ParcelFlowApiClient api, NativeSessionService session) : base("shipping-workstation", api, session) { } }
public sealed class SupervisorPage : NativeToolsPage { public SupervisorPage(ParcelFlowApiClient api, NativeSessionService session) : base("supervisor", api, session) { } }
public sealed class ShipmentSimulatorPage : NativeToolsPage { public ShipmentSimulatorPage(ParcelFlowApiClient api, NativeSessionService session) : base("simulator", api, session) { } }
public sealed class ReportsPage : NativeToolsPage { public ReportsPage(ParcelFlowApiClient api, NativeSessionService session) : base("reports", api, session) { } }
public sealed class SystemStatusPage : NativeToolsPage { public SystemStatusPage(ParcelFlowApiClient api, NativeSessionService session) : base("system", api, session) { } }
public sealed class SettingsPage : NativeToolsPage { public SettingsPage(ParcelFlowApiClient api, NativeSessionService session) : base("settings", api, session) { } }
