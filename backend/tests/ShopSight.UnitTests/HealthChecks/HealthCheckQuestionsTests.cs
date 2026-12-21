using ShopSight.Domain.HealthChecks;

namespace ShopSight.UnitTests.HealthChecks;

public class HealthCheckQuestionsTests
{
    [Test]
    public void For_CreatesTwoUnbrandedAndFiveBrandedQuestions()
    {
        var questions = HealthCheckQuestions.For(TestShops.Create());

        Assert.Multiple(() =>
        {
            Assert.That(questions.Count(question => !question.Branded), Is.EqualTo(2));
            Assert.That(questions.Count(question => question.Branded), Is.EqualTo(5));
        });
    }

    [Test]
    public void For_AsksAboutTheClosedDay()
    {
        var hours = HealthCheckQuestions.For(TestShops.Create()).Single(question => question.Kind == "hours");

        Assert.That(hours.Text, Is.EqualTo("巷口小館週一有開嗎？幾點關門？"));
    }
}
