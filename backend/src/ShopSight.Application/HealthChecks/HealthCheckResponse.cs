using ShopSight.Domain.HealthChecks;

namespace ShopSight.Application.HealthChecks;

public class HealthCheckResponse
{
    public Guid Id { get; init; }

    public Guid ShopId { get; init; }

    public DateTimeOffset CreatedAt { get; init; }

    public int VisibilityRate { get; init; }

    public int AccuracyRate { get; init; }

    public IReadOnlyList<CheckResult> Results { get; init; } = [];

    public static HealthCheckResponse From(HealthCheck healthCheck) => new()
    {
        Id = healthCheck.Id,
        ShopId = healthCheck.ShopId,
        CreatedAt = healthCheck.CreatedAt,
        VisibilityRate = healthCheck.VisibilityRate,
        AccuracyRate = healthCheck.AccuracyRate,
        Results = healthCheck.Results,
    };
}
