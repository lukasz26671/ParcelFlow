using ParcelFlow.Application.Features.Products;
using ParcelFlow.Domain.Entities.Orders;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.UnitTests;

public sealed class CreateProductCommandValidatorTests
{
    private readonly CreateProductCommandValidator _validator = new();

    [Fact]
    public async Task Valid_command_passes()
    {
        var result = await _validator.ValidateAsync(new CreateProductCommand(
            "SKU-OK-01",
            "Widget",
            [ProductCategoryId.New()],
            10m,
            Vat.Zero,
            0.5m,
            true,
            Description: "A useful product",
            Barcode: "0123456789012",
            LengthCm: 10m,
            WidthCm: 8.5m,
            HeightCm: 4m));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Omitted_optional_product_fields_pass_validation()
    {
        var result = await _validator.ValidateAsync(CreateCommand());

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Invalid_optional_dimensions_fail_validation()
    {
        var invalidCommands = new[]
        {
            CreateCommand(lengthCm: 0m),
            CreateCommand(widthCm: -0.1m),
            CreateCommand(heightCm: 10_001m),
        };

        foreach (var command in invalidCommands)
        {
            var result = await _validator.ValidateAsync(command);
            Assert.False(result.IsValid);
        }
    }

    [Fact]
    public async Task Empty_sku_fails_with_camelCase_property()
    {
        var result = await _validator.ValidateAsync(new CreateProductCommand(
            "",
            "Widget",
            [ProductCategoryId.New()],
            10m,
            Vat.Zero,
            0.5m,
            true));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e =>
            e.PropertyName.Equals("sku", StringComparison.OrdinalIgnoreCase));
    }

    private static CreateProductCommand CreateCommand(
        decimal? lengthCm = null,
        decimal? widthCm = null,
        decimal? heightCm = null) =>
        new(
            "SKU-OK-01",
            "Widget",
            [ProductCategoryId.New()],
            10m,
            Vat.Zero,
            0.5m,
            true,
            LengthCm: lengthCm,
            WidthCm: widthCm,
            HeightCm: heightCm);
}
