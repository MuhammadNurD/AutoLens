using CarAggregator.Api.Ingestion.Parsing;

namespace CarAggregator.Api.Ingestion.Collectors;

public sealed class ToyotaAutomarkCollector : IListingCollector
{
    public string SourceName => "Toyota";

    private static readonly string[] CategoryPaths =
    [
        "https://www.automark.co.za/find-a-vehicle/",
        "https://www.automark.co.za/find-a-vehicle/suv/",
        "https://www.automark.co.za/find-a-vehicle/sedan/",
        "https://www.automark.co.za/find-a-vehicle/hatch/",
        "https://www.automark.co.za/find-a-vehicle/bakkie/",
    ];

    public async Task<IReadOnlyList<ScrapedListing>> CollectAsync(
        IngestionOptions options,
        ScrapeClient scrape,
        CancellationToken cancellationToken)
    {
        var results = new List<ScrapedListing>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var url in CategoryPaths)
        {
            var html = await scrape.GetBrowserHtmlAsync(url, cancellationToken);
            foreach (var listing in JsonLdVehicleParser.ParseOfferCatalog(
                         html,
                         SourceName,
                         "https://www.automark.co.za",
                         item => item.Make.Equals("Toyota", StringComparison.OrdinalIgnoreCase)))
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
