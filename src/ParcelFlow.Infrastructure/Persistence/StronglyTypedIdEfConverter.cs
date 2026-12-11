using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Infrastructure.Persistence;

/// <summary>
/// EF value converter for strongly-typed ids. Builds expressions via
/// <see cref="Expression.New"/> so we avoid CS8927 (static abstract interface
/// members are not supported in expression trees).
/// </summary>
internal sealed class StronglyTypedIdEfConverter<TId> : ValueConverter<TId, Guid>
    where TId : struct, ITypedId<TId>
{
    public StronglyTypedIdEfConverter()
        : base(CreateToProviderExpression(), CreateFromProviderExpression())
    {
    }

    private static Expression<Func<TId, Guid>> CreateToProviderExpression()
    {
        var id = Expression.Parameter(typeof(TId), "id");
        var value = Expression.Property(id, nameof(ITypedId<TId>.Value));
        return Expression.Lambda<Func<TId, Guid>>(value, id);
    }

    private static Expression<Func<Guid, TId>> CreateFromProviderExpression()
    {
        var value = Expression.Parameter(typeof(Guid), "value");
        var ctor = typeof(TId).GetConstructor([typeof(Guid)])
            ?? throw new InvalidOperationException($"{typeof(TId).Name} must have a public Guid constructor.");
        return Expression.Lambda<Func<Guid, TId>>(Expression.New(ctor, value), value);
    }
}
