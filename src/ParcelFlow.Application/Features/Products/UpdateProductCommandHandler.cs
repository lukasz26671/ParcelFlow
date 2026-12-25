using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Auditing;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Catalog;

namespace ParcelFlow.Application.Features.Products;

public sealed class UpdateProductCommandHandler(
    IParcelFlowDbContext db,
    IAuditWriter audit,
    IOperationsNotifier notifier)
    : ICommandHandler<UpdateProductCommand, ProductDetailDto>
{
    public async Task<Result<ProductDetailDto>> HandleAsync(
        UpdateProductCommand command,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var product = await db.Products
            .Include(p => p.CategoryLinks)
            .FirstOrDefaultAsync(p => p.Id == command.ProductId, cancellationToken);

        if (product is null)
        {
            return Error.NotFound(
                "Produkt nie został znaleziony.",
                ErrorCodes.ProductNotFound);
        }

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
        if (sku != product.Sku &&
            await db.Products.AnyAsync(p => p.Sku == sku && p.Id != product.Id, cancellationToken))
        {
            return Error.Conflict(
                $"SKU produktu '{sku}' jest już używane.",
                ErrorCodes.ProductSkuConflict);
        }

        product.UpdateDetails(
            sku,
            command.Name.Trim(),
            command.UnitPrice,
            command.Vat,
            command.WeightKg,
            command.Description,
            command.Barcode,
            command.LengthCm,
            command.WidthCm,
            command.HeightCm);
        product.SetCategories(categoryIds);
        product.SetActive(command.IsActive);

        await db.SaveChangesAsync(cancellationToken);

        await audit.WriteAsync(
            nameof(Product),
            product.Id.Value,
            nameof(AuditAction.Updated),
            $"Product {product.Sku} updated",
            cancellationToken);
        await notifier.NotifyChangedAsync(nameof(Product), product.Id.Value, nameof(AuditAction.Updated), cancellationToken);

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
