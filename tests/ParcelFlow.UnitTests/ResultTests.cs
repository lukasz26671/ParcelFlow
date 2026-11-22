using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Extensions;

namespace ParcelFlow.UnitTests;

public class ResultTests
{
    [Fact]
    public void Success_case_matches_value()
    {
        Result<int> result = 42;

        var matched = false;
        result.Match(
            onSuccess: value =>
            {
                Assert.Equal(42, value);
                matched = true;
            },
            onError: _ => Assert.Fail("Expected success."));

        Assert.True(result.IsSuccess);
        Assert.False(result.IsError);
        Assert.True(matched);
    }

    [Fact]
    public void Error_case_matches_error()
    {
        Result<int> result = Error.NotFound("missing");

        result.Match(
            onSuccess: _ => Assert.Fail("Expected error."),
            onError: error =>
            {
                Assert.Equal(ErrorCode.NotFound, error.ErrorCode);
                Assert.Equal("missing", error.Description);
            });

        Assert.True(result.IsError);
        Assert.False(result.IsSuccess);
    }

    [Fact]
    public void Exhaustive_switch_covers_both_cases()
    {
        Result<string> success = "ok";
        Result<string> failure = Error.Conflict("duplicate");

        Assert.Equal("ok", Describe(success));
        Assert.Equal("conflict:duplicate", Describe(failure));
    }

    private static string Describe(Result<string> result) => result switch
    {
        string value => value,
        Error error => $"{error.ErrorCode.ToString().ToLowerInvariant()}:{error.Description}",
    };
}
