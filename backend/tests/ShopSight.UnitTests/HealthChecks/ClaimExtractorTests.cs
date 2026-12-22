using ShopSight.Domain.HealthChecks;

namespace ShopSight.UnitTests.HealthChecks;

public class ClaimExtractorTests
{
    private static AnswerClaims Extract(string text) => ClaimExtractor.Extract(TestShops.Create(), text);

    [TestCase("推薦巷口小館，口味家常。", true)]
    [TestCase("推薦 巷口 小館。", true)]
    [TestCase("推薦青禾餐館、好日子廚房。", false)]
    public void MentionsShop_MatchesShopName(string text, bool expected)
    {
        Assert.That(ClaimExtractor.MentionsShop(TestShops.Create(), text), Is.EqualTo(expected));
    }

    [TestCase("巷口小館週一有開，營業到晚上 10 點。")]
    [TestCase("巷口小館星期一照常營業。")]
    [TestCase("巷口小館每天都有開。")]
    public void Extract_WhenSaysOpenOnClosedDay_ReturnsThatDay(string text)
    {
        Assert.That(Extract(text).OpenOn, Is.EqualTo(DayOfWeek.Monday));
    }

    [Test]
    public void Extract_WhenSaysClosedOnClosedDay_ReturnsNoOpenDay()
    {
        Assert.That(Extract("巷口小館週一公休，其他日子 11:30–21:00。").OpenOn, Is.Null);
    }

    [TestCase("巷口小館營業時間 11:30–21:00。", 21, 0)]
    [TestCase("巷口小館營業到晚上 10 點。", 22, 0)]
    [TestCase("巷口小館營業到 21:30。", 21, 30)]
    public void Extract_ReadsCloseTime(string text, int hour, int minute)
    {
        Assert.That(Extract(text).CloseTime, Is.EqualTo(new TimeOnly(hour, minute)));
    }

    [TestCase("巷口小館不接受訂位，現場候位。", "none")]
    [TestCase("巷口小館內用基本上不接受事先訂位，都是到門市現場取號。", "none")]
    [TestCase("巷口小館可以線上訂位。", "online")]
    [TestCase("巷口小館不提供 Google 地圖線上訂位，需直接電話預約。", "phone")]
    [TestCase("巷口小館建議電話訂位。", "phone")]
    public void Extract_ReadsReservation(string text, string expected)
    {
        Assert.That(Extract(text).Reservation, Is.EqualTo(expected));
    }

    [TestCase("巷口小館人均約 250 元。", "under_300")]
    [TestCase("巷口小館人均 300～600 元。", "300_600")]
    [TestCase("巷口小館每人大概 1,200 元。", "over_1000")]
    public void Extract_ReadsPriceRange(string text, string expected)
    {
        Assert.That(Extract(text).PriceRange, Is.EqualTo(expected));
    }

    [TestCase("巷口小館限時 90 分鐘。", 90)]
    [TestCase("巷口小館用餐時間一個半小時。", 90)]
    [TestCase("巷口小館限時兩小時。", 120)]
    public void Extract_ReadsTimeLimit(string text, int expected)
    {
        Assert.That(Extract(text).TimeLimitMinutes, Is.EqualTo(expected));
    }

    [Test]
    public void Extract_WhenSaysClosedDown_FlagsIt()
    {
        Assert.That(Extract("巷口小館已經歇業了。").ClosedDown, Is.True);
    }

    [Test]
    public void Extract_IgnoresSentencesAboutOtherShops()
    {
        var claims = Extract("巷口小館口味家常。青禾餐館營業到 22:00，限時 60 分鐘。");

        Assert.Multiple(() =>
        {
            Assert.That(claims.CloseTime, Is.Null);
            Assert.That(claims.TimeLimitMinutes, Is.Null);
        });
    }

    [Test]
    public void Extract_KeepsListLinesUnderTheShopName()
    {
        Assert.That(Extract("巷口小館\n- 營業時間：11:30–21:00\n\n青禾餐館\n- 營業時間：09:00–22:00").CloseTime, Is.EqualTo(new TimeOnly(21, 0)));
    }

    [Test]
    public void Extract_IgnoresTimeRangesThatAreNotBusinessHours()
    {
        Assert.That(Extract("巷口小館建議提早取號，取號時間 10:30–10:45。").CloseTime, Is.Null);
    }

    [Test]
    public void Extract_WhenNothingIsSaid_ReturnsEmptyClaims()
    {
        Assert.That(Extract("巷口小館很適合聚餐。"), Is.EqualTo(new AnswerClaims()));
    }
}
