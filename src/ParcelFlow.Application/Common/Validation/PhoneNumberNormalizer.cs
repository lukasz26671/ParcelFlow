using PhoneNumbers;

namespace ParcelFlow.Application.Common.Validation;

public static class PhoneNumberNormalizer
{
    private static readonly PhoneNumberUtil Util = PhoneNumberUtil.GetInstance();

    public static bool TryNormalize(string? value, string? defaultRegion, out string? normalized)
    {
        normalized = null;
        if (string.IsNullOrWhiteSpace(value))
        {
            return true;
        }

        var region = defaultRegion?.Trim();
        if (region is not { Length: 2 } || !region.All(char.IsAsciiLetter))
        {
            region = "PL";
        }

        try
        {
            var phoneNumber = Util.Parse(value.Trim(), region.ToUpperInvariant());
            if (!Util.IsValidNumber(phoneNumber))
            {
                return false;
            }

            normalized = Util.Format(phoneNumber, PhoneNumberFormat.E164);
            return true;
        }
        catch (NumberParseException)
        {
            return false;
        }
    }
}