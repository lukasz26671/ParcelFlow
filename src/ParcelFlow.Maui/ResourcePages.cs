namespace ParcelFlow.Maui;

public sealed class OrdersPage : NativeResourcePage { public OrdersPage(ParcelFlowApiClient api, NativeSessionService session) : base("orders", api, session) { } }
public sealed class CustomersPage : NativeResourcePage { public CustomersPage(ParcelFlowApiClient api, NativeSessionService session) : base("customers", api, session) { } }
public sealed class ProductsPage : NativeResourcePage { public ProductsPage(ParcelFlowApiClient api, NativeSessionService session) : base("products", api, session) { } }
public sealed class PackagesPage : NativeResourcePage { public PackagesPage(ParcelFlowApiClient api, NativeSessionService session) : base("packages", api, session) { } }
public sealed class ShipmentsPage : NativeResourcePage { public ShipmentsPage(ParcelFlowApiClient api, NativeSessionService session) : base("shipments", api, session) { } }
public sealed class ExceptionsPage : NativeResourcePage { public ExceptionsPage(ParcelFlowApiClient api, NativeSessionService session) : base("exceptions", api, session) { } }
public sealed class ConveyorsPage : NativeResourcePage { public ConveyorsPage(ParcelFlowApiClient api, NativeSessionService session) : base("conveyors", api, session) { } }
