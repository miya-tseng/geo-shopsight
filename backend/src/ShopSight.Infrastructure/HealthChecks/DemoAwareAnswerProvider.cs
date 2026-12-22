using ShopSight.Application.HealthChecks;
using ShopSight.Domain.HealthChecks;
using ShopSight.Domain.Shops;

namespace ShopSight.Infrastructure.HealthChecks;

public class DemoAwareAnswerProvider(IAnswerProvider realProvider, FakeAnswerProvider demoProvider) : IAnswerProvider
{
    public Task<IReadOnlyList<AiAnswer>> AskAsync(Shop shop, IReadOnlyList<Question> questions) =>
        shop.IsDemo ? demoProvider.AskAsync(shop, questions) : realProvider.AskAsync(shop, questions);
}
