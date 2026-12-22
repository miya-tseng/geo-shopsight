using System.Globalization;
using ShopSight.Domain.Shops;

namespace ShopSight.Application.Shops;

public class ShopResponse
{
    public Guid Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string Category { get; init; } = string.Empty;

    public string City { get; init; } = string.Empty;

    public string District { get; init; } = string.Empty;

    public string Address { get; init; } = string.Empty;

    public string Telephone { get; init; } = string.Empty;

    public string OpenTime { get; init; } = string.Empty;

    public string CloseTime { get; init; } = string.Empty;

    public IReadOnlyList<int> ClosedDays { get; init; } = [];

    public string Reservation { get; init; } = string.Empty;

    public int? TimeLimitMinutes { get; init; }

    public string PriceRange { get; init; } = string.Empty;

    public bool IsDemo { get; init; }

    public static ShopResponse From(Shop shop, bool isDemo) => new()
    {
        Id = shop.Id,
        Name = shop.Name,
        Category = shop.Category,
        City = shop.City,
        District = shop.District,
        Address = shop.Address,
        Telephone = shop.Telephone,
        OpenTime = shop.OpenTime.ToString("HH:mm", CultureInfo.InvariantCulture),
        CloseTime = shop.CloseTime.ToString("HH:mm", CultureInfo.InvariantCulture),
        ClosedDays = shop.ClosedDays.Select(day => (int)day).ToList(),
        Reservation = shop.Reservation,
        TimeLimitMinutes = shop.TimeLimitMinutes,
        PriceRange = shop.PriceRange,
        IsDemo = isDemo,
    };
}
