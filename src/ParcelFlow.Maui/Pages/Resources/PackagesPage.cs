namespace ParcelFlow.Maui.Pages.Resources;

public sealed class PackagesPage : ResourcePage
{
    public PackagesPage(ParcelFlowApiClient api, SessionService session)
        : base(ResourceKind.Packages, api, session)
    {
    }
}
