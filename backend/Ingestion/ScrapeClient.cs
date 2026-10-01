using System.Net;

namespace CarAggregator.Api.Ingestion;

public sealed class ScrapeClient(HttpClient http)
{
    public static readonly string BrowserUserAgent =
        "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36";

    public static readonly string BotUserAgent =
        "Googlebot/2.1 (+http://www.google.com/bot.html)";

    public Task<string> GetBrowserHtmlAsync(string url, CancellationToken cancellationToken = default) =>
        GetHtmlAsync(url, BrowserUserAgent, extraHeaders: null, referer: null, cancellationToken);

    public Task<string> GetCarsHtmlAsync(string url, CancellationToken cancellationToken = default) =>
        GetHtmlAsync(
            url,
            BrowserUserAgent,
            extraHeaders: new Dictionary<string, string> { ["Accept-Language"] = "en-ZA,en;q=0.9" },
            referer: "https://www.cars.co.za/usedcars/",
            cancellationToken);

    public Task<string> GetBotHtmlAsync(string url, CancellationToken cancellationToken = default) =>
        GetHtmlAsync(url, BotUserAgent, extraHeaders: null, referer: null, cancellationToken);

    private async Task<string> GetHtmlAsync(
        string url,
        string userAgent,
        IReadOnlyDictionary<string, string>? extraHeaders,
        string? referer,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.TryAddWithoutValidation("User-Agent", userAgent);
        request.Headers.TryAddWithoutValidation("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8");
        if (!string.IsNullOrWhiteSpace(referer))
            request.Headers.TryAddWithoutValidation("Referer", referer);
        if (extraHeaders is not null)
        {
            foreach (var (key, value) in extraHeaders)
                request.Headers.TryAddWithoutValidation(key, value);
        }

        using var response = await http.SendAsync(request, cancellationToken);
        if (response.StatusCode is HttpStatusCode.Forbidden or HttpStatusCode.TooManyRequests)
            throw new HttpRequestException($"Blocked ({(int)response.StatusCode}) for {url}");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync(cancellationToken);
    }
}
