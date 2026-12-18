using System.Text.Json.Nodes;

namespace ParcelFlow.Maui.Services;

public static class EntityRelations
{
    private static readonly Relation[] Relations =
    [
        new("customerId", "customerName", ResourceKind.Customers, "Otwórz klienta"),
        new("orderId", "orderNumber", ResourceKind.Orders, "Otwórz zamówienie"),
        new("packageId", "packageNumber", ResourceKind.Packages, "Otwórz paczkę"),
        new("shipmentId", "trackingNumber", ResourceKind.Shipments, "Otwórz wysyłkę"),
        new("productId", "productName", ResourceKind.Products, "Otwórz produkt"),
    ];

    public static IReadOnlyList<EntityLink> FromDetail(JsonObject detail)
    {
        var links = new List<EntityLink>();
        foreach (var relation in Relations)
        {
            var id = Json.GetText(detail, relation.IdField, string.Empty);
            if (string.IsNullOrWhiteSpace(id))
                continue;

            var label = relation.LabelField is null
                ? string.Empty
                : Json.GetText(detail, relation.LabelField, string.Empty);
            links.Add(new EntityLink(
                relation.Kind,
                id,
                relation.ActionLabel,
                string.IsNullOrWhiteSpace(label) ? relation.ActionLabel : label));
        }

        AppendArrayLinks(detail, JsonFields.Packages, ResourceKind.Packages, JsonFields.PackageNumber, "Otwórz paczkę", links);
        AppendArrayLinks(detail, JsonFields.Items, ResourceKind.Products, JsonFields.ProductName, "Otwórz produkt", links, idField: "productId");
        AppendNestedShipmentLinks(detail, links);
        return links;
    }

    private static void AppendNestedShipmentLinks(JsonObject detail, List<EntityLink> links)
    {
        if (detail[JsonFields.Packages] is not JsonArray packages)
            return;

        foreach (var package in packages.OfType<JsonObject>())
        {
            var shipmentId = Json.GetText(package, "shipmentId", string.Empty);
            if (string.IsNullOrWhiteSpace(shipmentId))
                continue;
            if (links.Any(link =>
                    link.Kind == ResourceKind.Shipments &&
                    string.Equals(link.EntityId, shipmentId, StringComparison.OrdinalIgnoreCase)))
                continue;

            var tracking = Json.GetText(package, JsonFields.TrackingNumber, string.Empty);
            links.Add(new EntityLink(
                ResourceKind.Shipments,
                shipmentId,
                "Otwórz wysyłkę",
                string.IsNullOrWhiteSpace(tracking) ? "Otwórz wysyłkę" : tracking));
        }
    }

    public static bool IsRelationIdField(string key) =>
        Relations.Any(relation => string.Equals(relation.IdField, key, StringComparison.OrdinalIgnoreCase));

    private static void AppendArrayLinks(
        JsonObject detail,
        string arrayField,
        ResourceKind kind,
        string labelField,
        string actionLabel,
        List<EntityLink> links,
        string idField = JsonFields.Id)
    {
        if (detail[arrayField] is not JsonArray array)
            return;

        foreach (var item in array.OfType<JsonObject>())
        {
            var id = Json.GetText(item, idField, string.Empty);
            if (string.IsNullOrWhiteSpace(id))
                continue;
            if (links.Any(link =>
                    link.Kind == kind &&
                    string.Equals(link.EntityId, id, StringComparison.OrdinalIgnoreCase)))
                continue;

            var label = Json.GetText(item, labelField, string.Empty);
            links.Add(new EntityLink(
                kind,
                id,
                actionLabel,
                string.IsNullOrWhiteSpace(label) ? actionLabel : label));
        }
    }

    private sealed record Relation(
        string IdField,
        string? LabelField,
        ResourceKind Kind,
        string ActionLabel);
}
