namespace ShopSight.Domain.HealthChecks;

public static class Weekday
{
    public static string Label(DayOfWeek day) => "週" + "日一二三四五六"[(int)day];
}
