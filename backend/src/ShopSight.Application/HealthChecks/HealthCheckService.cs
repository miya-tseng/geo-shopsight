using ShopSight.Domain.HealthChecks;
using ShopSight.Domain.Shops;

namespace ShopSight.Application.HealthChecks;

public class HealthCheckService(
    IShopRepository shops,
    IHealthCheckRepository healthChecks,
    IAnswerProvider answerProvider,
    IDemoAnswerProvider demoAnswerProvider,
    DemoShops demoShops,
    TimeProvider timeProvider)
{
    public async Task<HealthCheckResponse?> RunAsync(Guid shopId, IReadOnlyCollection<string> fixedFields)
    {
        var shop = await shops.FindAsync(shopId);
        if (shop is null)
        {
            return null;
        }

        var now = timeProvider.GetUtcNow();
        var isDemo = demoShops.Contains(shop.Id);
        if (!isDemo)
        {
            HealthCheck.EnsureCanRun(await healthChecks.FindLatestAsync(shopId), now);
        }

        var questions = HealthCheckQuestions.For(shop);
        var answers = isDemo
            ? await demoAnswerProvider.AskAsync(shop, questions, fixedFields)
            : await answerProvider.AskAsync(shop, questions);
        var healthCheck = HealthCheck.Create(shop, answers, now);
        await healthChecks.AddAsync(healthCheck);
        return HealthCheckResponse.From(healthCheck);
    }

    public async Task<IReadOnlyList<HealthCheckResponse>?> ListAsync(Guid shopId)
    {
        if (await shops.FindAsync(shopId) is null)
        {
            return null;
        }

        var all = await healthChecks.ListAsync(shopId);
        return all.Select(HealthCheckResponse.From).ToList();
    }

    public async Task<HealthCheckResponse?> GetLatestAsync(Guid shopId)
    {
        var healthCheck = await healthChecks.FindLatestAsync(shopId);
        return healthCheck is null ? null : HealthCheckResponse.From(healthCheck);
    }
}
