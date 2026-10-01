using CarAggregator.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarAggregator.Api.Controllers;

[ApiController]
[Route("api/sources")]
public class SourcesController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var sources = await db.Sources
            .AsNoTracking()
            .OrderBy(source => source.Name)
            .Select(source => new { source.Id, source.Name, source.WebsiteUrl, source.IsActive })
            .ToListAsync(cancellationToken);
        return Ok(sources);
    }
}
