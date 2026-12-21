using Microsoft.AspNetCore.Mvc;
using ShopSight.Application.Shops;
using ShopSight.Domain.Shops;

namespace ShopSight.Api.Controllers;

[ApiController]
[Route("api/shops")]
public class ShopsController(ShopService shops) : ControllerBase
{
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
}
