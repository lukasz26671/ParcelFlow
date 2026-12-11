using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Application.Features.Exceptions;

public sealed record ExceptionReasonLookupDto(ExceptionReasonCodeId Id, string Code, string Name);
