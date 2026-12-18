using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace ParcelFlow.Maui.Services;

public static partial class DetailFormatter
{
    private static readonly string[] PreferredArrayFields =
    [
        JsonFields.ProductName,
        JsonFields.ProductSku,
        JsonFields.OrderNumber,
        JsonFields.PackageNumber,
        JsonFields.EventType,
        JsonFields.Status,
        JsonFields.Quantity,
        JsonFields.Notes,
        JsonFields.OccurredAtUtc,
    ];

    private static readonly IReadOnlyDictionary<string, string> PropertyLabels =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            [JsonFields.OrderNumber] = "Numer zamówienia",
            [JsonFields.PackageNumber] = "Numer paczki",
            [JsonFields.TrackingNumber] = "Numer śledzenia",
            [JsonFields.CaseNumber] = "Numer sprawy",
            [JsonFields.CustomerName] = "Klient",
            [JsonFields.CategoryName] = "Kategoria",
            [JsonFields.PackageTypeName] = "Typ paczki",
            [JsonFields.CarrierName] = "Przewoźnik",
            ["packingStationName"] = "Stanowisko pakowania",
            ["packedByEmployeeName"] = "Operator pakowania",
            ["sortingZoneName"] = "Strefa sortowania",
            ["assignedEmployeeName"] = "Przypisany pracownik",
            ["reasonCode"] = "Kod powodu",
            [JsonFields.Reason] = "Powód",
            [JsonFields.Sku] = "SKU",
            [JsonFields.Name] = "Nazwa",
            [JsonFields.Code] = "Kod",
            [JsonFields.Email] = "E-mail",
            [JsonFields.Phone] = "Telefon",
            ["addressLine1"] = "Adres",
            [JsonFields.City] = "Miasto",
            ["postalCode"] = "Kod pocztowy",
            ["country"] = "Kraj",
            [JsonFields.IsActive] = "Aktywny",
            [JsonFields.Status] = "Status",
            [JsonFields.Notes] = "Uwagi",
            [JsonFields.TotalAmount] = "Kwota łączna",
            [JsonFields.UnitPrice] = "Cena jednostkowa",
            ["weightKg"] = "Waga (kg)",
            [JsonFields.ItemCount] = "Liczba pozycji",
            [JsonFields.EventCount] = "Liczba zdarzeń",
            [JsonFields.OrderCount] = "Liczba zamówień",
            [JsonFields.ZoneCount] = "Liczba stref",
            [JsonFields.Quantity] = "Ilość",
            [JsonFields.Items] = "Pozycje",
            ["packages"] = "Paczki",
            ["events"] = "Zdarzenia",
            [JsonFields.ProductName] = "Produkt",
            [JsonFields.ProductSku] = "SKU produktu",
            [JsonFields.EventType] = "Typ zdarzenia",
            ["createdAtUtc"] = "Data utworzenia",
            [JsonFields.OrderedAtUtc] = "Data zamówienia",
            [JsonFields.PackedAtUtc] = "Data pakowania",
            ["shippedAtUtc"] = "Data wysyłki",
            ["deliveredAtUtc"] = "Data dostarczenia",
            [JsonFields.OpenedAtUtc] = "Data otwarcia",
            ["resolvedAtUtc"] = "Data rozwiązania",
            [JsonFields.OccurredAtUtc] = "Data zdarzenia",
        };

    public static AppIcon GetFieldIcon(string propertyName)
    {
        if (propertyName.Contains("status", StringComparison.OrdinalIgnoreCase) ||
            propertyName.Equals(JsonFields.IsActive, StringComparison.OrdinalIgnoreCase))
            return AppIcon.Activity;
        if (propertyName.Contains("date", StringComparison.OrdinalIgnoreCase) ||
            propertyName.EndsWith("AtUtc", StringComparison.OrdinalIgnoreCase))
            return AppIcon.Calendar;
        if (propertyName.Contains("amount", StringComparison.OrdinalIgnoreCase) ||
            propertyName.Contains("price", StringComparison.OrdinalIgnoreCase))
            return AppIcon.Money;
        if (propertyName.Contains("customer", StringComparison.OrdinalIgnoreCase) ||
            propertyName.Contains("employee", StringComparison.OrdinalIgnoreCase) ||
            propertyName.Equals(JsonFields.Name, StringComparison.OrdinalIgnoreCase))
            return AppIcon.Customers;
        if (propertyName.Contains("number", StringComparison.OrdinalIgnoreCase) ||
            propertyName.Contains("code", StringComparison.OrdinalIgnoreCase) ||
            propertyName.Equals(JsonFields.Sku, StringComparison.OrdinalIgnoreCase))
            return AppIcon.Orders;
        if (propertyName.Contains("package", StringComparison.OrdinalIgnoreCase) ||
            propertyName.Equals(JsonFields.Items, StringComparison.OrdinalIgnoreCase))
            return AppIcon.Packages;
        if (propertyName.Contains("note", StringComparison.OrdinalIgnoreCase))
            return AppIcon.Info;
        return AppIcon.Open;
    }

    public static string FormatValue(string key, JsonNode? value)
    {
        if (value is JsonArray array)
        {
            if (array.Count == 0)
                return UiText.None;

            return string.Join(Environment.NewLine, array.Take(8).Select(item =>
            {
                if (item is not JsonObject obj)
                    return ParcelFlowApiClient.Text(item);

                return string.Join(" · ", PreferredArrayFields
                    .Where(name => obj[name] is not null)
                    .Select(name => FormatNestedValue(name, obj[name])));
            }));
        }

        var text = ParcelFlowApiClient.Text(value);
        if (key.EndsWith("AtUtc", StringComparison.OrdinalIgnoreCase))
            return Json.FormatDate(text);
        if (key.Contains("Amount", StringComparison.OrdinalIgnoreCase) ||
            key.Contains("Price", StringComparison.OrdinalIgnoreCase))
            return Json.FormatMoney(text);
        if (key.Equals(JsonFields.Status, StringComparison.OrdinalIgnoreCase) ||
            key.Equals(JsonFields.IsActive, StringComparison.OrdinalIgnoreCase))
            return StatusLabel.Translate(text);
        return text;
    }

    public static string FormatPropertyName(string name)
    {
        if (PropertyLabels.TryGetValue(name, out var label))
            return label;

        var text = SplitCamelCase().Replace(name, "$1 $2").Trim();
        if (text.Length == 0)
            return name;

        return char.ToUpperInvariant(text[0]) + text[1..];
    }

    public static bool ShouldSkipProperty(string key) =>
        string.Equals(key, JsonFields.Id, StringComparison.OrdinalIgnoreCase) ||
        key.EndsWith("Id", StringComparison.OrdinalIgnoreCase);

    private static string FormatNestedValue(string key, JsonNode? value)
    {
        var text = ParcelFlowApiClient.Text(value);
        if (key.Equals(JsonFields.Status, StringComparison.OrdinalIgnoreCase))
            return StatusLabel.Translate(text);
        if (key.EndsWith("AtUtc", StringComparison.OrdinalIgnoreCase))
            return Json.FormatDate(text);
        return text;
    }

    [GeneratedRegex("([a-z])([A-Z])")]
    private static partial Regex SplitCamelCase();
}
