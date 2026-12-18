namespace ParcelFlow.Maui.Pages.Resources;

public sealed class ConveyorsPage : ResourcePage
{
    public ConveyorsPage(ParcelFlowApiClient api, SessionService session)
        : base(ResourceKind.Conveyors, api, session)
    {
    }
}
