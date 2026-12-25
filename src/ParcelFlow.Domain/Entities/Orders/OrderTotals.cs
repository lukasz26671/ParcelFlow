namespace ParcelFlow.Domain.Entities.Orders;

public readonly record struct OrderTotals(decimal Net, decimal Vat, decimal Gross);
