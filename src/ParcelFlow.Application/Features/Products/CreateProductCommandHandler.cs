using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Application.Common.Auditing;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Application.Features.Products;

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
                $"Kategoria produktu '{command.ProductCategoryId}' nie została znaleziona.",
                ErrorCodes.ProductCategoryNotFound);
        }

        var sku = command.Sku.Trim().ToUpperInvariant();
        var skuTaken = await db.Products.AnyAsync(p => p.Sku == sku, cancellationToken);
        if (skuTaken)
        {
            return Error.Conflict(
                $"SKU produktu '{sku}' jest już używane.",
                ErrorCodes.ProductSkuConflict);
        }

        var product = new Product
        {
            Id = ProductId.New(),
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
            nameof(Product),
            product.Id.Value,
            nameof(AuditAction.Created),
            $"Product {product.Sku} created",
            cancellationToken);
        await notifier.NotifyChangedAsync(nameof(Product), product.Id.Value, nameof(AuditAction.Created), cancellationToken);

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
