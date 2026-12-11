using System.Diagnostics.CodeAnalysis;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Application.Common.Cqrs;

public interface IQueryDispatcher
{
    Task<Result<TResponse>> Query<TResponse>(
        IQuery<TResponse> query,
        CancellationToken cancellationToken = default) where TResponse : notnull;
}
