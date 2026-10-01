using System.Net;
using System.Text.RegularExpressions;
using CarAggregator.Api.Services;

namespace CarAggregator.Api.Ingestion.Parsing;

internal static partial class AutoTraderParser
{
    private const string SourceName = "AutoTrader";
    private const string SourceWebsite = "https://www.autotrader.co.za";

    public static IReadOnlyList<(string Path, string Id)> ListingLinks(string html)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var results = new List<(string, string)>();
        foreach (Match match in ListingHref().Matches(html))
        {
            var path = match.Groups["path"].Value;
            var id = match.Groups["id"].Value;
            if (seen.Add(id))
                results.Add((path, id));
        }

        return results;
    }

    public static ScrapedListing? ParseDetailHtml(string html, string path, string id)
    {
        var fromJson = JsonLdVehicleParser.ParseVehiclePage(
            html,
            SourceName,
            SourceWebsite,
            id,
            $"{SourceWebsite}{path}");
        if (fromJson is not null)
            return fromJson;

        var segments = path.Trim('/').Split('/');
        if (segments.Length < 5)
            return null;

        var make = TitleCase(segments[2]);
        var model = TitleCase(segments[3].Replace("-", " "));
        var variant = TitleCase(segments[4].Replace("-", " "));
        var description = MetaContent().Match(html).Groups["content"].Value;
        var price = Normalise.Price(description);

        return new ScrapedListing(
            SourceName,
            SourceWebsite,
            id,
            $"{SourceWebsite}{path}",
            make,
            model,
            variant,
            ParseYear(description),
            null,
            null,
            null,
            null,
            null,
            null,
            price,
            null,
            null,
            WebUtility.HtmlDecode(description),
            null);
    }

    private static int? ParseYear(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return null;
        var match = YearPattern().Match(text);
        return match.Success && int.TryParse(match.Value, out var year) ? year : null;
    }

    private static string TitleCase(string value) =>
        string.Join(' ', value.Split('-', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(word => char.ToUpperInvariant(word[0]) + word[1..]));

    [GeneratedRegex("href=\"(?<path>/car-for-sale/[^\"/]+/[^\"/]+/[^\"/]+/(?<id>\\d+))\"", RegexOptions.IgnoreCase)]
    private static partial Regex ListingHref();

    [GeneratedRegex("<meta name=\"description\" content=\"(?<content>[^\"]+)\"", RegexOptions.IgnoreCase)]
    private static partial Regex MetaContent();

    [GeneratedRegex("\\b(19|20)\\d{2}\\b")]
    private static partial Regex YearPattern();
}
