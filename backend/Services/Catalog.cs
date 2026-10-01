using CarAggregator.Api.Models;

namespace CarAggregator.Api.Services;

public record VehicleQuery(
    string? Make,
    string? Model,
    string? Variant,
    decimal? MinPrice,
    decimal? MaxPrice,
    int? MinYear,
    int? MaxYear,
    int? MaxMileage,
    string? Fuel,
    string? Transmission,
    string? BodyType,
    string? Location,
    string? Source,
    string? Dealer,
    string Sort,
    int Page,
    int PageSize);

public record PricePointDto(decimal Price, DateTimeOffset RecordedAt);

public record ListingDto(
    Guid Id,
    string Source,
    string? SourceUrl,
    string? Dealer,
    string? Location,
    decimal? Price,
    decimal? PreviousPrice,
    int? Mileage,
    DateTimeOffset? FirstObserved,
    string? Description,
    string? ImageUrl,
    IReadOnlyList<PricePointDto> PriceHistory);

public record MarketDto(
    int SampleSize,
    decimal Median,
    decimal Average,
    decimal Minimum,
    decimal Maximum,
    decimal Difference,
    decimal DifferencePercent,
    string Summary);

public record VehicleCardDto(
    Guid Id,
    string Make,
    string Model,
    string? Variant,
    int? Year,
    int? Mileage,
    string? FuelType,
    string? Transmission,
    string? BodyType,
    string? Colour,
    decimal? Price,
    decimal? PreviousPrice,
    string? Location,
    string? Dealer,
    string? Source,
    string? ImageUrl,
    int SourceCount,
    DateTimeOffset? FirstObserved,
    decimal? PriceReduction,
    MarketDto? Market);

public record VehicleDetailDto(
    Guid Id,
    string Make,
    string Model,
    string? Variant,
    int? Year,
    int? Mileage,
    string? FuelType,
    string? Transmission,
    string? BodyType,
    string? DriveType,
    string? Colour,
    string? Condition,
    decimal? Price,
    string? ImageUrl,
    DateTimeOffset? FirstObserved,
    MarketDto? Market,
    ListingDto Primary,
    IReadOnlyList<ListingDto> Listings,
    IReadOnlyList<VehicleCardDto> Comparables);

public record SearchResultDto(
    int Total,
    int Page,
    int PageSize,
    IReadOnlyList<VehicleCardDto> Items);

public record FacetsDto(
    IReadOnlyList<string> Makes,
    IReadOnlyList<string> Models,
    IReadOnlyList<string> Fuels,
    IReadOnlyList<string> Transmissions,
    IReadOnlyList<string> BodyTypes,
    IReadOnlyList<string> Locations,
    IReadOnlyList<string> Sources);

public static class Catalog
{
    public static SearchResultDto Search(IReadOnlyList<Vehicle> vehicles, VehicleQuery query)
    {
        var cards = vehicles
            .Select(vehicle => ToCard(vehicle, vehicles))
            .Where(card => card.Price is not null)
            .Where(card => Matches(card, query))
            .ToList();

        cards.Sort((left, right) => Compare(left, right, query.Sort));

        var page = Math.Max(1, query.Page);
        var size = Math.Clamp(query.PageSize, 1, 48);
        var items = cards.Skip((page - 1) * size).Take(size).ToList();
        return new SearchResultDto(cards.Count, page, size, items);
    }

