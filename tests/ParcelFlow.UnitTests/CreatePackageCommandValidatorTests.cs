using ParcelFlow.Application.Features.Packages;

namespace ParcelFlow.UnitTests;

public sealed class CreatePackageCommandValidatorTests
{
    private readonly CreatePackageCommandValidator _validator = new();

    [Fact]
    public async Task Valid_command_passes()
    {
        var result = await _validator.ValidateAsync(new CreatePackageCommand(
            "PKG-OK-01",
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            1.2m,
            [new CreatePackageItemDto(Guid.NewGuid(), 1)]));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Empty_items_fails()
    {
        var result = await _validator.ValidateAsync(new CreatePackageCommand(
            "PKG-OK-01",
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            null,
            []));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e =>
            e.PropertyName.Equals("items", StringComparison.OrdinalIgnoreCase));
    }
}
