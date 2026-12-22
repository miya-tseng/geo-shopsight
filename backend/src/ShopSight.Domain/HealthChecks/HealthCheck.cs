using ShopSight.Domain.Shops;

namespace ShopSight.Domain.HealthChecks;

public class HealthCheck
{
    public static readonly TimeSpan Cooldown = TimeSpan.FromMinutes(10);

    private HealthCheck()
    {
    }

    public Guid Id { get; private set; }

    public Guid ShopId { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public int VisibilityRate { get; private set; }

    public int AccuracyRate { get; private set; }

    public IReadOnlyList<CheckResult> Results { get; private set; } = [];

    public static void EnsureCanRun(HealthCheck? latest, DateTimeOffset now)
    {
        if (latest is not null && now - latest.CreatedAt < Cooldown)
        {
            throw new HealthCheckTooFrequentException(Cooldown);
        }
    }

    public static HealthCheck Create(Shop shop, IReadOnlyList<AiAnswer> answers, DateTimeOffset now)
    {
        var results = answers.Select(answer => new CheckResult(
            answer.Platform,
            answer.Question,
            answer.Text,
            answer.MentionsShop,
            ProblemsOf(shop, answer))
        {
            Rivals = answer.Rivals,
            References = answer.References,
        }).ToList();

        return new HealthCheck
        {
            Id = Guid.NewGuid(),
            ShopId = shop.Id,
            CreatedAt = now,
            VisibilityRate = Percent(results.Where(result => !result.Question.Branded), result => result.MentionsShop),
            AccuracyRate = Percent(results.Where(result => result.Question.Branded), result => result.Problems.Count == 0),
            Results = results,
        };
    }

    private static IReadOnlyList<Problem> ProblemsOf(Shop shop, AiAnswer answer)
    {
        if (answer.Question.Branded)
        {
            return FactChecker.Check(shop, answer.Claims);
        }

        return answer.MentionsShop ? [] : [new Problem("visibility", "沒有推薦你", $"{shop.Name}符合條件", FactChecker.Medium)];
    }

    private static int Percent(IEnumerable<CheckResult> results, Func<CheckResult, bool> passes)
    {
        var list = results.ToList();
        return list.Count == 0 ? 0 : (int)Math.Round(100.0 * list.Count(passes) / list.Count);
    }
}
