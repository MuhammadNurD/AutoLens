namespace CarAggregator.Api.Ingestion;

public interface IListingCollector
{
    string SourceName { get; }

    Task<IReadOnlyList<ScrapedListing>> CollectAsync(
        IngestionOptions options,
        ScrapeClient scrape,
        CancellationToken cancellationToken);
}