    public static VehicleDetailDto? Detail(IReadOnlyList<Vehicle> vehicles, Guid id)
    {
        var vehicle = vehicles.FirstOrDefault(item => item.Id == id);
        if (vehicle is null) return null;

        var listings = vehicle.Listings
            .Where(listing => listing.IsActive)
            .OrderBy(listing => listing.Price)
            .Select(ToListing)
            .ToList();
        if (listings.Count == 0) return null;

        var primary = listings[0];
        var comparables = vehicles
            .Where(other => MarketAnalysis.IsComparable(vehicle, other))
            .Select(other => ToCard(other, vehicles))
            .Where(card => card.Price is not null)
            .OrderBy(card => card.Price)
            .Take(6)
            .ToList();

        return new VehicleDetailDto(
            vehicle.Id,
            vehicle.Make,
            vehicle.Model,
            vehicle.Variant,
            vehicle.Year,
            vehicle.Mileage,
            vehicle.FuelType,
            vehicle.Transmission,
            vehicle.BodyType,
            vehicle.DriveType,
            vehicle.Colour,
            vehicle.Condition,
            primary.Price,
            primary.ImageUrl ?? listings.Select(listing => listing.ImageUrl).FirstOrDefault(url => url is not null),
            listings.Min(listing => listing.FirstObserved),
            ToMarket(vehicle, vehicles),
            primary,
            listings,
            comparables);
    }

    public static IReadOnlyList<VehicleDetailDto> Compare(IReadOnlyList<Vehicle> vehicles, IReadOnlyList<Guid> ids)
    {
        return ids
            .Distinct()
            .Take(3)
            .Select(id => Detail(vehicles, id))
            .Where(detail => detail is not null)
            .Cast<VehicleDetailDto>()
            .ToList();
    }

    public static FacetsDto Facets(IReadOnlyList<Vehicle> vehicles)
    {
        string[] Field(Func<Vehicle, string?> pick) => vehicles
            .Select(pick)
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Select(value => value!)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(value => value)
            .ToArray();

        return new FacetsDto(
            Field(vehicle => vehicle.Make),
            Field(vehicle => vehicle.Model),
            Field(vehicle => vehicle.FuelType),
            Field(vehicle => vehicle.Transmission),
            Field(vehicle => vehicle.BodyType),
            vehicles.SelectMany(vehicle => vehicle.Listings).Select(listing => listing.Location).Where(value => value is not null).Distinct()!.OrderBy(value => value).Cast<string>().ToArray(),
            vehicles.SelectMany(vehicle => vehicle.Listings).Select(listing => listing.Source.Name).Distinct().OrderBy(value => value).ToArray());
    }

    private static bool Matches(VehicleCardDto card, VehicleQuery query)
    {
        if (!Contains(card.Make, query.Make)) return false;
        if (!Contains(card.Model, query.Model)) return false;
        if (!Contains(card.Variant, query.Variant)) return false;
        if (query.MinPrice is not null && (card.Price is null || card.Price < query.MinPrice)) return false;
        if (query.MaxPrice is not null && (card.Price is null || card.Price > query.MaxPrice)) return false;
        if (query.MinYear is not null && (card.Year is null || card.Year < query.MinYear)) return false;
        if (query.MaxYear is not null && (card.Year is null || card.Year > query.MaxYear)) return false;
        if (query.MaxMileage is not null && (card.Mileage is null || card.Mileage > query.MaxMileage)) return false;
        if (!EqualsFold(card.FuelType, query.Fuel)) return false;
        if (!EqualsFold(card.Transmission, query.Transmission)) return false;
        if (!EqualsFold(card.BodyType, query.BodyType)) return false;
        if (!string.IsNullOrWhiteSpace(query.Location) && (card.Location is null || !card.Location.Contains(query.Location.Trim(), StringComparison.OrdinalIgnoreCase)))
            return false;
        if (!string.IsNullOrWhiteSpace(query.Source) && !string.Equals(card.Source, query.Source.Trim(), StringComparison.OrdinalIgnoreCase))
            return false;
        if (!string.IsNullOrWhiteSpace(query.Dealer) && (card.Dealer is null || !card.Dealer.Contains(query.Dealer.Trim(), StringComparison.OrdinalIgnoreCase)))
            return false;
        return true;
    }

