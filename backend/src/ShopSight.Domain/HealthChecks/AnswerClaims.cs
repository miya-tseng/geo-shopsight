namespace ShopSight.Domain.HealthChecks;

public record AnswerClaims(
    DayOfWeek? OpenOn = null,
    TimeOnly? CloseTime = null,
    string? Reservation = null,
    string? PriceRange = null,
    int? TimeLimitMinutes = null,
    bool ClosedDown = false);
