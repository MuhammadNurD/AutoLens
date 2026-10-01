using CarAggregator.Api.Ingestion.Parsing;

namespace CarAggregator.Api.Ingestion.Collectors;

public sealed class HyundaiCollector : IListingCollector
{
    public string SourceName => "Hyundai";

    private static readonly string[] BrowseUrls =
    [
        "https://www.hyundai.co.za/pre-owned-vehicles/browse/",
        "https://www.hyundai.co.za/dealers/hyundai-cape-town/pre-owned-vehicles/browse",
        "https://www.hyundai.co.za/dealers/hyundai-northcliff/pre-owned-vehicles/browse",
        "https://www.hyundai.co.za/dealers/hyundai-jabulani-mall/pre-owned-vehicles/browse",
        "https://www.hyundai.co.za/dealers/hyundai-menlyn/pre-owned-vehicles/browse",
        "https://www.hyundai.co.za/dealers/hyundai-durban/pre-owned-vehicles/browse",
    ];

    public async Task<IReadOnlyList<ScrapedListing>> CollectAsync(
        IngestionOptions options,
        ScrapeClient scrape,
        CancellationToken cancellationToken)
    {
        var results = new List<ScrapedListing>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var url in BrowseUrls)
        {
            var html = await scrape.GetBrowserHtmlAsync(url, cancellationToken);
            foreach (var listing in HyundaiHtmlParser.ParseBrowseHtml(html, url))
            {
                if (seen.Add(listing.SourceListingId))
                    results.Add(listing);
            }

            if (results.Count >= options.MaxListingsPerSource)
                break;
            await Task.Delay(options.RequestDelayMs, cancellationToken);
        }

        return results.Take(options.MaxListingsPerSource).ToList();
    }
}
