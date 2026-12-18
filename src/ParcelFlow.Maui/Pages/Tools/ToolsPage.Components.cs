namespace ParcelFlow.Maui.Pages.Tools;

public abstract partial class ToolsPage
{
    protected void AddSection(string title, string subtitle, AppIcon icon)
    {
        _metrics.Flush();
        Body.Add(new SectionHeader(title, subtitle, Icons.Key(icon)) { Margin = new Thickness(0, 12, 0, 3) });
    }

    protected void AddMetric(string label, string value, AppIcon icon) =>
        _metrics.Add(label, value, icon);

    protected void AddText(string text, bool isWarning)
    {
        _metrics.Flush();
        Body.Add(new Notice(text, isWarning));
    }

    protected void AddStaticRow(string title, string subtitle, string meta, AppIcon icon)
    {
        _metrics.Flush();
        Body.Add(new DataCard(title, subtitle, meta, Icons.Key(icon)));
    }

    protected void AddRowCard(string title, string subtitle, string meta, Func<Task> onClick, AppIcon icon)
    {
        _metrics.Flush();
        var card = new DataCard(title, subtitle, meta, Icons.Key(icon), isInteractive: true);
        card.Clicked += async (_, _) =>
        {
            if (!card.IsEnabled)
                return;

            card.IsEnabled = false;
            try
            {
                await onClick();
            }
            catch (Exception exception)
            {
                await DisplayAlertAsync(UiText.OperationFailedTitle, exception.GetBaseException().Message, UiText.Ok);
            }
            finally
            {
                card.IsEnabled = true;
            }
        };
        Body.Add(card);
    }

    protected void AddButton(string title, Func<Task> onClick, AppIcon icon)
    {
        _metrics.Flush();
        var button = new Button { Text = title, HorizontalOptions = LayoutOptions.Start };
        Icons.Apply(button, icon, primary: true);
        button.Clicked += async (_, _) =>
        {
            try
            {
                await onClick();
            }
            catch (Exception exception)
            {
                await DisplayAlertAsync(UiText.ErrorTitle, exception.GetBaseException().Message, UiText.Ok);
            }
        };
        Body.Add(button);
    }

    protected void AddLabeledControl(string label, View control)
    {
        _metrics.Flush();
        Body.Add(new LabeledControl(label, control));
    }

    protected Task OpenResourceAsync(ResourceKind kind, string entityId, string? searchHint = null) =>
        ResourceNavigator.OpenAsync(this, kind, _api, _session, entityId, searchHint);
}
