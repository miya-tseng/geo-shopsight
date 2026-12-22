using System.Text;
using System.Text.Json;
using ShopSight.Application.HealthChecks;
using ShopSight.Domain.HealthChecks;
using ShopSight.Domain.Shops;

namespace ShopSight.Infrastructure.HealthChecks;

public class SerpApiAnswerProvider(HttpClient http, string apiKey) : IAnswerProvider
{
    private static readonly string[] TextKeys = ["title", "snippet", "answer"];

    public async Task<IReadOnlyList<AiAnswer>> AskAsync(Shop shop, IReadOnlyList<Question> questions)
    {
        var rivals = await RivalCandidatesAsync(shop);
        var answers = new List<AiAnswer>();
        foreach (var question in questions)
        {
            var results = await Task.WhenAll(HealthCheckQuestions.Platforms.Select(platform => AskAsync(shop, question, platform, rivals)));
            answers.AddRange(results.OfType<AiAnswer>());
        }

        return answers.Count == 0 ? throw new AnswersUnavailableException() : answers;
    }

    private async Task<IReadOnlyList<string>> RivalCandidatesAsync(Shop shop)
    {
        var root = await SearchAsync(new()
        {
            ["engine"] = "google_maps", ["q"] = $"{shop.City}{shop.District} {shop.Category}", ["hl"] = "zh-tw", ["gl"] = "tw",
        });

        if (root is not { } result || !result.TryGetProperty("local_results", out var places) || places.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        return places.EnumerateArray().Select(place => StringOf(place, "title")).OfType<string>().ToList();
    }

    private async Task<AiAnswer?> AskAsync(Shop shop, Question question, string platform, IReadOnlyList<string> rivals)
    {
        if (await FetchAsync(question.Text, platform) is not { } root)
        {
            return null;
        }

        var text = Text(root);
        var claims = question.Branded ? ClaimExtractor.Extract(shop, text) : new AnswerClaims();
        return new AiAnswer(platform, question, text, ClaimExtractor.MentionsShop(shop, text), claims)
        {
            Rivals = RivalMatcher.Mentioned(shop, rivals, text),
            References = References(root),
        };
    }

    private async Task<JsonElement?> FetchAsync(string query, string platform)
    {
        var root = await SearchAsync(platform switch
        {
            "chatgpt" => new() { ["engine"] = "chatgpt", ["q"] = query, ["country"] = "tw", ["web_search"] = "true" },
            "gemini" => new() { ["engine"] = "google_gemini", ["q"] = query },
            "google_ai_mode" => new() { ["engine"] = "google_ai_mode", ["q"] = query, ["hl"] = "zh-tw", ["gl"] = "tw" },
            _ => new() { ["engine"] = "google", ["q"] = query, ["hl"] = "zh-tw", ["gl"] = "tw" },
        });

        if (root is { } search && AiOverviewPageToken(search) is { } pageToken)
        {
            root = await SearchAsync(new() { ["engine"] = "google_ai_overview", ["page_token"] = pageToken });
        }

        return root;
    }

    private async Task<JsonElement?> SearchAsync(Dictionary<string, string> parameters)
    {
        parameters["api_key"] = apiKey;
        var query = string.Join("&",
            parameters.Select(parameter => $"{parameter.Key}={Uri.EscapeDataString(parameter.Value)}"));

        try
        {
            using var response = await http.GetAsync($"https://serpapi.com/search.json?{query}");
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            return HasError(document.RootElement) ? null : document.RootElement.Clone();
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            return null;
        }
    }

    private static IReadOnlyList<Reference> References(JsonElement root)
    {
        var container = root.TryGetProperty("ai_overview", out var overview) ? overview : root;
        if (!container.TryGetProperty("references", out var items) || items.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        return items.EnumerateArray()
            .Select(item => new Reference(StringOf(item, "title") ?? string.Empty, StringOf(item, "link") ?? string.Empty, StringOf(item, "source") ?? string.Empty))
            .Where(reference => IsWebLink(reference.Link))
            .DistinctBy(reference => reference.Link)
            .ToList();
    }

    private static bool IsWebLink(string link) =>
        Uri.TryCreate(link, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp);

    private static string? StringOf(JsonElement element, string key) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;

    private static bool HasError(JsonElement root) => root.TryGetProperty("error", out _);

    private static string Text(JsonElement root)
    {
        foreach (var key in new[] { "markdown", "reconstructed_markdown" })
        {
            if (root.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String)
            {
                return value.GetString()!;
            }
        }

        var container = root.TryGetProperty("ai_overview", out var overview) ? overview : root;
        if (!container.TryGetProperty("text_blocks", out var blocks))
        {
            return string.Empty;
        }

        var text = new StringBuilder();
        AppendText(blocks, text);
        return text.ToString().Trim();
    }

    private static string? AiOverviewPageToken(JsonElement root) =>
        root.TryGetProperty("ai_overview", out var overview)
        && !overview.TryGetProperty("text_blocks", out _)
        && overview.TryGetProperty("page_token", out var token)
            ? token.GetString()
            : null;

    private static void AppendText(JsonElement element, StringBuilder text)
    {
        if (element.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in element.EnumerateArray())
            {
                AppendText(item, text);
            }

            return;
        }

        if (element.ValueKind != JsonValueKind.Object)
        {
            return;
        }

        foreach (var key in TextKeys)
        {
            if (element.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String)
            {
                text.AppendLine(value.GetString());
            }
        }

        if (element.TryGetProperty("list", out var list))
        {
            AppendText(list, text);
        }
    }
}