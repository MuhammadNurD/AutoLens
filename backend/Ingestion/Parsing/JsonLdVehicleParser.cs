using System.Text.Json;
using CarAggregator.Api.Services;

namespace CarAggregator.Api.Ingestion.Parsing;

internal static class JsonLdVehicleParser
{
    public static IReadOnlyList<ScrapedListing> ParseOfferCatalog(
        string html,
        string sourceName,
        string sourceWebsite,
        Func<ScrapedListing, bool>? filter = null)
    {
        var results = new List<ScrapedListing>();
        foreach (var block in HtmlExtract.JsonLdBlocks(html))
        {
            try
            {
                using var doc = JsonDocument.Parse(block);
                ParseNode(doc.RootElement, sourceName, sourceWebsite, filter, results);
            }
            catch (JsonException)
            {
                // Ignore malformed blocks from third-party pages.
            }
        }

        return results.DistinctBy(item => item.SourceListingId).ToList();
    }

    public static ScrapedListing? ParseVehiclePage(
        string html,
        string sourceName,
        string sourceWebsite,
        string fallbackListingId,
        string fallbackUrl)
    {
        foreach (var block in HtmlExtract.JsonLdBlocks(html))
        {
            try
            {
                using var doc = JsonDocument.Parse(block);
                var listing = FindProductVehicle(doc.RootElement, sourceName, sourceWebsite, fallbackListingId, fallbackUrl);
                if (listing is not null)
                    return listing;
            }
            catch (JsonException)
            {
            }
        }

        return null;
    }

    private static void ParseNode(
        JsonElement node,
        string sourceName,
        string sourceWebsite,
        Func<ScrapedListing, bool>? filter,
        List<ScrapedListing> results)
    {
        switch (node.ValueKind)
        {
            case JsonValueKind.Object:
                if (node.TryGetProperty("@graph", out var graph) && graph.ValueKind == JsonValueKind.Array)
                {
                    foreach (var item in graph.EnumerateArray())
                        ParseNode(item, sourceName, sourceWebsite, filter, results);
                    return;
                }

                if (IsType(node, "OfferCatalog") && node.TryGetProperty("itemListElement", out var offers))
                {
                    foreach (var offer in offers.EnumerateArray())
                    {
                        var listing = MapOffer(offer, sourceName, sourceWebsite);
                        if (listing is not null && (filter is null || filter(listing)))
                            results.Add(listing);
                    }
                }

                if (IsType(node, "Offer"))
                {
                    var listing = MapOffer(node, sourceName, sourceWebsite);
                    if (listing is not null && (filter is null || filter(listing)))
                        results.Add(listing);
                }

                foreach (var property in node.EnumerateObject())
                    ParseNode(property.Value, sourceName, sourceWebsite, filter, results);
                break;
            case JsonValueKind.Array:
                foreach (var item in node.EnumerateArray())
                    ParseNode(item, sourceName, sourceWebsite, filter, results);
                break;
        }
    }

