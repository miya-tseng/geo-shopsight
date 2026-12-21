using ShopSight.Domain;

namespace ShopSight.Application.HealthChecks;

public class AnswersUnavailableException() : DomainException("目前無法取得 AI 回答，請稍後再試");
