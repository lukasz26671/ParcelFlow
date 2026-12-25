using System.Globalization;
using ParcelFlow.Application.Common.Validation;
using ParcelFlow.Domain.Entities.Orders;

namespace ParcelFlow.UnitTests;

public sealed class BusinessValidationTests
{
    [Theory]
    [InlineData("8567346215", "8567346215")]
    [InlineData("856 734 621-5", "8567346215")]
    public void Polish_nip_is_validated_and_normalized(string value, string expected)
    {
        Assert.True(PolishNipValidator.TryNormalize(value, out var normalized));
        Assert.Equal(expected, normalized);
    }

    [Theory]
    [InlineData("8567346214")]
    [InlineData("1234567890")]
    [InlineData("856734621")]
    public void Polish_nip_rejects_bad_checksum_or_length(string value)
    {
        Assert.False(PolishNipValidator.TryNormalize(value, out _));
    }

    [Fact]
    public void Phone_numbers_are_validated_and_normalized_to_e164()
    {
        Assert.True(PhoneNumberNormalizer.TryNormalize("500 123 456", "PL", out var normalized));
        Assert.Equal("+48500123456", normalized);
        Assert.False(PhoneNumberNormalizer.TryNormalize("+48 123", "PL", out _));
    }

    [Theory]
    [InlineData("100", "FixedAmount", "25.55", "25.55")]
    [InlineData("100", "Percentage", "25", "25")]
    [InlineData("100", "Percentage", "12.345", "12.35")]
    [InlineData("20", "FixedAmount", "50", "20")]
    public void Discount_amount_is_rounded_and_capped(
        string subtotal,
        string type,
        string value,
        string expected)
    {
        Assert.Equal(
            decimal.Parse(expected, CultureInfo.InvariantCulture),
            DiscountCalculator.CalculateAmount(
                decimal.Parse(subtotal, CultureInfo.InvariantCulture),
                Enum.Parse<DiscountType>(type),
                decimal.Parse(value, CultureInfo.InvariantCulture)));
    }

    [Fact]
    public void Discount_configuration_requires_a_valid_type_and_value_pair()
    {
        Assert.True(DiscountCalculator.IsValid(null, null));
        Assert.True(DiscountCalculator.IsValid(DiscountType.FixedAmount, 10m));
        Assert.True(DiscountCalculator.IsValid(DiscountType.Percentage, 100m));
        Assert.False(DiscountCalculator.IsValid(DiscountType.Percentage, 100.01m));
        Assert.True(DiscountCalculator.IsValid(DiscountType.Percentage, 12.5m));
        Assert.False(DiscountCalculator.IsValid(DiscountType.Percentage, 0.5m));
        Assert.False(DiscountCalculator.IsValid(DiscountType.Percentage, 12.55m));
        Assert.False(DiscountCalculator.IsValid(DiscountType.FixedAmount, -1m));
        Assert.False(DiscountCalculator.IsValid(DiscountType.FixedAmount, 1.001m));
        Assert.False(DiscountCalculator.IsValid(DiscountType.Percentage, null));
    }
}