using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Application.Features.Packages;

public sealed record GetPackageByIdQuery(PackageId PackageId) : IQuery<PackageDetailDto>;
