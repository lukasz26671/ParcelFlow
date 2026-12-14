using System.Globalization;
using System.Text.Json.Nodes;

namespace ParcelFlow.Maui;

public abstract partial class NativeToolsPage
{
    protected async Task<JsonArray> SafeArrayAsync(string path)
    {
        try
        {
            return await _api.GetArrayAsync(path);
        }
        catch
        {
            return new JsonArray();
        }
    }

    protected async Task<string?> ChooseIdAsync(JsonArray options, string title, Func<JsonObject, string> label)
    {
        var values = options.OfType<JsonObject>()
            .Select(obj => new NativeFormOption
            {
                Id = NativeJson.GetText(obj, "id", string.Empty),
                Label = label(obj),
            })
            .Where(item => !string.IsNullOrWhiteSpace(item.Id))
            .ToArray();

        if (values.Length == 0)
        {
            await DisplayAlert(title, "Brak dostępnych pozycji w API.", "OK");
            return null;
        }

        var field = new NativeFormField
        {
            Key = "selectedId",
            Label = title,
            Kind = NativeFormFieldKind.Choice,
            Options = values,
            IsRequired = true,
        };
        var result = await NativeEntityFormPage.ShowAsync(
            this,
            title,
            "Wybierz pozycję z danych dostępnych w ParcelFlow API.",
            "search",
            [field],
            "Wybierz");

        return result?.GetValueOrDefault("selectedId") as string;
    }

    protected async Task<int> PromptPositiveIntegerAsync(string title, string message, string defaultValue)
    {
        var field = new NativeFormField
        {
            Key = "value",
            Label = message,
            Kind = NativeFormFieldKind.Integer,
            Value = defaultValue,
            IsRequired = true,
            MaxLength = 9,
            Placeholder = "Liczba całkowita większa od zera",
        };
        var result = await NativeEntityFormPage.ShowAsync(
            this,
            title,
            "Wprowadź ilość do wykonania.",
            "chart",
            [field],
            "Zatwierdź");

        if (result is null)
            return int.Parse(defaultValue, CultureInfo.InvariantCulture);

        return result.TryGetValue("value", out var value) && value is int amount
            ? amount
            : int.Parse(defaultValue, CultureInfo.InvariantCulture);
    }
}
