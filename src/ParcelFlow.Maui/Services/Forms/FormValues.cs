namespace ParcelFlow.Maui.Services.Forms;

public sealed class FormValues(IReadOnlyDictionary<string, object?> values)
{
    public IReadOnlyDictionary<string, object?> Dictionary => values;

    public string? String(string key) =>
        values.TryGetValue(key, out var value) ? value as string : null;

    public bool Bool(string key) =>
        values.TryGetValue(key, out var value) && value is bool flag && flag;

    public decimal? Decimal(string key) =>
        values.TryGetValue(key, out var value) && value is decimal amount ? amount : null;

    public int? Int(string key) =>
        values.TryGetValue(key, out var value) && value is int amount ? amount : null;

    public static FormValues? From(IReadOnlyDictionary<string, object?>? values) =>
        values is null ? null : new FormValues(values);
}
