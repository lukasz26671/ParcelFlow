namespace ParcelFlow.Maui.Models;

public sealed class FormOption
{
    public string Id { get; init; } = string.Empty;
    public string Label { get; init; } = string.Empty;
    public override string ToString() => Label;
}
