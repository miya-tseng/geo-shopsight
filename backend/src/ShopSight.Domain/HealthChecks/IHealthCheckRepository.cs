namespace ShopSight.Domain.HealthChecks;

public interface IHealthCheckRepository
{
    Task<HealthCheck?> FindLatestAsync(Guid shopId);

    Task AddAsync(HealthCheck healthCheck);
}
