namespace ParcelFlow.Maui.Pages.Resources;

public sealed class ProductsPage : ResourcePage
{
    public ProductsPage(ParcelFlowApiClient api, SessionService session)
        : base(ResourceKind.Products, api, session)
    {
    }
}
