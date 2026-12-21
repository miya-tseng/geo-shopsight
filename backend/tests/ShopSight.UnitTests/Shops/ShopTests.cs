using ShopSight.Domain;
using ShopSight.Domain.Shops;

namespace ShopSight.UnitTests.Shops;

public class ShopTests
{
    private static ShopDetails ValidDetails() => new(
        Name: " 巷口小館 ",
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

    private static string FieldWithError(ShopDetails details) =>
        Assert.Throws<DomainException>(() => Shop.Create(details))!.Field!;

    [Test]
    public void Create_WithValidDetails_StoresTrimmedValues()
    {
        var shop = Shop.Create(ValidDetails());

        Assert.Multiple(() =>
        {
            Assert.That(shop.Name, Is.EqualTo("巷口小館"));
            Assert.That(shop.OpenTime, Is.EqualTo(new TimeOnly(11, 30)));
            Assert.That(shop.ClosedDays, Is.EqualTo(new[] { DayOfWeek.Monday }));
            Assert.That(shop.TimeLimitMinutes, Is.EqualTo(90));
        });
    }

    [Test]
    public void Create_WithOvernightHours_IsAllowed()
    {
        var shop = Shop.Create(ValidDetails() with { OpenTime = "17:00", CloseTime = "02:00" });

        Assert.That(shop.CloseTime, Is.EqualTo(new TimeOnly(2, 0)));
    }

    [Test]
    public void Create_WithoutTimeLimitOrClosedDays_IsAllowed()
    {
        var shop = Shop.Create(ValidDetails() with { TimeLimitMinutes = null, ClosedDays = [] });

        Assert.Multiple(() =>
        {
            Assert.That(shop.TimeLimitMinutes, Is.Null);
            Assert.That(shop.ClosedDays, Is.Empty);
        });
    }

    [Test]
    public void Create_WithSeveralInvalidFields_ReportsFirstError()
    {
        var details = ValidDetails() with { Name = " ", CloseTime = "25:00", TimeLimitMinutes = 10 };

        Assert.That(FieldWithError(details), Is.EqualTo("name"));
    }

    [TestCase(29)]
    [TestCase(481)]
    public void Create_WithTimeLimitOutOfRange_Fails(int minutes)
    {
        Assert.That(FieldWithError(ValidDetails() with { TimeLimitMinutes = minutes }), Is.EqualTo("timeLimitMinutes"));
    }

    [TestCase(30)]
    [TestCase(480)]
    public void Create_WithTimeLimitOnBoundary_IsAllowed(int minutes)
    {
        Assert.That(Shop.Create(ValidDetails() with { TimeLimitMinutes = minutes }).TimeLimitMinutes, Is.EqualTo(minutes));
    }

    [Test]
    public void Create_WithSameOpenAndCloseTime_Fails()
    {
        Assert.That(FieldWithError(ValidDetails() with { OpenTime = "10:00", CloseTime = "10:00" }), Is.EqualTo("closeTime"));
    }

    [Test]
    public void Create_ClosedEveryDay_Fails()
    {
        Assert.That(FieldWithError(ValidDetails() with { ClosedDays = [0, 1, 2, 3, 4, 5, 6] }), Is.EqualTo("closedDays"));
    }

    [Test]
    public void Create_WithUnknownWeekday_Fails()
    {
        Assert.That(FieldWithError(ValidDetails() with { ClosedDays = [7] }), Is.EqualTo("closedDays"));
    }

    [TestCase("臺北市", "西屯區")]
    [TestCase("臺北市", "不存在區")]
    [TestCase("火星市", "大安區")]
    public void Create_WithDistrictOutsideCity_Fails(string city, string district)
    {
        Assert.That(FieldWithError(ValidDetails() with { City = city, District = district }), Is.EqualTo("district"));
    }

    [Test]
    public void Create_WithCategoryTooLong_Fails()
    {
        Assert.That(FieldWithError(ValidDetails() with { Category = new string('菜', Shop.CategoryMaxLength + 1) }), Is.EqualTo("category"));
    }

    [Test]
    public void Create_WithNameTooLong_Fails()
    {
        Assert.That(FieldWithError(ValidDetails() with { Name = new string('店', Shop.NameMaxLength + 1) }), Is.EqualTo("name"));
    }

    [Test]
    public void Create_WithLettersInTelephone_Fails()
    {
        Assert.That(FieldWithError(ValidDetails() with { Telephone = "02-ABCD" }), Is.EqualTo("telephone"));
    }

    [Test]
    public void Create_WithUnknownReservation_Fails()
    {
        Assert.That(FieldWithError(ValidDetails() with { Reservation = "fax" }), Is.EqualTo("reservation"));
    }

    [Test]
    public void Create_WithoutPriceRange_Fails()
    {
        Assert.That(FieldWithError(ValidDetails() with { PriceRange = null }), Is.EqualTo("priceRange"));
    }
}
