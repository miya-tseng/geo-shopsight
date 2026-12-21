using System.Net;

namespace ShopSight.IntegrationTests;

public class ApiSkeletonTests
{
    [Test]
    public async Task Health_WithDatabaseRunning_ReturnsHealthy()
    {
        using var client = TestEnvironment.Factory.CreateClient();

        var response = await client.GetAsync("/health");

        Assert.Multiple(async () =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(await response.Content.ReadAsStringAsync(), Is.EqualTo("Healthy"));
        });
    }

    [Test]
    public async Task UnknownRoute_ReturnsProblemDetailsWithoutInternals()
    {
        using var client = TestEnvironment.Factory.CreateClient();

        var response = await client.GetAsync("/api/does-not-exist");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(response.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/problem+json"));
            Assert.That(body, Does.Not.Contain("   at "));
        });
    }

    [Test]
    public async Task OpenApiDocument_OutsideDevelopment_IsNotExposed()
    {
        using var client = TestEnvironment.Factory.CreateClient();

        var response = await client.GetAsync("/openapi/v1.json");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }
}
