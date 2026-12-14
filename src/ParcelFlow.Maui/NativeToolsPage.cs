using System.Globalization;
using System.Text.Json.Nodes;
using Microsoft.Maui.Storage;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Controls;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls.Shapes;
using Path = System.IO.Path;

namespace ParcelFlow.Maui;

public partial class NativeToolsPage : ContentPage
{
    private readonly string _mode;
    private readonly ParcelFlowApiClient _api;
    private readonly NativeSessionService _session;
    private readonly VerticalStackLayout _body = new() { Spacing = 14 };
    private Grid? _metricGrid;
    private int _metricCount;
    private readonly Label _feedback = new() { FontSize = 12, TextColor = Color.FromArgb("#94A3B8") };
    private DatePicker? _fromDate;
    private DatePicker? _toDate;
    private Entry? _apiUrlEntry;
    private Picker? _themePicker;
    private Picker? _densityPicker;
    private Switch? _showCodesSwitch;
    private Picker? _personaPicker;
    private Picker? _impersonationPicker;
    private IReadOnlyList<NativePersona> _personas = [];

    public NativeToolsPage(
        string mode,
        ParcelFlowApiClient api,
        NativeSessionService session)
    {
        _mode = mode;
        _api = api;
        _session = session;
        Title = TitleFor(mode);
        BackgroundColor = Color.FromArgb("#0B1220");

        var header = new NativePageHeader(
            "PARCELFLOW / WORKSPACE",
            Title,
            DescriptionFor(mode),
            NativeIcons.ForRoute(mode));

        _body.Padding = new Thickness(22, 4, 22, 24);
        _body.Children.Add(_feedback);
        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Spacing = 8,
                Children = { header, _body },
            },
        };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadAsync();
    }

    private async Task LoadAsync()
    {
        _body.Children.Clear();
        _metricGrid = null;
        _metricCount = 0;
        _feedback.Text = "Ładowanie...";
        _feedback.TextColor = Color.FromArgb("#91A3BC");
        try
        {
            switch (_mode)
            {
                case "work":
                    await LoadWorkspacesAsync();
                    break;
                case "packing-workstation":
                    await LoadPackingWorkstationAsync();
                    break;
                case "sorting-workstation":
                    await LoadSortingWorkstationAsync();
                    break;
                case "shipping-workstation":
                    await LoadShippingWorkstationAsync();
                    break;
                case "supervisor":
                    await LoadSupervisorAsync();
                    break;
                case "simulator":
                    await LoadSimulatorAsync();
                    break;
                case "reports":
                    BuildReportsForm();
                    _feedback.Text = "Wybierz zakres dat, aby pobrać raporty z API.";
                    break;
                case "system":
                    await LoadSystemAsync();
                    break;
                case "settings":
                    await LoadSettingsAsync();
                    break;
            }
        }
        catch (Exception exception)
        {
            _feedback.Text = "Błąd: " + exception.GetBaseException().Message;
            _feedback.TextColor = Color.FromArgb("#FCA5A5");
        }
    }
}
