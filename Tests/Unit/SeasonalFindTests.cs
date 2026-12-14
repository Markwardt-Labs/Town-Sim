namespace Markwardt.TownSim;

/// <summary>Tests of the nettle, elderflower, rosehip and spruce tips.</summary>
internal sealed class SeasonalFindTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();

    /// <summary>Each comes up in its season and cooks into a dish a neighbor teaches.</summary>
    [Test]
    public void EachHasItsSeasonAndItsDish()
    {
        foreach ((string find, Season season, string dish) in (ReadOnlySpan<(string, Season, string)>)[("nettle", Season.Spring, "nettle_soup"), ("elderflower", Season.Summer, "elderflower_cordial"), ("rosehip", Season.Fall, "rosehip_syrup"), ("spruce_tips", Season.Winter, "spruce_tea")])
        {
            catalog.Items[find].Kind.ShouldBe(ItemKind.Forage);
            catalog.ForageFinds[(int)season].ShouldContain(find);
            catalog.ForageFinds.Count(finds => finds.Contains(find)).ShouldBe(1);
            catalog.Items[dish].Kind.ShouldBe(ItemKind.Food);
            catalog.Recipes.ShouldContain(recipe => recipe.Output == dish && recipe.Ingredients.ContainsKey(find) && recipe.Teacher != null);
        }
    }
}
