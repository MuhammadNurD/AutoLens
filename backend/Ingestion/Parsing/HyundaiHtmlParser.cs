using System.Text.RegularExpressions;
using CarAggregator.Api.Services;

namespace CarAggregator.Api.Ingestion.Parsing;

internal static partial class HyundaiHtmlParser
{
    private const string SourceName = "Hyundai";
    private const string SourceWebsite = "https://www.hyundai.co.za";

    public static IReadOnlyList<ScrapedListing> ParseBrowseHtml(string html, string pageUrl)
    {
        var results = new List<ScrapedListing>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var dealer = DealerFromUrl(pageUrl);

        foreach (Match stockMatch in StockAsset().Matches(html))
        {
            var stockId = stockMatch.Groups["stock"].Value;
            var start = Math.Max(0, stockMatch.Index - 2000);
            var length = Math.Min(html.Length - start, 4000);
            var window = html.Substring(start, length);

            var title = AltTitle().Match(window).Groups["title"].Value.Trim();
            if (string.IsNullOrWhiteSpace(title))
                continue;

            var listingId = DetailLink().Match(window).Groups["id"].Success
                ? DetailLink().Match(window).Groups["id"].Value
                : stockId;
            if (!seen.Add(listingId))
                continue;

            var year = int.TryParse(YearToken().Match(title).Value, out var parsedYear) ? parsedYear : (int?)null;
            var mileage = Normalise.Mileage(MileageToken().Match(window).Value);
            var price = Normalise.Price(PriceToken().Match(window).Value);
            var image = ImageUrl().Match(window).Groups["url"].Success
                ? ImageUrl().Match(window).Groups["url"].Value
                : null;

            var titleWithoutYear = YearToken().Replace(title, "").Trim();
            var parts = titleWithoutYear.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var make = parts.Length > 0 ? parts[0] : "Hyundai";
            var model = parts.Length > 1 ? string.Join(' ', parts.Skip(1).TakeWhile(p => !p.Equals("image", StringComparison.OrdinalIgnoreCase))) : "";

            var url = DetailLink().Match(window).Success
                ? $"{SourceWebsite}/pre-owned-vehicles/details/{listingId}"
                : $"{SourceWebsite}/pre-owned-vehicles/{stockId}/asset";

            results.Add(new ScrapedListing(
                SourceName,
                SourceWebsite,
                listingId,
                url,
                make,
                model,
                null,
                year,
                mileage,
                null,
                null,
                null,
                null,
                null,
                price,
                dealer,
                null,
                null,
                image));
        }

        return results;
    }

    private static string DealerFromUrl(string pageUrl)
    {
        var match = DealerSegment().Match(pageUrl);
        if (!match.Success)
            return "Hyundai South Africa";
        var slug = match.Groups["dealer"].Value.Replace("-", " ");
        return $"Hyundai {CultureTitle(slug)}";
    }

    private static string CultureTitle(string value) =>
        string.Join(' ', value.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(word => char.ToUpperInvariant(word[0]) + word[1..]));

    [GeneratedRegex("/dealers/(?<dealer>[a-z0-9-]+)/pre-owned", RegexOptions.IgnoreCase)]
    private static partial Regex DealerSegment();

    [GeneratedRegex("pre-owned-vehicles/(?<stock>[a-z0-9]+)/asset", RegexOptions.IgnoreCase)]
    private static partial Regex StockAsset();

    [GeneratedRegex("alt=\"(?<title>\\d{4}\\sHyundai[^\"]+)\"", RegexOptions.IgnoreCase)]
    private static partial Regex AltTitle();

    [GeneratedRegex("pre-owned-vehicles/details/(?<id>\\d+)", RegexOptions.IgnoreCase)]
    private static partial Regex DetailLink();

    [GeneratedRegex("\\b(19|20)\\d{2}\\b")]
    private static partial Regex YearToken();

    [GeneratedRegex("(?<mileage>\\d[\\d\\s]{1,8})\\s*km", RegexOptions.IgnoreCase)]
    private static partial Regex MileageToken();

    [GeneratedRegex("R\\s*(?<price>[\\d\\s]{4,})")]
    private static partial Regex PriceToken();

    [GeneratedRegex("src=\"(?<url>https://cdn1\\.hyundai\\.co\\.za/images/vehicles/pre-owned-vehicles/[^\"]+)\"", RegexOptions.IgnoreCase)]
    private static partial Regex ImageUrl();
}
