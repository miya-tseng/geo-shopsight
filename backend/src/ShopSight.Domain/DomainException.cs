namespace ShopSight.Domain;

public class DomainException(string message, string? field = null) : Exception(message)
{
    public string? Field { get; } = field;
}
