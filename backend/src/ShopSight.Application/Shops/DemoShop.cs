using ShopSight.Domain.Shops;

namespace ShopSight.Application.Shops;

public static class DemoShop
{
    // 與 ShopConfiguration 的種子資料、scripts/reset-demo.sh 相同。
    public static readonly ShopDetails Defaults = new(
        Name: "巷口小館",
        Category: "台菜餐廳",
        City: "臺北市",
        District: "大安區",
        Address: "復興南路一段 50 號",
        Telephone: "02-0000-0001",
        OpenTime: "11:30",
        CloseTime: "21:00",
        ClosedDays: [1],
        Reservation: "phone",
        TimeLimitMinutes: 90,
        PriceRange: "300_600");
}
