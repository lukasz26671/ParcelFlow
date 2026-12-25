namespace ParcelFlow.Application.Common.Validation;

public static class PolishNipValidator
{
    private static readonly int[] Weights = [6, 5, 7, 2, 3, 4, 5, 6, 7];

    public static bool TryNormalize(string? value, out string? normalized)
    {
        normalized = null;
        if (string.IsNullOrWhiteSpace(value))
        {
            return true;
        }

        var digits = new List<char>(10);
        foreach (var character in value.Trim().AsSpan())
        {
            if (char.IsAsciiDigit(character))
            {
                digits.Add(character);
            }
            else if (character != '-' && !char.IsWhiteSpace(character))
            {
                return false;
            }
        }

        if (digits.Count != 10)
        {
            return false;
        }

        var checksum = 0;
        for (var index = 0; index < Weights.Length; index++)
        {
            checksum += (digits[index] - '0') * Weights[index];
        }

        if (checksum % 11 != digits[^1] - '0')
        {
            return false;
        }

        normalized = new string(digits.ToArray());
        return true;
    }
}
