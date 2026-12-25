namespace ParcelFlow.Domain.Entities.Orders;

public static class DiscountCalculator
{
    public static decimal CalculateAmount(decimal amountBeforeDiscount, DiscountType? discountType, decimal? discountValue)
    {
        if (amountBeforeDiscount <= 0m || discountType is null || discountValue is null || discountValue <= 0m)
        {
            return 0m;
        }

        var requestedAmount = discountType switch
        {
            DiscountType.FixedAmount => discountValue.Value,
            DiscountType.Percentage => amountBeforeDiscount * discountValue.Value / 100m,
            _ => 0m,
        };

        var roundedAmount = decimal.Round(requestedAmount, 2, MidpointRounding.AwayFromZero);
        return Math.Min(amountBeforeDiscount, roundedAmount);
    }

    public static bool IsValid(DiscountType? discountType, decimal? discountValue) =>
        (discountType is null && discountValue is null) ||
        (discountType == DiscountType.FixedAmount && IsMoneyValue(discountValue)) ||
        (discountType == DiscountType.Percentage &&
         discountValue is >= 1m and <= 100m && decimal.Round(discountValue.Value, 1) == discountValue.Value);

    private static bool IsMoneyValue(decimal? value) =>
        value is >= 0m and <= 9_999_999_999_999_999.99m &&
        decimal.Round(value.Value, 2) == value.Value;
}