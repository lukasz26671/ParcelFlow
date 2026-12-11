using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;

namespace ParcelFlow.Application;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddApplication()
        {
            ArgumentNullException.ThrowIfNull(services);

            services.TryAddScoped<RequestDispatcher>();
            services.TryAddScoped<ICommandDispatcher>(sp => sp.GetRequiredService<RequestDispatcher>());
            services.TryAddScoped<IQueryDispatcher>(sp => sp.GetRequiredService<RequestDispatcher>());
            services.TryAddSingleton<IOperationsNotifier, NoOpOperationsNotifier>();

            ValidatorOptions.Global.PropertyNameResolver = (_, memberInfo, _) =>
                memberInfo is null ? null : ToCamelCase(memberInfo.Name);

            var assembly = typeof(DependencyInjection).Assembly;
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(assembly);

            foreach (var implementation in assembly.DefinedTypes)
            {
                if (implementation is { IsAbstract: true } or { IsInterface: true } ||
                    implementation.ContainsGenericParameters)
                {
                    continue;
                }

                foreach (var service in implementation.ImplementedInterfaces)
                {
                    if (!service.IsGenericType)
                    {
                        continue;
                    }

                    var definition = service.GetGenericTypeDefinition();
                    if (definition == typeof(ICommandHandler<,>) ||
                        definition == typeof(IQueryHandler<,>) ||
                        definition == typeof(IValidator<>))
                    {
                        services.TryAddScoped(service, implementation);
                    }
                }
            }

            return services;
        }
    }

    private static string ToCamelCase(string name) =>
        string.IsNullOrEmpty(name)
            ? name
            : char.ToLowerInvariant(name[0]) + name[1..];
}
