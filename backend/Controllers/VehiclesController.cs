using CarAggregator.Api.Data;
using CarAggregator.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarAggregator.Api.Controllers;

[ApiController]
[Route("api/vehicles")]
public class VehiclesController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<SearchResultDto>> Search(
        [FromQuery] string? make,
        [FromQuery] string? model,
        [FromQuery] string? variant,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] int? minYear,
        [FromQuery] int? maxYear,
        [FromQuery] int? maxMileage,
        [FromQuery] string? fuel,
        [FromQuery] string? transmission,
        [FromQuery] string? bodyType,
        [FromQuery] string? location,
        [FromQuery] string? source,
        [FromQuery] string? dealer,
        [FromQuery] string sort = "relevance",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12,
        CancellationToken cancellationToken = default)
    {
        var vehicles = await Load(cancellationToken);
        var query = new VehicleQuery(
            make, model, variant, minPrice, maxPrice, minYear, maxYear, maxMileage,
            fuel, transmission, bodyType, location, source, dealer, sort, page, pageSize);
        return Ok(Catalog.Search(vehicles, query));
    }

    [HttpGet("facets")]
    public async Task<ActionResult<FacetsDto>> Facets(CancellationToken cancellationToken)
    {
        return Ok(Catalog.Facets(await Load(cancellationToken)));
    }

    [HttpGet("compare")]
    public async Task<ActionResult<IReadOnlyList<VehicleDetailDto>>> Compare(
        [FromQuery] string ids,
        CancellationToken cancellationToken)
    {
        var parsed = ids.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(value => Guid.TryParse(value, out var id) ? id : (Guid?)null)
            .Where(id => id is not null)
            .Select(id => id!.Value)
            .Take(3)
            .ToList();

        if (parsed.Count < 2)
            return BadRequest(new { message = "Choose two or three vehicles to compare." });

        return Ok(Catalog.Compare(await Load(cancellationToken), parsed));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<VehicleDetailDto>> Get(Guid id, CancellationToken cancellationToken)
    {
        var detail = Catalog.Detail(await Load(cancellationToken), id);
        return detail is null ? NotFound() : Ok(detail);
    }

    [HttpGet("{id:guid}/price-history")]
    public async Task<ActionResult<IReadOnlyList<PricePointDto>>> PriceHistory(Guid id, CancellationToken cancellationToken)
    {
        var detail = Catalog.Detail(await Load(cancellationToken), id);
        if (detail is null) return NotFound();
        return Ok(detail.Primary.PriceHistory);
    }

    private Task<List<Models.Vehicle>> Load(CancellationToken cancellationToken) =>
        db.Vehicles
            .AsNoTracking()
            .Include(vehicle => vehicle.Listings).ThenInclude(listing => listing.Source)
            .Include(vehicle => vehicle.Listings).ThenInclude(listing => listing.Dealer)
            .Include(vehicle => vehicle.Listings).ThenInclude(listing => listing.PriceHistory)
            .ToListAsync(cancellationToken);
}
