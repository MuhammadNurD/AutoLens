using System.Text.RegularExpressions;
using CarAggregator.Api.Ingestion.Parsing;

namespace CarAggregator.Api.Ingestion.Collectors;

public sealed partial class WeBuyCarsCollector : IListingCollector
{
    public string SourceName => "We Buy Cars";

    public async Task<IReadOnlyList<ScrapedListing>> CollectAsync(
        IngestionOptions options,
        ScrapeClient scrape,
        CancellationToken cancellationToken)
    {
        var urls = new List<string>();
        var sitemapFiles = Math.Max(1, options.MaxWeBuyCarsSitemapFiles);
        for (var file = 1; file <= sitemapFiles; file++)
        {
            var xml = await scrape.GetBrowserHtmlAsync(
                $"https://www.webuycars.co.za/sitemap-listings/{file}.xml",
                cancellationToken);
            urls.AddRange(SitemapLoc().Matches(xml).Select(match => match.Groups["loc"].Value));
            await Task.Delay(options.RequestDelayMs, cancellationToken);
        }

        var results = new List<ScrapedListing>();
        foreach (var url in urls.Distinct(StringComparer.OrdinalIgnoreCase).Take(options.MaxListingsPerSource))
        {
            var html = await scrape.GetBotHtmlAsync(url, cancellationToken);
            var id = url.TrimEnd('/').Split('/')[^1];
            var listing = JsonLdVehicleParser.ParseVehiclePage(
                html,
                SourceName,
                "https://www.webuycars.co.za",
                id,
                url);
            if (listing is not null)
                results.Add(listing);
            await Task.Delay(options.RequestDelayMs, cancellationToken);
        }

        return results;
    }

    [GeneratedRegex("<loc>(?<loc>https://www\\.webuycars\\.co\\.za/car-for-sale/[^<]+)</loc>", RegexOptions.IgnoreCase)]
    private static partial Regex SitemapLoc();
}
