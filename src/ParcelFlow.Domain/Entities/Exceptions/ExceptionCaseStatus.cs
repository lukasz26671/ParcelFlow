using System.ComponentModel;

namespace ParcelFlow.Domain.Entities.Exceptions;

public enum ExceptionCaseStatus
{
    [Description("Otwarty")]
    Open = 0,

    [Description("W toku")]
    InProgress = 1,

    [Description("Rozwiązany")]
    Resolved = 2,

    [Description("Anulowany")]
    Cancelled = 3
}
