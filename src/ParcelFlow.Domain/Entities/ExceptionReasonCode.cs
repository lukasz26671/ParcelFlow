using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Domain.Entities;

public sealed class ExceptionReasonCode
{
    public ExceptionReasonCodeId Id { get; set; }
    public required string Code { get; set; }
    public required string Name { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<ExceptionCase> ExceptionCases { get; set; } = new List<ExceptionCase>();
}
