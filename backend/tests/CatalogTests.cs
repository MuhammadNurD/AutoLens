using CarAggregator.Api.Models;
using CarAggregator.Api.Services;

namespace CarAggregator.Api.Tests;

public class CatalogTests
{
    [Theory]
    [InlineData("AT", "Automatic")]
    [InlineData("auto", "Automatic")]
    [InlineData("Manual", "Manual")]
    [InlineData("cvt", "Automatic")]
    public void Transmission_maps_common_aliases(string raw, string expected) =>
        Assert.Equal(expected, Normalise.Transmission(raw));

    [Fact]
    public void Price_strips_currency_formatting()
    {
        Assert.Equal(399900m, Normalise.Price("R399 900"));
        Assert.Equal(399900m, Normalise.Price("R399,900"));
        Assert.Equal(399900m, Normalise.Price("399900"));
    }

    [Fact]
    public void Same_vin_is_one_vehicle_with_several_listings()
    {
        var vehicle = Sample("BMW", "320i", 2022, 61000, 399900m);
        vehicle.Listings.Add(Listing(vehicle, 409900m, "Cars.co.za"));
        var result = Catalog.Detail([vehicle], vehicle.Id);
        Assert.NotNull(result);
        Assert.Equal(2, result.Listings.Count);
        Assert.Equal(399900m, result.Price);
    }

    [Fact]
    public void Different_model_is_not_comparable()
    {
        var bmw = Sample("BMW", "320i", 2022, 61000, 399900m);
        var audi = Sample("Audi", "A4", 2022, 53000, 539900m);
        Assert.False(MarketAnalysis.IsComparable(bmw, audi));
    }

    [Fact]
    public void Median_uses_only_similar_cars()
    {
        var subject = Sample("BMW", "320i", 2022, 61000, 399900m);
        var peers = new[]
        {
            subject,
            Sample("BMW", "320i", 2021, 70000, 379900m),
            Sample("BMW", "320i", 2022, 54000, 429900m),
            Sample("BMW", "320i", 2023, 48000, 459900m),
            Sample("Toyota", "Corolla", 2022, 40000, 249900m),
        };

        var detail = Catalog.Detail(peers, subject.Id);
        Assert.NotNull(detail?.Market);
        Assert.Equal(3, detail.Market.SampleSize);
        Assert.Equal(429900m, detail.Market.Median);
        Assert.Contains("below", detail.Market.Summary);
    }

    [Fact]
    public void Price_history_reports_the_drop_from_the_first_observed_price()
    {
        var vehicle = Sample("BMW", "320i", 2022, 61000, 399900m);
        var listing = vehicle.Listings.Single();
        listing.PriceHistory.Add(new PriceHistory { Price = 449900m, RecordedAt = DateTimeOffset.UtcNow.AddDays(-20) });
        listing.PriceHistory.Add(new PriceHistory { Price = 399900m, RecordedAt = DateTimeOffset.UtcNow });
        Assert.Equal(50000m, Catalog.Reduction(listing));
    }

    [Fact]
    public void Search_filters_price_and_paginates()
    {
        var cars = Enumerable.Range(0, 5)
            .Select(index => Sample("BMW", "320i", 2022, 40000 + index, 300000m + index * 50000))
            .ToList();

        var page = Catalog.Search(cars, new VehicleQuery(
            "BMW", null, null, null, 400000m, null, null, null, null, null, null, null, null, null,
            "price-asc", 1, 2));

        Assert.Equal(3, page.Total);
        Assert.Equal(2, page.Items.Count);
        Assert.Equal(300000m, page.Items[0].Price);
    }

    private static Vehicle Sample(string make, string model, int year, int mileage, decimal price)
    {
        var vehicle = new Vehicle
        {
            Id = Guid.NewGuid(),
            Make = make,
            Model = model,
            Variant = "M Sport",
            Year = year,
            Mileage = mileage,
            FuelType = "Petrol",
            Transmission = "Automatic",
            BodyType = "Sedan",
        };
        vehicle.Listings.Add(Listing(vehicle, price, "AutoTrader"));
        return vehicle;
    }

    private static Listing Listing(Vehicle vehicle, decimal price, string source) => new()
    {
        Id = Guid.NewGuid(),
        Vehicle = vehicle,
        VehicleId = vehicle.Id,
        IsActive = true,
        Price = price,
        Location = "Cape Town",
        Source = new Source { Name = source },
        Dealer = new Dealer { Name = "Cape Motor Group" },
        DateListed = DateTimeOffset.UtcNow.AddDays(-10),
    };
}
