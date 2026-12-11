namespace Markwardt.TownSim;

/// <summary>Tests of Frostpeak: the icefall that bars it, its hot spring, its fish and what comes of it.</summary>
internal sealed class FrostpeakTests(Node testScene) : TestClass(testScene)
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

    /// <summary>Whatever the seed, the spring, the lake's holes, the chest and the way up can be walked to.</summary>
    [Test]
    public void ThePeakIsNeverSealed()
    {
        for (int seed = 0; seed < 200; seed++)
        {
            MapState peak = game.Services.Generator.Frostpeak(seed);
            HashSet<Cell> reached = Reach(peak, peak.Places["spawn"]);

            reached.ShouldContain(new Cell(32, 21), $"seed {seed}");
            reached.ShouldContain(new Cell(39, 6), $"seed {seed}");
            reached.ShouldContain(new Cell(5, 11), $"seed {seed}");
            peak.Warps.ShouldAllBe(warp => warp.Map == "highlands" && reached.Contains(warp.From), $"seed {seed}");

            MapState highlands = game.Services.Generator.Highlands(seed);
            highlands.ObjectAt(new Cell(21, 1))!.Item.ShouldBe("icefall");
            highlands.ObjectAt(new Cell(22, 1))!.Item.ShouldBe("icefall");
            Reach(highlands, highlands.Places["spawn"]).ShouldContain(new Cell(21, 2), $"seed {seed}");
        }
    }

    /// <summary>The icefall is a goal only after the rockfall, and gives way to the smith's work.</summary>
    [Test]
    public void TheSmithThawsTheIcefall()
    {
        MapState highlands = game.State.Maps["highlands"];
        Cell ice = new(21, 1);
        game.Arrive("bram");
        game.Services.Settlement.Goals(game.Context).ShouldNotContain(goal => goal.Contains("frozen icefall"));
        game.World.Cleared.Add("rockfall");
        game.Services.Settlement.Goals(game.Context).ShouldContain(goal => goal.Contains("frozen icefall"));

        game.World.Money = 2500;
        Carry("coal", 40);
        Carry("wood", 80);
        Carry("gold_bar", 2);
        game.Stand(player, new Cell(21, 2), "highlands");
        game.Send(player, CommandKind.Interact, ice);

        game.World.Cleared.ShouldContain("icefall");
        game.World.Money.ShouldBe(0);
        highlands.ObjectAt(ice).ShouldBeNull();

        game.State.Enemies.Clear();
        game.Walk(player, 0, -1);
        game.Run(0.8f);
        player.Map.ShouldBe("frostpeak");
        game.Walk(player, 0, 0);
        game.State.Enemies.Clear();
        game.Walk(player, 0, 1);
        game.Run(1.2f);
        player.Map.ShouldBe("highlands");
    }

    /// <summary>The hot spring mends a farmer in or beside it a little at a time, and nobody farther off.</summary>
    [Test]
    public void TheHotSpringMendsSlowly()
    {
        game.State.Enemies.Clear();
        Weary(new Cell(32, 21));
        game.Run(2);
        player.Energy.ShouldBe(10);
        game.Run(4.5f);
        player.Energy.ShouldBe(22);
        player.Health.ShouldBe(26);

        game.State.Maps["frostpeak"].GroundAt(new Cell(27, 21)).ShouldNotBe(Ground.Spring);
        game.State.Maps["frostpeak"].GroundAt(new Cell(28, 21)).ShouldBe(Ground.Spring);
        Weary(new Cell(27, 21));
        game.Run(3.5f);
        player.Energy.ShouldBe(16);

        Weary(new Cell(21, 21));
        game.Run(7);
        player.Energy.ShouldBe(10);
        player.Health.ShouldBe(20);
    }

    /// <summary>Time stands still while everyone is in a menu, and so does the spring.</summary>
    [Test]
    public void TheHotSpringWaitsForTheClock()
    {
        game.State.Enemies.Clear();
        Weary(new Cell(32, 21));
        game.Send(player, CommandKind.Menu, number: 1);
        game.Run(10);

        player.Energy.ShouldBe(10);
    }

    /// <summary>The peak's fish bite only there, at least two in every season, and can be raised and smoked.</summary>
    [Test]
    public void ThePeakHasItsOwnFish()
    {
        Catalog catalog = game.Services.Catalog;

        foreach (string fish in (string[])["smelt", "burbot", "lake_trout"])
        {
            catalog.Fish.Single(known => known.Id == fish).Waters.ShouldBe(["frostpeak"]);
            catalog.Machines.ShouldContain(recipe => recipe.Machine == "fish_pond" && recipe.Input == fish && recipe.Output == "roe_" + fish);
            catalog.Machines.ShouldContain(recipe => recipe.Machine == "fish_smoker" && recipe.Output == "smoked_" + fish);
        }

        foreach (Season season in Enum.GetValues<Season>())
        {
            catalog.Fish.Count(fish => fish.Id != "old_boot" && fish.Waters.Contains("frostpeak") && fish.Seasons.Contains(season)).ShouldBeGreaterThanOrEqualTo(2);
        }
    }

    /// <summary>A rod held beside a hole in the ice casts into it.</summary>
    [Test]
    public void TheIceCanBeFished()
    {
        game.State.Enemies.Clear();
        game.Stand(player, new Cell(5, 11), "frostpeak");
        player.Facing = Direction.Right;
        game.Hold(player, "rod");

        game.Use(player, new Cell(6, 11));

        player.Activity.ShouldBe(PlayerActivity.Casting);
    }

    /// <summary>Frostite veins give frostite.</summary>
    [Test]
    public void FrostiteIsMined()
    {
        MapState peak = game.State.Maps["frostpeak"];
        Cell vein = new(21, 20);
        peak.Objects[peak.Index(vein)] = new MapObject { Kind = ObjectKind.Ore, Item = "ore_frost", Health = 1 };
        game.State.Enemies.Clear();
        game.Stand(player, new Cell(21, 21), "frostpeak");
        game.Hold(player, "pickaxe");

        game.Use(player, vein);

        peak.ObjectAt(vein).ShouldBeNull();
        (game.State.Drops.Any(drop => drop.Item == "frost_ore") || player.Inventory.CountOf("frost_ore") > 0).ShouldBeTrue();
    }

    /// <summary>Wolves and yetis roam from the start and each morning, and are asked for only once the ice is gone.</summary>
    [Test]
    public void WolvesAndYetisRoam()
    {
        Count("frost_wolf").ShouldBe(5);
        Count("yeti").ShouldBe(3);
        game.Services.Director.Prey(game.Context).ShouldNotContain("yeti");
        game.NewsDay();
        game.Services.Director.Encounter(game.Context, "monsters", "frostpeak", 2, "").ShouldBe("Frostpeak is still cut off.");

        game.State.Enemies.Clear();
        game.Sleep();
        Count("frost_wolf").ShouldBe(5);
        Count("yeti").ShouldBe(3);

        game.World.Cleared.Add("icefall");
        game.NewsDay();
        game.Services.Director.Prey(game.Context).ShouldContain("yeti");
        game.Services.Director.Encounter(game.Context, "monsters", "frostpeak", 2, "").ShouldBe("It happened.");
        Count("frost_wolf").ShouldBe(7);
    }

    /// <summary>Notices speak of the peak's monsters in good English.</summary>
    [Test]
    public void ManyWolvesAreWolves()
    {
        game.Services.Catalog.Enemies["frost_wolf"].Plural.ShouldBe("Frost Wolves");
        game.Services.Catalog.Enemies["yeti"].Plural.ShouldBe("Yetis");
        game.Services.Catalog.Enemies["mummy"].Plural.ShouldBe("Barrow Mummies");
        game.Services.Catalog.Enemies["monkey"].Plural.ShouldBe("Cheeky Monkeys");
    }

    /// <summary>Wild food, frostite and a dig spot come back overnight, within their limits.</summary>
    [Test]
    public void ThePeakRestocksOvernight()
    {
        MapState peak = game.State.Maps["frostpeak"];
        peak.Objects.Clear();

        game.Services.Days.Advance(game.Context, false);

        peak.Objects.Values.Count(found => found.Item is "frostberry" or "pine_nut" or "ice_bloom").ShouldBe(4);
        peak.Objects.Values.Count(found => found.Item == "ore_frost").ShouldBe(3);
        peak.Objects.Keys.ShouldAllBe(index => peak.GroundAt(peak.CellAt(index)) == Ground.Snow);

        for (int day = 0; day < 40; day++)
        {
            game.Services.Days.Advance(game.Context, false);
        }

        peak.Objects.Values.Count(found => found.Kind == ObjectKind.Ore).ShouldBeLessThanOrEqualTo(22);
        peak.Objects.Values.Count(found => found.Kind == ObjectKind.DigSpot).ShouldBe(3);
    }

    /// <summary>Nothing from the peak is sold in a shop, and what is made of it is taught.</summary>
    [Test]
    public void ThePeaksGoodsAreFoundAndMade()
    {
        Catalog catalog = game.Services.Catalog;
        string[] made = ["frostberry_pie", "smelt_fry", "burbot_chowder", "winter_tonic", "fur_boots", "ice_lantern", "ice_sculpture"];
        string[] found = ["frost_ore", "frostberry", "pine_nut", "ice_bloom", "wolf_pelt", "yeti_fur", "smelt", "burbot", "lake_trout"];

        made.ShouldAllBe(item => catalog.Recipes.Any(recipe => recipe.Output == item && recipe.Teacher != null));
        found.ShouldAllBe(item => catalog.Recipes.Any(recipe => recipe.Ingredients.ContainsKey(item)) || item == "lake_trout");
        catalog.Villagers.SelectMany(villager => villager.Stock).ShouldNotContain(offer => made.Contains(offer.Item) || found.Contains(offer.Item));
        catalog.Achievements.ShouldContain(goal => goal.Total == "slain_yeti");
    }

    /// <summary>A save from before the peak gains it and the icefall, keeping what players had in the way.</summary>
    [Test]
    public void AnOldSaveGetsThePeak()
    {
        GameState state = game.Services.Simulations.NewWorld(5);
        state.Maps.Remove("frostpeak");
        state.Enemies.RemoveAll(enemy => enemy.Map == "frostpeak");
        MapState highlands = state.Maps["highlands"];
        highlands.Warps.RemoveAll(warp => warp.Map == "frostpeak");

        foreach (Cell cell in from y in Enumerable.Range(0, 10) from x in Enumerable.Range(21, 2) select new Cell(x, y))
        {
            highlands.SetGround(cell, Ground.Alpine);
            highlands.Objects.Remove(highlands.Index(cell));
        }

        MapObject chest = new() { Kind = ObjectKind.Placed, Item = "chest", Contents = [new ItemStack { Item = "coal", Count = 7 }] };
        highlands.Objects[highlands.Index(new Cell(21, 1))] = chest;
        PlayerState hunter = new() { Id = "bo", Name = "Bo", Treasure = new TreasureState { Map = "highlands", X = 22, Y = 1 } };
        state.Players[hunter.Id] = hunter;

        game.Services.Upgrade.Apply(state);

        state.Maps.ShouldContainKey("frostpeak");
        highlands.Warps.Where(warp => warp.Map == "frostpeak").Select(warp => warp.From).ShouldBe([new Cell(21, 0), new Cell(22, 0)]);
        highlands.ObjectAt(new Cell(21, 1))!.Item.ShouldBe("icefall");
        Cell moved = highlands.CellAt(highlands.Objects.Single(pair => ReferenceEquals(pair.Value, chest)).Key);
        (moved.X is 21 or 22 && moved.Y <= 9).ShouldBeFalse();
        chest.Contents!.CountOf("coal").ShouldBe(7);
        (hunter.Treasure!.X is 21 or 22 && hunter.Treasure.Y <= 9).ShouldBeFalse();

        string once = game.Services.Json.Write(state);
        game.Services.Upgrade.Apply(state);
        game.Services.Json.Write(state).ShouldBe(once);
    }

    private void Carry(string item, int count)
        => player.Inventory.Add(game.Services.Catalog.Items[item], count);

    private int Count(string kind)
        => game.State.Enemies.Count(enemy => enemy.Map == "frostpeak" && enemy.Kind == kind);

    private void Weary(Cell cell)
    {
        game.Stand(player, cell, "frostpeak");
        player.Energy = 10;
        player.Health = 20;
    }

    private HashSet<Cell> Reach(MapState map, Cell from)
    {
        HashSet<Cell> reached = [from];
        Queue<Cell> next = new([from]);

        while (next.TryDequeue(out Cell cell))
        {
            foreach (Cell side in (Cell[])[new(cell.X - 1, cell.Y), new(cell.X + 1, cell.Y), new(cell.X, cell.Y - 1), new(cell.X, cell.Y + 1)])
            {
                if (!map.IsBlocked(side) && reached.Add(side))
                {
                    next.Enqueue(side);
                }
            }
        }

        return reached;
    }
}
