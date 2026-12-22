namespace ShopSight.Domain.HealthChecks;

public record CheckResult(string Platform, Question Question, string Answer, bool MentionsShop, IReadOnlyList<Problem> Problems)
{
    public IReadOnlyList<string> Rivals { get; init; } = [];

    public IReadOnlyList<Reference> References { get; init; } = [];
}
