namespace ParcelFlow.Maui.Pages.Tools;

internal sealed class MetricGridBuilder(IList<IView> body)
{
    private Grid? _grid;
    private int _count;

    public void Add(string label, string value, AppIcon icon)
    {
        EnsureGrid();
        var card = new MetricCard(label, value, Icons.Key(icon));
        var row = _count / 2;
        var column = _count % 2;
        while (_grid!.RowDefinitions.Count <= row)
            _grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        _grid.Children.Add(card);
        Grid.SetRow(card, row);
        Grid.SetColumn(card, column);
        _count++;
    }

    public void Flush()
    {
        _grid = null;
        _count = 0;
    }

    private void EnsureGrid()
    {
        if (_grid is not null)
            return;

        _grid = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(new GridLength(1, GridUnitType.Star)),
                new ColumnDefinition(new GridLength(1, GridUnitType.Star)),
            },
            ColumnSpacing = 10,
            RowSpacing = 10,
        };
        body.Add(_grid);
    }
}
