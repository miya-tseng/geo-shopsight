namespace ShopSight.Application.HealthChecks;

public class DemoShops(IReadOnlyCollection<Guid> shopIds)
{
    public bool Contains(Guid shopId) => shopIds.Contains(shopId);
}
