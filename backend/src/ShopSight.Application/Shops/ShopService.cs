using ShopSight.Domain.Shops;

namespace ShopSight.Application.Shops;

public class ShopService(IShopRepository shops)
{
    public async Task<ShopResponse> CreateAsync(ShopDetails details)
    {
        var shop = Shop.Create(details);
        await shops.AddAsync(shop);
        return ShopResponse.From(shop);
    }

    public async Task<ShopResponse?> GetAsync(Guid id)
    {
        var shop = await shops.FindAsync(id);
        return shop is null ? null : ShopResponse.From(shop);
    }
}
