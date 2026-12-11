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
            BuildingState caravan = dunes.Buildings.Single(building => building.Id == "caravan");

            reached.ShouldContain(new Cell(caravan.Door.X, caravan.Door.Y + 1), $"seed {seed}");
            reached.ShouldContain(new Cell(38, 28), $"seed {seed}");
            reached.ShouldContain(cell => Beside(cell).Any(next => dunes.GroundAt(next) == Ground.Water), $"seed {seed}");
            dunes.Warps.ShouldAllBe(warp => warp.Map == "coast" && reached.Contains(warp.From), $"seed {seed}");
        }
    }

    /// <summary>The dunes hold a palm-ringed pool, cacti that block, bones that do not, and riches.</summary>
    [Test]
    public void TheDunesAreLaidOut()
    {
        MapState dunes = game.State.Maps["dunes"];
        Cell[] cells = [.. Enumerable.Range(0, dunes.Width * dunes.Height).Select(dunes.CellAt)];
        List<MapObject> found = [.. dunes.Objects.Values];

        (dunes.Width, dunes.Height).ShouldBe((44, 34));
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
        MapState coast = game.State.Maps["coast"];
        Cell sand = new(6, 30);
        coast.ObjectAt(sand)!.Item.ShouldBe("dunegate");
        coast.ObjectAt(new Cell(7, 30))!.Item.ShouldBe("dunegate");
        game.Stand(player, new Cell(6, 29), "coast");

        game.Send(player, CommandKind.Interact, sand);
        game.Messages.ShouldContain(message => message.Contains("You will need"));

        game.Arrive("orrin");
        game.World.Money = 1500;
        player.Inventory.Add(game.Services.Catalog.Items["stone"], 100);
        player.Inventory.Add(game.Services.Catalog.Items["iron_bar"], 5);
        game.Send(player, CommandKind.Interact, sand);

        game.World.Cleared.ShouldContain("dunegate");
        game.World.Money.ShouldBe(0);
        player.Inventory.CountOf("stone").ShouldBe(0);
        player.Inventory.CountOf("iron_bar").ShouldBe(0);
        coast.ObjectAt(sand).ShouldBeNull();

        game.State.Enemies.Clear();
        game.Walk(player, 0, 1);
        game.Run(0.8f);
        player.Map.ShouldBe("dunes");
        game.Walk(player, 0, 0);
        game.State.Enemies.Clear();
        game.Walk(player, 0, -1);
        game.Run(1.2f);
        player.Map.ShouldBe("coast");
    }

    /// <summary>The stall opens at its door and sells for money once the road is open, with nobody to mind it.</summary>
    [Test]
    public void TheCaravanTrades()
    {
        game.World.Money = 1000;
        Buy("sunfruit_seeds");
        player.Inventory.CountOf("sunfruit_seeds").ShouldBe(0);

        game.World.Cleared.Add("dunegate");
        BuildingState caravan = game.State.Maps["dunes"].Buildings.Single(building => building.Id == "caravan");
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
        Count("scorpion").ShouldBe(5);
        Count("serpent").ShouldBe(4);
        game.Services.Director.Prey(game.Context).ShouldNotContain("scorpion");
        game.NewsDay();
        game.Services.Director.Encounter(game.Context, "monsters", "dunes", 2, "").ShouldBe("The dunes are still cut off.");

        game.State.Enemies.Clear();
        game.Sleep();

        Count("scorpion").ShouldBe(5);
        Count("serpent").ShouldBe(4);

        game.World.Cleared.Add("dunegate");
        game.NewsDay();
        game.Services.Director.Prey(game.Context).ShouldContain("serpent");
        game.Services.Director.Encounter(game.Context, "monsters", "dunes", 2, "").ShouldBe("It happened.");
        Count("scorpion").ShouldBe(7);
    }

    /// <summary>Cactus fruit, roses, ore and dig spots come back overnight.</summary>
    [Test]
    public void TheDunesRestockOvernight()
    {
        MapState dunes = game.State.Maps["dunes"];
        dunes.Objects.Clear();

        game.Services.Days.Advance(game.Context, false);

        List<MapObject> forage = [.. dunes.Objects.Values.Where(found => found.Kind == ObjectKind.Forage)];
        forage.Count.ShouldBe(4);
        forage.ShouldAllBe(found => found.Item == "cactus_fruit" || found.Item == "desert_rose");
        dunes.Objects.Values.Count(found => found.Kind == ObjectKind.Ore).ShouldBe(2);
        dunes.Objects.Values.Count(found => found.Kind == ObjectKind.DigSpot).ShouldBe(2);
    }

    /// <summary>A save from before the dunes gains them and the road, keeping what players had there.</summary>
    [Test]
    public void AnOldSaveGetsTheDunes()
    {
        GameState state = Old();
        MapState coast = state.Maps["coast"];
        MapObject chest = new() { Kind = ObjectKind.Placed, Item = "chest", Contents = [new ItemStack { Item = "coal", Count = 7 }] };
        MapObject pot = new() { Kind = ObjectKind.Placed, Item = "crab_pot" };
        SoilState soil = new() { Crop = "parsnip", Days = 1 };
        coast.Objects[coast.Index(new Cell(6, 19))] = chest;
        coast.Objects[coast.Index(new Cell(7, 22))] = pot;
        coast.Soil[coast.Index(new Cell(7, 18))] = soil;

        game.Services.Upgrade.Apply(state);

        state.Maps.ShouldContainKey("dunes");
        coast.Warps.Where(warp => warp.Map == "dunes").Select(warp => warp.From).ShouldBe([new Cell(6, 31), new Cell(7, 31)]);
        coast.ObjectAt(new Cell(6, 30))!.Item.ShouldBe("dunegate");
        coast.ObjectAt(new Cell(7, 30))!.Item.ShouldBe("dunegate");

        Cell kept = coast.CellAt(coast.Objects.Single(pair => ReferenceEquals(pair.Value, chest)).Key);
        kept.X.ShouldNotBeInRange(6, 7);
        Cell moved = coast.CellAt(coast.Objects.Single(pair => ReferenceEquals(pair.Value, pot)).Key);
        coast.GroundAt(moved).ShouldBe(Ground.Water);
        moved.X.ShouldNotBeInRange(6, 7);
        coast.Soil.Single(pair => ReferenceEquals(pair.Value, soil)).Key.ShouldNotBe(coast.Index(new Cell(7, 18)));

        string once = game.Services.Json.Write(state);
        game.Services.Upgrade.Apply(state);
        game.Services.Json.Write(state).ShouldBe(once);
    }

    private GameState Old()
    {
        GameState state = game.Services.Simulations.NewWorld(5);
        state.Maps.Remove("dunes");
        state.Enemies.RemoveAll(enemy => enemy.Map == "dunes");
        MapState coast = state.Maps["coast"];
        coast.Warps.RemoveAll(warp => warp.Map == "dunes");

        foreach (Cell cell in from y in Enumerable.Range(17, 15) from x in Enumerable.Range(6, 2) select new Cell(x, y))
        {
            coast.SetGround(cell, cell.Y >= 22 ? Ground.Water : Ground.Grass);
            coast.Objects.Remove(coast.Index(cell));
        }

        return state;
    }

    private void Buy(string item)
        => game.Send(player, CommandKind.Buy, text: item, target: "caravan");

    private int Count(string kind)
        => game.State.Enemies.Count(enemy => enemy.Map == "dunes" && enemy.Kind == kind);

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
