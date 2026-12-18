using ParcelFlow.Maui.Services.Forms;

namespace ParcelFlow.Maui.Pages.Resources.Creators;

internal sealed class ProductCreator : IResourceCreator
{
    public async Task<ResourceCreateResult?> CreateAsync(Page host, ParcelFlowApiClient api)
    {
        var categories = ApiLookups.ToOptions(
            await api.GetArrayAsync(ApiRoutes.Lookups.ProductCategories),
            obj => Json.GetText(obj, JsonFields.Name) + " (" + Json.GetText(obj, JsonFields.Code) + ")");
        if (categories.Count == 0)
            throw new InvalidOperationException("Najpierw utwórz kategorię produktu.");

        var fields = new[]
        {
            FormFieldFactory.Choice("productCategoryId", "Kategoria", categories, required: true),
            FormFieldFactory.Text(JsonFields.Sku, "SKU", required: true),
            FormFieldFactory.Text(JsonFields.Name, "Nazwa produktu", required: true),
            FormFieldFactory.Number(JsonFields.UnitPrice, "Cena jednostkowa", "0", required: true, isDecimal: true),
            FormFieldFactory.Number("weightKg", "Waga w kg", "0.5", isDecimal: true),
            FormFieldFactory.Toggle(JsonFields.IsActive, "Produkt aktywny", true),
        };
        var values = FormValues.From(await EntityFormPage.ShowAsync(
            host,
            "Nowy produkt",
            "Dodaj produkt do katalogu i określ jego parametry.",
            Icons.Key(AppIcon.Products),
            fields));
        if (values is null)
            return null;

        var created = await api.PostAsync(ApiRoutes.Products, new
        {
            sku = values.String(JsonFields.Sku),
            name = values.String(JsonFields.Name),
            productCategoryId = values.String("productCategoryId"),
            unitPrice = values.Decimal(JsonFields.UnitPrice) ?? 0m,
            weightKg = values.Decimal("weightKg") ?? 0.5m,
            isActive = values.Bool(JsonFields.IsActive),
        });
        return new ResourceCreateResult(Json.TryGetEntityId(created));
    }

    public static async Task<bool> CreateCategoryAsync(Page host, ParcelFlowApiClient api)
    {
        var fields = new[]
        {
            FormFieldFactory.Text(JsonFields.Code, "Kod kategorii", required: true),
            FormFieldFactory.Text(JsonFields.Name, "Nazwa kategorii", required: true),
            FormFieldFactory.Text("description", "Opis", kind: FormFieldKind.Multiline),
        };
        var values = FormValues.From(await EntityFormPage.ShowAsync(
            host,
            UiText.NewCategoryTitle,
            UiText.NewCategorySubtitle,
            Icons.Key(AppIcon.Products),
            fields));
        if (values is null)
            return false;

        await api.PostAsync(ApiRoutes.ProductCategories, new
        {
            code = values.String(JsonFields.Code),
            name = values.String(JsonFields.Name),
            description = values.String("description"),
        });
        await host.DisplayAlertAsync(UiText.CategoryCreatedTitle, UiText.CategoryCreatedMessage, UiText.Ok);
        return true;
    }
}
