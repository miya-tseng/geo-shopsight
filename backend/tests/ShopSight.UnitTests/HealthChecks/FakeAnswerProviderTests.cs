using ShopSight.Domain.HealthChecks;
using ShopSight.Infrastructure.HealthChecks;

namespace ShopSight.UnitTests.HealthChecks;

public class FakeAnswerProviderTests
{
    private static async Task<HealthCheck> RunAsync(params string[] fixedFields)
    {
        var shop = TestShops.Create();
        var answers = await new FakeAnswerProvider().AskAsync(shop, HealthCheckQuestions.For(shop), fixedFields);
        return HealthCheck.Create(shop, answers, DateTimeOffset.UnixEpoch);
    }

    private static IEnumerable<string> ProblemFields(HealthCheck healthCheck) =>
        healthCheck.Results.SelectMany(result => result.Problems).Select(problem => problem.Field).Distinct();

    [Test]
    public async Task AskAsync_WithoutFixes_HasEveryKindOfProblem()
    {
        var healthCheck = await RunAsync();

        Assert.That(ProblemFields(healthCheck), Is.EquivalentTo(new[] { "visibility", "status", "closedDays", "closeTime", "reservation", "priceRange", "timeLimitMinutes" }));
    }

    [Test]
    public async Task AskAsync_WithFixedFields_RemovesOnlyThoseProblems()
    {
        var healthCheck = await RunAsync("closedDays", "priceRange");

        Assert.That(ProblemFields(healthCheck), Is.EquivalentTo(new[] { "visibility", "status", "closeTime", "reservation", "timeLimitMinutes" }));
    }

    [Test]
    public async Task AskAsync_WithEveryFieldFixed_ScoresFullMarks()
    {
        var before = await RunAsync();
        var after = await RunAsync("visibility", "status", "closedDays", "closeTime", "reservation", "priceRange", "timeLimitMinutes");

        Assert.Multiple(() =>
        {
            Assert.That(before.VisibilityRate, Is.EqualTo(25));
            Assert.That(before.AccuracyRate, Is.EqualTo(55));
            Assert.That(after.VisibilityRate, Is.EqualTo(100));
            Assert.That(after.AccuracyRate, Is.EqualTo(100));
        });
    }
}
