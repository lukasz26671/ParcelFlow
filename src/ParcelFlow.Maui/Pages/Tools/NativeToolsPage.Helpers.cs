using System.Globalization;
using System.Text.Json.Nodes;
using Microsoft.Maui.Storage;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Controls;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls.Shapes;
using Path = System.IO.Path;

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
            .Select(obj => (Id: NativeJson.GetText(obj, "id", string.Empty), Label: label(obj)))
            .Where(item => !string.IsNullOrWhiteSpace(item.Id))
            .ToArray();
        if (values.Length == 0)
        {
            await DisplayAlert(title, "Brak dostępnych pozycji w API.", "OK");
            return null;
        }

        var selected = await DisplayActionSheet(title, "Anuluj", null, values.Select(item => item.Label).ToArray());
        if (string.IsNullOrWhiteSpace(selected) || selected == "Anuluj") return null;
        return values.FirstOrDefault(item => item.Label == selected).Id;
    }

    protected async Task<int> PromptPositiveIntegerAsync(string title, string message, string defaultValue)
    {
        var value = await DisplayPromptAsync(title, message, "OK", "Anuluj", initialValue: defaultValue, keyboard: Keyboard.Numeric);
        if (value is null) return int.Parse(defaultValue, CultureInfo.InvariantCulture);
        if (!int.TryParse(value, out var result) || result <= 0)
            throw new InvalidOperationException("Wartość musi być dodatnią liczbą całkowitą.");
        return result;
    }
}
