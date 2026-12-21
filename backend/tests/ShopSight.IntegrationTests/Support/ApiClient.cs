using System.Net.Http.Json;
using ShopSight.Application.Shops;
using ShopSight.Domain.Shops;

namespace ShopSight.IntegrationTests.Support;

public static class ApiClient
{
    public static readonly ShopDetails ValidShop = new(
        Name: "巷口小館 二代店",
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

    public static async Task<ShopResponse> CreateShopAsync(this HttpClient client, ShopDetails details)
    {
        var response = await client.PostAsJsonAsync("/api/shops", details);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<ShopResponse>())!;
    }
}
