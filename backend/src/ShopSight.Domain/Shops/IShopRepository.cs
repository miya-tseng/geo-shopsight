namespace ShopSight.Domain.Shops;

public interface IShopRepository
{
    Task<Shop?> FindAsync(Guid id);

    Task AddAsync(Shop shop);
}
