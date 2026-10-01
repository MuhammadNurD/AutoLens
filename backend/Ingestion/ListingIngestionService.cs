using CarAggregator.Api.Data;
using CarAggregator.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CarAggregator.Api.Ingestion;

public sealed class ListingIngestionService(AppDbContext db)
{
    public async Task<int> UpsertAsync(IReadOnlyList<ScrapedListing> listings, CancellationToken cancellationToken)
    {
        var upserted = 0;
        var now = DateTimeOffset.UtcNow;

        foreach (var item in listings)
        {
            if (string.IsNullOrWhiteSpace(item.SourceListingId))
                continue;

            var source = await EnsureSourceAsync(item.SourceName, item.SourceWebsite, cancellationToken);
            Dealer? dealer = null;
            if (!string.IsNullOrWhiteSpace(item.Dealer))
                dealer = await EnsureDealerAsync(item.Dealer, cancellationToken);

            var listing = await db.Listings
                .Include(l => l.Vehicle)
                .Include(l => l.PriceHistory)
                .FirstOrDefaultAsync(
                    l => l.SourceId == source.Id && l.SourceListingId == item.SourceListingId,
                    cancellationToken);

            Vehicle vehicle;
            if (listing is null)
            {
                Vehicle? existing = !string.IsNullOrWhiteSpace(item.Vin)
                    ? await db.Vehicles.FirstOrDefaultAsync(v => v.Vin == item.Vin, cancellationToken)
                    : null;
                vehicle = existing ?? new Vehicle();
                if (vehicle.Id == Guid.Empty)
                    db.Vehicles.Add(vehicle);

                listing = new Listing
                {
                    SourceId = source.Id,
                    SourceListingId = item.SourceListingId,
                    Vehicle = vehicle,
                };
                db.Listings.Add(listing);
            }
            else
            {
                vehicle = listing.Vehicle;
            }

            vehicle.Make = NormaliseText(item.Make, vehicle.Make);
            vehicle.Model = NormaliseText(item.Model, vehicle.Model);
            vehicle.Variant = item.Variant ?? vehicle.Variant;
            vehicle.Year = item.Year ?? vehicle.Year;
            vehicle.Mileage = item.Mileage ?? vehicle.Mileage;
            vehicle.FuelType = item.Fuel ?? vehicle.FuelType;
            vehicle.Transmission = item.Transmission ?? vehicle.Transmission;
            vehicle.BodyType = item.BodyType ?? vehicle.BodyType;
            vehicle.Colour = item.Colour ?? vehicle.Colour;
            if (!string.IsNullOrWhiteSpace(item.Vin))
                vehicle.Vin = item.Vin;

            listing.SourceUrl = item.SourceUrl;
            listing.Location = item.Location ?? listing.Location;
            listing.Description = item.Description ?? listing.Description;
            listing.ImageUrl = item.ImageUrl ?? listing.ImageUrl;
            listing.Dealer = dealer;
            listing.DealerId = dealer?.Id;
            listing.LastSeen = now;
            listing.IsActive = true;
            listing.DateUpdated = now;
            listing.DateListed ??= now;

            if (item.Price is not null && listing.Price != item.Price)
            {
                if (listing.Price is not null)
                    listing.PreviousPrice = listing.Price;
                listing.Price = item.Price;
                listing.PriceHistory.Add(new PriceHistory
                {
                    Price = item.Price.Value,
                    RecordedAt = now,
                });
            }
            else if (item.Price is not null)
            {
                listing.Price ??= item.Price;
            }

            upserted++;
        }

        await db.SaveChangesAsync(cancellationToken);
        return upserted;
    }

    private async Task<Source> EnsureSourceAsync(string name, string website, CancellationToken cancellationToken)
    {
        var source = await db.Sources.FirstOrDefaultAsync(s => s.Name == name, cancellationToken);
        if (source is not null)
            return source;

        source = new Source { Name = name, WebsiteUrl = website, IsActive = true };
        db.Sources.Add(source);
        await db.SaveChangesAsync(cancellationToken);
        return source;
    }

    private async Task<Dealer> EnsureDealerAsync(string name, CancellationToken cancellationToken)
    {
        var dealer = await db.Dealers.FirstOrDefaultAsync(d => d.Name == name, cancellationToken);
        if (dealer is not null)
            return dealer;

        dealer = new Dealer { Name = name };
        db.Dealers.Add(dealer);
        await db.SaveChangesAsync(cancellationToken);
        return dealer;
    }

    private static string NormaliseText(string value, string fallback) =>
        string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();
}
