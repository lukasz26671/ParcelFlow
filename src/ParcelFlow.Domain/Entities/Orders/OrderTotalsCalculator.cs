namespace ParcelFlow.Domain.Entities.Orders;

public static class OrderTotalsCalculator
{
    /// <summary>
    /// Spreads the order discount proportionally over VAT rates and rounds VAT once per rate.
    /// </summary>
    public static OrderTotals Calculate(
        IEnumerable<(decimal Net, int VatPercent)> lines,
        decimal orderDiscount,
        SaleType saleType)
    {
        var items = lines.ToList();
        var subtotal = items.Sum(line => line.Net);
        var net = subtotal - orderDiscount;

        if (saleType == SaleType.Net || subtotal <= 0m)
        {
            return new OrderTotals(net, 0m, net);
        }

        var vat = items
            .GroupBy(line => line.VatPercent)
            .Sum(rate => decimal.Round(
                rate.Sum(line => line.Net) * net / subtotal * rate.Key / 100m,
                2,
                MidpointRounding.AwayFromZero));

        return new OrderTotals(net, vat, net + vat);
    }
}
