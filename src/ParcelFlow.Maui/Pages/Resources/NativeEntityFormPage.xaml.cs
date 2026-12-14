using System.Globalization;
using System.Net.Mail;
using Microsoft.Maui.Controls;

namespace ParcelFlow.Maui;

public partial class NativeEntityFormPage : ContentPage
{
    private readonly TaskCompletionSource<IReadOnlyDictionary<string, object?>?> _completion =
        new(TaskCreationOptions.RunContinuationsAsynchronously);

    public IReadOnlyList<NativeFormField> Fields { get; }

    private NativeEntityFormPage(
        string title,
        string subtitle,
        string iconKey,
        IReadOnlyList<NativeFormField> fields,
        string submitText)
    {
        InitializeComponent();
        Title = title;
        Fields = fields;
        PageHeader.SetContent("NOWY REKORD", title, subtitle, iconKey);
        SubmitButton.Text = submitText;
        BindableLayout.SetItemsSource(FieldsHost, Fields);
        CancelButton.Clicked += OnCancelClicked;
        SubmitButton.Clicked += OnSubmitClicked;
        NavigationPage.SetHasNavigationBar(this, false);
    }

    public static async Task<IReadOnlyDictionary<string, object?>?> ShowAsync(
        Page owner,
        string title,
        string subtitle,
        string iconKey,
        IReadOnlyList<NativeFormField> fields,
        string submitText = "Utwórz")
    {
        var page = new NativeEntityFormPage(title, subtitle, iconKey, fields, submitText);
        await owner.Navigation.PushModalAsync(new NavigationPage(page));
        return await page._completion.Task;
    }

    private async void OnSubmitClicked(object? sender, EventArgs e)
    {
        ValidationNotice.IsVisible = false;
        var values = new Dictionary<string, object?>(StringComparer.Ordinal);
        var hasErrors = false;

        foreach (var field in Fields)
        {
            field.Error = null;
            var rawValue = field.Value.Trim();

            if (field.IsRequired &&
                (field.Kind is NativeFormFieldKind.Text or NativeFormFieldKind.Email or NativeFormFieldKind.Multiline) &&
                string.IsNullOrWhiteSpace(rawValue))
            {
                field.Error = "To pole jest wymagane.";
                hasErrors = true;
                continue;
            }

            if (field.IsRequired &&
                field.Kind is NativeFormFieldKind.Decimal or NativeFormFieldKind.Integer &&
                string.IsNullOrWhiteSpace(rawValue))
            {
                field.Error = "To pole jest wymagane.";
                hasErrors = true;
                continue;
            }

            if (field.Kind == NativeFormFieldKind.Choice && field.SelectedOption is null)
            {
                field.Error = "Wybierz jedną z dostępnych pozycji.";
                hasErrors = true;
                continue;
            }

            switch (field.Kind)
            {
                case NativeFormFieldKind.Text:
                case NativeFormFieldKind.Email:
                case NativeFormFieldKind.Multiline:
                    if (field.Kind == NativeFormFieldKind.Email &&
                        !string.IsNullOrWhiteSpace(rawValue) &&
                        !MailAddress.TryCreate(rawValue, out _))
                    {
                        field.Error = "Wprowadź poprawny adres e-mail.";
                        hasErrors = true;
                        break;
                    }
                    if (rawValue.Length > field.MaxLength)
                    {
                        field.Error = $"Maksymalna długość tego pola to {field.MaxLength} znaków.";
                        hasErrors = true;
                        break;
                    }
                    values[field.Key] = string.IsNullOrWhiteSpace(rawValue) ? null : rawValue;
                    break;

                case NativeFormFieldKind.Decimal:
                    if (string.IsNullOrWhiteSpace(rawValue))
                    {
                        values[field.Key] = null;
                        break;
                    }
                    if (!decimal.TryParse(rawValue, NumberStyles.Number, CultureInfo.CurrentCulture, out var decimalValue) &&
                        !decimal.TryParse(rawValue, NumberStyles.Number, CultureInfo.InvariantCulture, out decimalValue))
                    {
                        field.Error = "Wprowadź poprawną liczbę.";
                        hasErrors = true;
                        break;
                    }
                    values[field.Key] = decimalValue;
                    break;

                case NativeFormFieldKind.Integer:
                    if (!int.TryParse(rawValue, NumberStyles.Integer, CultureInfo.CurrentCulture, out var integerValue) || integerValue <= 0)
                    {
                        field.Error = "Wprowadź liczbę całkowitą większą od zera.";
                        hasErrors = true;
                        break;
                    }
                    values[field.Key] = integerValue;
                    break;

                case NativeFormFieldKind.Date:
                    values[field.Key] = field.DateValue.Date;
                    break;

                case NativeFormFieldKind.Choice:
                case NativeFormFieldKind.OptionalChoice:
                    values[field.Key] = field.SelectedOption?.Id;
                    break;

                case NativeFormFieldKind.Toggle:
                    values[field.Key] = field.BoolValue;
                    break;
            }
        }

        if (hasErrors)
        {
            ValidationNotice.Text = "Sprawdź pola oznaczone poniżej. Niektóre wartości są wymagane lub mają nieprawidłowy format.";
            ValidationNotice.IsWarning = true;
            ValidationNotice.IsVisible = true;
            return;
        }

        SubmitButton.IsEnabled = false;
        CancelButton.IsEnabled = false;
        _completion.TrySetResult(values);
        await Navigation.PopModalAsync();
    }

    private async void OnCancelClicked(object? sender, EventArgs e)
    {
        SubmitButton.IsEnabled = false;
        CancelButton.IsEnabled = false;
        _completion.TrySetResult(null);
        await Navigation.PopModalAsync();
    }

    protected override bool OnBackButtonPressed()
    {
        _completion.TrySetResult(null);
        return base.OnBackButtonPressed();
    }
}
