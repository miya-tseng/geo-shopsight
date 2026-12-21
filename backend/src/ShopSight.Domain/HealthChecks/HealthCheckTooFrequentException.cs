namespace ShopSight.Domain.HealthChecks;

public class HealthCheckTooFrequentException(TimeSpan cooldown)
    : DomainException($"同一家店 {cooldown.TotalMinutes:0} 分鐘內只能健檢一次，請稍後再試");
