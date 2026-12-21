namespace ShopSight.Domain.Shops;

public record ShopDetails(
    string? Name,
    string? Category,
    string? City,
    string? District,
    string? Address,
    string? Telephone,
    string? OpenTime,
    string? CloseTime,
    IReadOnlyList<int>? ClosedDays,
    string? Reservation,
    int? TimeLimitMinutes,
    string? PriceRange);
