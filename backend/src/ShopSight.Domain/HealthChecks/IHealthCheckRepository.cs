namespace ShopSight.Domain.HealthChecks;

public interface IHealthCheckRepository
{
    Task<HealthCheck?> FindLatestAsync(Guid shopId);

    Task<IReadOnlyList<HealthCheck>> ListAsync(Guid shopId);

    Task AddAsync(HealthCheck healthCheck);

    Task DeleteAllAsync(Guid shopId);
}
