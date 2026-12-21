using ShopSight.Domain.HealthChecks;

namespace ShopSight.UnitTests.HealthChecks;

public class FactCheckerTests
{
    [Test]
    public void Check_WhenAiSaysOpenOnClosedDay_ReportsHighSeverity()
    {
        var problem = FactChecker.Check(TestShops.Create(), new AnswerClaims(OpenOn: DayOfWeek.Monday)).Single();

        Assert.Multiple(() =>
        {
            Assert.That(problem.Field, Is.EqualTo("closedDays"));
            Assert.That(problem.Claimed, Is.EqualTo("週一有開"));
            Assert.That(problem.Truth, Is.EqualTo("週一公休"));
            Assert.That(problem.Severity, Is.EqualTo(FactChecker.High));
        });
    }

    [Test]
    public void Check_WhenAiSaysOpenOnBusinessDay_ReportsNothing()
    {
        Assert.That(FactChecker.Check(TestShops.Create(), new AnswerClaims(OpenOn: DayOfWeek.Tuesday)), Is.Empty);
    }

    [Test]
    public void Check_WhenClaimsMatchShop_ReportsNothing()
    {
        var claims = new AnswerClaims(CloseTime: new TimeOnly(21, 0), Reservation: "phone", PriceRange: "300_600", TimeLimitMinutes: 90);

        Assert.That(FactChecker.Check(TestShops.Create(), claims), Is.Empty);
    }

    [Test]
    public void Check_WhenAiSaysNothing_ReportsNothing()
    {
        Assert.That(FactChecker.Check(TestShops.Create(), new AnswerClaims()), Is.Empty);
    }

    [Test]
    public void Check_WithWrongDetails_ReportsEachFieldAsMedium()
    {
        var claims = new AnswerClaims(CloseTime: new TimeOnly(22, 0), Reservation: "online", PriceRange: "over_1000", TimeLimitMinutes: 60);

        var problems = FactChecker.Check(TestShops.Create(), claims);

        Assert.Multiple(() =>
        {
            Assert.That(problems.Select(problem => problem.Field), Is.EquivalentTo(new[] { "closeTime", "reservation", "priceRange", "timeLimitMinutes" }));
            Assert.That(problems.Select(problem => problem.Severity), Is.All.EqualTo(FactChecker.Medium));
        });
    }

    [Test]
    public void Check_WhenAiSaysClosedDown_ReportsHighSeverity()
    {
        var problem = FactChecker.Check(TestShops.Create(), new AnswerClaims(ClosedDown: true)).Single();

        Assert.That(problem.Severity, Is.EqualTo(FactChecker.High));
    }
}
