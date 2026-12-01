using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace CB_Skool.Services;

public static partial class PhoneNumbers
{
    [GeneratedRegex(@"^20(10|11|12|15)\d{8}$")]
    private static partial Regex EgyptMobile();

    /// <summary>
    /// Cleans an Egyptian mobile number to the stored +20 format, for example +201012345678.
    /// Accepts 01012345678, 201012345678, +201012345678, 00201012345678 and Arabic-Indic digits.
    /// Returns null when the number is not a valid Egyptian mobile number.
    /// </summary>
    public static string? Normalize(string? input)
    {
        if (string.IsNullOrWhiteSpace(input)) return null;

        var sb = new StringBuilder();
        foreach (var c in input)
        {
            var v = CharUnicodeInfo.GetDecimalDigitValue(c);
            if (v >= 0) sb.Append((char)('0' + v));
        }
        var d = sb.ToString();

        if (d.StartsWith("0020")) d = d[2..];                 // 00201...
        else if (d.StartsWith('0') && d.Length == 11) d = "20" + d[1..]; // 01...
        else if (d.StartsWith('1') && d.Length == 10) d = "20" + d;      // 1...

        return EgyptMobile().IsMatch(d) ? "+" + d : null;
    }
}