    private static int Compare(VehicleCardDto left, VehicleCardDto right, string sort)
    {
        int By(decimal? a, decimal? b) => Nullable.Compare(a, b);
        return sort switch
        {
            "price-asc" => By(left.Price, right.Price),
            "price-desc" => By(right.Price, left.Price),
            "mileage-asc" => Nullable.Compare(left.Mileage, right.Mileage),
            "newest" => Nullable.Compare(right.Year, left.Year),
            "updated" => Nullable.Compare(right.FirstObserved, left.FirstObserved),
            "reduction" => By(right.PriceReduction, left.PriceReduction),
            "median" => Distance(left).CompareTo(Distance(right)),
            _ => Nullable.Compare(right.Year, left.Year),
        };
    }

    private static decimal Distance(VehicleCardDto card)
    {
        if (card.Market is null || card.Price is null) return decimal.MaxValue;
        return Math.Abs(card.Market.DifferencePercent);
    }

    private static VehicleCardDto ToCard(Vehicle vehicle, IReadOnlyList<Vehicle> all)
    {
        var listings = vehicle.Listings.Where(listing => listing.IsActive && listing.Price is not null).OrderBy(listing => listing.Price).ToList();
        var primary = listings.FirstOrDefault();
        var reduction = primary is null ? null : Reduction(primary);
        return new VehicleCardDto(
            vehicle.Id,
            vehicle.Make,
            vehicle.Model,
            vehicle.Variant,
            vehicle.Year,
            vehicle.Mileage,
            vehicle.FuelType,
            vehicle.Transmission,
            vehicle.BodyType,
            vehicle.Colour,
            primary?.Price,
            primary?.PreviousPrice,
            primary?.Location,
            primary?.Dealer?.Name,
            primary?.Source.Name,
            primary?.ImageUrl,
            listings.Count,
            listings.Count == 0 ? null : listings.Min(listing => listing.DateListed),
            reduction,
            primary?.Price is decimal price ? ToMarket(vehicle, all, price) : null);
    }

    private static MarketDto? ToMarket(Vehicle vehicle, IReadOnlyList<Vehicle> all, decimal? price = null)
    {
        var asking = price ?? MarketAnalysis.AskingPrice(vehicle);
        if (asking is null) return null;
        var prices = all
            .Where(other => MarketAnalysis.IsComparable(vehicle, other))
            .Select(MarketAnalysis.AskingPrice)
            .Where(value => value is not null)
            .Select(value => value!.Value)
            .ToList();
        var position = MarketAnalysis.Analyse(asking.Value, prices);
        return position is null
            ? null
            : new MarketDto(position.SampleSize, position.Median, position.Average, position.Minimum, position.Maximum, position.Difference, position.DifferencePercent, position.Summary);
    }

    private static ListingDto ToListing(Listing listing)
    {
        var history = listing.PriceHistory.OrderBy(point => point.RecordedAt).Select(point => new PricePointDto(point.Price, point.RecordedAt)).ToList();
        return new ListingDto(
            listing.Id,
            listing.Source.Name,
            listing.SourceUrl,
            listing.Dealer?.Name,
            listing.Location,
            listing.Price,
            listing.PreviousPrice,
            listing.Vehicle.Mileage,
            listing.DateListed,
            listing.Description,
            listing.ImageUrl,
            history);
    }

    public static decimal? Reduction(Listing listing)
    {
        if (listing.Price is null) return null;
        var first = listing.PriceHistory.OrderBy(point => point.RecordedAt).FirstOrDefault()?.Price ?? listing.Price.Value;
        var drop = first - listing.Price.Value;
        return drop > 0 ? drop : null;
    }

    private static bool Contains(string? value, string? query) =>
        string.IsNullOrWhiteSpace(query) || (value?.Contains(query.Trim(), StringComparison.OrdinalIgnoreCase) ?? false);

    private static bool EqualsFold(string? value, string? query) =>
        string.IsNullOrWhiteSpace(query) || string.Equals(value, query.Trim(), StringComparison.OrdinalIgnoreCase);
}
