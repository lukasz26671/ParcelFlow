using FluentValidation.TestHelper;
using ParcelFlow.Application.Features.Orders;
using ParcelFlow.Domain.Entities.Orders;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.UnitTests;

public sealed class CreateOrderCommandValidatorTests
{
    private readonly CreateOrderCommandValidator _validator = new();

    [Fact]
    public async Task Valid_command_passes()
    {
        var command = new CreateOrderCommand(
            CustomerId.New(),
            "ORD-TEST-1",
            null,
            [new CreateOrderItemDto(ProductId.New(), 2)]);

        var result = await _validator.TestValidateAsync(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task Empty_order_number_is_allowed_for_server_assignment()
    {
        var command = new CreateOrderCommand(
            CustomerId.New(),
            null,
            null,
            [new CreateOrderItemDto(ProductId.New(), 1)]);

        var result = await _validator.TestValidateAsync(command);

        result.ShouldNotHaveValidationErrorFor(x => x.OrderNumber);
    }

    [Fact]
    public async Task Empty_items_fails()
    {
        var command = new CreateOrderCommand(
            CustomerId.New(),
            "ORD-TEST-2",
            null,
            []);

        var result = await _validator.TestValidateAsync(command);

        result.ShouldHaveValidationErrorFor(x => x.Items);
    }

    [Fact]
    public async Task Duplicate_products_fail()
    {
        var productId = ProductId.New();
        var command = new CreateOrderCommand(
            CustomerId.New(),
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
            CustomerId.New(),
            "ORD-TEST-4",
            null,
            [new CreateOrderItemDto(ProductId.New(), 0)]);

        var result = await _validator.TestValidateAsync(command);

        result.ShouldHaveValidationErrorFor("items[0].quantity");
    }

    [Fact]
    public async Task Invalid_priority_and_oversized_recipient_fields_fail()
    {
        var command = new CreateOrderCommand(
            CustomerId.New(),
            "ORD-TEST-5",
            null,
            [new CreateOrderItemDto(ProductId.New(), 1)],
            (OrderPriority)99,
            RecipientName: new string('R', 201),
            DeliveryCountry: new string('C', 65));

        var result = await _validator.TestValidateAsync(command);

        result.ShouldHaveValidationErrorFor(x => x.Priority);
        result.ShouldHaveValidationErrorFor(x => x.RecipientName);
        result.ShouldHaveValidationErrorFor(x => x.DeliveryCountry);
    }
}
