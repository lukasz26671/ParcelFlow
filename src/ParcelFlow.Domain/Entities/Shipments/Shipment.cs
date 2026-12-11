using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities.Auditing;
using ParcelFlow.Domain.Entities.Exceptions;
using ParcelFlow.Domain.Entities.Packages;
using ParcelFlow.Domain.Entities.Warehouse;

namespace ParcelFlow.Domain.Entities.Shipments;

public sealed class Shipment : AuditableEntity
{
    private Shipment()
    {
    }

    public ShipmentId Id { get; private set; }
    public string TrackingNumber { get; private set; } = string.Empty;
    public PackageId PackageId { get; private set; }
    public CarrierId CarrierId { get; private set; }
    public SortingZoneId? SortingZoneId { get; private set; }
    public ShipmentStatus Status { get; private set; } = ShipmentStatus.Created;
    public DateTimeOffset? ShippedAtUtc { get; private set; }
    public DateTimeOffset? DeliveredAtUtc { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public Package Package { get; private set; } = null!;
    public Carrier Carrier { get; private set; } = null!;
    public SortingZone? SortingZone { get; private set; }
    public ICollection<ShipmentEvent> Events { get; private set; } = new List<ShipmentEvent>();
    public ICollection<ExceptionCase> ExceptionCases { get; private set; } = new List<ExceptionCase>();

    public static Shipment Create(
        string trackingNumber,
        PackageId packageId,
        CarrierId carrierId,
        SortingZoneId? sortingZoneId,
        ShipmentStatus status = ShipmentStatus.Created,
        ShipmentId? id = null) =>
        new()
        {
            Id = id ?? ShipmentId.New(),
            TrackingNumber = trackingNumber,
            PackageId = packageId,
            CarrierId = carrierId,
            SortingZoneId = sortingZoneId,
            Status = status,
        };

    public void Rename(string trackingNumber) => TrackingNumber = trackingNumber;

    public void AssignSortingZone(SortingZoneId? sortingZoneId) => SortingZoneId = sortingZoneId;

    public Result<ShipmentTransitionOutcome> HandOver(DateTimeOffset virtualTimeUtc) =>
        Apply(ShipmentTransitionAction.HandOver, virtualTimeUtc);

    public Result<ShipmentTransitionOutcome> StartTransit(DateTimeOffset virtualTimeUtc) =>
        Apply(ShipmentTransitionAction.StartTransit, virtualTimeUtc);

    public Result<ShipmentTransitionOutcome> Deliver(DateTimeOffset virtualTimeUtc) =>
        Apply(ShipmentTransitionAction.Deliver, virtualTimeUtc);

    public Result<ShipmentTransitionOutcome> Return(DateTimeOffset virtualTimeUtc) =>
        Apply(ShipmentTransitionAction.Return, virtualTimeUtc);

    public Result<ShipmentTransitionOutcome> RecordTransportProblem(DateTimeOffset virtualTimeUtc) =>
        Apply(ShipmentTransitionAction.RecordTransportProblem, virtualTimeUtc);

    public Result<ShipmentTransitionOutcome> Apply(
        ShipmentTransitionAction action,
        DateTimeOffset virtualTimeUtc)
    {
        var evaluated = ShipmentStateMachine.Evaluate(
            Status,
            action,
            virtualTimeUtc,
            ShippedAtUtc,
            DeliveredAtUtc);

        if (evaluated is Error error)
        {
            return error;
        }

        if (evaluated is not ShipmentTransitionOutcome outcome)
        {
            return Error.BusinessRule(
                "Nieoczekiwany wynik przejścia statusu wysyłki.",
                ErrorCodes.ShipmentTransitionNotAllowed);
        }

        Status = outcome.Status;
        ShippedAtUtc = outcome.ShippedAtUtc;
        DeliveredAtUtc = outcome.DeliveredAtUtc;
        return outcome;
    }

    public void UpdateFrom(Shipment source)
    {
        ArgumentNullException.ThrowIfNull(source);
        Rename(source.TrackingNumber);
        AssignSortingZone(source.SortingZoneId);
        Status = source.Status;
        ShippedAtUtc = source.ShippedAtUtc;
        DeliveredAtUtc = source.DeliveredAtUtc;
    }
}
