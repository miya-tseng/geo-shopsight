using ShopSight.Domain.HealthChecks;
using ShopSight.Domain.Shops;

namespace ShopSight.Application.HealthChecks;

public interface IDemoAnswerProvider
{
    Task<IReadOnlyList<AiAnswer>> AskAsync(Shop shop, IReadOnlyList<Question> questions, IReadOnlyCollection<string> fixedFields);
}
