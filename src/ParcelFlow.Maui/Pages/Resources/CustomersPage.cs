namespace ParcelFlow.Maui.Pages.Resources;

public sealed class CustomersPage : ResourcePage
{
    public CustomersPage(ParcelFlowApiClient api, SessionService session)
        : base(ResourceKind.Customers, api, session)
    {
    }
}
