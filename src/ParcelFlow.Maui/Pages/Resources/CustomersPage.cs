namespace ParcelFlow.Maui;

public sealed class CustomersPage : NativeResourcePage
{
    public CustomersPage(ParcelFlowApiClient api, NativeSessionService session)
        : base("customers", api, session)
    {
    }
}