    private static ScrapedListing? FindProductVehicle(
        JsonElement node,
        string sourceName,
        string sourceWebsite,
        string fallbackListingId,
        string fallbackUrl)
    {
        if (node.ValueKind == JsonValueKind.Object)
        {
            if (node.TryGetProperty("@graph", out var graph) && graph.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in graph.EnumerateArray())
                {
                    var found = FindProductVehicle(item, sourceName, sourceWebsite, fallbackListingId, fallbackUrl);
                    if (found is not null)
                        return found;
                }
            }

            if (IsProductOrVehicle(node))
                return MapProduct(node, sourceName, sourceWebsite, fallbackListingId, fallbackUrl);

            foreach (var property in node.EnumerateObject())
            {
                var found = FindProductVehicle(property.Value, sourceName, sourceWebsite, fallbackListingId, fallbackUrl);
                if (found is not null)
                    return found;
            }
        }
        else if (node.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in node.EnumerateArray())
            {
                var found = FindProductVehicle(item, sourceName, sourceWebsite, fallbackListingId, fallbackUrl);
                if (found is not null)
                    return found;
            }
        }

        return null;
    }

    private static ScrapedListing? MapOffer(JsonElement offer, string sourceName, string sourceWebsite)
    {
        var url = GetString(offer, "url");
        if (string.IsNullOrWhiteSpace(url))
            return null;

        var id = ListingIdFromUrl(url);
        if (string.IsNullOrWhiteSpace(id))
            return null;

        var price = Normalise.Price(GetString(offer, "price"));
        JsonElement car = offer;
        if (offer.TryGetProperty("itemOffered", out var itemOffered))
            car = itemOffered;

        return MapCar(car, sourceName, sourceWebsite, id, url, price, GetString(offer, "description"));
    }

    private static ScrapedListing? MapProduct(
        JsonElement node,
        string sourceName,
        string sourceWebsite,
        string fallbackListingId,
        string fallbackUrl)
    {
        var url = GetString(node, "url") ?? fallbackUrl;
        var id = GetString(node, "sku") ?? ListingIdFromUrl(url) ?? fallbackListingId;
        decimal? price = null;
        string? dealer = null;
        if (node.TryGetProperty("offers", out var offersNode))
        {
            price = offersNode.ValueKind == JsonValueKind.Array
                ? Normalise.Price(GetString(offersNode[0], "price"))
                : Normalise.Price(GetString(offersNode, "price"));
            dealer = GetString(offersNode, "seller", "name");
        }

        var images = node.TryGetProperty("image", out var imageNode)
            ? imageNode.ValueKind == JsonValueKind.Array ? GetString(imageNode[0]) : GetString(imageNode)
            : null;

        return MapCar(
            node,
            sourceName,
            sourceWebsite,
            id,
            url,
            price,
            GetString(node, "description"),
            dealer,
            images);
    }

    private static ScrapedListing MapCar(
        JsonElement car,
        string sourceName,
        string sourceWebsite,
        string listingId,
        string url,
        decimal? price,
        string? description,
        string? dealer = null,
        string? image = null)
    {
        var make = ReadBrand(car) ?? SplitMake(GetString(car, "name"));
        var model = GetString(car, "model") ?? "";
        var year = ParseYear(car);
        var mileage = ParseMileage(car);
        var name = GetString(car, "name");
        var variant = InferVariant(name, make, model);

        return new ScrapedListing(
            sourceName,
            sourceWebsite,
            TruncateId(listingId),
            url,
            make ?? "Unknown",
            model,
            variant,
            year,
            mileage,
            Normalise.Fuel(GetString(car, "fuelType")),
            Normalise.Transmission(GetString(car, "vehicleTransmission")),
            GetString(car, "bodyType"),
            GetString(car, "color"),
            null,
            price,
            dealer,
            null,
            description,
            image);
    }

    private static bool IsType(JsonElement node, string typeName)
    {
        if (!node.TryGetProperty("@type", out var type))
            return false;
        if (type.ValueKind == JsonValueKind.String)
            return type.GetString()?.Contains(typeName, StringComparison.OrdinalIgnoreCase) == true;
        if (type.ValueKind == JsonValueKind.Array)
            return type.EnumerateArray().Any(t => t.GetString()?.Contains(typeName, StringComparison.OrdinalIgnoreCase) == true);
        return false;
    }

    private static bool IsProductOrVehicle(JsonElement node)
    {
        if (!node.TryGetProperty("@type", out var type))
            return false;
        static bool Match(string? value) =>
            value?.Contains("Product", StringComparison.OrdinalIgnoreCase) == true
            || value?.Contains("Vehicle", StringComparison.OrdinalIgnoreCase) == true
            || value?.Contains("Car", StringComparison.OrdinalIgnoreCase) == true;

        return type.ValueKind switch
        {
            JsonValueKind.String => Match(type.GetString()),
            JsonValueKind.Array => type.EnumerateArray().Any(t => Match(t.GetString())),
            _ => false,
        };
    }

    private static int? ParseYear(JsonElement car)
    {
        if (car.TryGetProperty("vehicleModelDate", out var modelDate) && modelDate.TryGetInt32(out var year))
            return year;
        if (car.TryGetProperty("productionDate", out var production))
        {
            var text = production.GetString();
            if (int.TryParse(text?[..4], out var parsed))
                return parsed;
        }
        if (car.TryGetProperty("modelDate", out var modelDateText))
        {
            var text = modelDateText.GetString();
            if (int.TryParse(text?[..4], out var parsed))
                return parsed;
        }

        return null;
    }

    private static int? ParseMileage(JsonElement car)
    {
        if (car.TryGetProperty("mileageFromOdometer", out var mileageNode))
        {
            if (mileageNode.ValueKind == JsonValueKind.Object && mileageNode.TryGetProperty("value", out var value))
                return Normalise.Mileage(value.GetRawText());
            return Normalise.Mileage(mileageNode.GetRawText());
        }

        return Normalise.Mileage(GetString(car, "mileageFromOdometer"));
    }

    private static string? ReadBrand(JsonElement car)
    {
        if (!car.TryGetProperty("brand", out var brand))
            return null;
        return brand.ValueKind switch
        {
            JsonValueKind.String => brand.GetString(),
            JsonValueKind.Object => GetString(brand, "name"),
            _ => null,
        };
    }

    private static string? GetString(JsonElement node, params string[] path)
    {
        var current = node;
        foreach (var segment in path)
        {
            if (current.ValueKind != JsonValueKind.Object || !current.TryGetProperty(segment, out current))
                return null;
        }

        return current.ValueKind switch
        {
            JsonValueKind.String => current.GetString(),
            JsonValueKind.Number => current.GetRawText(),
            _ => null,
        };
    }

    private static string? SplitMake(string? title)
    {
        if (string.IsNullOrWhiteSpace(title))
            return null;
        var parts = title.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length > 1 ? parts[1] : parts[0];
    }

    private static string? InferVariant(string? title, string? make, string? model)
    {
        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(make) || string.IsNullOrWhiteSpace(model))
            return null;
        var trimmed = title.Replace(make, "", StringComparison.OrdinalIgnoreCase)
            .Replace(model, "", StringComparison.OrdinalIgnoreCase)
            .Trim();
        return string.IsNullOrWhiteSpace(trimmed) ? null : trimmed;
    }

    private static string? ListingIdFromUrl(string url)
    {
        var segments = url.TrimEnd('/').Split('/');
        return segments.Length == 0 ? null : segments[^1].Split('-')[0];
    }

    private static string TruncateId(string id) =>
        id.Length <= 120 ? id : id[..120];
}
