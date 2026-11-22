using FluentValidation.TestHelper;
using ParcelFlow.Application.Features.Orders;

namespace ParcelFlow.UnitTests;

public sealed class CreateOrderCommandValidatorTests
{
    private readonly CreateOrderCommandValidator _validator = new();

    [Fact]
    public async Task Valid_command_passes()
    {
        var command = new CreateOrderCommand(
            Guid.NewGuid(),
            "ORD-TEST-1",
            null,
            [new CreateOrderItemDto(Guid.NewGuid(), 2)]);

        var result = await _validator.TestValidateAsync(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task Empty_order_number_is_allowed_for_server_assignment()
    {
        var command = new CreateOrderCommand(
            Guid.NewGuid(),
            null,
            null,
            [new CreateOrderItemDto(Guid.NewGuid(), 1)]);

        var result = await _validator.TestValidateAsync(command);

        result.ShouldNotHaveValidationErrorFor(x => x.OrderNumber);
    }

    [Fact]
    public async Task Empty_items_fails()
    {
        var command = new CreateOrderCommand(
            Guid.NewGuid(),
            "ORD-TEST-2",
            null,
            []);

        var result = await _validator.TestValidateAsync(command);

        result.ShouldHaveValidationErrorFor(x => x.Items);
    }

    [Fact]
    public async Task Duplicate_products_fail()
    {
        var productId = Guid.NewGuid();
        var command = new CreateOrderCommand(
            Guid.NewGuid(),
            "ORD-TEST-3",
            null,
            [
                new CreateOrderItemDto(productId, 1),
                new CreateOrderItemDto(productId, 2),
            ]);

        var result = await _validator.TestValidateAsync(command);

        result.ShouldHaveValidationErrorFor(x => x.Items);
    }

    [Fact]
    public async Task Non_positive_quantity_fails()
    {
        var command = new CreateOrderCommand(
            Guid.NewGuid(),
            "ORD-TEST-4",
            null,
            [new CreateOrderItemDto(Guid.NewGuid(), 0)]);

        var result = await _validator.TestValidateAsync(command);

        result.ShouldHaveValidationErrorFor("items[0].quantity");
    }
}
