using System.Globalization;
using System.Net.Mail;
using Microsoft.Maui.Controls;

namespace ParcelFlow.Maui.Pages.Resources;

public partial class EntityFormPage : ContentPage
{
    private readonly TaskCompletionSource<IReadOnlyDictionary<string, object?>?> _completion =
        new(TaskCreationOptions.RunContinuationsAsynchronously);

    public IReadOnlyList<FormField> Fields { get; }

    private EntityFormPage(
        string title,
        string subtitle,
        string iconKey,
        FormField[] fields,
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

    public static Task<IReadOnlyDictionary<string, object?>?> ShowAsync(
        Page owner,
        string title,
        string subtitle,
        string iconKey,
        FormField[] fields,
        string submitText = UiText.Create) =>
        ShowCoreAsync(owner, title, subtitle, iconKey, fields, submitText);

    public static Task<IReadOnlyDictionary<string, object?>?> ShowAsync(
        Page owner,
        string title,
        string subtitle,
        AppIcon icon,
        FormField[] fields,
        string submitText = UiText.Create) =>
        ShowCoreAsync(owner, title, subtitle, Icons.Key(icon), fields, submitText);

    private static async Task<IReadOnlyDictionary<string, object?>?> ShowCoreAsync(
        Page owner,
        string title,
        string subtitle,
        string iconKey,
        FormField[] fields,
        string submitText)
    {
        var page = new EntityFormPage(title, subtitle, iconKey, fields, submitText);
        var navigation = ResolveNavigation(owner);
        await navigation.PushModalAsync(new NavigationPage(page));
        return await page._completion.Task;
    }

    private static INavigation ResolveNavigation(Page owner)
    {
        if (Shell.Current?.Navigation is { } shellNavigation)
            return shellNavigation;
        if (owner.Navigation is { } pageNavigation)
            return pageNavigation;
        throw new InvalidOperationException("Brak stosu nawigacji do wyświetlenia formularza modalnego.");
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
                (field.Kind is FormFieldKind.Text or FormFieldKind.Email or FormFieldKind.Multiline) &&
                string.IsNullOrWhiteSpace(rawValue))
            {
                field.Error = "To pole jest wymagane.";
                hasErrors = true;
                continue;
            }

            if (field.IsRequired &&
                field.Kind is FormFieldKind.Decimal or FormFieldKind.Integer &&
                string.IsNullOrWhiteSpace(rawValue))
            {
                field.Error = "To pole jest wymagane.";
                hasErrors = true;
                continue;
            }

            if (field.Kind == FormFieldKind.Choice && field.SelectedOption is null)
            {
                field.Error = "Wybierz jedną z dostępnych pozycji.";
                hasErrors = true;
                continue;
            }

            switch (field.Kind)
            {
                case FormFieldKind.Text:
                case FormFieldKind.Email:
                case FormFieldKind.Multiline:
                    if (field.Kind == FormFieldKind.Email &&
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

                case FormFieldKind.Decimal:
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

                case FormFieldKind.Integer:
                    if (!int.TryParse(rawValue, NumberStyles.Integer, CultureInfo.CurrentCulture, out var integerValue) || integerValue <= 0)
                    {
                        field.Error = "Wprowadź liczbę całkowitą większą od zera.";
                        hasErrors = true;
                        break;
                    }
                    values[field.Key] = integerValue;
                    break;

                case FormFieldKind.Date:
                    values[field.Key] = field.DateValue.Date;
                    break;

                case FormFieldKind.Choice:
                case FormFieldKind.OptionalChoice:
                    values[field.Key] = field.SelectedOption?.Id;
                    break;

                case FormFieldKind.Toggle:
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
        await PopModalSafeAsync();
        _completion.TrySetResult(values);
    }

    private async void OnCancelClicked(object? sender, EventArgs e)
    {
        SubmitButton.IsEnabled = false;
        CancelButton.IsEnabled = false;
        await PopModalSafeAsync();
        _completion.TrySetResult(null);
    }

    private async Task PopModalSafeAsync()
    {
        var navigation = Shell.Current?.Navigation ?? Navigation;
        if (navigation.ModalStack.Count > 0)
            await navigation.PopModalAsync();
    }

    protected override bool OnBackButtonPressed()
    {
        _completion.TrySetResult(null);
        return base.OnBackButtonPressed();
    }
}
