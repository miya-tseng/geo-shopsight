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
        var answers = new List<AiAnswer>();
        foreach (var question in questions)
        {
            var results = await Task.WhenAll(HealthCheckQuestions.Platforms.Select(platform => AskAsync(shop, question, platform)));
            answers.AddRange(results.OfType<AiAnswer>());
        }

        return answers.Count == 0 ? throw new AnswersUnavailableException() : answers;
    }

    private async Task<AiAnswer?> AskAsync(Shop shop, Question question, string platform)
    {
        var text = await FetchTextAsync(question.Text, platform);
        if (text is null)
        {
            return null;
        }

        var claims = question.Branded ? ClaimExtractor.Extract(shop, text) : new AnswerClaims();
        return new AiAnswer(platform, question, text, ClaimExtractor.MentionsShop(shop, text), claims);
    }

    private async Task<string?> FetchTextAsync(string query, string platform)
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

        return root is { } result ? Text(result) : null;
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