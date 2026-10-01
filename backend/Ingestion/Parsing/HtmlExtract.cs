using System.Text.RegularExpressions;

namespace CarAggregator.Api.Ingestion.Parsing;

internal static partial class HtmlExtract
{
    public static IEnumerable<string> JsonLdBlocks(string html)
    {
        foreach (Match match in JsonLdScript().Matches(html))
        {
            var json = match.Groups["json"].Value;
            if (!string.IsNullOrWhiteSpace(json))
                yield return json;
        }
    }

    public static string? NextDataJson(string html)
    {
        var match = NextDataScript().Match(html);
        return match.Success ? match.Groups["json"].Value : null;
    }

    [GeneratedRegex(
        "<script[^>]*type=[\"']application/ld\\+json[\"'][^>]*>(?<json>.*?)</script>",
        RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex JsonLdScript();

    [GeneratedRegex(
        "<script id=[\"']__NEXT_DATA__[\"'] type=[\"']application/json[\"']>(?<json>.*?)</script>",
        RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex NextDataScript();
}
