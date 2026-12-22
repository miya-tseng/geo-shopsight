using ShopSight.Domain.HealthChecks;
using ShopSight.Domain.Shops;

namespace ShopSight.UnitTests.HealthChecks;

public class RivalMatcherTests
{
    private static readonly Shop Shop = Shop.Create(TestShops.Details with { Name = "巷子龍家常菜", Category = "湘菜" });

    [TestCase("湘八老湘菜料理", "推薦湘八老，菜色道地。", "湘八老湘菜料理")]
    [TestCase("龍翔園餐廳", "可考慮龍翔園，價格實惠。", "龍翔園餐廳")]
    [TestCase("鼎泰豐 信義店", "鼎泰豐也很適合聚餐。", "鼎泰豐")]
    [TestCase("湘鼎坊（大安店）", "湘鼎坊的剁椒魚頭有名。", "湘鼎坊")]
    public void Mentioned_MatchesNameWithoutCategoryOrBranch(string candidate, string text, string expected)
    {
        Assert.That(RivalMatcher.Mentioned(Shop, [candidate], text), Is.EqualTo(new[] { expected }));
    }

    [Test]
    public void Mentioned_SkipsShopItself()
    {
        Assert.That(RivalMatcher.Mentioned(Shop, ["巷子龍家常菜", "巷子龍"], "首推巷子龍家常菜。"), Is.Empty);
    }

    [Test]
    public void Mentioned_SkipsRivalsNotInText()
    {
        Assert.That(RivalMatcher.Mentioned(Shop, ["湘八老湘菜料理", "龍翔園餐廳"], "推薦湘八老。"), Is.EqualTo(new[] { "湘八老湘菜料理" }));
    }

    [Test]
    public void Mentioned_WhenTwoCandidatesAreTheSameShop_KeepsTheLongerName()
    {
        Assert.That(RivalMatcher.Mentioned(Shop, ["1010湘", "1010湘食堂"], "也可以去1010湘食堂。"), Is.EqualTo(new[] { "1010湘食堂" }));
    }
}
