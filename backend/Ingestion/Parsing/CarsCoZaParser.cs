using System.Text.Json;
using CarAggregator.Api.Services;

namespace CarAggregator.Api.Ingestion.Parsing;

internal static class CarsCoZaParser
{
    private const string SourceName = "Cars.co.za";
    private const string SourceWebsite = "https://www.cars.co.za";

    public static IReadOnlyList<ScrapedListing> ParseSearchHtml(string html)
    {
        var json = HtmlExtract.NextDataJson(html);
        if (string.IsNullOrWhiteSpace(json))
            return [];

        try
        {
            using var doc = JsonDocument.Parse(json);
            return ExtractVehicles(doc.RootElement);
        }
        catch (JsonException)
        {
            return [];
        }
    }

    private static List<ScrapedListing> ExtractVehicles(JsonElement root)
    {
        var results = new List<ScrapedListing>();
        Walk(root, results);
        return results;
    }

    private static void Walk(JsonElement node, List<ScrapedListing> results)
    {
        if (node.ValueKind == JsonValueKind.Object)
        {
            if (node.TryGetProperty("type", out var type) && type.GetString() == "vehicle"
                && node.TryGetProperty("id", out var idNode)
                && node.TryGetProperty("attributes", out var attributes))
            {
                var listing = MapVehicle(idNode.GetString() ?? "", attributes);
                if (listing is not null)
                    results.Add(listing);
            }

            foreach (var property in node.EnumerateObject())
                Walk(property.Value, results);
        }
        else if (node.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in node.EnumerateArray())
                Walk(item, results);
        }
    }

    private static ScrapedListing? MapVehicle(string id, JsonElement attributes)
    {
        if (string.IsNullOrWhiteSpace(id))
            return null;

        var make = attributes.GetPropertyString("make") ?? "Unknown";
        var model = attributes.GetPropertyString("model") ?? "";
        var url = attributes.GetPropertyString("website_url")
            ?? $"{SourceWebsite}/for-sale/used/{id}/";

        return new ScrapedListing(
            SourceName,
            SourceWebsite,
            id,
            url,
            make,
            model,
            attributes.GetPropertyString("variant"),
            attributes.GetPropertyInt("year"),
            Normalise.Mileage(attributes.GetPropertyString("mileage")),
            Normalise.Fuel(attributes.GetPropertyString("fuel_type")),
            Normalise.Transmission(attributes.GetPropertyString("transmission")),
            attributes.GetPropertyString("body_type"),
            attributes.GetPropertyString("colour"),
            null,
            attributes.GetPropertyDecimal("price"),
            attributes.GetPropertyString("agent_name"),
            attributes.GetPropertyString("agent_locality") ?? attributes.GetPropertyString("province"),
            attributes.GetPropertyString("description"),
            attributes.GetPropertyString("image") is null
                ? null
                : $"https://img-ik.cars.co.za/carsimages/{id}/1.jpg");
    }

    private static string? GetPropertyString(this JsonElement node, string name) =>
        node.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

    private static int? GetPropertyInt(this JsonElement node, string name) =>
        node.TryGetProperty(name, out var value) && value.TryGetInt32(out var parsed) ? parsed : null;

    private static decimal? GetPropertyDecimal(this JsonElement node, string name) =>
        node.TryGetProperty(name, out var value) && value.TryGetDecimal(out var parsed) ? parsed : null;
}
