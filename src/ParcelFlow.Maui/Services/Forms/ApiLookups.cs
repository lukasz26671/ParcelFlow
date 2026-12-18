using System.Text.Json.Nodes;

namespace ParcelFlow.Maui.Services.Forms;

public static class ApiLookups
{
    public static IReadOnlyList<FormOption> ToOptions(JsonArray options, Func<JsonObject, string> label) =>
        options.OfType<JsonObject>()
            .Select(obj => new FormOption
            {
                Id = Json.GetText(obj, JsonFields.Id, string.Empty),
                Label = label(obj),
            })
            .Where(item => !string.IsNullOrWhiteSpace(item.Id))
            .ToArray();

    public static async Task<string?> ChooseIdAsync(
        Page page,
        JsonArray options,
        string title,
        Func<JsonObject, string> label)
    {
        var mapped = ToOptions(options, label);
        if (mapped.Count == 0)
        {
            await page.DisplayAlertAsync(title, UiText.NoApiItems, UiText.Ok);
            return null;
        }

        var field = FormFieldFactory.Choice("selectedId", title, mapped, required: true);
        var result = await EntityFormPage.ShowAsync(
            page,
            title,
            UiText.ChooseFromApi,
            Icons.Key(AppIcon.Search),
            [field],
            UiText.Choose);

        return FormValues.From(result)?.String("selectedId");
    }
}
