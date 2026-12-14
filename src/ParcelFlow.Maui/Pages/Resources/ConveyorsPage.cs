namespace ParcelFlow.Maui;

public sealed class ConveyorsPage : NativeResourcePage
{
    public ConveyorsPage(ParcelFlowApiClient api, NativeSessionService session)
        : base("conveyors", api, session)
    {
    }
}
