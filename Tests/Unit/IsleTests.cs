namespace Markwardt.TownSim;

/// <summary>Tests of Gull Isle: the sailboat that goes there, what is found there and what comes of it.</summary>
internal sealed class IsleTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a world.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
    }

    /// <summary>Whatever the seed, the sailboat can be walked to from the river, and nothing else gets in its way.</summary>
    [Test]
    public void TheSailboatCanAlwaysBeReached()
    {
        for (int seed = 0; seed < 300; seed++)
        {
            MapState coast = game.Services.Generator.Coast(seed);
            HashSet<Cell> reached = Reach(coast, coast.Places["spawn"]);

            reached.ShouldContain(new Cell(20, 26), $"seed {seed}");
            reached.ShouldContain(new Cell(21, 26), $"seed {seed}");
            coast.Warps.Where(warp => warp.Map == "isles").Select(warp => warp.From).ShouldBe([new Cell(20, 28), new Cell(21, 28)]);
            coast.ObjectAt(new Cell(20, 27))!.Item.ShouldBe("skiff");
            coast.ObjectAt(new Cell(21, 27))!.Item.ShouldBe("skiff");
            coast.ObjectAt(new Cell(23, 28)).ShouldBeNull();
        }
    }

    /// <summary>Whatever the seed, the chest, the way back and every shore can be walked to without clearing anything.</summary>
    [Test]
    public void TheIslandIsNeverSealed()
    {
        for (int seed = 0; seed < 300; seed++)
        {
            MapState isle = game.Services.Generator.Isle(seed);
            HashSet<Cell> reached = Reach(isle, isle.Places["spawn"]);

            reached.ShouldContain(new Cell(37, 18), $"seed {seed}");
            reached.ShouldContain(new Cell(8, 19), $"seed {seed}");
            reached.ShouldContain(new Cell(24, 30), $"seed {seed}");
            // The way on to the volcano is choked until it is cleared.
            isle.Warps.Where(warp => warp.Map != "isles").ShouldAllBe(warp => warp.Map == "overworld" && reached.Contains(warp.From), $"seed {seed}");
        }
    }

    /// <summary>The island is ringed by sea, with a lagoon, palms, banana plants, fruit, dig spots and a chest.</summary>
    [Test]
    public void TheIslandIsLaidOut()
    {
        MapState isle = game.State.MapOf("isle")!;
        Cell[] cells = [.. new Zone(isle, "isle").Cells];
        List<MapObject> found = [.. cells.Select(isle.ObjectAt).OfType<MapObject>()];

        cells.ShouldContain(cell => isle.GroundAt(cell) == Ground.Sand);
        cells.ShouldContain(cell => isle.GroundAt(cell) == Ground.Grass);
        isle.GroundAt(TestAt.Of("isle", 31, 24)).ShouldBe(Ground.Water);
        isle.GroundAt(TestAt.Of("isle", 1, 18)).ShouldBe(Ground.Water);

        foreach (string item in (string[])["tree_palm", "banana_plant", "tiki", "rock", "chest", "boat"])
        {
            found.ShouldContain(thing => thing.Item == item, item);
        }

        found.Count(thing => thing.Kind == ObjectKind.DigSpot).ShouldBeGreaterThanOrEqualTo(4);
        isle.IsBlocked(cells.First(cell => isle.ObjectAt(cell) is { Item: "banana_plant" })).ShouldBeTrue();
    }

    /// <summary>Finn mends the sailboat, which leaves it riding by the landing and takes players there and back.</summary>
    [Test]
    public void MendingTheSailboatOpensTheIsland()
    {
        MapState coast = game.State.MapOf("coast")!;
        Cell hull = TestAt.Of("coast", 20, 27);
        game.Stand(player, TestAt.Of("coast", 20, 26), "coast");

        game.Send(player, CommandKind.Interact, hull);
        game.Messages.ShouldContain(message => message.Contains("You will need"));

        game.Arrive("finn");
        game.World.Money = 2000;
        player.Inventory.Add(game.Services.Catalog.Items["wood"], 80);
        player.Inventory.Add(game.Services.Catalog.Items["iron_bar"], 5);
        player.Inventory.Add(game.Services.Catalog.Items["cloth"], 2);
        game.Send(player, CommandKind.Interact, hull);

        game.World.Cleared.ShouldContain("skiff");
        game.World.Money.ShouldBe(0);
        coast.ObjectAt(hull).ShouldBeNull();
        coast.ObjectAt(TestAt.Of("coast", 23, 28))!.Item.ShouldBe("boat");

        game.State.Enemies.Clear();
        game.Walk(player, 0, 1);
        game.Run(0.8f);
        game.State.AreaOf(player).ShouldBe("isle");
        game.Walk(player, 0, 0);
        game.State.Enemies.Clear();
        game.Walk(player, 0, -1);
        game.Run(1.2f);
        game.State.AreaOf(player).ShouldBe("coast");
    }

    /// <summary>The island's fish bite only there, some in every season, and can be raised and smoked.</summary>
    [Test]
    public void TheIslandHasItsOwnFish()
    {
        Catalog catalog = game.Services.Catalog;

        foreach (string fish in (string[])["clownfish", "parrotfish", "marlin"])
        {
            catalog.Fish.Single(known => known.Id == fish).Waters.ShouldBe(["isle"]);
            catalog.Machines.ShouldContain(recipe => recipe.Machine == "fish_pond" && recipe.Input == fish && recipe.Output == "roe_" + fish);
            catalog.Machines.ShouldContain(recipe => recipe.Machine == "fish_smoker" && recipe.Output == "smoked_" + fish);
        }

        foreach (Season season in Enum.GetValues<Season>())
        {
            catalog.Fish.Count(fish => fish.Id != "old_boot" && fish.Waters.Contains("isle") && fish.Seasons.Contains(season)).ShouldBe(season is Season.Summer ? 3 : 2);
        }
    }

    /// <summary>Monkeys roam from the start and each morning, and are asked for only once the boat is mended.</summary>
    [Test]
    public void MonkeysRoam()
    {
        Count().ShouldBe(Roaming());
        game.Services.Director.Prey(game.Context).ShouldNotContain("monkey");
        game.NewsDay();
        game.Services.Director.Encounter(game.Context, "monsters", "isle", 2, "").ShouldBe("The isle is still cut off.");

        game.State.Enemies.Clear();
        game.Sleep();
        Count().ShouldBe(Roaming());

        game.World.Cleared.Add("skiff");
        game.NewsDay();
        game.Services.Director.Prey(game.Context).ShouldContain("monkey");
        game.Services.Director.Encounter(game.Context, "monsters", "isle", 2, "").ShouldBe("It happened.");
        Count().ShouldBeGreaterThanOrEqualTo(Roaming() + 2);
        game.Services.Catalog.Hunts.ShouldContain(hunt => hunt.Enemy == "monkey");
    }

    /// <summary>Fruit and treasure come back overnight, and in time a black pearl washes up, never more than one.</summary>
    [Test]
    public void TheIslandRestocksOvernight()
    {
        MapState isle = game.State.MapOf("isle")!;
        Cell[] cells = [.. new Zone(isle, "isle").Cells];

        foreach (Cell cell in cells)
        {
            isle.Objects.Remove(isle.Index(cell));
        }

        game.Services.Days.Advance(game.Context);

        List<MapObject> fruit = [.. cells.Select(isle.ObjectAt).OfType<MapObject>().Where(found => found.Item is "pineapple" or "banana")];
        fruit.Count.ShouldBe(6);
        cells.Select(isle.ObjectAt).OfType<MapObject>().Count(found => found.Kind == ObjectKind.DigSpot).ShouldBe(3);

        for (int day = 0; day < 60; day++)
        {
            game.Services.Days.Advance(game.Context);
        }

        cells.Select(isle.ObjectAt).OfType<MapObject>().Count(found => found.Item == "black_pearl").ShouldBe(1);
        cells.Select(isle.ObjectAt).OfType<MapObject>().Count(found => found.Kind == ObjectKind.DigSpot).ShouldBe(9);
    }

    /// <summary>The island's dishes are taught by villagers and use what grows there, and one gives a boost.</summary>
    [Test]
    public void TheIslandsGoodsAreCooked()
    {
        Catalog catalog = game.Services.Catalog;

        foreach (string dish in (string[])["banana_bread", "pineapple_smoothie", "pineapple_rice"])
        {
            RecipeInfo recipe = catalog.Recipes.Single(known => known.Output == dish);
            recipe.Teacher.ShouldNotBeNull();
            recipe.Ingredients.Keys.ShouldContain(item => item == "banana" || item == "pineapple");
        }

        catalog.Items["pineapple_rice"].Buff.ShouldBe(BuffKind.Might);
        catalog.Villagers.SelectMany(villager => villager.Stock).ShouldNotContain(offer => offer.Item == "pineapple" || offer.Item == "banana" || offer.Item == "black_pearl");
    }

    private int Roaming()
        => game.Services.Catalog.Populations.Single(population => population.Area == "isle" && population.Kind == "monkey").Count;

    private int Count()
        => game.State.Enemies.Count(enemy => game.State.AreaOf(enemy) == "isle" && enemy.Kind == "monkey");

    private HashSet<Cell> Reach(MapState map, Cell start)
    {
        HashSet<Cell> seen = [start];
        Queue<Cell> open = new([start]);

        while (open.TryDequeue(out Cell at))
        {
            foreach (Cell next in (Cell[])[new(at.X - 1, at.Y), new(at.X + 1, at.Y), new(at.X, at.Y - 1), new(at.X, at.Y + 1)])
            {
                if (map.Contains(next) && !map.IsBlocked(next) && seen.Add(next))
                {
                    open.Enqueue(next);
                }
            }
        }

        return seen;
    }
}
