using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;

namespace ParcelFlow.Application.Features.Products;

public sealed record CreateProductCategoryCommand(
    string Code,
    string Name,
    string? Description) : ICommand<ProductCategoryLookupDto>;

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
                $"Product category code '{code}' is already in use.",
                "product_category.code_conflict");
        }

        var category = new ProductCategory
        {
            Id = Guid.NewGuid(),
            Code = code,
            Name = command.Name.Trim(),
            Description = string.IsNullOrWhiteSpace(command.Description)
                ? null
                : command.Description.Trim(),
        };

        db.ProductCategories.Add(category);
        await db.SaveChangesAsync(cancellationToken);

        await audit.WriteAsync(
            "ProductCategory",
            category.Id,
            "Created",
            $"Product category {category.Code} created",
            cancellationToken);
        await notifier.NotifyChangedAsync("ProductCategory", category.Id, "Created", cancellationToken);

        return new ProductCategoryLookupDto(category.Id, category.Code, category.Name);
    }
}
