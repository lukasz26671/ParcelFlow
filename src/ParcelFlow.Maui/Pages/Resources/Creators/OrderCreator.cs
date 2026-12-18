using ParcelFlow.Maui.Services.Forms;

namespace ParcelFlow.Maui.Pages.Resources.Creators;

internal sealed class OrderCreator : IResourceCreator
{
    public async Task<ResourceCreateResult?> CreateAsync(Page host, ParcelFlowApiClient api)
    {
        var customers = ApiLookups.ToOptions(
            await api.GetArrayAsync(ApiRoutes.Lookups.Customers),
            obj => Json.GetText(obj, JsonFields.Name) + " (" + Json.GetText(obj, JsonFields.Code) + ")");
        var products = ApiLookups.ToOptions(
            await api.GetArrayAsync(ApiRoutes.Lookups.Products),
            obj => Json.GetText(obj, JsonFields.Sku) + " · " + Json.GetText(obj, JsonFields.Name));
        if (customers.Count == 0 || products.Count == 0)
            throw new InvalidOperationException(
                "Do utworzenia zamówienia potrzebny jest co najmniej jeden klient i jeden produkt.");

        var fields = new[]
        {
            FormFieldFactory.Choice("customerId", "Klient", customers, required: true),
            FormFieldFactory.Text(JsonFields.OrderNumber, "Numer zamówienia",
                placeholder: "Pozostaw puste, aby wygenerować automatycznie"),
            FormFieldFactory.Choice("productId", "Produkt", products, required: true),
            FormFieldFactory.Number(JsonFields.Quantity, "Ilość", "1", required: true),
            FormFieldFactory.Text(JsonFields.Notes, "Uwagi", kind: FormFieldKind.Multiline),
        };
        var values = FormValues.From(await EntityFormPage.ShowAsync(
            host,
            "Nowe zamówienie",
            "Wybierz odbiorcę, produkt i ilość. Formularz tworzy jedną pozycję.",
            Icons.Key(AppIcon.Orders),
            fields));
        if (values is null)
            return null;

        var created = await api.PostAsync(ApiRoutes.Orders, new
        {
            customerId = values.String("customerId"),
            orderNumber = values.String(JsonFields.OrderNumber),
            notes = values.String(JsonFields.Notes),
            items = new[]
            {
                new
                {
                    productId = values.String("productId"),
                    quantity = values.Int(JsonFields.Quantity) ?? 1,
                },
            },
        });
        return new ResourceCreateResult(Json.TryGetEntityId(created));
    }
}
