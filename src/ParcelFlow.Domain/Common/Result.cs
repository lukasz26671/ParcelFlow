namespace ParcelFlow.Domain.Common;

public readonly union Result<T>(T, Error)
    where T : notnull;
