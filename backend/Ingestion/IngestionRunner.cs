using CarAggregator.Api.Ingestion.Collectors;
using Microsoft.Extensions.Options;

namespace CarAggregator.Api.Ingestion;

public sealed class IngestionRunner(
    IEnumerable<IListingCollector> collectors,
    ListingIngestionService ingestion,
    ScrapeClient scrape,
    IOptions<IngestionOptions> options,
    ILogger<IngestionRunner> logger)
{
    public async Task<IngestionRunResult> RunAsync(CancellationToken cancellationToken = default)
    {
        var settings = options.Value;
        var sourceResults = new List<IngestionSourceResult>();
        var total = 0;

        foreach (var collector in collectors)
        {
            try
            {
                logger.LogInformation("Collecting listings from {Source}", collector.SourceName);
                var scraped = await collector.CollectAsync(settings, scrape, cancellationToken);
                var upserted = await ingestion.UpsertAsync(scraped, cancellationToken);
                total += upserted;
                sourceResults.Add(new IngestionSourceResult(collector.SourceName, scraped.Count, upserted, null));
                logger.LogInformation(
                    "Finished {Source}: scraped {Scraped}, upserted {Upserted}",
                    collector.SourceName,
                    scraped.Count,
                    upserted);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Collector {Source} failed", collector.SourceName);
                sourceResults.Add(new IngestionSourceResult(collector.SourceName, 0, 0, ex.Message));
            }
        }

        return new IngestionRunResult(sourceResults, total);
    }
}

public static class IngestionServiceCollectionExtensions
{
    public static IServiceCollection AddListingIngestion(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<IngestionOptions>(configuration.GetSection("Ingestion"));
        services.AddHttpClient<ScrapeClient>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(90);
        });
        services.AddScoped<ListingIngestionService>();
        services.AddScoped<IngestionRunner>();
        services.AddScoped<IListingCollector, AutoTraderCollector>();
        services.AddScoped<IListingCollector, CarsCoZaCollector>();
        services.AddScoped<IListingCollector, WeBuyCarsCollector>();
        services.AddScoped<IListingCollector, ToyotaAutomarkCollector>();
        services.AddScoped<IListingCollector, HyundaiCollector>();
        services.AddScoped<IListingCollector, SuzukiNttCollector>();
        return services;
    }
}
