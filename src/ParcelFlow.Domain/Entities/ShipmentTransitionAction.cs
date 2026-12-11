namespace ParcelFlow.Domain.Entities;

public enum ShipmentTransitionAction
{
    HandOver = 0,
    StartTransit = 1,
    Deliver = 2,
    Return = 3,
    RecordTransportProblem = 4,
}
