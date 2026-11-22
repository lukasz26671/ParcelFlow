using Microsoft.Extensions.DependencyInjection;
using ParcelFlow.Application;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Features.Smoke;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Extensions;

namespace ParcelFlow.UnitTests;

public class CqrsDispatcherTests
{
    [Fact]
    public async Task Command_send_returns_success()
    {
        var mediator = CreateMediator();

        var result = await mediator.Send(new PingCommand("hi"));

        result.Match(
            onSuccess: value => Assert.Equal("pong:hi", value),
            onError: _ => Assert.Fail("Expected success."));
    }

    [Fact]
    public async Task Command_send_returns_validation_error()
    {
        var mediator = CreateMediator();

        var result = await mediator.Send(new PingCommand(string.Empty));

        result.Match(
            onSuccess: _ => Assert.Fail("Expected validation error."),
            onError: error =>
            {
                Assert.Equal(ErrorCode.Validation, error.ErrorCode);
                Assert.NotNull(error.ValidationErrors);
                Assert.True(error.ValidationErrors.ContainsKey("message"));
            });
    }

    [Fact]
    public async Task Query_send_returns_not_found()
    {
        var mediator = CreateMediator();

        var result = await mediator.Query(new GetPingQuery("missing"));

        result.Match(
            onSuccess: _ => Assert.Fail("Expected not found."),
            onError: error => Assert.Equal(ErrorCode.NotFound, error.ErrorCode));
    }

    [Fact]
    public async Task Command_send_respects_cancellation()
    {
        var mediator = CreateMediator();
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            mediator.Send(new PingCommand("hi"), cts.Token));
    }

    private static IMediator CreateMediator()
    {
        var services = new ServiceCollection();
        services.AddApplication();
        return services
            .BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = false })
            .CreateScope()
            .ServiceProvider
            .GetRequiredService<IMediator>();
    }
}

