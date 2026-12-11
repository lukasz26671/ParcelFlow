using ParcelFlow.Domain.Common;

namespace ParcelFlow.Application.Common.Cqrs;

public interface ICommandDispatcher
{
    Task<Result<TResponse>> Send<TResponse>(
        ICommand<TResponse> command,
        CancellationToken cancellationToken = default) where TResponse : notnull;
}
