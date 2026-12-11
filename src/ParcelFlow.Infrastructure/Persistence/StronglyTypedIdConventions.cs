using Microsoft.EntityFrameworkCore;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Infrastructure.Persistence;

internal static class StronglyTypedIdConventions
{
    public static void Apply(ModelConfigurationBuilder configurationBuilder)
    {
        foreach (var idType in DiscoverIdTypes())
        {
            var converterType = typeof(StronglyTypedIdEfConverter<>).MakeGenericType(idType);
            configurationBuilder.Properties(idType).HaveConversion(converterType);
        }
    }

    private static IEnumerable<Type> DiscoverIdTypes()
    {
        var tagMarker = typeof(IIdTag);
        return typeof(IIdTag).Assembly
            .GetTypes()
            .Where(type =>
                type is { IsValueType: true, IsAbstract: false } &&
                tagMarker.IsAssignableFrom(type))
            .Select(tag => typeof(Id<>).MakeGenericType(tag));
    }
}
