namespace CarAggregator.Api.Ingestion;

public sealed record ScrapedListing(
    string SourceName,
    string SourceWebsite,
    string SourceListingId,
    string SourceUrl,
    string Make,
    string Model,
    string? Variant,
    int? Year,
    int? Mileage,
    string? Fuel,
    string? Transmission,
    string? BodyType,
    string? Colour,
    string? Vin,
    decimal? Price,
    string? Dealer,
    string? Location,
    string? Description,
    string? ImageUrl);

public sealed record IngestionOptions
{
    public int MaxPagesPerSource { get; init; } = 3;
    public int MaxListingsPerSource { get; init; } = 150;
    public int RequestDelayMs { get; init; } = 400;
    public bool EnrichAutoTraderDetails { get; init; } = true;
    public int MaxWeBuyCarsSitemapFiles { get; init; } = 2;
}

public sealed record IngestionSourceResult(string SourceName, int Scraped, int Upserted, string? Error);

public sealed record IngestionRunResult(IReadOnlyList<IngestionSourceResult> Sources, int TotalUpserted);
