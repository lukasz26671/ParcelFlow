using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;

namespace ParcelFlow.Application.Features.Products;

public sealed record CreateProductCommand(
    string Sku,
    string Name,
    Guid ProductCategoryId,
    decimal UnitPrice,
    decimal WeightKg,
    bool IsActive) : ICommand<ProductDetailDto>;

public sealed class CreateProductCommandHandler(
    IParcelFlowDbContext db,
    IAuditWriter audit,
    IOperationsNotifier notifier)
    : ICommandHandler<CreateProductCommand, ProductDetailDto>
{
    public async Task<Result<ProductDetailDto>> HandleAsync(
        CreateProductCommand command,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var category = await db.ProductCategories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == command.ProductCategoryId, cancellationToken);

        if (category is null)
        {
            return Error.NotFound(
                $"Product category '{command.ProductCategoryId}' was not found.",
                "product_category.not_found");
        }

        var sku = command.Sku.Trim().ToUpperInvariant();
        var skuTaken = await db.Products.AnyAsync(p => p.Sku == sku, cancellationToken);
        if (skuTaken)
        {
            return Error.Conflict(
                $"Product SKU '{sku}' is already in use.",
                "product.sku_conflict");
        }

        var product = new Product
        {
            Id = Guid.NewGuid(),
            Sku = sku,
            Name = command.Name.Trim(),
            ProductCategoryId = category.Id,
            UnitPrice = command.UnitPrice,
            WeightKg = command.WeightKg,
            IsActive = command.IsActive,
        };

        db.Products.Add(product);
        await db.SaveChangesAsync(cancellationToken);

        await audit.WriteAsync(
            "Product",
            product.Id,
            "Created",
            $"Product {product.Sku} created",
            cancellationToken);
        await notifier.NotifyChangedAsync("Product", product.Id, "Created", cancellationToken);

        return new ProductDetailDto(
            product.Id,
            product.Sku,
            product.Name,
            category.Id,
            category.Name,
            product.UnitPrice,
            product.WeightKg,
            product.IsActive);
    }
}
