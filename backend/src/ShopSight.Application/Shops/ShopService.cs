using ShopSight.Domain.HealthChecks;
using ShopSight.Domain.Shops;

namespace ShopSight.Application.Shops;

public class ShopService(IShopRepository shops, IHealthCheckRepository healthChecks)
{
    public async Task<ShopResponse> CreateAsync(ShopDetails details)
    {
        var shop = Shop.Create(details);
        await shops.AddAsync(shop);
        return ShopResponse.From(shop);
    }

    public async Task<IReadOnlyList<ShopResponse>> ListAsync()
    {
        var all = await shops.ListAsync();
        return all.Select(ShopResponse.From).ToList();
    }

    public async Task<ShopResponse?> UpdateAsync(Guid id, ShopDetails details)
    {
        var shop = await shops.FindAsync(id);
        if (shop is null)
        {
            return null;
        }

        shop.Update(details);
        await shops.UpdateAsync(shop);
        return ShopResponse.From(shop);
    }

    public async Task<ShopResponse?> GetAsync(Guid id)
    {
        var shop = await shops.FindAsync(id);
        return shop is null ? null : ShopResponse.From(shop);
    }

    public async Task<ShopResponse?> ResetDemoAsync()
    {
        var all = await shops.ListAsync();
        var demo = all.FirstOrDefault(shop => shop.IsDemo);
        if (demo is null)
        {
            return null;
        }

        demo.Update(DemoShop.Defaults);
        await shops.UpdateAsync(demo);
        await healthChecks.DeleteAllAsync(demo.Id);
        return ShopResponse.From(demo);
    }
}
