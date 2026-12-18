namespace ParcelFlow.Maui.Services;

public sealed record EntityLink(
    ResourceKind Kind,
    string EntityId,
    string ActionLabel,
    string DisplayLabel);
