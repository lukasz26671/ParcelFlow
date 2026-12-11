using ParcelFlow.Domain.Ids;
namespace ParcelFlow.Application.Features.Packages;

public sealed record EmployeeLookupDto(EmployeeId Id, string EmployeeNumber, string DisplayName);
