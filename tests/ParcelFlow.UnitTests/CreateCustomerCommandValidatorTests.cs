using FluentValidation.TestHelper;
using ParcelFlow.Application.Features.Customers;

namespace ParcelFlow.UnitTests;

public sealed class CreateCustomerCommandValidatorTests
{
    private readonly CreateCustomerCommandValidator _validator = new();

    [Fact]
    public async Task Valid_command_passes()
    {
        var command = new CreateCustomerCommand(
            "CUST-OK",
            "Acme Sp. z o.o.",
            "ops@acme.local",
            null,
            null,
            "Warszawa",
            null,
            "PL",
            true);

        var result = await _validator.TestValidateAsync(command);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task Empty_code_is_allowed_for_server_assignment()
    {
        var command = new CreateCustomerCommand(
            null,
            "Acme",
            null,
            null,
            null,
            null,
            null,
            null,
            true);

        var result = await _validator.TestValidateAsync(command);
        result.ShouldNotHaveValidationErrorFor(x => x.Code);
    }

    [Fact]
    public async Task Invalid_email_fails()
    {
        var command = new CreateCustomerCommand(
            "CUST-X",
            "Acme",
            "not-an-email",
            null,
            null,
            null,
            null,
            null,
            true);

        var result = await _validator.TestValidateAsync(command);
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }
}
