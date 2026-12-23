using System.Globalization;
using System.Text.RegularExpressions;

namespace ShopSight.Domain.Shops;

public partial class Shop
{
    public const int NameMaxLength = 40;
    public const int CategoryMaxLength = 20;
    public const int AddressMaxLength = 120;
    public const int TelephoneMaxLength = 20;
    public const int TimeLimitMin = 30;
    public const int TimeLimitMax = 480;

    private static readonly string[] ReservationOptions = ["none", "phone", "online"];

    private static readonly string[] PriceRangeOptions = ["under_300", "300_600", "600_1000", "over_1000"];

    private Shop()
    {
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Category { get; private set; } = string.Empty;

    public string City { get; private set; } = string.Empty;

    public string District { get; private set; } = string.Empty;

    public string Address { get; private set; } = string.Empty;

    public string Telephone { get; private set; } = string.Empty;

    public TimeOnly OpenTime { get; private set; }

    public TimeOnly CloseTime { get; private set; }

    public DayOfWeek[] ClosedDays { get; private set; } = [];

    public string Reservation { get; private set; } = string.Empty;

    public int? TimeLimitMinutes { get; private set; }

    public bool IsDemo { get; private set; }

    public string PriceRange { get; private set; } = string.Empty;

    public static Shop Create(ShopDetails details)
    {
        var shop = new Shop { Id = Guid.NewGuid() };
        shop.Update(details);
        return shop;
    }

    public void Update(ShopDetails details)
    {
        var name = details.Name?.Trim() ?? string.Empty;
        var category = details.Category?.Trim() ?? string.Empty;
        var city = details.City?.Trim() ?? string.Empty;
        var district = details.District?.Trim() ?? string.Empty;
        var address = details.Address?.Trim() ?? string.Empty;
        var telephone = details.Telephone?.Trim() ?? string.Empty;
        var closedDays = details.ClosedDays ?? [];

        Require(name.Length > 0, "name", "請填寫店名");
        Require(name.Length <= NameMaxLength, "name", $"店名最多 {NameMaxLength} 字");
        Require(category.Length > 0, "category", "請填寫店家類型，例如「台菜餐廳」");
        Require(category.Length <= CategoryMaxLength, "category", $"店家類型最多 {CategoryMaxLength} 字");
        Require(TaiwanAreas.Contains(city, district), "district", "請選擇縣市與鄉鎮市區");
        Require(address.Length > 0, "address", "請填寫路段與門牌，例如「復興南路一段 50 號」");
        Require(address.Length <= AddressMaxLength, "address", $"地址最多 {AddressMaxLength} 字");
        Require(telephone.Length <= TelephoneMaxLength && TelephonePattern().IsMatch(telephone), "telephone", "電話只能包含數字、空白、括號、+、- 與 #");
        Require(IsValidTime(details.OpenTime), "openTime", "開始營業時間格式應為 HH:mm（00:00–23:59）");
        Require(IsValidTime(details.CloseTime), "closeTime", "結束營業時間格式應為 HH:mm（00:00–23:59）");
        Require(details.OpenTime != details.CloseTime, "closeTime", "開始與結束時間不能相同；跨午夜請填隔天的結束時間，例如 17:00 到 02:00");
        Require(details.ClosedDays is not null, "closedDays", "請提供公休日；沒有公休日請傳 []");
        Require(closedDays.All(day => day is >= 0 and <= 6), "closedDays", "公休日格式錯誤");
        Require(closedDays.Distinct().Count() < 7, "closedDays", "公休日不能是整週");
        Require(ReservationOptions.Contains(details.Reservation), "reservation", "請選擇訂位方式");
        Require(details.TimeLimitMinutes is null or (>= TimeLimitMin and <= TimeLimitMax), "timeLimitMinutes", $"限時請填 {TimeLimitMin}～{TimeLimitMax} 分鐘的整數；不限時請選「不限時」");
        Require(PriceRangeOptions.Contains(details.PriceRange), "priceRange", "請選擇每人價位");

        Name = name;
        Category = category;
        City = city;
        District = district;
        Address = address;
        Telephone = telephone;
        OpenTime = ParseTime(details.OpenTime!);
        CloseTime = ParseTime(details.CloseTime!);
        ClosedDays = closedDays.Distinct().Order().Select(day => (DayOfWeek)day).ToArray();
        Reservation = details.Reservation!;
        TimeLimitMinutes = details.TimeLimitMinutes;
        PriceRange = details.PriceRange!;
    }

    private static void Require(bool valid, string field, string message)
    {
        if (!valid)
        {
            throw new DomainException(message, field);
        }
    }

    private static bool IsValidTime(string? value) => value is not null && TimePattern().IsMatch(value);

    private static TimeOnly ParseTime(string value) => TimeOnly.ParseExact(value, "HH:mm", CultureInfo.InvariantCulture);

    [GeneratedRegex(@"^([01]\d|2[0-3]):[0-5]\d$")]
    private static partial Regex TimePattern();

    [GeneratedRegex(@"^[0-9()+\-\s#]*$")]
    private static partial Regex TelephonePattern();
}
