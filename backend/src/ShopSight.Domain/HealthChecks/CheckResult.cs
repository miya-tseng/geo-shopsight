namespace ShopSight.Domain.HealthChecks;

public record CheckResult(string Platform, Question Question, string Answer, bool MentionsShop, IReadOnlyList<Problem> Problems);
