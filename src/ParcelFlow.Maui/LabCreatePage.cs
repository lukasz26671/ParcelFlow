using System.Globalization;

namespace ParcelFlow.Maui;

public sealed class LabCreatePage : ContentPage
{
    private readonly string _entityName;
    private readonly LabDataService _dataService;
    private readonly Dictionary<string, Entry> _entries = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, Picker> _pickers = new(StringComparer.OrdinalIgnoreCase);
    private readonly ActivityIndicator _activity = new() { IsRunning = false, IsVisible = false };
    private readonly Button _saveButton = new()
    {
        Text = "Zapisz rekord",
        BackgroundColor = Color.FromArgb("#2563EB"),
        TextColor = Colors.White
    };

    public LabCreatePage(string entityName, LabDataService dataService)
    {
        _entityName = entityName;
        _dataService = dataService;
        Title = "Nowy rekord";
        BackgroundColor = Color.FromArgb("#0B1220");

        _saveButton.Clicked += OnSaveClicked;
        BuildFormAsync();
    }

    private async void BuildFormAsync()
    {
        var layout = new VerticalStackLayout { Padding = 24, Spacing = 12 };
        layout.Add(new Label
        {
            Text = $"Dodawanie: {_entityName}",
            FontSize = 25,
            FontAttributes = FontAttributes.Bold,
            TextColor = Colors.White
        });
        layout.Add(new Label
        {
            Text = "Formularz jest tworzony na podstawie parametrów metody Create encji.",
            FontSize = 13,
            TextColor = Color.FromArgb("#91A0B5")
        });

        try
        {
            var fields = await _dataService.GetCreateFieldsAsync(_entityName);
            foreach (var field in fields)
            {
                layout.Add(new Label
                {
                    Text = field.Required ? $"{field.Label} *" : field.Label,
                    TextColor = Color.FromArgb("#CBD5E1"),
                    FontSize = 13
                });

                if (field.Choices.Count > 0)
                {
                    var picker = new Picker
                    {
                        Title = "Wybierz wartość",
                        ItemsSource = field.Choices.ToList(),
                        TextColor = Colors.White,
                        BackgroundColor = Color.FromArgb("#172337")
                    };

                    if (!string.IsNullOrWhiteSpace(field.DefaultValue))
                    {
                        var defaultIndex = field.Choices
                            .ToList()
                            .FindIndex(value => string.Equals(value, field.DefaultValue, StringComparison.OrdinalIgnoreCase));
                        picker.SelectedIndex = defaultIndex >= 0 ? defaultIndex : 0;
                    }
                    else if (field.Choices.Count > 0)
                    {
                        picker.SelectedIndex = 0;
                    }

                    _pickers[field.Name] = picker;
                    layout.Add(picker);
                }
                else
                {
                    var keyboard = field.TypeName is "Int32" or "Int64" or "Decimal" or "Double" or "Single"
                        ? Keyboard.Numeric
                        : Keyboard.Default;

                    var entry = new Entry
                    {
                        Placeholder = field.Required ? "Wartość wymagana" : "Opcjonalnie",
                        Text = field.DefaultValue,
                        Keyboard = keyboard,
                        TextColor = Colors.White,
                        PlaceholderColor = Color.FromArgb("#718096"),
                        BackgroundColor = Color.FromArgb("#172337")
                    };

                    _entries[field.Name] = entry;
                    layout.Add(entry);
                }
            }

            layout.Add(_activity);
            layout.Add(_saveButton);
            Content = new ScrollView { Content = layout };
        }
        catch (Exception exception)
        {
            layout.Add(new Label
            {
                Text = exception.GetBaseException().Message,
                TextColor = Color.FromArgb("#FCA5A5")
            });
            Content = new ScrollView { Content = layout };
            _saveButton.IsEnabled = false;
        }
    }

    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        var values = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        foreach (var pair in _entries)
        {
            values[pair.Key] = pair.Value.Text;
        }

        foreach (var pair in _pickers)
        {
            values[pair.Key] = pair.Value.SelectedItem?.ToString();
        }

        try
        {
            _saveButton.IsEnabled = false;
            _activity.IsVisible = true;
            _activity.IsRunning = true;

            await _dataService.CreateAsync(_entityName, values);
            await DisplayAlert("Zapisano", "Rekord został dodany do bazy ParcelFlow.", "OK");
            await Navigation.PopModalAsync();
        }
        catch (Exception exception)
        {
            await DisplayAlert("Nie udało się zapisać", exception.GetBaseException().Message, "OK");
        }
        finally
        {
            _activity.IsRunning = false;
            _activity.IsVisible = false;
            _saveButton.IsEnabled = true;
        }
    }
}