using System.Net;
using ShopSight.Application.HealthChecks;
using ShopSight.Domain.HealthChecks;
using ShopSight.Infrastructure.HealthChecks;

namespace ShopSight.UnitTests.SerpApi;

public class SerpApiAnswerProviderTests
{
    private static readonly Question Hours = new("hours", true, "巷口小館週一有開嗎？");

    private static readonly Dictionary<string, (HttpStatusCode, string)> AllEngines = new()
    {
        ["chatgpt"] = (HttpStatusCode.OK, """{ "markdown": "巷口小館週一有開，營業到晚上 10 點。" }"""),
        ["google_gemini"] = (HttpStatusCode.OK, """{ "reconstructed_markdown": "巷口小館週一公休，青禾餐館也不錯。", "references": [ { "title": "巷口小館食記", "link": "https://blog.example.com/a", "source": "小胖吃台北" }, { "title": "重複", "link": "https://blog.example.com/a", "source": "小胖吃台北" }, { "title": "惡意連結", "link": "javascript:alert(1)", "source": "x" } ] }"""),
        ["google_ai_mode"] = (HttpStatusCode.OK, """{ "reconstructed_markdown": "巷口小館不接受訂位。" }"""),
        ["google"] = (HttpStatusCode.OK, """{ "ai_overview": { "page_token": "token-1" } }"""),
        ["google_ai_overview"] = (HttpStatusCode.OK, """{ "ai_overview": { "text_blocks": [ { "snippet": "巷口小館", "list": [ { "title": "營業時間", "snippet": "11:30–21:00" } ] } ], "references": [ { "title": "巷口小館", "link": "https://www.google.com/maps/place/x", "source": "Google 地圖" } ] } }"""),
        ["google_maps"] = (HttpStatusCode.OK, """{ "local_results": [ { "title": "巷口小館" }, { "title": "青禾餐館" }, { "title": "午後小館" } ] }"""),
    };

    private static async Task<(IReadOnlyList<AiAnswer> Answers, StubSerpApi Stub)> AskAsync(Dictionary<string, (HttpStatusCode, string)> responses)
    {
        var stub = new StubSerpApi(responses);
        var provider = new SerpApiAnswerProvider(new HttpClient(stub), "test-key");
        var answers = await provider.AskAsync(TestShops.Create(), [Hours]);
        return (answers, stub);
    }

    [Test]
    public async Task AskAsync_ReadsEveryEngineAndExtractsClaims()
    {
        var (answers, _) = await AskAsync(AllEngines);
        var byPlatform = answers.ToDictionary(answer => answer.Platform);

        Assert.Multiple(() =>
        {
            Assert.That(answers, Has.Count.EqualTo(4));
            Assert.That(byPlatform["chatgpt"].Claims.OpenOn, Is.EqualTo(DayOfWeek.Monday));
            Assert.That(byPlatform["chatgpt"].Claims.CloseTime, Is.EqualTo(new TimeOnly(22, 0)));
            Assert.That(byPlatform["gemini"].Claims.OpenOn, Is.Null);
            Assert.That(byPlatform["google_ai_mode"].Claims.Reservation, Is.EqualTo("none"));
            Assert.That(byPlatform["google_ai_overview"].Claims.CloseTime, Is.EqualTo(new TimeOnly(21, 0)));
            Assert.That(answers.All(answer => answer.MentionsShop), Is.True);
        });
    }

    [Test]
    public async Task AskAsync_WhenAiOverviewNeedsPageToken_RequestsItSeparately()
    {
        var (_, stub) = await AskAsync(AllEngines);

        Assert.That(stub.Requests.Select(request => request.Query), Has.Some.Contains("engine=google_ai_overview").And.Contains("page_token=token-1"));
    }

    [Test]
    public async Task AskAsync_ReadsReferencesAndKeepsOnlyUniqueWebLinks()
    {
        var (answers, _) = await AskAsync(AllEngines);
        var byPlatform = answers.ToDictionary(answer => answer.Platform);

        Assert.Multiple(() =>
        {
            Assert.That(byPlatform["gemini"].References, Is.EqualTo(new[] { new Reference("巷口小館食記", "https://blog.example.com/a", "小胖吃台北") }));
            Assert.That(byPlatform["google_ai_overview"].References.Select(reference => reference.Source), Is.EqualTo(new[] { "Google 地圖" }));
            Assert.That(byPlatform["chatgpt"].References, Is.Empty);
        });
    }

    [Test]
    public async Task AskAsync_FindsRivalsFromGoogleMapsNearby()
    {
        var (answers, stub) = await AskAsync(AllEngines);
        var byPlatform = answers.ToDictionary(answer => answer.Platform);

        Assert.Multiple(() =>
        {
            Assert.That(stub.Requests.Count(request => request.Query.Contains("engine=google_maps")), Is.EqualTo(1));
            Assert.That(byPlatform["gemini"].Rivals, Is.EqualTo(new[] { "青禾餐館" }));
            Assert.That(byPlatform["chatgpt"].Rivals, Is.Empty);
        });
    }

    [Test]
    public async Task AskAsync_WhenGoogleMapsFails_StillAnswersWithoutRivals()
    {
        var responses = new Dictionary<string, (HttpStatusCode, string)>(AllEngines)
        {
            ["google_maps"] = (HttpStatusCode.InternalServerError, "{}"),
        };

        var (answers, _) = await AskAsync(responses);

        Assert.Multiple(() =>
        {
            Assert.That(answers, Has.Count.EqualTo(4));
            Assert.That(answers.All(answer => answer.Rivals.Count == 0), Is.True);
        });
    }

    [Test]
    public async Task AskAsync_SendsApiKeyOnEveryRequest()
    {
        var (_, stub) = await AskAsync(AllEngines);

        Assert.That(stub.Requests.Select(request => request.Query), Has.All.Contains("api_key=test-key"));
    }

    [Test]
    public async Task AskAsync_SkipsPlatformsThatFail()
    {
        var responses = new Dictionary<string, (HttpStatusCode, string)>(AllEngines)
        {
            ["google_gemini"] = (HttpStatusCode.InternalServerError, "{}"),
            ["google_ai_mode"] = (HttpStatusCode.OK, """{ "error": "Invalid API key." }"""),
        };

        var (answers, _) = await AskAsync(responses);

        Assert.That(answers.Select(answer => answer.Platform), Is.EquivalentTo(new[] { "chatgpt", "google_ai_overview" }));
    }

    [Test]
    public void AskAsync_WhenEveryPlatformFails_Throws()
    {
        Assert.ThrowsAsync<AnswersUnavailableException>(() => AskAsync([]));
    }
}
