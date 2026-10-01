using System.Text.RegularExpressions;
using CarAggregator.Api.Services;

namespace CarAggregator.Api.Ingestion.Parsing;

internal static partial class NttSuzukiParser
{
    private const string SourceName = "Suzuki";
    private const string SourceWebsite = "https://www.nttsuzuki.co.za";

    public static IReadOnlyList<ScrapedListing> ParseListingPage(string html)
    {
        var results = new List<ScrapedListing>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (Match match in CardAnchor().Matches(html))
        {
            var url = match.Groups["url"].Value;
            var id = url.TrimEnd('/').Split('/')[^1];
            if (!seen.Add(id))
                continue;

            var start = Math.Max(0, match.Index - 200);
            var end = Math.Min(html.Length, match.Index + 2500);
            var window = html.Substring(start, end - start);

            var price = Normalise.Price(PriceHeading().Match(window).Groups["price"].Value);
            var title = TitleHeading().Match(window).Groups["title"].Value.Trim();
            var variant = VariantLine().Match(window).Groups["variant"].Value.Trim();
            var year = int.TryParse(YearBadge().Match(window).Value, out var parsedYear) ? parsedYear : (int?)null;
            var mileage = Normalise.Mileage(MileageBadge().Match(window).Value);
            var image = ImageSrc().Match(window).Groups["url"].Success ? ImageSrc().Match(window).Groups["url"].Value : null;

            var model = title.Replace("SUZUKI", "", StringComparison.OrdinalIgnoreCase).Trim();

            results.Add(new ScrapedListing(
                SourceName,
                SourceWebsite,
                id,
                url,
                "Suzuki",
                model,
                string.IsNullOrWhiteSpace(variant) ? null : variant,
                year,
                mileage,
                null,
                null,
                null,
                null,
                null,
                price,
                "NTT Suzuki",
                null,
                null,
                image));
        }

        return results;
    }

    [GeneratedRegex("href=\"(?<url>https://www\\.nttsuzuki\\.co\\.za/car-for-sale/[^\"]+)\"", RegexOptions.IgnoreCase)]
    private static partial Regex CardAnchor();

    [GeneratedRegex("<h2[^>]*>\\s*R\\s*(?<price>[\\d\\s]+)\\s*</h2>", RegexOptions.IgnoreCase)]
    private static partial Regex PriceHeading();

    [GeneratedRegex("text-2xl font-bold text-bp-text\">(?<title>[^<]+)</div>", RegexOptions.IgnoreCase)]
    private static partial Regex TitleHeading();

    [GeneratedRegex("text-bp-text-muted\">(?<variant>[^<]*)</div>", RegexOptions.IgnoreCase)]
    private static partial Regex VariantLine();

    [GeneratedRegex(">(?<year>20\\d{2}|19\\d{2})</span>", RegexOptions.IgnoreCase)]
    private static partial Regex YearBadge();

    [GeneratedRegex(">(?<mileage>[\\d\\s]+ km)</span>", RegexOptions.IgnoreCase)]
    private static partial Regex MileageBadge();

    [GeneratedRegex("src=\"(?<url>https://images\\.webeng\\.co/[^\"]+)\"", RegexOptions.IgnoreCase)]
    private static partial Regex ImageSrc();
}
