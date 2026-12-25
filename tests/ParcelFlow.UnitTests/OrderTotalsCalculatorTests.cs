using ParcelFlow.Domain.Entities.Orders;

namespace ParcelFlow.UnitTests;

public sealed class OrderTotalsCalculatorTests
{
    private static readonly (decimal Net, int VatPercent)[] Lines = [(100m, 23), (100m, 8)];

    [Theory]
    [InlineData(SaleType.Receipt)]
    [InlineData(SaleType.Invoice)]
    public void Spreads_order_discount_over_vat_rates(SaleType saleType)
    {
        var totals = OrderTotalsCalculator.Calculate(Lines, 20m, saleType);

        Assert.Equal(new OrderTotals(180m, 27.90m, 207.90m), totals);
    }

    [Fact]
    public void Net_sale_charges_no_vat()
    {
        var totals = OrderTotalsCalculator.Calculate(Lines, 20m, SaleType.Net);

        Assert.Equal(new OrderTotals(180m, 0m, 180m), totals);
    }
}
