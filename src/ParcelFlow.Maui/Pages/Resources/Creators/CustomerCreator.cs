using ParcelFlow.Maui.Services.Forms;

namespace ParcelFlow.Maui.Pages.Resources.Creators;

internal sealed class CustomerCreator : IResourceCreator
{
    public async Task<ResourceCreateResult?> CreateAsync(Page host, ParcelFlowApiClient api)
    {
        var fields = new[]
        {
            FormFieldFactory.Text("name", "Nazwa firmy", required: true, placeholder: "Nazwa klienta"),
            FormFieldFactory.Text("code", "Kod klienta", placeholder: "Opcjonalny kod"),
            FormFieldFactory.Text("email", "Adres e-mail", placeholder: "kontakt@firma.pl",
                kind: FormFieldKind.Email, maxLength: 256),
            FormFieldFactory.Text("phone", "Telefon", placeholder: "+48 ...", maxLength: 64),
            FormFieldFactory.Text("addressLine1", "Ulica i numer", maxLength: 256),
            FormFieldFactory.Text("city", "Miasto", maxLength: 128),
            FormFieldFactory.Text("postalCode", "Kod pocztowy", maxLength: 32),
            FormFieldFactory.Text("country", "Kraj", defaultValue: "PL", maxLength: 64),
            FormFieldFactory.Toggle(JsonFields.IsActive, "Klient aktywny", true),
        };
        var values = FormValues.From(await EntityFormPage.ShowAsync(
            host,
            "Nowy klient",
            "Uzupełnij dane firmy i dane kontaktowe.",
            Icons.Key(AppIcon.Customers),
            fields));
        if (values is null)
            return null;

        var created = await api.PostAsync(ApiRoutes.Customers, new
        {
            name = values.String("name"),
            code = values.String("code"),
            email = values.String("email"),
            phone = values.String("phone"),
            addressLine1 = values.String("addressLine1"),
            city = values.String("city"),
            postalCode = values.String("postalCode"),
            country = values.String("country"),
            isActive = values.Bool(JsonFields.IsActive),
        });
        return new ResourceCreateResult(Json.TryGetEntityId(created));
    }
}
