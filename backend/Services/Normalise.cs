using System.Globalization;
using System.Text.RegularExpressions;

namespace CarAggregator.Api.Services;

public static partial class Normalise
{
    public static string? Transmission(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        var token = value.Trim().ToLowerInvariant();
        return token switch
        {
            "auto" or "at" or "automatic" or "a/t" or "cvt" => "Automatic",
            "manual" or "mt" or "m/t" => "Manual",
            _ => CultureInfo.InvariantCulture.TextInfo.ToTitleCase(token),
        };
    }

    public static string? Fuel(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        var token = value.Trim().ToLowerInvariant();
        return token switch
        {
            "petrol" or "gas" or "gasoline" => "Petrol",
            "diesel" => "Diesel",
            "hybrid" or "hev" => "Hybrid",
            "electric" or "ev" or "bev" => "Electric",
            _ => CultureInfo.InvariantCulture.TextInfo.ToTitleCase(token),
        };
    }

    public static decimal? Price(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        var digits = Digits().Replace(value, "");
        if (digits.Length == 0) return null;
        return decimal.Parse(digits, CultureInfo.InvariantCulture);
    }

    public static int? Mileage(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        var digits = Digits().Replace(value, "");
        if (digits.Length == 0) return null;
        return int.Parse(digits, CultureInfo.InvariantCulture);
    }

    public static string Text(string value) => value.Trim();

    [GeneratedRegex(@"[^\d]")]
    private static partial Regex Digits();
}
