namespace Markwardt.TownSim;

/// <summary>Tests of the material tiers: where each finer material comes from, and that nothing asks for a material before the places that give it can be reached.</summary>
internal sealed class MaterialTierTests(Node testScene) : TestClass(testScene)
{
    private readonly string[] tiered = ["plank", "brick", "rope", "hardwood", "granite", "steel_bar", "frost_bar"];
    private TestGame game = null!;

    /// <summary>Starts a game.</summary>
    [Setup]
    public void Setup()
        => game = new TestGame();

    /// <summary>Every tiered material is an item with a way to get it.</summary>
    [Test]
    public void EveryTierHasASource()
    {
        ICatalog catalog = game.Services.Catalog;

        foreach (string item in tiered)
        {
            catalog.Items.ContainsKey(item).ShouldBeTrue(item);
            (catalog.Recipes.Any(recipe => recipe.Output == item) || catalog.Machines.Any(recipe => recipe.Output == item) || catalog.Sources.Any(source => source.Item == item)).ShouldBeTrue(item);
        }
    }

    /// <summary>The sawmill makes planks, the furnace bricks and steel, and the bench rope.</summary>
    [Test]
    public void RefiningNeedsAStation()
    {
        ICatalog catalog = game.Services.Catalog;
        catalog.Machines.ShouldContain(recipe => recipe.Machine == "sawmill" && recipe.Input == "wood" && recipe.Output == "plank");
        catalog.StationOf(catalog.Recipes.Single(recipe => recipe.Output == "brick")).ShouldBe("furnace");
        catalog.Recipes.Single(recipe => recipe.Output == "brick").Ingredients.ShouldContainKey("clay");
        catalog.StationOf(catalog.Recipes.Single(recipe => recipe.Output == "rope")).ShouldBe("workbench");
        catalog.Recipes.Single(recipe => recipe.Output == "rope").Ingredients.ShouldContainKey("fiber");
        catalog.Recipes.Single(recipe => recipe.Output == "steel_bar").Ingredients.ShouldContainKey("sea_salt");
        catalog.Machines.ShouldContain(recipe => recipe.Machine == "sawmill" && recipe.Input == "hardwood" && recipe.Output == "beam");
        catalog.Recipes.Single(recipe => recipe.Output == "slab").Ingredients.ShouldContainKey("granite");
        catalog.StationOf(catalog.Recipes.Single(recipe => recipe.Output == "steel_plate")).ShouldBe("furnace");
        catalog.Recipes.Single(recipe => recipe.Output == "frost_bar").Ingredients.ShouldContainKey("frost_ore");
        catalog.Recipes.ShouldContain(recipe => recipe.Output == "sawmill");
    }

    /// <summary>A felled tree on the coast gives hardwood and one on the farm or in the marsh never does.</summary>
    [Test]
    public void TreesInWetWoodsGiveHardwood()
    {
        Windfall("coast", ObjectKind.Tree, "hardwood").ShouldBeGreaterThan(0);
        Windfall("settlement", ObjectKind.Tree, "hardwood").ShouldBe(0);
        Windfall("marsh", ObjectKind.Tree, "hardwood").ShouldBe(0);
        Windfall("coast", ObjectKind.Rock, "hardwood").ShouldBe(0);
    }

    /// <summary>Broken rock in the high country gives granite, and the mine and the farm do not.</summary>
    [Test]
    public void RocksInHighCountryGiveGranite()
    {
        Windfall("highlands", ObjectKind.Rock, "granite").ShouldBeGreaterThan(0);
        Windfall("mine6", ObjectKind.Rock, "granite").ShouldBe(0);
        Windfall("settlement", ObjectKind.Rock, "granite").ShouldBe(0);
    }

    /// <summary>Ore seams give no granite.</summary>
    [Test]
    public void OreGivesNoGranite()
    {
        MapState map = game.State.MapOf("highlands")!;
        Cell cell = map.At("highlands", 5, 5);
        game.State.Drops.Clear();

        for (int seam = 0; seam < 100; seam++)
        {
            game.Services.Quarry.Break(game.Context, null, map, cell, new MapObject { Kind = ObjectKind.Ore, Item = "ore_iron" });
        }

        game.State.Drops.Count(drop => drop.Item == "granite").ShouldBe(0);
    }

    /// <summary>What an obstacle asks for in hardwood or granite comes from somewhere that is not behind that obstacle.</summary>
    [Test]
    public void NoObstacleAsksForWhatLiesBehindIt()
    {
        ICatalog catalog = game.Services.Catalog;

        foreach (ObstacleInfo obstacle in catalog.Obstacles)
        {
            foreach (string item in obstacle.Materials.Keys.Where(key => Areas(key).Any()))
            {
                Areas(item).ShouldContain(area => !Behind(area, obstacle), $"{obstacle.Id} asks for {item}");
            }
        }
    }

    /// <summary>The airship needs frost bars, which only the cold peak's ore can make, and not anything from the airship itself.</summary>
    [Test]
    public void FrostBarsLeadToTheAirship()
    {
        ICatalog catalog = game.Services.Catalog;
        catalog.Works.Single(work => work.Id == "airship").Materials.ShouldContainKey("frost_bar");
        catalog.Obstacles.Single(obstacle => obstacle.Area == "frostpeak").Materials.ShouldContainKey("steel_bar");
        catalog.Obstacles.Single(obstacle => obstacle.Area == "volcano").Materials.ShouldContainKey("steel_bar");
    }

    private IEnumerable<string> Areas(string item)
        => item switch
        {
            "beam" => Areas("hardwood"),
            "slab" => Areas("granite"),
            "steel_bar" or "steel_plate" => ["headland"],
            "frost_bar" or "frost_plate" => ["frostpeak"],
            "mythril_ore" or "mythril_bar" or "mythril_plate" => ["mine20", "cinder", "glacier"],
            "croc_hide" => ["mangrove"],
            "cinder_core" => ["cinder"],
            "rime_shard" => ["glacier"],
            _ => game.Services.Catalog.Sources.Where(source => source.Item == item).Select(source => source.Area),
        };

    private bool Behind(string area, ObstacleInfo obstacle)
    {
        ICatalog catalog = game.Services.Catalog;
        string door = area == "mine" ? "mine1" : area;
        ObstacleInfo? own = catalog.Obstacles.FirstOrDefault(other => other.Area == door);

        while (own is not null)
        {
            if (own.Id == obstacle.Id)
            {
                return true;
            }

            own = own.After is null ? null : catalog.Obstacles.First(other => other.Id == own.After);
        }

        return false;
    }

    private int Windfall(string id, ObjectKind kind, string item)
    {
        MapState map = game.State.MapOf(id) ?? game.Services.Actions.Map(game.Context, id);
        game.State.Drops.Clear();
        Cell cell = map.At(id, 5, 5);

        for (int roll = 0; roll < 200; roll++)
        {
            game.Context.Windfall(map, kind, cell.X + 0.5f, cell.Y + 0.5f);
        }

        return game.State.Drops.Where(drop => drop.Item == item).Sum(drop => drop.Count);
    }
}
