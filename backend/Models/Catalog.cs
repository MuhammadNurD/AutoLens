namespace CarAggregator.Api.Models;

public class Vehicle
{
    public Guid Id { get; set; }
    public string? Vin { get; set; }
    public string Make { get; set; } = "";
    public string Model { get; set; } = "";
    public string? Variant { get; set; }
    public int? Year { get; set; }
    public int? Mileage { get; set; }
    public string? FuelType { get; set; }
    public string? Transmission { get; set; }
    public string? BodyType { get; set; }
    public string? DriveType { get; set; }
    public string? Colour { get; set; }
    public string? Condition { get; set; }

    public List<Listing> Listings { get; set; } = [];
}

public class Source
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public string? WebsiteUrl { get; set; }
    public bool IsActive { get; set; } = true;

    public List<Listing> Listings { get; set; } = [];
}

public class Dealer
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public string? Phone { get; set; }
    public string? WebsiteUrl { get; set; }

    public List<Listing> Listings { get; set; } = [];
}

public class Listing
{
    public Guid Id { get; set; }
    public Guid VehicleId { get; set; }
    public Vehicle Vehicle { get; set; } = null!;
    public Guid SourceId { get; set; }
    public Source Source { get; set; } = null!;
    public string SourceListingId { get; set; } = "";
    public string? SourceUrl { get; set; }
    public decimal? Price { get; set; }
    public decimal? PreviousPrice { get; set; }
    public Guid? DealerId { get; set; }
    public Dealer? Dealer { get; set; }
    public string? Location { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public DateTimeOffset? DateListed { get; set; }
    public DateTimeOffset? DateUpdated { get; set; }
    public DateTimeOffset? LastSeen { get; set; }
    public bool IsActive { get; set; } = true;

    public List<PriceHistory> PriceHistory { get; set; } = [];
}

public class PriceHistory
{
    public Guid Id { get; set; }
    public Guid ListingId { get; set; }
    public Listing Listing { get; set; } = null!;
    public decimal Price { get; set; }
    public DateTimeOffset RecordedAt { get; set; }
}
