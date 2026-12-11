using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Application.Features.Smoke;

public sealed class GetPingQueryHandler : IQueryHandler<GetPingQuery, string>
{
    public Task<Result<string>> HandleAsync(GetPingQuery query, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (string.Equals(query.Name, "missing", StringComparison.OrdinalIgnoreCase))
        {
            Result<string> notFound = Error.NotFound("Nie znaleziono celu ping.");
            return Task.FromResult(notFound);
        }

        Result<string> result = $"hello:{query.Name}";
        return Task.FromResult(result);
    }
}
