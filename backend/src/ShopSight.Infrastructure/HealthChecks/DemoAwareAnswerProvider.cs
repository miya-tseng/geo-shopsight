using ShopSight.Application.HealthChecks;
using ShopSight.Domain.HealthChecks;
using ShopSight.Domain.Shops;

namespace ShopSight.Infrastructure.HealthChecks;

public class DemoAwareAnswerProvider(IAnswerProvider realProvider, FakeAnswerProvider demoProvider, DemoShops demoShops) : IAnswerProvider
{
    public Task<IReadOnlyList<AiAnswer>> AskAsync(Shop shop, IReadOnlyList<Question> questions) =>
        demoShops.Contains(shop.Id) ? demoProvider.AskAsync(shop, questions) : realProvider.AskAsync(shop, questions);
}
