namespace ParcelFlow.Maui.Pages.Resources;

public sealed class ShipmentsPage : ResourcePage
{
    public ShipmentsPage(ParcelFlowApiClient api, SessionService session)
        : base(ResourceKind.Shipments, api, session)
    {
    }
}
