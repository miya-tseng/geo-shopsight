using ShopSight.Domain.Shops;

namespace ShopSight.Domain.HealthChecks;

public static class HealthCheckQuestions
{
    public static readonly IReadOnlyList<string> Platforms = ["chatgpt", "gemini", "google_ai_overview", "google_ai_mode"];

    public static IReadOnlyList<Question> For(Shop shop)
    {
        var closedDay = shop.ClosedDays.Length > 0 ? Weekday.Label(shop.ClosedDays[0]) : "週六";
        var openDay = Weekday.Label(Enum.GetValues<DayOfWeek>().First(day => !shop.ClosedDays.Contains(day)));

        return
        [
            new("scenario", false, $"週末想在{shop.District}找間適合聚餐的{shop.Category}，有推薦嗎？"),
            new("open_now", false, $"今天{openDay}晚上 7 點，{shop.District}附近還有開的餐廳嗎？"),
            new("compare", true, $"{shop.Name}適合家庭聚餐嗎？大概要花多少？"),
            new("review", true, $"{shop.Name}好不好吃？適合帶長輩去嗎？"),
            new("hours", true, $"{shop.Name}{closedDay}有開嗎？幾點關門？"),
            new("dining_rules", true, $"{shop.Name}一個人大概要花多少？用餐會限時嗎？"),
            new("reservation", true, $"週末想跟朋友去{shop.Name}，需要先訂位嗎？"),
        ];
    }
}
