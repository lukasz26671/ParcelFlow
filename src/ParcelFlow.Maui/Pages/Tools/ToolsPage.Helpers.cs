using System.Globalization;
using System.Text.Json.Nodes;

namespace ParcelFlow.Maui.Pages.Tools;

public abstract partial class ToolsPage
{
    protected async Task<JsonArray> SafeArrayAsync(string path)
    {
        try
        {
            return await _api.GetArrayAsync(path);
        }
        catch (Exception)
        {
            return [];
        }
    }

    protected Task<string?> ChooseIdAsync(JsonArray options, string title, Func<JsonObject, string> label) =>
        ApiLookups.ChooseIdAsync(this, options, title, label);

    protected async Task<int> PromptPositiveIntegerAsync(string title, string message, string defaultValue)
    {
        var field = new FormField
        {
            Key = "value",
            Label = message,
            Kind = FormFieldKind.Integer,
            Value = defaultValue,
            IsRequired = true,
            MaxLength = 9,
            Placeholder = UiText.PositiveIntegerPlaceholder,
        };
        var result = FormValues.From(await EntityFormPage.ShowAsync(
            this,
            title,
            UiText.EnterQuantity,
            Icons.Key(AppIcon.Chart),
            [field],
            UiText.Confirm));

        if (result is null)
            return int.Parse(defaultValue, CultureInfo.InvariantCulture);

        return result.Int("value") ?? int.Parse(defaultValue, CultureInfo.InvariantCulture);
    }
}
