namespace ParcelFlow.Maui;

public sealed class PackagesPage : NativeResourcePage
{
    public PackagesPage(ParcelFlowApiClient api, NativeSessionService session)
        : base("packages", api, session)
    {
    }
}
