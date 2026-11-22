using FluentValidation.Results;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Application.Common.Validation;

public static class ValidationErrorFactory
{
    public static Error FromFailures(params IEnumerable<ValidationFailure> failures)
    {
        var errors = failures
            .GroupBy(failure => string.IsNullOrWhiteSpace(failure.PropertyName) ? string.Empty : failure.PropertyName)
            .ToDictionary(
                group => group.Key,
                group => group.Select(failure => failure.ErrorMessage).ToArray(),
                StringComparer.Ordinal);

        return Error.Validation(errors);
    }
}
