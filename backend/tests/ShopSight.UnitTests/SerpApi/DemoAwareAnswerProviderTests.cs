using ShopSight.Application.HealthChecks;
using ShopSight.Domain.HealthChecks;
using ShopSight.Infrastructure.HealthChecks;

namespace ShopSight.UnitTests.SerpApi;

public class DemoAwareAnswerProviderTests
{
    [Test]
    public void AskAsync_ForShopCreatedByOwner_CallsSerpApi()
    {
        var shop = TestShops.Create();
        var stub = new StubSerpApi([]);
        var provider = new DemoAwareAnswerProvider(new SerpApiAnswerProvider(new HttpClient(stub), "test-key"), new FakeAnswerProvider());

        Assert.ThrowsAsync<AnswersUnavailableException>(() => provider.AskAsync(shop, HealthCheckQuestions.For(shop)));
        Assert.That(stub.Requests, Is.Not.Empty);
    }
}
