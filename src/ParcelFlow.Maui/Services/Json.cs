using System.Globalization;
using System.Text.Json.Nodes;

namespace ParcelFlow.Maui.Services;

public static class Json
{
    public static string GetText(JsonNode? node, string key, string fallback = "—") =>
        ParcelFlowApiClient.Text((node as JsonObject)?[key], fallback);

    public static string GetText(JsonObject? obj, string key, string fallback = "—") =>
        GetText((JsonNode?)obj, key, fallback);

    public static string? TryGetEntityId(JsonNode? node)
    {
        if (node is not JsonObject obj)
            return null;

        var id = GetText(obj, JsonFields.Id, string.Empty);
        return string.IsNullOrWhiteSpace(id) ? null : id;
    }

    public static string FormatDate(string value)
    {
        if (DateTimeOffset.TryParse(value, CultureInfo.InvariantCulture, out var date))
        {
            return date.ToLocalTime().ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
        }

        return value;
    }

    public static string FormatMoney(string value)
    {
        if (decimal.TryParse(value, NumberStyles.Any,
                CultureInfo.InvariantCulture, out var amount))
        {
            return amount.ToString("C", CultureInfo.GetCultureInfo("pl-PL"));
        }

        return value;
    }

    public static string Flatten(JsonNode? node)
    {
        if (node is null)
        {
            return "—";
        }

        if (node is JsonValue value)
        {
            return ParcelFlowApiClient.Text(value);
        }

        if (node is JsonArray array)
        {
            return array.Count == 0 ? "Brak" : "Pozycji: " + array.Count;
        }

        if (node is JsonObject obj)
        {
            return string.Join(" · ", obj.Select(pair => pair.Key + ": " + ParcelFlowApiClient.Text(pair.Value)));
        }

        return node.ToJsonString();
    }
}
