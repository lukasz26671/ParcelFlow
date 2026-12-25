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
            "+48 500 123 456",
            null,
            "Warszawa",
            null,
            "PL",
            true,
            "856 734 621-5",
            "  J. Doe  ");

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

    [Fact]
    public async Task Business_metadata_length_limits_are_validated()
    {
        var command = new CreateCustomerCommand(
            "CUST-X",
            "Acme",
            null,
            null,
            null,
            null,
            null,
            null,
            true,
            new string('T', 129),
            new string('C', 201));

        var result = await _validator.TestValidateAsync(command);

        result.ShouldHaveValidationErrorFor(x => x.Nip);
        result.ShouldHaveValidationErrorFor(x => x.ContactPerson);
    }

    [Fact]
    public async Task Invalid_nip_checksum_and_phone_number_fail_validation()
    {
        var command = new CreateCustomerCommand(
            "CUST-X",
            "Acme",
            null,
            "+48 123",
            null,
            null,
            null,
            "PL",
            true,
            "8567346214");

        var result = await _validator.TestValidateAsync(command);

        result.ShouldHaveValidationErrorFor(x => x.Nip);
        result.ShouldHaveValidationErrorFor(x => x.Phone);
    }
}
