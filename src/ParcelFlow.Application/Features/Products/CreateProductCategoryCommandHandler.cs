using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Ids;
using ParcelFlow.Application.Common.Auditing;

namespace ParcelFlow.Application.Features.Products;

public sealed class CreateProductCategoryCommandHandler(
    IParcelFlowDbContext db,
    IAuditWriter audit,
    IOperationsNotifier notifier)
    : ICommandHandler<CreateProductCategoryCommand, ProductCategoryLookupDto>
{
    public async Task<Result<ProductCategoryLookupDto>> HandleAsync(
        CreateProductCategoryCommand command,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var code = command.Code.Trim().ToUpperInvariant();
        var codeTaken = await db.ProductCategories.AnyAsync(c => c.Code == code, cancellationToken);
        if (codeTaken)
        {
            return Error.Conflict(
                $"Kod kategorii produktu '{code}' jest już używany.",
                ErrorCodes.ProductCategoryCodeConflict);
        }

        var category = new ProductCategory
        {
            Id = ProductCategoryId.New(),
            Code = code,
            Name = command.Name.Trim(),
            Description = string.IsNullOrWhiteSpace(command.Description)
                ? null
                : command.Description.Trim(),
        };

        db.ProductCategories.Add(category);
        await db.SaveChangesAsync(cancellationToken);

        await audit.WriteAsync(
            nameof(ProductCategory),
            category.Id.Value,
            nameof(AuditAction.Created),
            $"Product category {category.Code} created",
            cancellationToken);
        await notifier.NotifyChangedAsync(nameof(ProductCategory), category.Id.Value, nameof(AuditAction.Created), cancellationToken);

        return new ProductCategoryLookupDto(category.Id, category.Code, category.Name);
    }
}
