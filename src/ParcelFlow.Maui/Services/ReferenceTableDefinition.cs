namespace ParcelFlow.Maui.Services;

public sealed record ReferenceTableDefinition(
    string TableName,
    string Title,
    string Description,
    string Endpoint,
    bool Paged,
    AppIcon Icon,
    ReferenceTableKind Kind);
