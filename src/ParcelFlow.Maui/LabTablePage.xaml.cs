namespace ParcelFlow.Maui;

public partial class LabTablePage : ContentPage
{
    private readonly string _entityName;
    private readonly LabDataService _dataService;
    private LabTableData? _tableData;

    public LabTablePage(string entityName, string title, LabDataService dataService)
    {
        InitializeComponent();
        _entityName = entityName;
        _dataService = dataService;
        PageTitleLabel.Text = title;
        PageSubtitleLabel.Text = $"Tabela EF Core: {entityName}";
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadAsync();
    }

    private async Task LoadAsync()
    {
        try
        {
            AddButton.IsEnabled = false;
            _tableData = await _dataService.ReadTableAsync(_entityName);
            HeaderLayout.BindingContext = _tableData;
            TableRows.ItemsSource = _tableData.Rows;
            AddButton.IsVisible = _tableData.Definition.CanCreate;
            AddButton.IsEnabled = _tableData.Definition.CanCreate;

            PageSubtitleLabel.Text = _tableData.Definition.HasForeignKeys
                ? $"Tabela EF Core: {_entityName} • widok uwzględnia powiązania FK • {_tableData.Rows.Count} rekordów"
                : $"Tabela EF Core: {_entityName} • bez kluczy obcych • {_tableData.Rows.Count} rekordów";
        }
        catch (Exception exception)
        {
            AddButton.IsVisible = false;
            await DisplayAlert("Nie udało się wczytać tabeli", exception.GetBaseException().Message, "OK");
        }
    }

    private void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (_tableData is null)
        {
            return;
        }

        var term = e.NewTextValue?.Trim();
        TableRows.ItemsSource = string.IsNullOrWhiteSpace(term)
            ? _tableData.Rows
            : _tableData.Rows
                .Where(row => row.Cells.Any(cell =>
                    cell.Value.Contains(term, StringComparison.CurrentCultureIgnoreCase)))
                .ToArray();
    }

    private async void OnAddClicked(object? sender, EventArgs e)
    {
        if (_tableData is null || !_tableData.Definition.CanCreate)
        {
            return;
        }

        await Navigation.PushModalAsync(
            new NavigationPage(new LabCreatePage(_entityName, _dataService)));

        await LoadAsync();
    }
}