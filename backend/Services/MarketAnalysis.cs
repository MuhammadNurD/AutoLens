using CarAggregator.Api.Models;

namespace CarAggregator.Api.Services;

public record MarketPosition(
    int SampleSize,
    decimal Median,
    decimal Average,
    decimal Minimum,
    decimal Maximum,
    decimal Difference,
    decimal DifferencePercent,
    string Summary);

public static class MarketAnalysis
{
    public const int MinimumSample = 3;

    public static bool IsComparable(Vehicle subject, Vehicle other)
    {
        if (subject.Id == other.Id) return false;
        if (!Same(subject.Make, other.Make) || !Same(subject.Model, other.Model)) return false;
        if (subject.Year is int year && other.Year is int otherYear && Math.Abs(year - otherYear) > 1)
            return false;
        if (BothSetAndDifferent(subject.FuelType, other.FuelType)) return false;
        if (BothSetAndDifferent(subject.Transmission, other.Transmission)) return false;
        if (BothSetAndDifferent(subject.BodyType, other.BodyType)) return false;
        if (subject.Mileage is int mileage && other.Mileage is int otherMileage)
        {
            var allowance = Math.Max(40_000, (int)(mileage * 0.4));
            if (Math.Abs(mileage - otherMileage) > allowance) return false;
        }

        return true;
    }

    public static MarketPosition? Analyse(decimal askingPrice, IReadOnlyList<decimal> comparablePrices)
    {
        if (comparablePrices.Count < MinimumSample) return null;

        var ordered = comparablePrices.OrderBy(price => price).ToArray();
        var median = Median(ordered);
        var average = Math.Round(ordered.Average(), 2);
        var difference = askingPrice - median;
        var percent = median == 0 ? 0 : Math.Round(difference / median * 100, 1);

        return new MarketPosition(
            ordered.Length,
            median,
            average,
            ordered[0],
            ordered[^1],
            difference,
            percent,
            Describe(difference));
    }

    public static decimal? AskingPrice(Vehicle vehicle) =>
        vehicle.Listings
            .Where(listing => listing.IsActive && listing.Price is not null)
            .Select(listing => listing.Price!.Value)
            .DefaultIfEmpty()
            .Min() is var price && price > 0 ? price : null;

    public static decimal Median(IReadOnlyList<decimal> ordered)
    {
        var mid = ordered.Count / 2;
        if (ordered.Count % 2 == 1) return ordered[mid];
        return Math.Round((ordered[mid - 1] + ordered[mid]) / 2, 2);
    }

    public static string Describe(decimal differenceFromMedian)
    {
        var amount = Math.Abs(differenceFromMedian);
        var formatted = amount.ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("en-ZA"));
        if (differenceFromMedian < 0)
            return $"R{formatted} below the current median asking price for comparable listings.";
        if (differenceFromMedian > 0)
            return $"R{formatted} above the current median asking price for comparable listings.";
        return "Level with the current median asking price for comparable listings.";
    }

    private static bool BothSetAndDifferent(string? left, string? right) =>
        !string.IsNullOrWhiteSpace(left)
        && !string.IsNullOrWhiteSpace(right)
        && !Same(left, right);

    private static bool Same(string? left, string? right) =>
        string.Equals(left?.Trim(), right?.Trim(), StringComparison.OrdinalIgnoreCase);
}
