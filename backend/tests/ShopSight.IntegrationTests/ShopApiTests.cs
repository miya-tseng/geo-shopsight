using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using ShopSight.Application.Shops;
using ShopSight.Infrastructure.Data;
using ShopSight.IntegrationTests.Support;

namespace ShopSight.IntegrationTests;

public class ShopApiTests
{
    [Test]
    public async Task CreateShop_ThenGet_ReturnsSavedValues()
    {
        using var client = TestEnvironment.Factory.CreateClient();

        var created = await client.CreateShopAsync(ApiClient.ValidShop);
        var shop = await client.GetFromJsonAsync<ShopResponse>($"/api/shops/{created.Id}");

        Assert.Multiple(() =>
        {
            Assert.That(shop!.Name, Is.EqualTo("巷口小館 二代店"));
            Assert.That(shop.OpenTime, Is.EqualTo("11:30"));
            Assert.That(shop.ClosedDays, Is.EqualTo(new[] { 1 }));
            Assert.That(shop.PriceRange, Is.EqualTo("300_600"));
        });
    }

    [Test]
    public async Task CreateShop_WithBlankName_Returns422()
    {
        using var client = TestEnvironment.Factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/shops", ApiClient.ValidShop with { Name = " " });
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();

        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.UnprocessableEntity));
            Assert.That(problem!.Extensions["field"]!.ToString(), Is.EqualTo("name"));
            Assert.That(problem.Detail, Is.EqualTo("請填寫店名"));
        });
    }

    [Test]
    public async Task CreateShop_WithSqlInjectionText_StoresItAsPlainText()
    {
        const string name = "x'); DROP TABLE shops; --";
        using var client = TestEnvironment.Factory.CreateClient();

        var created = await client.CreateShopAsync(ApiClient.ValidShop with { Name = name });
        var shop = await client.GetFromJsonAsync<ShopResponse>($"/api/shops/{created.Id}");
        var seeded = await client.GetAsync($"/api/shops/{DemoData.ShopId}");

        Assert.Multiple(() =>
        {
            Assert.That(shop!.Name, Is.EqualTo(name));
            Assert.That(seeded.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        });
    }

    [Test]
    public async Task GetShop_WithUnknownId_Returns404()
    {
        using var client = TestEnvironment.Factory.CreateClient();

        var response = await client.GetAsync($"/api/shops/{Guid.NewGuid()}");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    public async Task UpdateShop_ThenGet_ReturnsUpdatedValues()
    {
        using var client = TestEnvironment.Factory.CreateClient();
        var created = await client.CreateShopAsync(ApiClient.ValidShop);

        var response = await client.PutAsJsonAsync($"/api/shops/{created.Id}", ApiClient.ValidShop with { CloseTime = "22:00", ClosedDays = [2] });
        var shop = await client.GetFromJsonAsync<ShopResponse>($"/api/shops/{created.Id}");

        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(shop!.CloseTime, Is.EqualTo("22:00"));
            Assert.That(shop.ClosedDays, Is.EqualTo(new[] { 2 }));
        });
    }

    [Test]
    public async Task UpdateShop_WithInvalidTimeLimit_Returns422AndKeepsOldValues()
    {
        using var client = TestEnvironment.Factory.CreateClient();
        var created = await client.CreateShopAsync(ApiClient.ValidShop);

        var response = await client.PutAsJsonAsync($"/api/shops/{created.Id}", ApiClient.ValidShop with { TimeLimitMinutes = 10 });
        var shop = await client.GetFromJsonAsync<ShopResponse>($"/api/shops/{created.Id}");

        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.UnprocessableEntity));
            Assert.That(shop!.TimeLimitMinutes, Is.EqualTo(90));
        });
    }

    [TestCase("closedDays")]
    [TestCase("timeLimitMinutes")]
    public async Task UpdateShop_WithoutAmbiguousField_Returns422AndKeepsOldValues(string field)
    {
        using var client = TestEnvironment.Factory.CreateClient();
        var created = await client.CreateShopAsync(ApiClient.ValidShop);
        var body = JsonSerializer.SerializeToNode(ApiClient.ValidShop, JsonSerializerOptions.Web)!.AsObject();
        body.Remove(field);

        var response = await client.PutAsync($"/api/shops/{created.Id}", JsonContent.Create(body));
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        var shop = await client.GetFromJsonAsync<ShopResponse>($"/api/shops/{created.Id}");

        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.UnprocessableEntity));
            Assert.That(problem!.Extensions["field"]!.ToString(), Is.EqualTo(field));
            Assert.That(shop!.TimeLimitMinutes, Is.EqualTo(90));
            Assert.That(shop.ClosedDays, Is.EqualTo(new[] { 1 }));
        });
    }

    [Test]
    public async Task UpdateShop_WithExplicitNullTimeLimit_MeansNoLimit()
    {
        using var client = TestEnvironment.Factory.CreateClient();
        var created = await client.CreateShopAsync(ApiClient.ValidShop);

        await client.PutAsJsonAsync($"/api/shops/{created.Id}", ApiClient.ValidShop with { TimeLimitMinutes = null });
        var shop = await client.GetFromJsonAsync<ShopResponse>($"/api/shops/{created.Id}");

        Assert.That(shop!.TimeLimitMinutes, Is.Null);
    }

    [Test]
    public async Task CreateShop_WithWrongType_Returns422WithoutInternalNames()
    {
        using var client = TestEnvironment.Factory.CreateClient();
        var body = JsonSerializer.SerializeToNode(ApiClient.ValidShop, JsonSerializerOptions.Web)!.AsObject();
        body["timeLimitMinutes"] = "abc";

        var response = await client.PostAsync("/api/shops", JsonContent.Create(body));
        var text = await response.Content.ReadAsStringAsync();

        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.UnprocessableEntity));
            Assert.That(response.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/problem+json"));
            Assert.That(text, Does.Contain("\"field\":\"timeLimitMinutes\""));
            Assert.That(text, Does.Not.Contain("ShopSight."));
        });
    }

    [Test]
    public async Task CreateShop_WithEmptyBody_Returns422()
    {
        using var client = TestEnvironment.Factory.CreateClient();

        var response = await client.PostAsync("/api/shops", new StringContent("", System.Text.Encoding.UTF8, "application/json"));

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.UnprocessableEntity));
    }

    [Test]
    public async Task ListShops_IncludesDemoShop()
    {
        using var client = TestEnvironment.Factory.CreateClient();

        var shops = await client.GetFromJsonAsync<List<ShopResponse>>("/api/shops");

        Assert.That(shops!.Select(shop => shop.Id), Does.Contain(DemoData.ShopId));
    }

    [Test]
    public async Task ListShops_MarksOnlySeededShopsAsDemo()
    {
        using var client = TestEnvironment.Factory.CreateClient();
        var created = await client.CreateShopAsync(ApiClient.ValidShop);

        var shops = await client.GetFromJsonAsync<List<ShopResponse>>("/api/shops");

        Assert.Multiple(() =>
        {
            Assert.That(shops!.Single(shop => shop.Id == DemoData.ShopId).IsDemo, Is.True);
            Assert.That(shops!.Single(shop => shop.Id == created.Id).IsDemo, Is.False);
        });
    }
}
