using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using ParcelFlow.Application.Common.Validation;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Application.Common.Cqrs;

internal static class RequestValidator
{
    public static async Task<Error?> ValidateAsync<TRequest>(
        IServiceProvider services,
        TRequest request,
        CancellationToken cancellationToken)
    {
        var validators = services.GetServices<IValidator<TRequest>>().ToArray();
        if (validators.Length == 0)
        {
            return null;
        }

        var failures = new List<FluentValidation.Results.ValidationFailure>();
        foreach (var validator in validators)
        {
            var result = await validator.ValidateAsync(request, cancellationToken);
            if (!result.IsValid)
            {
                failures.AddRange(result.Errors);
            }
        }

        return failures.Count == 0 ? null : ValidationErrorFactory.FromFailures(failures);
    }
}
