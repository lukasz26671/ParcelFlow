namespace ParcelFlow.Maui;

public sealed class OrdersPage : NativeResourcePage
{
    public OrdersPage(ParcelFlowApiClient api, NativeSessionService session)
        : base("orders", api, session)
    {
    }
}
