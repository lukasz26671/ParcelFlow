using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Application.Common.Auditing;
using ParcelFlow.Domain.Entities.Catalog;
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

        var categoryIds = command.ProductCategoryIds.Distinct().ToList();
        var categories = await db.ProductCategories
            .AsNoTracking()
            .Where(c => categoryIds.Contains(c.Id))
            .ToListAsync(cancellationToken);

        if (categories.Count != categoryIds.Count)
        {
            return Error.NotFound(
                "Co najmniej jedna kategoria produktu nie została znaleziona.",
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

        var product = Product.Create(
            sku,
            command.Name.Trim(),
            categoryIds,
            command.UnitPrice,
            command.Vat,
            command.WeightKg,
            command.IsActive,
            description: command.Description,
            barcode: command.Barcode,
            lengthCm: command.LengthCm,
            widthCm: command.WidthCm,
            heightCm: command.HeightCm);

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
            ProductDetailMapper.ToCategoryDtos(categories),
            product.UnitPrice,
            product.Vat,
            product.WeightKg,
            product.IsActive,
            product.Description,
            product.Barcode,
            product.LengthCm,
            product.WidthCm,
            product.HeightCm);
    }
}
