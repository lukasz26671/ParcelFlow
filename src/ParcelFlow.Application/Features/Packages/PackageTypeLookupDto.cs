using ParcelFlow.Domain.Ids;
namespace ParcelFlow.Application.Features.Packages;

public sealed record PackageTypeLookupDto(PackageTypeId Id, string Code, string Name);
