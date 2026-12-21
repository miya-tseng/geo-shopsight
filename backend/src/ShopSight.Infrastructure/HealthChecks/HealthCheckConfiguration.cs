using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopSight.Domain.HealthChecks;
using ShopSight.Domain.Shops;

namespace ShopSight.Infrastructure.HealthChecks;

public class HealthCheckConfiguration : IEntityTypeConfiguration<HealthCheck>
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public void Configure(EntityTypeBuilder<HealthCheck> builder)
    {
        builder.ToTable("health_checks");
        builder.HasKey(healthCheck => healthCheck.Id);
        builder.HasOne<Shop>().WithMany().HasForeignKey(healthCheck => healthCheck.ShopId);
        builder.HasIndex(healthCheck => new { healthCheck.ShopId, healthCheck.CreatedAt });
        builder.Property(healthCheck => healthCheck.Results)
            .HasColumnType("jsonb")
            .HasConversion(
                results => JsonSerializer.Serialize(results, Json),
                json => JsonSerializer.Deserialize<List<CheckResult>>(json, Json)!,
                new ValueComparer<IReadOnlyList<CheckResult>>(
                    (left, right) => JsonSerializer.Serialize(left, Json) == JsonSerializer.Serialize(right, Json),
                    results => JsonSerializer.Serialize(results, Json).GetHashCode(),
                    results => results));
    }
}
