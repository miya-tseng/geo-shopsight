using ShopSight.Application.HealthChecks;
using ShopSight.Domain.HealthChecks;
using ShopSight.Infrastructure.HealthChecks;

namespace ShopSight.UnitTests.SerpApi;

public class DemoAwareAnswerProviderTests
{
    [Test]
    public async Task AskAsync_ForDemoShop_UsesFakeAnswersWithoutCallingSerpApi()
    {
        var shop = TestShops.Create();
        var stub = new StubSerpApi([]);
        var provider = new DemoAwareAnswerProvider(new SerpApiAnswerProvider(new HttpClient(stub), "test-key"), new FakeAnswerProvider(), new DemoShops([shop.Id]));

        var answers = await provider.AskAsync(shop, HealthCheckQuestions.For(shop));

        Assert.Multiple(() =>
        {
            Assert.That(stub.Requests, Is.Empty);
            Assert.That(answers, Has.Count.EqualTo(28));
        });
    }

    [Test]
    public void AskAsync_ForRealShop_CallsSerpApi()
    {
        var shop = TestShops.Create();
        var stub = new StubSerpApi([]);
        var provider = new DemoAwareAnswerProvider(new SerpApiAnswerProvider(new HttpClient(stub), "test-key"), new FakeAnswerProvider(), new DemoShops([]));

        Assert.ThrowsAsync<AnswersUnavailableException>(() => provider.AskAsync(shop, HealthCheckQuestions.For(shop)));
        Assert.That(stub.Requests, Is.Not.Empty);
    }
}
