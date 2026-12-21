namespace ShopSight.Domain.HealthChecks;

public record AiAnswer(string Platform, Question Question, string Text, bool MentionsShop, AnswerClaims Claims);
