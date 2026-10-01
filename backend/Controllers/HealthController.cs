using CarAggregator.Api.Data;
using CarAggregator.Api.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarAggregator.Api.Controllers;

[ApiController]
[Route("api/health")]
public class HealthController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<HealthResponse>> Get(CancellationToken cancellationToken)
    {
        try
        {
            var canConnect = await db.Database.CanConnectAsync(cancellationToken);
            if (!canConnect)
            {
                return Ok(new HealthResponse(
                    "degraded",
                    "car-aggregator-api",
                    new DatabaseHealth("unavailable", null, "The API is up. PostgreSQL did not accept a connection.")));
            }

            var count = await db.Vehicles.CountAsync(cancellationToken);
            return Ok(new HealthResponse(
                "ok",
                "car-aggregator-api",
                new DatabaseHealth("connected", count, null)));
        }
        catch (Exception ex)
        {
            return Ok(new HealthResponse(
                "degraded",
                "car-aggregator-api",
                new DatabaseHealth("unavailable", null, ex.GetType().Name)));
        }
    }
}
