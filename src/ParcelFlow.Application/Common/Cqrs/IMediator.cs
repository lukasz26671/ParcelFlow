using ParcelFlow.Domain.Common;

namespace ParcelFlow.Application.Common.Cqrs;

public interface IMediator
{
    Task<Result<TResponse>> Send<TResponse>(
        ICommand<TResponse> command,
        CancellationToken cancellationToken = default);

    Task<Result<TResponse>> Query<TResponse>(
        IQuery<TResponse> query,
        CancellationToken cancellationToken = default);
}
