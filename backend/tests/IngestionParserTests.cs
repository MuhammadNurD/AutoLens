using CarAggregator.Api.Ingestion.Parsing;

namespace CarAggregator.Api.Tests;

public class IngestionParserTests
{
    [Fact]
    public void AutoTraderParser_FindsListingLinks()
    {
        const string html = """
            <a href="/car-for-sale/toyota/fortuner/2-8gd-6/28760654">Fortuner</a>
            <a href="/car-for-sale/suzuki/swift/1-2/28724955">Swift</a>
            """;

        var links = AutoTraderParser.ListingLinks(html);
        Assert.Equal(2, links.Count);
        Assert.Contains(links, link => link.Id == "28760654");
    }

    [Fact]
    public void JsonLdVehicleParser_ReadsOfferCatalog()
    {
        const string html = """
            <script type="application/ld+json">
            {"@context":"https://schema.org","@graph":[{"@type":"OfferCatalog","itemListElement":[{"@type":"Offer","price":"R 199 900","url":"https://www.automark.co.za/find-a-vehicle/12345-toyota-corolla/","itemOffered":{"@type":"Car","name":"Toyota Corolla 1.6","brand":"Toyota","model":"Corolla","productionDate":"2020","fuelType":"Petrol","mileageFromOdometer":"45000","vehicleTransmission":"Automatic"}}]}]}
            </script>
            """;

        var listings = JsonLdVehicleParser.ParseOfferCatalog(
            html,
            "Toyota",
            "https://www.automark.co.za");

        Assert.Single(listings);
        Assert.Equal("12345", listings[0].SourceListingId);
        Assert.Equal(199900m, listings[0].Price);
        Assert.Equal("Corolla", listings[0].Model);
    }
}
