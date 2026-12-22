namespace Markwardt.TownSim;

/// <summary>Tests of the desert south of the coast: the way in, what is found there and what its stall sells.</summary>
internal sealed class DunesTests(Node testScene) : TestClass(testScene)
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

    /// <summary>Whatever the seed, the stall, the pool, the chest and the way north can be walked to without clearing anything.</summary>
    [Test]
    public void TheDunesAreNeverSealed()
    {
        for (int seed = 0; seed < 300; seed++)
        {
            MapState dunes = game.Services.Generator.Dunes(seed);
            HashSet<Cell> reached = Reach(dunes, dunes.Places["spawn"]);
            BuildingState caravan = new() { X = dunes.Places["stall"].X, Y = dunes.Places["stall"].Y, Width = 3, Height = 2 };

            reached.ShouldContain(new Cell(caravan.Door.X, caravan.Door.Y + 1), $"seed {seed}");
            reached.ShouldContain(new Cell(38, 28), $"seed {seed}");
            reached.ShouldContain(cell => Beside(cell).Any(next => dunes.GroundAt(next) == Ground.Water), $"seed {seed}");
            dunes.Warps.ShouldAllBe(warp => warp.Map == "overworld" && reached.Contains(warp.From), $"seed {seed}");
        }
    }

    /// <summary>The dunes hold a palm-ringed pool, cacti that block, bones that do not, and riches.</summary>
    [Test]
    public void TheDunesAreLaidOut()
    {
        MapState dunes = game.State.MapOf("dunes")!;
        Cell[] cells = [.. new Zone(dunes, "dunes").Cells];
        List<MapObject> found = [.. cells.Select(dunes.ObjectAt).OfType<MapObject>()];

        game.Services.Catalog.Regions.Where(region => region.Area == "dunes").Select(region => (region.Width, region.Height)).ShouldBe([(44, 34)]);
        cells.ShouldContain(cell => dunes.GroundAt(cell) == Ground.Dune);
        cells.ShouldContain(cell => dunes.GroundAt(cell) == Ground.Water);

        foreach (string item in (string[])["tree_palm", "cactus", "desert_bones", "ore_gold", "ore_crystal", "rock", "chest"])
        {
            found.ShouldContain(thing => thing.Item == item, item);
        }

        found.Count(thing => thing.Kind == ObjectKind.DigSpot).ShouldBeGreaterThanOrEqualTo(6);
        dunes.IsBlocked(cells.First(cell => dunes.ObjectAt(cell) is { Item: "cactus" })).ShouldBeTrue();
        dunes.IsBlocked(cells.First(cell => dunes.ObjectAt(cell) is { Item: "desert_bones" })).ShouldBeFalse();
    }

    /// <summary>The stonemason digs out the road, and the way south leads there and back.</summary>
    [Test]
    public void ClearingTheRoadOpensTheDunes()
    {
        MapState coast = game.State.MapOf("coast")!;
        Cell sand = TestAt.Edge("coast", 6, 30);
        coast.ObjectAt(sand)!.Item.ShouldBe("dunegate");
        coast.ObjectAt(TestAt.Edge("coast", 7, 30))!.Item.ShouldBe("dunegate");
        game.Stand(player, TestAt.Edge("coast", 6, 29), "coast");

        game.Send(player, CommandKind.Interact, sand);
        game.Messages.ShouldContain(message => message.Contains("You will need"));

        game.Arrive("orrin");
        game.World.Money = 1500;
        game.Stock(player, "dunegate");
        game.Send(player, CommandKind.Interact, sand);

        game.World.Cleared.ShouldContain("dunegate");
        game.World.Money.ShouldBe(0);
        player.Inventory.CountOf("granite").ShouldBe(0);
        player.Inventory.CountOf("iron_bar").ShouldBe(0);
        coast.ObjectAt(sand).ShouldBeNull();

        Follow(coast, "dunes");
        game.State.AreaOf(player).ShouldBe("dunes");
        Follow(coast, "coast");
        game.State.AreaOf(player).ShouldBe("coast");
    }

    /// <summary>The stall goes up once the caravan master lives in the valley, then opens at its door and sells for money.</summary>
    [Test]
    public void TheCaravanTrades()
    {
        game.World.Money = 1000;
        Buy("sunfruit_seeds");
        player.Inventory.CountOf("sunfruit_seeds").ShouldBe(0);

        game.World.Cleared.Add("dunegate");
        game.Services.Travel.Lay(game.Context);
        game.State.MapOf("dunes")!.Buildings.ShouldNotContain(building => building.Id == "caravan");

        game.Arrive("samira");
        game.Services.Travel.Lay(game.Context);
        BuildingState caravan = game.State.MapOf("dunes")!.Buildings.Single(building => building.Id == "caravan");
        game.State.Enemies.Clear();
        game.Stand(player, new Cell(caravan.Door.X, caravan.Door.Y + 1), "dunes");
        game.Send(player, CommandKind.Interact, caravan.Door);
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.OpenShop && happened.Text == "caravan");

        Buy("sunfruit_seeds");
        Buy("arrow");

        player.Inventory.CountOf("sunfruit_seeds").ShouldBe(1);
        player.Inventory.CountOf("arrow").ShouldBe(10);
        game.World.Money.ShouldBe(760);
    }

    /// <summary>Nothing from the stall sells for more than it cost, and only the stall has sunfruit seeds.</summary>
    [Test]
    public void TheCaravanIsNoWayToPrintMoney()
    {
        Catalog catalog = game.Services.Catalog;

        foreach (ShopItem offer in catalog.Caravan)
        {
            game.World.SaleOf(catalog.Items[offer.Item].Price * offer.Count).ShouldBeLessThan(offer.Price, offer.Item);
        }

        catalog.Villagers.SelectMany(villager => villager.Stock).ShouldNotContain(offer => offer.Item == "sunfruit_seeds");
        game.Services.Merchant.PriceOf("sunfruit_seeds").ShouldBeNull();
    }

    /// <summary>Sunfruit grows over twelve summer days and goes into kegs, jars and casks.</summary>
    [Test]
    public void SunfruitIsASummerCrop()
    {
        Catalog catalog = game.Services.Catalog;
        CropInfo crop = catalog.Crops["sunfruit"];

        (crop.Days, crop.Regrow, crop.SeedPrice, crop.Price).ShouldBe((12, 0, 200, 450));
        crop.Seasons.ShouldBe([Season.Summer]);

        foreach (string made in (string[])["wine_sunfruit", "jam_sunfruit", "aged_wine_sunfruit"])
        {
            catalog.Items.ShouldContainKey(made);
            catalog.Machines.ShouldContain(recipe => recipe.Output == made);
        }
    }

    /// <summary>The oasis has fish of its own, which can be raised and smoked.</summary>
    [Test]
    public void TheOasisHasItsOwnFish()
    {
        Catalog catalog = game.Services.Catalog;

        foreach (string fish in (string[])["sand_darter", "oasis_perch", "dune_eel"])
        {
            catalog.Fish.Single(known => known.Id == fish).Waters.ShouldBe(["dunes"]);
            catalog.Machines.ShouldContain(recipe => recipe.Machine == "fish_pond" && recipe.Input == fish && recipe.Output == "roe_" + fish);
            catalog.Machines.ShouldContain(recipe => recipe.Machine == "fish_smoker" && recipe.Output == "smoked_" + fish);
        }
    }

    /// <summary>Scorpions and serpents roam from the start and again each morning, and are asked for only once the road is open.</summary>
    [Test]
    public void ScorpionsAndSerpentsRoam()
    {
        Count("scorpion").ShouldBe(Roaming("scorpion"));
        Count("serpent").ShouldBe(Roaming("serpent"));
        game.Services.Director.Prey(game.Context).ShouldNotContain("scorpion");
        game.NewsDay();
        game.Services.Director.Encounter(game.Context, "monsters", "dunes", 2, "").ShouldBe("The dunes are still cut off.");

        game.State.Enemies.Clear();
        game.Sleep();

        Count("scorpion").ShouldBe(Roaming("scorpion"));
        Count("serpent").ShouldBe(Roaming("serpent"));

        game.World.Cleared.Add("dunegate");
        game.NewsDay();
        game.Services.Director.Prey(game.Context).ShouldContain("serpent");
        game.Services.Director.Encounter(game.Context, "monsters", "dunes", 2, "").ShouldBe("It happened.");
        Count("scorpion").ShouldBeGreaterThanOrEqualTo(Roaming("scorpion") + 2);
    }

    /// <summary>Cactus fruit, roses, ore and dig spots come back overnight.</summary>
    [Test]
    public void TheDunesRestockOvernight()
    {
        MapState dunes = game.State.MapOf("dunes")!;
        Cell[] cells = [.. new Zone(dunes, "dunes").Cells];

        foreach (Cell cell in cells)
        {
            dunes.Objects.Remove(dunes.Index(cell));
        }

        game.Services.Days.Advance(game.Context);

        List<MapObject> here = [.. cells.Select(dunes.ObjectAt).OfType<MapObject>()];
        List<MapObject> forage = [.. here.Where(found => found.Kind == ObjectKind.Forage)];
        string[] gleaned = [.. game.Services.Catalog.Gleanings.Where(gleaning => gleaning.Area == "dunes" && gleaning.Seasons.Contains(game.World.Season)).Select(gleaning => gleaning.Item)];
        forage.Count.ShouldBe(gleaned.Length > 0 ? 6 : 4);
        forage.ShouldAllBe(found => found.Item == "cactus_fruit" || found.Item == "desert_rose" || gleaned.Contains(found.Item));
        here.Count(found => found.Kind == ObjectKind.Ore).ShouldBe(2);
        here.Count(found => found.Kind == ObjectKind.DigSpot).ShouldBe(2);
    }

    private void Follow(MapState map, string area)
    {
        Cell start = new((int)MathF.Floor(player.X), (int)MathF.Floor(player.Y));
        Dictionary<Cell, Cell> came = [];
        Queue<Cell> open = new([start]);
        Cell? goal = null;

        while (goal is null && open.TryDequeue(out Cell at))
        {
            foreach (Cell next in (Cell[])[new(at.X + 1, at.Y), new(at.X - 1, at.Y), new(at.X, at.Y + 1), new(at.X, at.Y - 1)])
            {
                if (map.Contains(next) && !map.IsBlocked(next) && next != start && came.TryAdd(next, at))
                {
                    open.Enqueue(next);
                    goal ??= map.AreaAt(next) == area ? next : null;
                }
            }
        }

        goal.ShouldNotBeNull();
        List<Cell> route = [];

        for (Cell step = goal.Value; step != start; step = came[step])
        {
            route.Insert(0, step);
        }

        foreach (Cell cell in route)
        {
            for (int tick = 0; tick < 40 && Math.Abs(player.X - cell.X - 0.5f) + Math.Abs(player.Y - cell.Y - 0.6f) > 0.3f; tick++)
            {
                game.State.Enemies.Clear();
                game.Walk(player, cell.X + 0.5f - player.X, cell.Y + 0.6f - player.Y);
                game.Run(0.1f);
            }
        }

        game.Walk(player, 0, 0);
    }

    private void Buy(string item)
        => game.Send(player, CommandKind.Buy, text: item, target: "caravan");

    private int Roaming(string kind)
        => game.Services.Catalog.Populations.Single(population => population.Area == "dunes" && population.Kind == kind).Count;

    private int Count(string kind)
        => game.State.Enemies.Count(enemy => game.State.AreaOf(enemy) == "dunes" && enemy.Kind == kind);

    private IEnumerable<Cell> Beside(Cell at)
        => [new(at.X - 1, at.Y), new(at.X + 1, at.Y), new(at.X, at.Y - 1), new(at.X, at.Y + 1)];

    private HashSet<Cell> Reach(MapState map, Cell start)
    {
        HashSet<Cell> seen = [start];
        Queue<Cell> open = new([start]);

        while (open.TryDequeue(out Cell at))
        {
            foreach (Cell next in Beside(at))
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
