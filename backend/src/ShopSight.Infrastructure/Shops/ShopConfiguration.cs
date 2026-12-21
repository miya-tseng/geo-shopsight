using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopSight.Domain.Shops;
using ShopSight.Infrastructure.Data;

namespace ShopSight.Infrastructure.Shops;

public class ShopConfiguration : IEntityTypeConfiguration<Shop>
{
    public void Configure(EntityTypeBuilder<Shop> builder)
    {
        builder.ToTable("shops");
        builder.HasKey(shop => shop.Id);
        builder.Property(shop => shop.Name).HasMaxLength(Shop.NameMaxLength);
        builder.Property(shop => shop.Category).HasMaxLength(Shop.CategoryMaxLength);
        builder.Property(shop => shop.City).HasMaxLength(10);
        builder.Property(shop => shop.District).HasMaxLength(10);
        builder.Property(shop => shop.Address).HasMaxLength(Shop.AddressMaxLength);
        builder.Property(shop => shop.Telephone).HasMaxLength(Shop.TelephoneMaxLength);
        builder.Property(shop => shop.Reservation).HasMaxLength(20);
        builder.Property(shop => shop.PriceRange).HasMaxLength(20);

        builder.HasData(
            new
            {
                Id = DemoData.ShopA,
                Name = "巷口小館",
                Category = "台菜餐廳",
                City = "臺北市",
                District = "大安區",
                Address = "復興南路一段 50 號",
                Telephone = "02-0000-0001",
                OpenTime = new TimeOnly(11, 30),
                CloseTime = new TimeOnly(21, 0),
                ClosedDays = new[] { DayOfWeek.Monday },
                Reservation = "phone",
                TimeLimitMinutes = (int?)90,
                PriceRange = "300_600",
            },
            new
            {
                Id = DemoData.ShopB,
                Name = "木白食堂",
                Category = "日式定食",
                City = "臺北市",
                District = "中正區",
                Address = "汀州路三段 30 號",
                Telephone = "02-0000-0002",
                OpenTime = new TimeOnly(11, 0),
                CloseTime = new TimeOnly(20, 30),
                ClosedDays = new[] { DayOfWeek.Wednesday },
                Reservation = "online",
                TimeLimitMinutes = (int?)null,
                PriceRange = "600_1000",
            });
    }
}
