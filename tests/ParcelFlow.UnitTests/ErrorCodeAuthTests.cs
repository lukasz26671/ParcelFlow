using ParcelFlow.Domain.Common;

namespace ParcelFlow.UnitTests;

public sealed class ErrorCodeAuthTests
{
    [Fact]
    public void Unauthorized_and_forbidden_factories_set_codes()
    {
        var unauthorized = Error.Unauthorized();
        Assert.Equal(ErrorCode.Unauthorized, unauthorized.ErrorCode);
        Assert.Equal(ErrorCodes.AuthUnauthorized, unauthorized.Code);

        var forbidden = Error.Forbidden();
        Assert.Equal(ErrorCode.Forbidden, forbidden.ErrorCode);
        Assert.Equal(ErrorCodes.AuthForbidden, forbidden.Code);
    }
}
