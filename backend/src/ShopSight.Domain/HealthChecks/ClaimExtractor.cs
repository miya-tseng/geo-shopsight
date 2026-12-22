using System.Globalization;
using System.Text.RegularExpressions;
using ShopSight.Domain.Shops;

namespace ShopSight.Domain.HealthChecks;

public static partial class ClaimExtractor
{
    public static bool MentionsShop(Shop shop, string text) => Normalize(text).Contains(Normalize(shop.Name));

    public static AnswerClaims Extract(Shop shop, string text)
    {
        var aboutShop = SentencesAbout(shop, text);
        return new AnswerClaims(
            OpenOn: OpenOnClosedDay(shop, aboutShop),
            CloseTime: CloseTime(aboutShop),
            Reservation: Reservation(aboutShop),
            PriceRange: PriceRange(aboutShop),
            TimeLimitMinutes: TimeLimitMinutes(aboutShop),
            ClosedDown: ClosedDownPattern().IsMatch(aboutShop));
    }

    private static string SentencesAbout(Shop shop, string text)
    {
        var sentences = SentenceBreak().Split(text);
        var mentioning = sentences.Where(sentence => MentionsShop(shop, sentence)).ToList();
        return mentioning.Count > 0 ? string.Join("。", mentioning) : text;
    }

    private static DayOfWeek? OpenOnClosedDay(Shop shop, string text)
    {
        if (shop.ClosedDays.Length > 0 && OpenEveryDayPattern().IsMatch(text))
        {
            return shop.ClosedDays[0];
        }

        foreach (var day in shop.ClosedDays)
        {
            var names = DayNames(day);
            var saysOpen = new Regex($"({names})[^。，,；;]{{0,6}}(有開|有營業|照常營業|正常營業|營業中)").IsMatch(text);
            var saysClosed = new Regex($"({names})[^。；;]{{0,6}}(公休|休息|不營業|店休)").IsMatch(text);
            if (saysOpen && !saysClosed)
            {
                return day;
            }
        }

        return null;
    }

    private static TimeOnly? CloseTime(string text)
    {
        var range = TimeRangePattern().Match(text);
        if (range.Success)
        {
            return ToTime(range.Groups[3].Value, range.Groups[4].Value, null);
        }

        var until = OpenUntilPattern().Match(text);
        return until.Success ? ToTime(until.Groups[2].Value, until.Groups[3].Value, until.Groups[1].Value) : null;
    }

    private static string? Reservation(string text)
    {
        if (NoReservationPattern().IsMatch(text))
        {
            return "none";
        }

        if (OnlineReservationPattern().IsMatch(text))
        {
            return "online";
        }

        return PhoneReservationPattern().IsMatch(text) ? "phone" : null;
    }

    private static string? PriceRange(string text)
    {
        var match = PricePattern().Match(text);
        if (!match.Success)
        {
            return null;
        }

        var low = ParseNumber(match.Groups[1].Value);
        var price = match.Groups[2].Success ? (low + ParseNumber(match.Groups[2].Value)) / 2 : low;
        return price switch
        {
            < 300 => "under_300",
            < 600 => "300_600",
            < 1000 => "600_1000",
            _ => "over_1000",
        };
    }

    private static int? TimeLimitMinutes(string text)
    {
        var minutes = TimeLimitMinutesPattern().Match(text);
        if (minutes.Success)
        {
            return int.Parse(minutes.Groups[1].Value, CultureInfo.InvariantCulture);
        }

        var hours = TimeLimitHoursPattern().Match(text);
        return hours.Groups[1].Value switch
        {
            "1" or "一" => 60,
            "1.5" or "一個半" => 90,
            "2" or "兩" => 120,
            _ => null,
        };
    }

    private static TimeOnly? ToTime(string hourText, string minuteText, string? period)
    {
        var hour = int.Parse(hourText, CultureInfo.InvariantCulture);
        var minute = string.IsNullOrEmpty(minuteText) ? 0 : int.Parse(minuteText, CultureInfo.InvariantCulture);
        if (period is "晚上" or "下午" && hour < 12)
        {
            hour += 12;
        }

        return hour is >= 0 and < 24 && minute is >= 0 and < 60 ? new TimeOnly(hour, minute) : null;
    }

    private static int ParseNumber(string value) => int.Parse(value.Replace(",", string.Empty), CultureInfo.InvariantCulture);

    private static string DayNames(DayOfWeek day)
    {
        var name = Weekday.Label(day)[1..];
        return day == DayOfWeek.Sunday ? "週日|星期日|星期天|禮拜日|禮拜天" : $"週{name}|星期{name}|禮拜{name}";
    }

    internal static string Normalize(string text) => text.Replace(" ", string.Empty).Replace("台", "臺");

    [GeneratedRegex(@"[。！？!?]|\n\s*\n")]
    private static partial Regex SentenceBreak();

    [GeneratedRegex("每天都有開|每天營業|天天營業|全年無休|週一到週日都有開")]
    private static partial Regex OpenEveryDayPattern();

    [GeneratedRegex("歇業|倒閉|停業|結束營業|已經收了|收掉了")]
    private static partial Regex ClosedDownPattern();

    [GeneratedRegex(@"營業[^。]{0,12}?(\d{1,2})[:：](\d{2})\s*[-–—~～至到]\s*(\d{1,2})[:：](\d{2})")]
    private static partial Regex TimeRangePattern();

    [GeneratedRegex(@"營業到\s*(晚上|下午)?\s*(\d{1,2})\s*(?:[:：點]\s*(\d{2})?)?")]
    private static partial Regex OpenUntilPattern();

    [GeneratedRegex("不(接受|開放|提供)?(事先|事前|預先)?(訂位|預約)|無法(事先)?訂位|現場(候位|取號)")]
    private static partial Regex NoReservationPattern();

    [GeneratedRegex("(?<!(不|無|沒有|不提供|不開放|不接受)[^，。,；;]{0,10})(線上|網路|網上)(訂位|預約)")]
    private static partial Regex OnlineReservationPattern();

    [GeneratedRegex("電話(訂位|預約)")]
    private static partial Regex PhoneReservationPattern();

    [GeneratedRegex(@"(?:人均|每人|一人|平均)[^0-9]{0,4}([\d,]{2,6})(?:\s*[-~～至到]\s*([\d,]{2,6}))?\s*元")]
    private static partial Regex PricePattern();

    [GeneratedRegex(@"(?:限時|用餐時間|用餐時限)\s*(\d{2,3})\s*分鐘")]
    private static partial Regex TimeLimitMinutesPattern();

    [GeneratedRegex(@"(?:限時|用餐時間|用餐時限)\s*(1\.5|一個半|1|一|2|兩)\s*(?:個)?\s*小時")]
    private static partial Regex TimeLimitHoursPattern();
}
