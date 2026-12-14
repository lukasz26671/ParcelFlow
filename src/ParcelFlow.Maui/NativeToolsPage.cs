using System.Globalization;
using System.Text.Json.Nodes;
using Microsoft.Maui.Storage;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Controls;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls.Shapes;
using Path = System.IO.Path;

namespace ParcelFlow.Maui;


    protected async Task LoadAsync()
    {
        _body.Children.Clear();
        _metricGrid = null;
        _metricCount = 0;
        _feedback.Text = "Ładowanie...";
        _feedback.TextColor = Color.FromArgb("#91A3BC");
        try
        {
            await LoadContentAsync();
        }
        catch (Exception exception)
        {
            _feedback.Text = "Błąd: " + exception.GetBaseException().Message;
            _feedback.TextColor = Color.FromArgb("#FCA5A5");
        }
    }

    protected abstract Task LoadContentAsync();
}
