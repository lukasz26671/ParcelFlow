using System.Text.Json.Nodes;

namespace ParcelFlow.Maui.Models;

public sealed class ListRow
{
    public string Id { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Subtitle { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public string Meta { get; init; } = string.Empty;
    public string IconGlyph { get; init; } = Icons.Glyph("work");
    public JsonObject Data { get; init; } = [];
}
