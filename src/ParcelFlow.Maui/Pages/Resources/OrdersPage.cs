namespace ParcelFlow.Maui.Pages.Resources;

public sealed class OrdersPage : ResourcePage
{
    public OrdersPage(ParcelFlowApiClient api, SessionService session)
        : base(ResourceKind.Orders, api, session)
    {
    }
}
