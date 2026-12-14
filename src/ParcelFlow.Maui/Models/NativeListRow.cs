using System.Text.Json.Nodes;

namespace ParcelFlow.Maui;

public sealed class NativeListRow
{
    public string Id { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Subtitle { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public string Meta { get; init; } = string.Empty;
    public string IconGlyph { get; init; } = NativeIcons.Glyph("work");
    public JsonObject Data { get; init; } = [];
}
