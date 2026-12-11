using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Application.Features.Products;

public sealed record GetProductCategoryLookupsQuery : IQuery<IReadOnlyList<ProductCategoryLookupDto>>;
