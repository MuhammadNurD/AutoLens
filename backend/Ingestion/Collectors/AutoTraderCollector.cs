using CarAggregator.Api.Ingestion.Parsing;

namespace CarAggregator.Api.Ingestion.Collectors;

public sealed class AutoTraderCollector : IListingCollector
{
    public string SourceName => "AutoTrader";

    public async Task<IReadOnlyList<ScrapedListing>> CollectAsync(
        IngestionOptions options,
        ScrapeClient scrape,
        CancellationToken cancellationToken)
    {
        var brandPaths = new[]
        {
            "/cars-for-sale",
            "/cars-for-sale/toyota",
            "/cars-for-sale/hyundai",
            "/cars-for-sale/suzuki",
        };

        var links = new List<(string Path, string Id)>();
        var pages = Math.Max(1, options.MaxPagesPerSource);
        foreach (var brandPath in brandPaths)
        {
            for (var page = 1; page <= pages && links.Count < options.MaxListingsPerSource; page++)
            {
                var url = page == 1
                    ? $"https://www.autotrader.co.za{brandPath}"
                    : $"https://www.autotrader.co.za{brandPath}?pagenumber={page}";
                var html = await scrape.GetBrowserHtmlAsync(url, cancellationToken);
                links.AddRange(AutoTraderParser.ListingLinks(html));
                await Task.Delay(options.RequestDelayMs, cancellationToken);
            }
        }

        var distinct = links
            .DistinctBy(link => link.Id, StringComparer.OrdinalIgnoreCase)
            .Take(options.MaxListingsPerSource)
            .ToList();

        var results = new List<ScrapedListing>();
        foreach (var (path, id) in distinct)
        {
            if (!options.EnrichAutoTraderDetails)
            {
                results.Add(StubFromPath(path, id));
                continue;
            }

            var detailUrl = $"https://www.autotrader.co.za{path}";
            var detailHtml = await scrape.GetBrowserHtmlAsync(detailUrl, cancellationToken);
            var listing = AutoTraderParser.ParseDetailHtml(detailHtml, path, id);
            if (listing is not null)
                results.Add(listing);
            await Task.Delay(options.RequestDelayMs, cancellationToken);
        }

        return results;
    }

    private static ScrapedListing StubFromPath(string path, string id)
    {
        var segments = path.Trim('/').Split('/');
        var make = segments.Length > 2 ? segments[2] : "Unknown";
        var model = segments.Length > 3 ? segments[3] : "";
        var variant = segments.Length > 4 ? segments[4] : null;
        return new ScrapedListing(
            "AutoTrader",
            "https://www.autotrader.co.za",
            id,
            $"https://www.autotrader.co.za{path}",
            make,
            model,
            variant,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            null);
    }
}
