namespace ShopSight.Domain.HealthChecks;

public record AiAnswer(string Platform, Question Question, string Text, bool MentionsShop, AnswerClaims Claims)
{
    public IReadOnlyList<string> Rivals { get; init; } = [];

    public IReadOnlyList<Reference> References { get; init; } = [];
}
