using CarAggregator.Api.Data;
using CarAggregator.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CarAggregator.Api.Services;

public static class CatalogSeed
{
    public static async Task EnsureAsync(AppDbContext db, CancellationToken cancellationToken = default)
    {
        if (await db.Vehicles.AnyAsync(cancellationToken)) return;

        var now = DateTimeOffset.UtcNow;
        var sources = new Dictionary<string, Source>(StringComparer.OrdinalIgnoreCase);
        var dealers = new Dictionary<string, Dealer>(StringComparer.OrdinalIgnoreCase);

        Source Source(string name, string url) =>
            sources.TryGetValue(name, out var existing)
                ? existing
                : sources[name] = new Source { Name = name, WebsiteUrl = url };

        Dealer Dealer(string name) =>
            dealers.TryGetValue(name, out var existing)
                ? existing
                : dealers[name] = new Dealer { Name = name };

        foreach (var draft in Drafts())
        {
            var vehicle = new Vehicle
            {
                Vin = draft.Vin,
                Make = draft.Make,
                Model = draft.Model,
                Variant = draft.Variant,
                Year = draft.Year,
                Mileage = Normalise.Mileage(draft.Mileage),
                FuelType = Normalise.Fuel(draft.Fuel),
                Transmission = Normalise.Transmission(draft.Transmission),
                BodyType = draft.Body,
                DriveType = draft.Drive,
                Colour = draft.Colour,
                Condition = "Used",
            };

            foreach (var item in draft.Listings)
            {
                var prices = item.Prices.Select(price => Normalise.Price(price)!.Value).ToArray();
                var current = prices[^1];
                var previous = prices.Length > 1 ? prices[^2] : (decimal?)null;
                var listing = new Listing
                {
                    Vehicle = vehicle,
                    Source = Source(item.Source, item.SourceUrl),
                    SourceListingId = item.ExternalId,
                    SourceUrl = item.Url,
                    Price = current,
                    PreviousPrice = previous,
                    Dealer = Dealer(item.Dealer),
                    Location = item.City,
                    Description = item.Description,
                    ImageUrl = item.Image,
                    DateListed = now.AddDays(-item.DaysAgo),
                    DateUpdated = now.AddDays(-Math.Min(2, item.DaysAgo)),
                    LastSeen = now,
                    IsActive = true,
                };

                for (var index = 0; index < prices.Length; index++)
                {
                    var days = item.DaysAgo - index * 6;
                    listing.PriceHistory.Add(new PriceHistory
                    {
                        Price = prices[index],
                        RecordedAt = now.AddDays(-Math.Max(days, 0)),
                    });
                }

                vehicle.Listings.Add(listing);
            }

            db.Vehicles.Add(vehicle);
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    private static IEnumerable<Draft> Drafts()
    {
        var bmw = "https://images.unsplash.com/photo-1555215695-3004980ad54e?auto=format&fit=crop&w=1200&q=80";
        var toyota = "https://images.unsplash.com/photo-1621007947382-bb3c3994e3fb?auto=format&fit=crop&w=1200&q=80";
        var vw = "https://images.unsplash.com/photo-1471444928139-48c5bf5173f8?auto=format&fit=crop&w=1200&q=80";
        var merc = "https://images.unsplash.com/photo-1618843479313-40f8afb4b4d8?auto=format&fit=crop&w=1200&q=80";
        var audi = "https://images.unsplash.com/photo-1606664515524-ed2f786a0bd6?auto=format&fit=crop&w=1200&q=80";
        var ranger = "https://images.unsplash.com/photo-1559416523-140ddc3d238c?auto=format&fit=crop&w=1200&q=80";
        var hyundai = "https://images.unsplash.com/photo-1629897048514-3dd7414fe72a?auto=format&fit=crop&w=1200&q=80";
        var kia = "https://images.unsplash.com/photo-1619767886558-efdc259cde1a?auto=format&fit=crop&w=1200&q=80";
        var mazda = "https://images.unsplash.com/photo-1616422285623-13ff0162193c?auto=format&fit=crop&w=1200&q=80";
        var honda = "https://images.unsplash.com/photo-1590362891991-f776e747a588?auto=format&fit=crop&w=1200&q=80";

        yield return Car("BMW", "320i", "M Sport", 2022, "61 000 km", "Petrol", "Automatic", "Sedan", "RWD", "Alpine White", "WBA8E9G50NBM32001", bmw,
            Ad("at-320-1", "AutoTrader", "https://www.autotrader.co.za", "https://www.autotrader.co.za/cars/bmw/320i", "Cape Motor Group", "Cape Town", 21, "R449 900", "R429,900", "399900"),
            Ad("cars-320-1", "Cars.co.za", "https://www.cars.co.za", "https://www.cars.co.za/usedcars/bmw/320i", "Cape Motor Group", "Cape Town", 18, "R419,900", "399900"));

        yield return Car("BMW", "320i", "M Sport", 2021, "74 000", "petrol", "AT", "Sedan", "RWD", "Black", null, bmw,
            Ad("at-320-2", "AutoTrader", "https://www.autotrader.co.za", "https://www.autotrader.co.za/cars/bmw/320i/2", "Sandton Executive", "Johannesburg", 40, "R389 900"));

        yield return Car("BMW", "320i", "M Sport", 2023, "28 400 km", "Petrol", "Automatic", "Sedan", "RWD", "Portimao Blue", null, bmw,
            Ad("dl-320-3", "Dealer site", "https://example.com/dealers", "https://example.com/dealers/bmw-320-3", "Umhlanga Motors", "Durban", 9, "R519,900", "R499 900"));

        yield return Car("BMW", "320i", "Sport Line", 2022, "54 200", "Petrol", "Automatic", "Sedan", "RWD", "Grey", null, bmw,
            Ad("at-320-4", "AutoTrader", "https://www.autotrader.co.za", "https://www.autotrader.co.za/cars/bmw/320i/4", "Pretoria Premium", "Pretoria", 15, "R429900"));

        yield return Car("BMW", "320i", "M Sport", 2022, "48 000 km", "Petrol", "Manual", "Sedan", "RWD", "White", null, bmw,
            Ad("cars-320-5", "Cars.co.za", "https://www.cars.co.za", "https://www.cars.co.za/usedcars/bmw/320i/5", "Stellenbosch Select", "Stellenbosch", 33, "R415 000", "R405,000"));

        yield return Car("BMW", "320i", "M Sport", 2020, "96 000", "Petrol", "Automatic", "Sedan", "RWD", "Silver", null, bmw,
            Ad("at-320-6", "AutoTrader", "https://www.autotrader.co.za", "https://www.autotrader.co.za/cars/bmw/320i/6", "Eastern Cape Cars", "Gqeberha", 50, "R329,900"));

        yield return Car("Toyota", "Corolla Cross", "XR", 2023, "32 000 km", "Petrol", "Automatic", "SUV", "FWD", "Silver", "JTDBB4BE503C00021", toyota,
            Ad("at-cc-1", "AutoTrader", "https://www.autotrader.co.za", "https://www.autotrader.co.za/cars/toyota/corolla-cross", "Toyota Centurion", "Pretoria", 12, "R429 900", "R419,900"),
            Ad("cars-cc-1", "Cars.co.za", "https://www.cars.co.za", "https://www.cars.co.za/usedcars/toyota/corolla-cross", "Toyota Centurion", "Pretoria", 11, "R424 900"));

        yield return Car("Toyota", "Corolla Cross", "XR", 2022, "51 500", "Petrol", "CVT", "SUV", "FWD", "White", null, toyota,
            Ad("dl-cc-2", "Dealer site", "https://example.com/dealers", "https://example.com/dealers/corolla-cross", "N1 City Toyota", "Cape Town", 27, "R389,900"));

        yield return Car("Toyota", "Corolla Cross", "Xs", 2022, "44 000 km", "Hybrid", "Automatic", "SUV", "FWD", "Grey", null, toyota,
            Ad("at-cc-3", "AutoTrader", "https://www.autotrader.co.za", "https://www.autotrader.co.za/cars/toyota/corolla-cross/3", "Durban Toyota", "Durban", 19, "R409 900"));

        yield return Car("Toyota", "Corolla Cross", "XR", 2021, "68 200", "Petrol", "Automatic", "SUV", "FWD", "Blue", null, toyota,
            Ad("cars-cc-4", "Cars.co.za", "https://www.cars.co.za", "https://www.cars.co.za/usedcars/toyota/corolla-cross/4", "Joburg Toyota", "Johannesburg", 44, "R359,900", "R349900"));

        yield return Car("Toyota", "Corolla", "XR", 2020, "81 000 km", "Petrol", "Manual", "Sedan", "FWD", "White", null, toyota,
            Ad("at-cor-5", "AutoTrader", "https://www.autotrader.co.za", "https://www.autotrader.co.za/cars/toyota/corolla", "Boland Toyota", "Stellenbosch", 60, "R249 900"));

        yield return Car("Volkswagen", "Golf", "GTI", 2022, "39 000", "Petrol", "Automatic", "Hatch", "FWD", "Red", "WVWZZZCDZNW000031", vw,
            Ad("at-gti-1", "AutoTrader", "https://www.autotrader.co.za", "https://www.autotrader.co.za/cars/volkswagen/golf", "VW Hatfield", "Pretoria", 16, "R589 900", "R569,900", "549900"),
            Ad("dl-gti-1", "Dealer site", "https://example.com/dealers", "https://example.com/dealers/golf-gti", "VW Hatfield", "Pretoria", 14, "R559 900"));

        yield return Car("Volkswagen", "Golf", "R-Line", 2021, "58 000 km", "Petrol", "Automatic", "Hatch", "FWD", "White", null, vw,
            Ad("cars-golf-2", "Cars.co.za", "https://www.cars.co.za", "https://www.cars.co.za/usedcars/volkswagen/golf", "Cape VW", "Cape Town", 22, "R429,900"));

        yield return Car("Volkswagen", "Polo", "Life", 2023, "18 400", "Petrol", "Manual", "Hatch", "FWD", "Grey", null, vw,
            Ad("at-polo-3", "AutoTrader", "https://www.autotrader.co.za", "https://www.autotrader.co.za/cars/volkswagen/polo", "Northcliff VW", "Johannesburg", 8, "R329 900"));

        yield return Car("Volkswagen", "Polo", "R-Line", 2022, "41 000 km", "Petrol", "Automatic", "Hatch", "FWD", "Black", null, vw,
            Ad("cars-polo-4", "Cars.co.za", "https://www.cars.co.za", "https://www.cars.co.za/usedcars/volkswagen/polo", "Umhlanga VW", "Durban", 29, "R369,900", "R359 900"));

        yield return Car("Mercedes-Benz", "C200", "AMG Line", 2022, "46 500", "Petrol", "Automatic", "Sedan", "RWD", "Black", "W1K2050422F000041", merc,
            Ad("at-c-1", "AutoTrader", "https://www.autotrader.co.za", "https://www.autotrader.co.za/cars/mercedes-benz/c200", "Mercedes Bedfordview", "Johannesburg", 13, "R649 900", "R629,900"),
            Ad("cars-c-1", "Cars.co.za", "https://www.cars.co.za", "https://www.cars.co.za/usedcars/mercedes/c200", "Mercedes Bedfordview", "Johannesburg", 10, "R639 900"),
            Ad("dl-c-1", "Dealer site", "https://example.com/dealers", "https://example.com/dealers/c200", "Mercedes Bedfordview", "Johannesburg", 10, "R619,900"));

        yield return Car("Mercedes-Benz", "C200", "Avantgarde", 2021, "71 000 km", "Petrol", "Automatic", "Sedan", "RWD", "Silver", null, merc,
            Ad("at-c-2", "AutoTrader", "https://www.autotrader.co.za", "https://www.autotrader.co.za/cars/mercedes-benz/c200/2", "Constantia Mercedes", "Cape Town", 36, "R529 900"));

        yield return Car("Mercedes-Benz", "C200", "AMG Line", 2023, "22 800", "Petrol", "AT", "Sedan", "RWD", "White", null, merc,
            Ad("dl-c-3", "Dealer site", "https://example.com/dealers", "https://example.com/dealers/c200-3", "Menlyn Mercedes", "Pretoria", 6, "R749,900"));

        yield return Car("Mercedes-Benz", "C200", "AMG Line", 2020, "88 000 km", "Diesel", "Automatic", "Sedan", "RWD", "Grey", null, merc,
            Ad("cars-c-4", "Cars.co.za", "https://www.cars.co.za", "https://www.cars.co.za/usedcars/mercedes/c200/4", "Durban Mercedes", "Durban", 48, "R469 900", "R449,900"));

        yield return Car("Audi", "A4", "35 TFSI S line", 2022, "53 000", "Petrol", "Automatic", "Sedan", "FWD", "Navarra Blue", null, audi,
            Ad("at-a4-1", "AutoTrader", "https://www.autotrader.co.za", "https://www.autotrader.co.za/cars/audi/a4", "Audi Centre Johannesburg", "Johannesburg", 17, "R559 900", "R539,900"));

        yield return Car("Audi", "A4", "40 TFSI", 2021, "64 200 km", "Petrol", "Automatic", "Sedan", "Quattro", "Grey", null, audi,
            Ad("cars-a4-2", "Cars.co.za", "https://www.cars.co.za", "https://www.cars.co.za/usedcars/audi/a4", "Audi Centre Cape Town", "Cape Town", 25, "R499,900"));

        yield return Car("Audi", "A4", "35 TFSI", 2022, "47 800", "Petrol", "Automatic", "Sedan", "FWD", "White", "WAUZZZF4XNA000023", audi,
            Ad("at-a4-3", "AutoTrader", "https://www.autotrader.co.za", "https://www.autotrader.co.za/cars/audi/a4/3", "Audi Centre Pretoria", "Pretoria", 11, "R529 900"),
            Ad("dl-a4-3", "Dealer site", "https://example.com/dealers", "https://example.com/dealers/a4", "Audi Centre Pretoria", "Pretoria", 9, "R519,900"));

        yield return Car("Audi", "A3", "Sportback", 2021, "59 000 km", "Petrol", "Automatic", "Hatch", "FWD", "Black", null, audi,
            Ad("cars-a3-4", "Cars.co.za", "https://www.cars.co.za", "https://www.cars.co.za/usedcars/audi/a3", "Audi Umhlanga", "Durban", 31, "R429 900"));

        yield return Car("Ford", "Ranger", "Wildtrak", 2023, "34 000", "Diesel", "Automatic", "Bakkie", "4x4", "Blue", null, ranger,
            Ad("at-rg-1", "AutoTrader", "https://www.autotrader.co.za", "https://www.autotrader.co.za/cars/ford/ranger", "Ford Bryanston", "Johannesburg", 14, "R799 900", "R779,900"));

        yield return Car("Ford", "Ranger", "XLT", 2022, "62 000 km", "Diesel", "Automatic", "Bakkie", "4x4", "White", "AFARANGER20220002", ranger,
            Ad("cars-rg-2", "Cars.co.za", "https://www.cars.co.za", "https://www.cars.co.za/usedcars/ford/ranger", "Ford Cape Town", "Cape Town", 20, "R589,900"),
            Ad("dl-rg-2", "Dealer site", "https://example.com/dealers", "https://example.com/dealers/ranger", "Ford Cape Town", "Cape Town", 19, "R579 900"));

        yield return Car("Ford", "Ranger", "Wildtrak", 2022, "71 500", "Diesel", "Automatic", "Bakkie", "4x4", "Grey", null, ranger,
            Ad("at-rg-3", "AutoTrader", "https://www.autotrader.co.za", "https://www.autotrader.co.za/cars/ford/ranger/3", "Ford Durban", "Durban", 28, "R689 900"));

        yield return Car("Ford", "Ranger", "XLT", 2021, "95 000 km", "Diesel", "Manual", "Bakkie", "4x2", "White", null, ranger,
            Ad("cars-rg-4", "Cars.co.za", "https://www.cars.co.za", "https://www.cars.co.za/usedcars/ford/ranger/4", "Ford Pretoria", "Pretoria", 55, "R469,900"));

        yield return Car("Hyundai", "Tucson", "Elite", 2022, "49 000", "Petrol", "Automatic", "SUV", "FWD", "White", null, hyundai,
            Ad("at-tu-1", "AutoTrader", "https://www.autotrader.co.za", "https://www.autotrader.co.za/cars/hyundai/tucson", "Hyundai Sandton", "Johannesburg", 18, "R489 900", "R469,900"));

        yield return Car("Hyundai", "Tucson", "Elite", 2023, "26 400 km", "Hybrid", "Automatic", "SUV", "FWD", "Grey", null, hyundai,
            Ad("dl-tu-2", "Dealer site", "https://example.com/dealers", "https://example.com/dealers/tucson", "Hyundai Cape Town", "Cape Town", 7, "R569,900"));

        yield return Car("Hyundai", "Tucson", "Premium", 2021, "73 000", "Diesel", "Automatic", "SUV", "AWD", "Black", null, hyundai,
            Ad("cars-tu-3", "Cars.co.za", "https://www.cars.co.za", "https://www.cars.co.za/usedcars/hyundai/tucson", "Hyundai Durban", "Durban", 42, "R419 900"));

        yield return Car("Kia", "Sportage", "EX", 2023, "21 000 km", "Petrol", "Automatic", "SUV", "FWD", "Steel Grey", null, kia,
            Ad("at-sp-1", "AutoTrader", "https://www.autotrader.co.za", "https://www.autotrader.co.za/cars/kia/sportage", "Kia Motors Johannesburg", "Johannesburg", 10, "R549,900"));

        yield return Car("Kia", "Sportage", "GT Line", 2022, "44 800", "Diesel", "Automatic", "SUV", "AWD", "Black", null, kia,
            Ad("cars-sp-2", "Cars.co.za", "https://www.cars.co.za", "https://www.cars.co.za/usedcars/kia/sportage", "Kia Cape Town", "Cape Town", 24, "R519 900", "R499,900"));

        yield return Car("Kia", "Sportage", "EX", 2022, "58 000 km", "Petrol", "Automatic", "SUV", "FWD", "White", "KNAMA81ABP7000003", kia,
            Ad("at-sp-3", "AutoTrader", "https://www.autotrader.co.za", "https://www.autotrader.co.za/cars/kia/sportage/3", "Kia Menlyn", "Pretoria", 15, "R469 900"),
            Ad("dl-sp-3", "Dealer site", "https://example.com/dealers", "https://example.com/dealers/sportage", "Kia Menlyn", "Pretoria", 13, "R459,900"));

        yield return Car("Mazda", "CX-5", "Akera", 2022, "52 000", "Petrol", "Automatic", "SUV", "AWD", "Soul Red", null, mazda,
            Ad("at-cx-1", "AutoTrader", "https://www.autotrader.co.za", "https://www.autotrader.co.za/cars/mazda/cx-5", "Mazda Bryanston", "Johannesburg", 19, "R529 900", "R509,900"));

        yield return Car("Mazda", "CX-5", "Dynamic", 2021, "67 400 km", "Petrol", "Automatic", "SUV", "FWD", "Grey", null, mazda,
            Ad("cars-cx-2", "Cars.co.za", "https://www.cars.co.za", "https://www.cars.co.za/usedcars/mazda/cx-5", "Mazda Cape Town", "Cape Town", 34, "R429,900"));

        yield return Car("Mazda", "CX-5", "Akera", 2023, "19 200", "Petrol", "Automatic", "SUV", "AWD", "White", null, mazda,
            Ad("dl-cx-3", "Dealer site", "https://example.com/dealers", "https://example.com/dealers/cx5", "Mazda Umhlanga", "Durban", 5, "R619 900"));

        yield return Car("Honda", "Civic", "RS", 2022, "38 000 km", "Petrol", "CVT", "Sedan", "FWD", "White", null, honda,
            Ad("at-hc-1", "AutoTrader", "https://www.autotrader.co.za", "https://www.autotrader.co.za/cars/honda/civic", "Honda Sandton", "Johannesburg", 12, "R489,900", "R469 900"));

        yield return Car("Honda", "Civic", "Executive", 2021, "61 500", "Petrol", "Automatic", "Sedan", "FWD", "Grey", null, honda,
            Ad("cars-hc-2", "Cars.co.za", "https://www.cars.co.za", "https://www.cars.co.za/usedcars/honda/civic", "Honda Cape Town", "Cape Town", 26, "R399 900"));

        yield return Car("BMW", "320i", "M Sport", 2022, "57 500 km", "Petrol", "Automatic", "Sedan", "RWD", "White", null, bmw,
            Ad("cars-320-7", "Cars.co.za", "https://www.cars.co.za", "https://www.cars.co.za/usedcars/bmw/320i/7", "BMW Cape Town", "Cape Town", 12, "R439,900"));

        yield return Car("BMW", "320i", "Sport Line", 2021, "66 000", "Petrol", "Automatic", "Sedan", "RWD", "Blue", null, bmw,
            Ad("dl-320-8", "Dealer site", "https://example.com/dealers", "https://example.com/dealers/320-8", "BMW Johannesburg", "Johannesburg", 30, "R379 900", "R369,900"));

        yield return Car("Toyota", "Corolla Cross", "XR", 2022, "40 200 km", "Petrol", "Automatic", "SUV", "FWD", "Red", null, toyota,
            Ad("at-cc-6", "AutoTrader", "https://www.autotrader.co.za", "https://www.autotrader.co.za/cars/toyota/corolla-cross/6", "Toyota Sandton", "Johannesburg", 16, "R399,900"));

        yield return Car("Mercedes-Benz", "C200", "AMG Line", 2022, "55 000 km", "Petrol", "Automatic", "Sedan", "RWD", "Grey", null, merc,
            Ad("cars-c-5", "Cars.co.za", "https://www.cars.co.za", "https://www.cars.co.za/usedcars/mercedes/c200/5", "Mercedes Cape Town", "Cape Town", 21, "R599 900"));

        yield return Car("Audi", "A4", "35 TFSI", 2022, "41 000", "Petrol", "Automatic", "Sedan", "FWD", "Black", null, audi,
            Ad("dl-a4-5", "Dealer site", "https://example.com/dealers", "https://example.com/dealers/a4-5", "Audi Durban", "Durban", 18, "R545,900"));

        yield return Car("Ford", "Ranger", "Wildtrak", 2022, "58 000 km", "Diesel", "Automatic", "Bakkie", "4x4", "Grey", null, ranger,
            Ad("dl-rg-5", "Dealer site", "https://example.com/dealers", "https://example.com/dealers/ranger-5", "Ford Sandton", "Johannesburg", 23, "R709 900", "R689,900"));

        yield return Car("Honda", "Civic", "RS", 2023, "14 800 km", "Petrol", "CVT", "Sedan", "FWD", "Blue", "JHMFC1F35PX000003", honda,
            Ad("dl-hc-3", "Dealer site", "https://example.com/dealers", "https://example.com/dealers/civic", "Honda Menlyn", "Pretoria", 4, "R559,900"),
            Ad("at-hc-3", "AutoTrader", "https://www.autotrader.co.za", "https://www.autotrader.co.za/cars/honda/civic/3", "Honda Menlyn", "Pretoria", 4, "R549 900"));
    }

    private static Draft Car(
        string make, string model, string variant, int year, string mileage, string fuel, string transmission,
        string body, string drive, string colour, string? vin, string image, params ListingDraft[] listings)
    {
        foreach (var listing in listings)
            listing.Image ??= image;
        return new Draft(make, model, variant, year, mileage, fuel, transmission, body, drive, colour, vin, listings);
    }

    private static ListingDraft Ad(
        string externalId, string source, string sourceUrl, string url, string dealer, string city, int daysAgo, params string[] prices) =>
        new(externalId, source, sourceUrl, url, dealer, city, daysAgo, prices, null, null);

    private sealed record Draft(
        string Make, string Model, string Variant, int Year, string Mileage, string Fuel, string Transmission,
        string Body, string Drive, string Colour, string? Vin, ListingDraft[] Listings);

    private sealed record ListingDraft(
        string ExternalId, string Source, string SourceUrl, string Url, string Dealer, string City, int DaysAgo,
        string[] Prices, string? Image, string? Description)
    {
        public string? Image { get; set; } = Image;
    }
}
