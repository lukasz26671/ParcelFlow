using ParcelFlow.Maui.Services.Forms;

namespace ParcelFlow.Maui.Pages.Resources.Creators;

internal sealed class ExceptionCreator : IResourceCreator
{
    public async Task<ResourceCreateResult?> CreateAsync(Page host, ParcelFlowApiClient api)
    {
        var reasons = ApiLookups.ToOptions(
            await api.GetArrayAsync(ApiRoutes.Lookups.ExceptionReasons),
            obj => Json.GetText(obj, JsonFields.Name) + " (" + Json.GetText(obj, JsonFields.Code) + ")");
        var shipments = ApiLookups.ToOptions(
            await api.GetArrayAsync(ApiRoutes.Lookups.Shipments),
            obj => Json.GetText(obj, JsonFields.TrackingNumber) + " · " + Json.GetText(obj, JsonFields.PackageNumber));
        if (reasons.Count == 0)
            throw new InvalidOperationException("Brak skonfigurowanych powodów incydentów.");

        var fields = new[]
        {
            FormFieldFactory.Choice("exceptionReasonCodeId", "Powód incydentu", reasons, required: true),
            FormFieldFactory.Choice("shipmentId", "Powiązana przesyłka (opcjonalnie)", shipments, optional: true),
            FormFieldFactory.Text(JsonFields.Notes, "Opis incydentu", kind: FormFieldKind.Multiline),
        };
        var values = FormValues.From(await EntityFormPage.ShowAsync(
            host,
            "Nowy incydent",
            "Opisz problem i opcjonalnie powiąż go z przesyłką.",
            Icons.Key(AppIcon.Exceptions),
            fields));
        if (values is null)
            return null;

        var created = await api.PostAsync(ApiRoutes.Exceptions, new
        {
            exceptionReasonCodeId = values.String("exceptionReasonCodeId"),
            shipmentId = values.String("shipmentId"),
            notes = values.String(JsonFields.Notes),
        });
        return new ResourceCreateResult(Json.TryGetEntityId(created));
    }
}
