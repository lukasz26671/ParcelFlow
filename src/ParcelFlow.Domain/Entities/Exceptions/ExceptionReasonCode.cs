using ParcelFlow.Domain.Entities.Auditing;

namespace ParcelFlow.Domain.Entities.Exceptions;

public sealed class ExceptionReasonCode : AuditableEntity
{
    private ExceptionReasonCode()
    {
    }

    public ExceptionReasonCodeId Id { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public bool IsActive { get; private set; } = true;

    public ICollection<ExceptionCase> ExceptionCases { get; private set; } = new List<ExceptionCase>();

    public static ExceptionReasonCode Create(
        string code,
        string name,
        bool isActive = true,
        ExceptionReasonCodeId? id = null) =>
        new()
        {
            Id = id ?? ExceptionReasonCodeId.New(),
            Code = code,
            Name = name,
            IsActive = isActive,
        };

    public void Rename(string name) => Name = name;

    public void SetActive(bool isActive) => IsActive = isActive;

    public void UpdateFrom(ExceptionReasonCode source)
    {
        ArgumentNullException.ThrowIfNull(source);
        Rename(source.Name);
        SetActive(source.IsActive);
    }
}
