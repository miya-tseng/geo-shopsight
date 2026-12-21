namespace ShopSight.Domain.HealthChecks;

public record Problem(string Field, string Claimed, string Truth, string Severity);
