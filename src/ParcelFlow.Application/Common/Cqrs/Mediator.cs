using System.Collections.Concurrent;
using Microsoft.Extensions.DependencyInjection;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Application.Common.Cqrs;

public sealed class Mediator(IServiceProvider serviceProvider) : IMediator
{
    private static readonly ConcurrentDictionary<Type, object> CommandPipelines = new();
    private static readonly ConcurrentDictionary<Type, object> QueryPipelines = new();

    public Task<Result<TResponse>> Send<TResponse>(
        ICommand<TResponse> command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        cancellationToken.ThrowIfCancellationRequested();

        var pipeline = (ICommandPipeline<TResponse>)CommandPipelines.GetOrAdd(
            command.GetType(),
            static (type, responseType) => Activator.CreateInstance(
                typeof(CommandPipeline<,>).MakeGenericType(type, responseType))!,
            typeof(TResponse));

        return pipeline.HandleAsync(serviceProvider, command, cancellationToken);
    }

    public Task<Result<TResponse>> Query<TResponse>(
        IQuery<TResponse> query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        var pipeline = (IQueryPipeline<TResponse>)QueryPipelines.GetOrAdd(
            query.GetType(),
            static (type, responseType) => Activator.CreateInstance(
                typeof(QueryPipeline<,>).MakeGenericType(type, responseType))!,
            typeof(TResponse));

        return pipeline.HandleAsync(serviceProvider, query, cancellationToken);
    }

    private interface ICommandPipeline<TResponse>
    {
        Task<Result<TResponse>> HandleAsync(
            IServiceProvider services,
            ICommand<TResponse> command,
            CancellationToken cancellationToken);
    }

    private interface IQueryPipeline<TResponse>
    {
        Task<Result<TResponse>> HandleAsync(
            IServiceProvider services,
            IQuery<TResponse> query,
            CancellationToken cancellationToken);
    }

    private sealed class CommandPipeline<TCommand, TResponse> : ICommandPipeline<TResponse>
        where TCommand : ICommand<TResponse>
    {
        public async Task<Result<TResponse>> HandleAsync(
            IServiceProvider services,
            ICommand<TResponse> command,
            CancellationToken cancellationToken)
        {
            var typed = (TCommand)command;

            var validationError = await RequestValidator.ValidateAsync(services, typed, cancellationToken);
            if (validationError is not null)
            {
                return validationError;
            }

            var handler = services.GetRequiredService<ICommandHandler<TCommand, TResponse>>();
            return await handler.HandleAsync(typed, cancellationToken);
        }
    }

    private sealed class QueryPipeline<TQuery, TResponse> : IQueryPipeline<TResponse>
        where TQuery : IQuery<TResponse>
    {
        public async Task<Result<TResponse>> HandleAsync(
            IServiceProvider services,
            IQuery<TResponse> query,
            CancellationToken cancellationToken)
        {
            var typed = (TQuery)query;

            var validationError = await RequestValidator.ValidateAsync(services, typed, cancellationToken);
            if (validationError is not null)
            {
                return validationError;
            }

            var handler = services.GetRequiredService<IQueryHandler<TQuery, TResponse>>();
            return await handler.HandleAsync(typed, cancellationToken);
        }
    }
}
