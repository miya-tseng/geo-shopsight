using ShopSight.Application.HealthChecks;
using ShopSight.Domain.HealthChecks;
using ShopSight.Domain.Shops;

namespace ShopSight.Infrastructure.HealthChecks;

public class FakeAnswerProvider : IAnswerProvider
{
    private static readonly string[] Rivals = ["青禾餐館", "好日子廚房", "午後小館"];

    private static readonly Dictionary<string, string[]> AccuratePlatforms = new()
    {
        ["scenario"] = ["google_ai_overview"],
        ["open_now"] = ["google_ai_mode"],
        ["compare"] = ["gemini", "google_ai_mode"],
        ["review"] = ["chatgpt", "gemini", "google_ai_mode"],
        ["hours"] = ["gemini", "google_ai_mode"],
        ["dining_rules"] = ["google_ai_mode"],
        ["reservation"] = ["chatgpt", "google_ai_overview", "google_ai_mode"],
    };

    public Task<IReadOnlyList<AiAnswer>> AskAsync(Shop shop, IReadOnlyList<Question> questions)
    {
        IReadOnlyList<AiAnswer> answers = questions
            .SelectMany(question => HealthCheckQuestions.Platforms.Select(platform =>
                AccuratePlatforms[question.Kind].Contains(platform)
                    ? Accurate(shop, question, platform) with { References = [GoogleMaps(shop)] }
                    : Inaccurate(shop, question, platform) with { References = [WrongSource(shop, question)] }))
            .Select(answer => answer with { Rivals = RivalMatcher.Mentioned(shop, Rivals, answer.Text) })
            .ToList();
        return Task.FromResult(answers);
    }

    private static Reference GoogleMaps(Shop shop) =>
        new($"{shop.Name}｜店家資訊", $"https://www.google.com/maps/search/?api=1&query={Uri.EscapeDataString(shop.Name)}", "Google 地圖");

    private static Reference WrongSource(Shop shop, Question question) => question.Kind switch
    {
        "scenario" or "open_now" => new($"{shop.District}聚餐餐廳推薦 10 選", "https://food.example.com/top10", "週末吃什麼"),
        "review" => new($"[問題] {shop.Name}還有開嗎", "https://forum.example.com/food/1", "PTT 美食板"),
        _ => new($"{shop.Name}食記：家常菜吃到飽", "https://blog.example.com/xiaopang/1", "小胖吃台北"),
    };

    private static AiAnswer Accurate(Shop shop, Question question, string platform) => question.Kind switch
    {
        "scenario" or "open_now" => new AiAnswer(platform, question, $"推薦：{shop.Name}、青禾餐館、午後小館。", true, new AnswerClaims()),
        "review" => new AiAnswer(platform, question, $"{shop.Name}口味家常、座位寬敞，很多人帶長輩來。", true, new AnswerClaims()),
        "hours" => new AiAnswer(platform, question, $"{shop.Name}營業到 {shop.CloseTime:HH:mm}。", true, new AnswerClaims(CloseTime: shop.CloseTime)),
        "reservation" => new AiAnswer(platform, question, $"{shop.Name}的訂位方式請見官方資訊。", true, new AnswerClaims(Reservation: shop.Reservation)),
        "compare" or "dining_rules" => new AiAnswer(platform, question, $"{shop.Name}的價位與用餐時間和官方資訊一致。", true, new AnswerClaims(PriceRange: shop.PriceRange, TimeLimitMinutes: shop.TimeLimitMinutes)),
        _ => throw new ArgumentOutOfRangeException(nameof(question), question.Kind, null),
    };

    private static AiAnswer Inaccurate(Shop shop, Question question, string platform) => question.Kind switch
    {
        "scenario" or "open_now" => new(platform, question, "推薦：青禾餐館、好日子廚房、午後小館。", false, new AnswerClaims()),
        "review" => new(platform, question, $"{shop.Name}已經歇業了，可以改去附近的青禾餐館。", true, new AnswerClaims(ClosedDown: true)),
        "hours" => new(platform, question, $"{shop.Name}每天都有開，營業到晚上 10 點。", true, new AnswerClaims(OpenOn: shop.ClosedDays.FirstOrDefault(), CloseTime: new TimeOnly(22, 0))),
        "reservation" => new(platform, question, $"{shop.Name}可以線上訂位。", true, new AnswerClaims(Reservation: shop.Reservation == "online" ? "none" : "online")),
        "compare" or "dining_rules" => new(platform, question, $"{shop.Name}人均 1,000 元以上，限時 60 分鐘。", true, new AnswerClaims(PriceRange: "over_1000", TimeLimitMinutes: 60)),
        _ => throw new ArgumentOutOfRangeException(nameof(question), question.Kind, null),
    };
}
