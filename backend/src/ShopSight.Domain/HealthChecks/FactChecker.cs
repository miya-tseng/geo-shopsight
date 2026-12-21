using ShopSight.Domain.Shops;

namespace ShopSight.Domain.HealthChecks;

public static class FactChecker
{
    public const string High = "high";
    public const string Medium = "medium";

    private static readonly Dictionary<string, string> ReservationLabels = new()
    {
        ["none"] = "不接受訂位",
        ["phone"] = "電話訂位",
        ["online"] = "線上訂位",
    };

    private static readonly Dictionary<string, string> PriceRangeLabels = new()
    {
        ["under_300"] = "人均 300 元以下",
        ["300_600"] = "人均 300～600 元",
        ["600_1000"] = "人均 600～1,000 元",
        ["over_1000"] = "人均 1,000 元以上",
    };

    public static IReadOnlyList<Problem> Check(Shop shop, AnswerClaims claims)
    {
        var problems = new List<Problem>();

        if (claims.ClosedDown)
        {
            problems.Add(new Problem("status", "已經歇業", "營業中", High));
        }

        if (claims.OpenOn is { } openOn && shop.ClosedDays.Contains(openOn))
        {
            problems.Add(new Problem("closedDays", $"{Weekday.Label(openOn)}有開", $"{Weekday.Label(openOn)}公休", High));
        }

        if (claims.CloseTime is { } closeTime && closeTime != shop.CloseTime)
        {
            problems.Add(new Problem("closeTime", $"營業到 {closeTime:HH:mm}", $"營業到 {shop.CloseTime:HH:mm}", Medium));
        }

        if (claims.Reservation is { } reservation && reservation != shop.Reservation)
        {
            problems.Add(new Problem("reservation", ReservationLabels[reservation], ReservationLabels[shop.Reservation], Medium));
        }

        if (claims.PriceRange is { } priceRange && priceRange != shop.PriceRange)
        {
            problems.Add(new Problem("priceRange", PriceRangeLabels[priceRange], PriceRangeLabels[shop.PriceRange], Medium));
        }

        if (claims.TimeLimitMinutes is { } minutes && minutes != shop.TimeLimitMinutes)
        {
            problems.Add(new Problem("timeLimitMinutes", $"限時 {minutes} 分鐘", shop.TimeLimitMinutes is { } truth ? $"限時 {truth} 分鐘" : "不限時", Medium));
        }

        return problems;
    }
}
