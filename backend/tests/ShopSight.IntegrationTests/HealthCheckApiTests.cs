using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using ShopSight.Application.HealthChecks;
using ShopSight.Infrastructure.Data;
using ShopSight.IntegrationTests.Support;

namespace ShopSight.IntegrationTests;

public class HealthCheckApiTests
{
    [Test]
    public async Task RunHealthCheck_ThenGetLatest_ReturnsTheSameResult()
    {
        using var client = TestEnvironment.Factory.CreateClient();
        var shop = await client.CreateShopAsync(ApiClient.ValidShop);

        var run = await client.PostAsync($"/api/shops/{shop.Id}/health-checks", null);
        var created = await run.Content.ReadFromJsonAsync<HealthCheckResponse>();
        var latest = await client.GetFromJsonAsync<HealthCheckResponse>($"/api/shops/{shop.Id}/health-checks/latest");

        Assert.Multiple(() =>
        {
            Assert.That(run.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(latest!.Id, Is.EqualTo(created!.Id));
            Assert.That(latest.Results, Has.Count.EqualTo(28));
            Assert.That(latest.VisibilityRate, Is.EqualTo(25));
            Assert.That(latest.AccuracyRate, Is.EqualTo(55));
            Assert.That(latest.Results.SelectMany(result => result.Problems).Any(problem => problem is { Field: "closedDays", Claimed: "週一有開", Severity: "high" }), Is.True);
            Assert.That(latest.Results.Where(result => !result.Question.Branded).SelectMany(result => result.Rivals), Has.Member("青禾餐館"));
        });
    }

    [Test]
    public async Task RunHealthCheck_TwiceWithinCooldown_Returns429()
    {
        using var client = TestEnvironment.Factory.CreateClient();
        var shop = await client.CreateShopAsync(ApiClient.ValidShop);

        await client.PostAsync($"/api/shops/{shop.Id}/health-checks", null);
        var second = await client.PostAsync($"/api/shops/{shop.Id}/health-checks", null);
        var problem = await second.Content.ReadFromJsonAsync<ProblemDetails>();

        Assert.Multiple(() =>
        {
            Assert.That(second.StatusCode, Is.EqualTo(HttpStatusCode.TooManyRequests));
            Assert.That(problem!.Detail, Is.EqualTo("同一家店 10 分鐘內只能健檢一次，請稍後再試"));
            Assert.That(problem.Extensions.ContainsKey("field"), Is.False);
        });
    }

    [Test]
    public async Task RunHealthCheck_ForDemoShop_AllowsRepeatedRuns()
    {
        using var client = TestEnvironment.Factory.CreateClient();

        var first = await client.PostAsync($"/api/shops/{DemoData.ShopId}/health-checks", null);
        var second = await client.PostAsync($"/api/shops/{DemoData.ShopId}/health-checks", null);

        Assert.Multiple(() =>
        {
            Assert.That(first.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(second.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        });
    }

    [Test]
    public async Task RunHealthCheck_ForDemoShopWithFixedFields_ImprovesScores()
    {
        using var client = TestEnvironment.Factory.CreateClient();

        var before = await RunAsync(client, DemoData.ShopId, []);
        var after = await RunAsync(client, DemoData.ShopId, ["visibility", "closedDays", "closeTime"]);

        Assert.Multiple(() =>
        {
            Assert.That(after.VisibilityRate, Is.GreaterThan(before.VisibilityRate));
            Assert.That(after.AccuracyRate, Is.GreaterThan(before.AccuracyRate));
            Assert.That(after.Results.SelectMany(result => result.Problems).Select(problem => problem.Field), Has.No.Member("closedDays"));
        });
    }

    [Test]
    public async Task RunHealthCheck_ForRealShop_IgnoresFixedFields()
    {
        using var client = TestEnvironment.Factory.CreateClient();
        var shop = await client.CreateShopAsync(ApiClient.ValidShop);

        var result = await RunAsync(client, shop.Id, ["visibility", "closedDays"]);

        Assert.Multiple(() =>
        {
            Assert.That(result.VisibilityRate, Is.EqualTo(25));
            Assert.That(result.AccuracyRate, Is.EqualTo(55));
        });
    }

    private static async Task<HealthCheckResponse> RunAsync(HttpClient client, Guid shopId, string[] fixedFields)
    {
        var response = await client.PostAsJsonAsync($"/api/shops/{shopId}/health-checks", new RunHealthCheckRequest { FixedFields = fixedFields });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<HealthCheckResponse>())!;
    }

    [Test]
    public async Task RunHealthCheck_ForUnknownShop_Returns404()
    {
        using var client = TestEnvironment.Factory.CreateClient();

        var response = await client.PostAsync($"/api/shops/{Guid.NewGuid()}/health-checks", null);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    public async Task GetLatest_BeforeAnyHealthCheck_Returns404()
    {
        using var client = TestEnvironment.Factory.CreateClient();
        var shop = await client.CreateShopAsync(ApiClient.ValidShop);

        var response = await client.GetAsync($"/api/shops/{shop.Id}/health-checks/latest");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    public async Task ListHealthChecks_ReturnsNewestFirst()
    {
        using var client = TestEnvironment.Factory.CreateClient();
        var shop = await client.CreateShopAsync(ApiClient.ValidShop);
        await client.PostAsync($"/api/shops/{shop.Id}/health-checks", null);

        var all = await client.GetFromJsonAsync<List<HealthCheckResponse>>($"/api/shops/{shop.Id}/health-checks");

        Assert.That(all, Has.Count.EqualTo(1));
    }
}
