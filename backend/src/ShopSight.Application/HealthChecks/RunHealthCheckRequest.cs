namespace ShopSight.Application.HealthChecks;

public class RunHealthCheckRequest
{
    public IReadOnlyList<string> FixedFields { get; init; } = [];
}
