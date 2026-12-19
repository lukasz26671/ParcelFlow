using ParcelFlow.Application.Features.Products;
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
            0.5m,
            true));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Empty_sku_fails_with_camelCase_property()
    {
        var result = await _validator.ValidateAsync(new CreateProductCommand(
            "",
            "Widget",
            [ProductCategoryId.New()],
            10m,
            0.5m,
            true));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e =>
            e.PropertyName.Equals("sku", StringComparison.OrdinalIgnoreCase));
    }
}
