using ShopSight.Domain.Shops;
using ShopSight.Infrastructure.Data;

namespace ShopSight.Infrastructure.Shops;

public class ShopRepository(AppDbContext dbContext) : IShopRepository
{
    public async Task<Shop?> FindAsync(Guid id)
    {
        return await dbContext.Shops.FindAsync(id);
    }

    public async Task AddAsync(Shop shop)
    {
        dbContext.Shops.Add(shop);
        await dbContext.SaveChangesAsync();
    }
}
