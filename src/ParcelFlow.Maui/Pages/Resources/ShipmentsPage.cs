namespace ParcelFlow.Maui;

public sealed class ShipmentsPage : NativeResourcePage
{
    public ShipmentsPage(ParcelFlowApiClient api, NativeSessionService session)
        : base("shipments", api, session)
    {
    }
}
