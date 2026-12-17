namespace Markwardt.TownSim;

/// <summary>Tests that nothing bought can be handed straight back for more than it cost.</summary>
internal sealed class EconomyLoopTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;

    /// <summary>Starts a game.</summary>
    [Setup]
    public void Setup()
        => game = new TestGame();

    /// <summary>Nothing the mill takes is for sale, and everything baked from its meal or the new crops needs something grown.</summary>
    [Test]
    public void TheMillAndTheOvenNeedSomethingGrown()
    {
        HashSet<string> sold = [.. game.Services.Catalog.Villagers.SelectMany(villager => villager.Stock)
            .Concat(game.Services.Catalog.Caravan)
            .Select(offer => offer.Item)
            .Concat(game.Services.Catalog.Items.Keys.Where(item => game.Services.Merchant.PriceOf(item) is not null))];
        List<MachineRecipe> milled = [.. game.Services.Catalog.Machines.Where(recipe => recipe.Machine == "mill")];

        milled.ShouldNotBeEmpty();
        milled.ShouldAllBe(recipe => !sold.Contains(recipe.Input!) && !sold.Contains(recipe.Output));

        foreach (string baked in (string[])["oat_cookies", "cornbread", "rye_bread", "poppy_cake", "rice_cakes", "yam_pie", "cucumber_sandwich"])
        {
            RecipeInfo recipe = game.Services.Catalog.Recipes.Single(known => known.Output == baked);
            recipe.Ingredients.Keys.ShouldContain(part => !sold.Contains(part), baked);
        }
    }

    /// <summary>A hat is only given once, so one left lying outlasts the night and the mines.</summary>
    [Test]
    public void AHatLeftLyingIsNeverThrownAway()
    {
        game.Context.Drop("crown", 1, "settlement", 30.5f, 30.5f);
        game.Context.Drop("horned_helm", 1, "mine3", 10.5f, 10.5f);

        for (int heap = 0; heap < 70; heap++)
        {
            game.Context.Drop("stone", 1, "settlement", 40.5f, 30.5f);
        }

        game.Sleep();

        game.State.Drops.Count(drop => drop.Item == "stone").ShouldBe(60);
        game.State.Drops.ShouldContain(drop => drop.Item == "crown" && game.State.AreaOf(drop) == "settlement");
        game.State.Drops.ShouldContain(drop => drop.Item == "horned_helm" && game.State.AreaOf(drop) == "settlement");
    }
}
