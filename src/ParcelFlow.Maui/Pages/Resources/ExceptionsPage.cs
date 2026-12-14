namespace ParcelFlow.Maui;

public sealed class ExceptionsPage : NativeResourcePage
{
    public ExceptionsPage(ParcelFlowApiClient api, NativeSessionService session)
        : base("exceptions", api, session)
    {
    }
}
