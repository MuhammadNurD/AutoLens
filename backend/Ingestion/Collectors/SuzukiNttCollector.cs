using CarAggregator.Api.Ingestion.Parsing;

namespace CarAggregator.Api.Ingestion.Collectors;

public sealed class SuzukiNttCollector : IListingCollector
{
    public string SourceName => "Suzuki";

    public async Task<IReadOnlyList<ScrapedListing>> CollectAsync(
        IngestionOptions options,
        ScrapeClient scrape,
        CancellationToken cancellationToken)
    {
        var html = await scrape.GetBrowserHtmlAsync(
            "https://www.nttsuzuki.co.za/used-cars-for-sale/",
            cancellationToken);
        return NttSuzukiParser.ParseListingPage(html).Take(options.MaxListingsPerSource).ToList();
    }
}
