using ShopSight.Application.HealthChecks;
using ShopSight.Domain.Shops;

namespace ShopSight.Application.Shops;

public class ShopService(IShopRepository shops, DemoShops demoShops)
{
    public async Task<ShopResponse> CreateAsync(ShopDetails details)
    {
        var shop = Shop.Create(details);
        await shops.AddAsync(shop);
        return ToResponse(shop);
    }

    public async Task<IReadOnlyList<ShopResponse>> ListAsync()
    {
        var all = await shops.ListAsync();
        return all.Select(ToResponse).ToList();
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
        return ToResponse(shop);
    }

    public async Task<ShopResponse?> GetAsync(Guid id)
    {
        var shop = await shops.FindAsync(id);
        return shop is null ? null : ToResponse(shop);
    }

    private ShopResponse ToResponse(Shop shop) => ShopResponse.From(shop, demoShops.Contains(shop.Id));
}
