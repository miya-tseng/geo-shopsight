using Microsoft.AspNetCore.Mvc;
using ShopSight.Application.HealthChecks;
using ShopSight.Application.Shops;
using ShopSight.Domain.Shops;

namespace ShopSight.Api.Controllers;

[ApiController]
[Route("api/shops")]
public class ShopsController(ShopService shops, HealthCheckService healthChecks) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<ShopResponse>> List()
    {
        return shops.ListAsync();
    }

    [HttpPost]
    public Task<ShopResponse> Create(ShopDetails details)
    {
        return shops.CreateAsync(details);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ShopResponse>> Get(Guid id)
    {
        var shop = await shops.GetAsync(id);
        if (shop is null)
        {
            return NotFound();
        }

        return shop;
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ShopResponse>> Update(Guid id, ShopDetails details)
    {
        var shop = await shops.UpdateAsync(id, details);
        if (shop is null)
        {
            return NotFound();
        }

        return shop;
    }

    [HttpGet("{id:guid}/health-checks")]
    public async Task<ActionResult<IReadOnlyList<HealthCheckResponse>>> ListHealthChecks(Guid id)
    {
        var all = await healthChecks.ListAsync(id);
        if (all is null)
        {
            return NotFound();
        }

        return Ok(all);
    }

    [HttpPost("{id:guid}/health-checks")]
    public async Task<ActionResult<HealthCheckResponse>> RunHealthCheck(Guid id)
    {
        var healthCheck = await healthChecks.RunAsync(id);
        if (healthCheck is null)
        {
            return NotFound();
        }

        return healthCheck;
    }

    [HttpGet("{id:guid}/health-checks/latest")]
    public async Task<ActionResult<HealthCheckResponse>> GetLatestHealthCheck(Guid id)
    {
        var healthCheck = await healthChecks.GetLatestAsync(id);
        if (healthCheck is null)
        {
            return NotFound();
        }

        return healthCheck;
    }
}
