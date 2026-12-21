using ShopSight.IntegrationTests.Support;

namespace ShopSight.IntegrationTests;

[SetUpFixture]
public class TestEnvironment
{
    public static ShopSightApiFactory Factory { get; private set; } = null!;

    [OneTimeSetUp]
    public async Task StartAsync()
    {
        Factory = new ShopSightApiFactory();
        await Factory.InitializeAsync();
    }

    [OneTimeTearDown]
    public async Task StopAsync()
    {
        await Factory.DisposeAsync();
    }
}
