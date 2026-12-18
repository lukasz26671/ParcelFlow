namespace ParcelFlow.Maui.Pages.Resources.Creators;

internal static class ResourceCreatorFactory
{
    public static IResourceCreator? For(ResourceKind kind) => kind switch
    {
        ResourceKind.Customers => new CustomerCreator(),
        ResourceKind.Products => new ProductCreator(),
        ResourceKind.Orders => new OrderCreator(),
        ResourceKind.Packages => new PackageCreator(),
        ResourceKind.Shipments => new ShipmentCreator(),
        ResourceKind.Exceptions => new ExceptionCreator(),
        _ => null,
    };
}
