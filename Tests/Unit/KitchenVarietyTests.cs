namespace Markwardt.TownSim;

/// <summary>Tests of the dishes and crafted goods taught by the valley villagers who teach little else.</summary>
internal sealed class KitchenVarietyTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();
    private readonly List<string> added =
    [
        "potato_dumplings", "rye_kvass", "cheese_pierogi", "mango_lassi", "saffron_pilaf", "lime_ceviche", "grouper_curry", "dragon_tea", "travel_biscuits", "courier_pasty", "ice_pear_compote", "charred_carp", "moon_milk", "lime_pie", "dragonfruit_pavlova",
        "trophy_mount", "parcel_stack", "stone_trough", "herb_rack", "rope_coil", "floor_cushions", "towel_rack", "lavender_soap",
    ];

    private IArt art = null!;

    /// <summary>Loads the sheet.</summary>
    /// <returns>A task for the loading.</returns>
    [SetupAll]
    public async Task Load()
        => art = (await TestScreens.Load()).Art;

    /// <summary>Lets the sheet go while the engine is still up.</summary>
    [CleanupAll]
    public void Release()
    {
        art = null!;
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>Every new item has a recipe that makes it, a teacher who lives in the valley, ingredients that exist and a price.</summary>
    [Test]
    public void EveryNewItemHasAWayToMakeIt()
    {
        foreach (string item in added)
        {
            catalog.Items.ShouldContainKey(item);
            catalog.Items[item].Price.ShouldBeGreaterThan(0, item);
            RecipeInfo recipe = catalog.Recipes.Single(found => found.Output == item);
            catalog.Villagers.ShouldContain(villager => villager.Id == recipe.Teacher, item);
            recipe.Home.ShouldBeInRange(0, 3, item);
            recipe.Ingredients.Keys.ShouldAllBe(part => catalog.Items.ContainsKey(part), item);
        }
    }

    /// <summary>Every new dish restores something and has a picture on the picnic cloth, and everything else has its icon and, if set down, its own picture.</summary>
    [Test]
    public void EveryNewItemHasArt()
    {
        foreach (string item in added)
        {
            art.Has("item_" + item).ShouldBeTrue(item);

            switch (catalog.Items[item].Kind)
            {
                case ItemKind.Food:
                    catalog.Items[item].IsEdible.ShouldBeTrue(item);
                    art.Has("spread_" + item).ShouldBeTrue(item);
                    break;
                case ItemKind.Placeable:
                    art.Has(item).ShouldBeTrue(item);
                    break;
            }
        }
    }

    /// <summary>The tavern's renown recipes are asked of renown, and the rest of nothing but a lesson.</summary>
    [Test]
    public void RenownRecipesAreTaughtByTheTavern()
    {
        catalog.Recipes.Where(recipe => added.Contains(recipe.Output) && recipe.Renown > 0).Select(recipe => recipe.Teacher).Distinct().ShouldBe(["juniper"]);
        catalog.Recipes.Single(recipe => recipe.Output == "lime_pie").Renown.ShouldBeLessThan(catalog.SupperRanks[^1].Renown);
        catalog.Recipes.Single(recipe => recipe.Output == "dragonfruit_pavlova").Renown.ShouldBeLessThanOrEqualTo(catalog.SupperRanks[^1].Renown);
    }

    /// <summary>The neighbors who taught little now teach at least three things, and grow into them as their homes are raised.</summary>
    [Test]
    public void LightTeachersTeachMore()
    {
        foreach (string teacher in (string[])["wren", "samira", "halvard", "yarrow", "pell", "orrin", "sable", "ione"])
        {
            List<RecipeInfo> taught = [.. catalog.Recipes.Where(recipe => recipe.Teacher == teacher)];
            taught.Count.ShouldBeGreaterThanOrEqualTo(3, teacher);
        }

        catalog.Recipes.Where(recipe => recipe.Teacher == "wren").Select(recipe => recipe.Home).Distinct().Count().ShouldBeGreaterThanOrEqualTo(3);
    }

    /// <summary>Some of the new dishes are dear to the neighbors who teach them.</summary>
    [Test]
    public void NeighborsLikeWhatTheyTeach()
    {
        catalog.Villagers.Single(villager => villager.Id == "wren").Loved.ShouldContain("cheese_pierogi");
        catalog.Villagers.Single(villager => villager.Id == "samira").Liked.ShouldContain("mango_lassi");
        catalog.Villagers.Single(villager => villager.Id == "pell").Loved.ShouldContain("travel_biscuits");
    }
}
