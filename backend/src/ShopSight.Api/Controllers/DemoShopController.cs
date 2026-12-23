using Microsoft.AspNetCore.Mvc;
using ShopSight.Application.Shops;

namespace ShopSight.Api.Controllers;

[ApiController]
[Route("api/demo-shop")]
public class DemoShopController(ShopService shops) : ControllerBase
{
    // 只會重設示範店：刪除它的健檢紀錄，店家資料回到預設值。真實店家不受影響。
    [HttpPost("reset")]
    public async Task<ActionResult<ShopResponse>> Reset()
    {
        var shop = await shops.ResetDemoAsync();
        if (shop is null)
        {
            return NotFound();
        }

        return shop;
    }
}
