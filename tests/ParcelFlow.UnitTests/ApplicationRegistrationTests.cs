using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using ParcelFlow.Application;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Features.Orders;
using ParcelFlow.Application.Features.Smoke;

namespace ParcelFlow.UnitTests;

public class ApplicationRegistrationTests
{
    [Fact]
    public void AddApplication_discovers_handlers_and_validators()
    {
        var services = new ServiceCollection();
        services.AddApplication();

        Assert.Contains(services, d => d.ServiceType == typeof(ICommandHandler<CreateOrderCommand, OrderDetailDto>));
        Assert.Contains(services, d => d.ServiceType == typeof(IValidator<CreateOrderCommand>));

        // ValidateOnBuild is false: order handlers require IParcelFlowDbContext from Infrastructure.
        using var provider = services.BuildServiceProvider(
            new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = false });
        using var scope = provider.CreateScope();
        var sp = scope.ServiceProvider;

        Assert.NotNull(sp.GetService<ICommandDispatcher>());
        Assert.NotNull(sp.GetService<IQueryDispatcher>());
        Assert.NotNull(sp.GetService<ICommandHandler<PingCommand, string>>());
        Assert.NotNull(sp.GetService<IQueryHandler<GetPingQuery, string>>());
        Assert.NotNull(sp.GetService<IValidator<PingCommand>>());
        Assert.NotNull(sp.GetService<IValidator<CreateOrderCommand>>());
    }



    [Fact]
    public void AddApplication_is_idempotent()
    {
        var services = new ServiceCollection();
        services.AddApplication();
        services.AddApplication();

        var commandHandlers = services.Count(descriptor =>
            descriptor.ServiceType == typeof(ICommandHandler<PingCommand, string>));

        Assert.Equal(1, commandHandlers);
    }
}
