using System.Net;
using System.Net.Http.Json;
using ShopSight.Application.HealthChecks;
using ShopSight.Application.Shops;
using ShopSight.Infrastructure.Data;
using ShopSight.IntegrationTests.Support;

namespace ShopSight.IntegrationTests;

public class DemoShopApiTests
{
    [Test]
    public async Task ResetDemoShop_RestoresDefaultsAndDeletesOnlyItsHealthChecks()
    {
        using var client = TestEnvironment.Factory.CreateClient();
        var other = await client.CreateShopAsync(ApiClient.ValidShop);
        await client.PostAsync($"/api/shops/{other.Id}/health-checks", null);
        await client.PutAsJsonAsync($"/api/shops/{DemoData.ShopId}", DemoShop.Defaults with { Name = "改過的示範店", ClosedDays = [3] });
        await client.PostAsync($"/api/shops/{DemoData.ShopId}/health-checks", null);

        var reset = await client.PostAsync("/api/demo-shop/reset", null);
        var shop = await reset.Content.ReadFromJsonAsync<ShopResponse>();
        var demoLatest = await client.GetAsync($"/api/shops/{DemoData.ShopId}/health-checks/latest");
        var otherChecks = await client.GetFromJsonAsync<List<HealthCheckResponse>>($"/api/shops/{other.Id}/health-checks");

        Assert.Multiple(() =>
        {
            Assert.That(reset.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(shop!.Id, Is.EqualTo(DemoData.ShopId));
            Assert.That(shop.Name, Is.EqualTo("巷口小館"));
            Assert.That(shop.ClosedDays, Is.EqualTo(new[] { 1 }));
            Assert.That(shop.TimeLimitMinutes, Is.EqualTo(90));
            Assert.That(shop.IsDemo, Is.True);
            Assert.That(demoLatest.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(otherChecks, Has.Count.EqualTo(1));
        });
    }

    [Test]
    public async Task ResetDemoShop_AllowsHealthCheckAgainRightAway()
    {
        using var client = TestEnvironment.Factory.CreateClient();
        await client.PostAsync("/api/demo-shop/reset", null);
        await client.PostAsync($"/api/shops/{DemoData.ShopId}/health-checks", null);

        await client.PostAsync("/api/demo-shop/reset", null);
        var again = await client.PostAsync($"/api/shops/{DemoData.ShopId}/health-checks", null);

        Assert.That(again.StatusCode, Is.EqualTo(HttpStatusCode.OK));
    }
}
