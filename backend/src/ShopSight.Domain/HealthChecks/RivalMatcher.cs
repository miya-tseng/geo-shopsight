using ShopSight.Domain.Shops;

namespace ShopSight.Domain.HealthChecks;

public static class RivalMatcher
{
    private const int MinCoreLength = 2;
    private static readonly char[] Separators = ['(', '（', '-', '－', '|', '｜', '·', '・'];
    private static readonly string[] GenericSuffixes = ["餐廳", "料理", "餐館", "菜館", "飯館", "食堂"];

    public static IReadOnlyList<string> Mentioned(Shop shop, IReadOnlyList<string> candidates, string text)
    {
        var normalizedText = ClaimExtractor.Normalize(text);
        var matched = candidates
            .Select(DisplayName)
            .Where(name => name.Length > 0 && !IsShop(shop, name))
            .Where(name => normalizedText.Contains(ClaimExtractor.Normalize(CoreName(shop, name))))
            .Distinct()
            .ToList();
        return matched.Where(name => !matched.Any(other => IsShorterFormOf(name, other))).ToList();
    }

    private static bool IsShorterFormOf(string name, string other) =>
        other.Length > name.Length && ClaimExtractor.Normalize(other).Contains(ClaimExtractor.Normalize(name));

    public static string DisplayName(string title)
    {
        var name = title.Trim();
        var cut = name.IndexOfAny(Separators);
        if (cut > 0)
        {
            name = name[..cut].Trim();
        }

        var lastSpace = name.LastIndexOf(' ');
        if (lastSpace > 0 && name.EndsWith('店'))
        {
            name = name[..lastSpace].Trim();
        }

        return name;
    }

    private static bool IsShop(Shop shop, string name) =>
        ClaimExtractor.MentionsShop(shop, name)
        || ClaimExtractor.Normalize(shop.Name).Contains(ClaimExtractor.Normalize(CoreName(shop, name)));

    private static string CoreName(Shop shop, string name)
    {
        var suffixes = GenericSuffixes.Append(shop.Category).Where(suffix => suffix.Length > 0).ToArray();
        var core = name;
        var suffix = NextSuffix(core, suffixes);
        while (suffix is not null)
        {
            core = core[..^suffix.Length].Trim();
            suffix = NextSuffix(core, suffixes);
        }

        return core;
    }

    private static string? NextSuffix(string name, string[] suffixes) =>
        suffixes.FirstOrDefault(suffix => name.EndsWith(suffix) && name.Length - suffix.Length >= MinCoreLength);
}
