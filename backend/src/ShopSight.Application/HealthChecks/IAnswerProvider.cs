using ShopSight.Domain.HealthChecks;
using ShopSight.Domain.Shops;

namespace ShopSight.Application.HealthChecks;

public interface IAnswerProvider
{
    Task<IReadOnlyList<AiAnswer>> AskAsync(Shop shop, IReadOnlyList<Question> questions);
}
