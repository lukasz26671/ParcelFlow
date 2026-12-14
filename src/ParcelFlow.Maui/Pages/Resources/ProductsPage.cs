namespace ParcelFlow.Maui;

public sealed class ProductsPage : NativeResourcePage
{
    public ProductsPage(ParcelFlowApiClient api, NativeSessionService session)
        : base("products", api, session)
    {
    }
}
