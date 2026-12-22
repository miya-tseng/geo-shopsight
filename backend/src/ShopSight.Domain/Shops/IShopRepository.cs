namespace ShopSight.Domain.Shops;

public interface IShopRepository
{
    Task<IReadOnlyList<Shop>> ListAsync();

    Task<Shop?> FindAsync(Guid id);

    Task AddAsync(Shop shop);

    Task UpdateAsync(Shop shop);
}
