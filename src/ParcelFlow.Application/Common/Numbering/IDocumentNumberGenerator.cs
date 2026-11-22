namespace ParcelFlow.Application.Common.Numbering;

public interface IDocumentNumberGenerator
{
    Task<string> NextOrderNumberAsync(CancellationToken cancellationToken = default);
    Task<string> NextPackageNumberAsync(CancellationToken cancellationToken = default);
    Task<string> NextTrackingNumberAsync(CancellationToken cancellationToken = default);
    Task<string> NextExceptionCaseNumberAsync(CancellationToken cancellationToken = default);
    Task<string> NextCustomerCodeAsync(CancellationToken cancellationToken = default);
}
