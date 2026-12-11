using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Application.Common.Auditing;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Application.Features.Products;

public sealed record CreateProductCommand(
    string Sku,
    string Name,
    ProductCategoryId ProductCategoryId,
    decimal UnitPrice,
    decimal WeightKg,
    bool IsActive) : ICommand<ProductDetailDto>;
