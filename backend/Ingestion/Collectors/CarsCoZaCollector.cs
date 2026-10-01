using CarAggregator.Api.Ingestion.Parsing;

namespace CarAggregator.Api.Ingestion.Collectors;

public sealed class CarsCoZaCollector : IListingCollector
{
    public string SourceName => "Cars.co.za";

    public async Task<IReadOnlyList<ScrapedListing>> CollectAsync(
        IngestionOptions options,
        ScrapeClient scrape,
        CancellationToken cancellationToken)
    {
        var paths = new[]
        {
            "https://www.cars.co.za/usedcars/",
            "https://www.cars.co.za/usedcars/Toyota/",
            "https://www.cars.co.za/usedcars/Hyundai/",
            "https://www.cars.co.za/usedcars/Suzuki/",
        };

        var results = new List<ScrapedListing>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var pages = Math.Max(1, options.MaxPagesPerSource);

        foreach (var path in paths)
        {
            for (var page = 1; page <= pages && results.Count < options.MaxListingsPerSource; page++)
            {
                var url = page == 1 ? path : $"{path}?P={page}";
                var html = await scrape.GetCarsHtmlAsync(url, cancellationToken);
                foreach (var listing in CarsCoZaParser.ParseSearchHtml(html))
                {
                    if (seen.Add(listing.SourceListingId))
                        results.Add(listing);
                    if (results.Count >= options.MaxListingsPerSource)
                        break;
                }

                await Task.Delay(options.RequestDelayMs, cancellationToken);
            }
        }

        return results;
    }
}
