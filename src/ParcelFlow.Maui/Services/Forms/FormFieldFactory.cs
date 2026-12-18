namespace ParcelFlow.Maui.Services.Forms;

public static class FormFieldFactory
{
    public static FormField Text(
        string key,
        string label,
        bool required = false,
        string? defaultValue = null,
        string? placeholder = null,
        FormFieldKind kind = FormFieldKind.Text,
        int maxLength = 512) =>
        new()
        {
            Key = key,
            Label = label,
            IsRequired = required,
            Kind = kind,
            Value = defaultValue ?? string.Empty,
            Placeholder = placeholder ?? string.Empty,
            MaxLength = maxLength,
        };

    public static FormField Number(
        string key,
        string label,
        string defaultValue,
        bool required = false,
        bool isDecimal = false) =>
        Text(
            key,
            label,
            required,
            defaultValue,
            isDecimal ? UiText.DecimalPlaceholder : UiText.IntegerPlaceholder,
            isDecimal ? FormFieldKind.Decimal : FormFieldKind.Integer);

    public static FormField Toggle(string key, string label, bool defaultValue) =>
        new()
        {
            Key = key,
            Label = label,
            Kind = FormFieldKind.Toggle,
            BoolValue = defaultValue,
        };

    public static FormField Choice(
        string key,
        string label,
        IReadOnlyList<FormOption> options,
        bool required = false,
        bool optional = false) =>
        new()
        {
            Key = key,
            Label = label,
            Kind = optional ? FormFieldKind.OptionalChoice : FormFieldKind.Choice,
            Options = options,
            IsRequired = required,
            Placeholder = optional ? UiText.OptionalChoicePlaceholder : UiText.RequiredChoicePlaceholder,
        };
}
