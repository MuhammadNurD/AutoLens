using CarAggregator.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarAggregator.Api.Controllers;

[ApiController]
[Route("api/dealers")]
public class DealersController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var dealers = await db.Dealers
            .AsNoTracking()
            .OrderBy(dealer => dealer.Name)
            .Select(dealer => new { dealer.Id, dealer.Name, dealer.Phone, dealer.WebsiteUrl })
            .ToListAsync(cancellationToken);
        return Ok(dealers);
    }
}
