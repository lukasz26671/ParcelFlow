namespace ParcelFlow.Maui.Pages.Resources;

public sealed class ExceptionsPage : ResourcePage
{
    public ExceptionsPage(ParcelFlowApiClient api, SessionService session)
        : base(ResourceKind.Exceptions, api, session)
    {
    }
}
