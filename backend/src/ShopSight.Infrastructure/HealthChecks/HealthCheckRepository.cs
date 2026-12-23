using Microsoft.EntityFrameworkCore;
using ShopSight.Domain.HealthChecks;
using ShopSight.Infrastructure.Data;

namespace ShopSight.Infrastructure.HealthChecks;

public class HealthCheckRepository(AppDbContext dbContext) : IHealthCheckRepository
{
    public Task<HealthCheck?> FindLatestAsync(Guid shopId) =>
        dbContext.HealthChecks
            .Where(healthCheck => healthCheck.ShopId == shopId)
            .OrderByDescending(healthCheck => healthCheck.CreatedAt)
            .FirstOrDefaultAsync();

    public async Task<IReadOnlyList<HealthCheck>> ListAsync(Guid shopId) =>
        await dbContext.HealthChecks
            .Where(healthCheck => healthCheck.ShopId == shopId)
            .OrderByDescending(healthCheck => healthCheck.CreatedAt)
            .ToListAsync();

    public async Task AddAsync(HealthCheck healthCheck)
    {
        dbContext.HealthChecks.Add(healthCheck);
        await dbContext.SaveChangesAsync();
    }

    public Task DeleteAllAsync(Guid shopId) =>
        dbContext.HealthChecks
            .Where(healthCheck => healthCheck.ShopId == shopId)
            .ExecuteDeleteAsync();
}
