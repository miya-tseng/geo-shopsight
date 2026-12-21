using ShopSight.Domain.HealthChecks;

namespace ShopSight.UnitTests.HealthChecks;

public class HealthCheckTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 21, 12, 0, 0, TimeSpan.Zero);

    private static readonly Question Scenario = new("scenario", false, "找聚餐的餐廳");

    private static readonly Question Hours = new("hours", true, "週一有開嗎？");

    private static AiAnswer Answer(Question question, bool mentionsShop, AnswerClaims? claims = null) =>
        new("chatgpt", question, "回答", mentionsShop, claims ?? new AnswerClaims());

    [Test]
    public void Create_CalculatesVisibilityAndAccuracy()
    {
        AiAnswer[] answers =
        [
            Answer(Scenario, mentionsShop: true),
            Answer(Scenario, mentionsShop: false),
            Answer(Scenario, mentionsShop: false),
            Answer(Scenario, mentionsShop: false),
            Answer(Hours, mentionsShop: true),
            Answer(Hours, mentionsShop: true, new AnswerClaims(OpenOn: DayOfWeek.Monday)),
        ];

        var healthCheck = HealthCheck.Create(TestShops.Create(), answers, Now);

        Assert.Multiple(() =>
        {
            Assert.That(healthCheck.VisibilityRate, Is.EqualTo(25));
            Assert.That(healthCheck.AccuracyRate, Is.EqualTo(50));
            Assert.That(healthCheck.Results, Has.Count.EqualTo(6));
        });
    }

    [Test]
    public void Create_WhenNotRecommended_ReportsVisibilityProblem()
    {
        var healthCheck = HealthCheck.Create(TestShops.Create(), [Answer(Scenario, mentionsShop: false)], Now);

        Assert.That(healthCheck.Results[0].Problems.Single().Field, Is.EqualTo("visibility"));
    }

    [Test]
    public void EnsureCanRun_WithinCooldown_Throws()
    {
        var latest = HealthCheck.Create(TestShops.Create(), [], Now);

        Assert.Throws<HealthCheckTooFrequentException>(() => HealthCheck.EnsureCanRun(latest, Now.AddMinutes(9)));
    }

    [Test]
    public void EnsureCanRun_AfterCooldown_IsAllowed()
    {
        var latest = HealthCheck.Create(TestShops.Create(), [], Now);

        Assert.DoesNotThrow(() => HealthCheck.EnsureCanRun(latest, Now.AddMinutes(10)));
    }

    [Test]
    public void EnsureCanRun_WithoutPreviousCheck_IsAllowed()
    {
        Assert.DoesNotThrow(() => HealthCheck.EnsureCanRun(null, Now));
    }
}
