namespace Markwardt.TownSim;

/// <summary>Tests of Gannet Head: the way there, the lighthouse and its beacon, what is found on the headland and the keeper who comes to live in the valley.</summary>
internal sealed class HeadlandTests(Node testScene) : TestClass(testScene)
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

    /// <summary>Whatever the seed, the lighthouse door, the glass, the chest, the cave mouth and the way down can be walked to, and so can the cave's ways out.</summary>
    [Test]
    public void TheHeadlandIsNeverSealed()
    {
        for (int seed = 0; seed < 200; seed++)
        {
            MapState headland = game.Services.Generator.Headland(seed);
            HashSet<Cell> reached = Reach(headland, headland.Places["spawn"]);
            BuildingState lighthouse = headland.Buildings.Single(building => building.Id == "lighthouse");

            reached.ShouldContain(new Cell(lighthouse.Door.X, lighthouse.Door.Y + 1), $"seed {seed}");
            reached.ShouldContain(headland.Places["lookout"], $"seed {seed}");
            reached.ShouldContain(cell => Math.Abs(cell.X - 39) + Math.Abs(cell.Y - 8) == 1, $"the chest, seed {seed}");
            headland.Warps.ShouldAllBe(warp => reached.Contains(warp.From), $"seed {seed}");
            headland.Warps.Select(warp => warp.Map).Distinct().Order().ShouldBe(["coast", "seacave"]);
            headland.Objects.Values.ShouldContain(found => found.Item == "lookout_glass");
            headland.Objects.Values.ShouldContain(found => found.Item == "ore_lodestone");

            MapState cave = game.Services.Generator.SeaCave(seed);
            HashSet<Cell> inside = Reach(cave, cave.Places["spawn"]);
            cave.Warps.ShouldAllBe(warp => warp.Map == "headland" && inside.Contains(warp.From), $"seed {seed}");
            cave.IsIndoors.ShouldBeTrue();
        }
    }

    /// <summary>The stair is torn out until the stonemason's helper rebuilds it, and then the way north leads to the headland and back.</summary>
    [Test]
    public void ClearingTheStairOpensTheHeadland()
    {
        MapState coast = game.State.Maps["coast"];
        coast.ObjectAt(new Cell(20, 1))!.Item.ShouldBe("seastair");
        coast.ObjectAt(new Cell(21, 1))!.Item.ShouldBe("seastair");
        game.Stand(player, new Cell(20, 2), "coast");

        game.Send(player, CommandKind.Interact, new Cell(20, 1));
        game.Messages.ShouldContain(message => message.Contains("You will need"));

        game.Arrive("rowan");
        game.World.Cleared.Add("causeway");
        game.World.Money = 1800;
        player.Inventory.Add(game.Services.Catalog.Items["wood"], 100);
        player.Inventory.Add(game.Services.Catalog.Items["stone"], 120);
        player.Inventory.Add(game.Services.Catalog.Items["iron_bar"], 4);
        game.Send(player, CommandKind.Interact, new Cell(20, 1));

        game.World.Cleared.ShouldContain("seastair");
        game.World.Money.ShouldBe(0);
        coast.ObjectAt(new Cell(20, 1)).ShouldBeNull();

        game.State.Enemies.Clear();
        game.Walk(player, 0, -1);
        game.Run(0.8f);
        player.Map.ShouldBe("headland");
        game.Walk(player, 0, 0);
        game.State.Enemies.Clear();
        game.Walk(player, 0, 1);
        game.Run(1.5f);
        player.Map.ShouldBe("coast");
    }

    /// <summary>The keeper moves in once the stair is mended, and not before.</summary>
    [Test]
    public void TheKeeperArrivesWhenTheStairIsMended()
    {
        game.Services.Settlement.IsEligible(game.Context, "halvard").ShouldBeFalse();

        game.World.Cleared.Add("seastair");

        game.Services.Settlement.IsEligible(game.Context, "halvard").ShouldBeTrue();
        game.Services.Generator.DoorOf("halvard").ShouldBe(new Cell(58, 9));
    }

    /// <summary>The beacon wants the evening and fuel, burns once a night and takes only what it needs.</summary>
    [Test]
    public void TheBeaconNeedsTheEveningAndFuel()
    {
        Cell door = AtTheLighthouse();
        game.State.Phase = DayPhase.Afternoon;
        player.Inventory.Add(game.Services.Catalog.Items["lamp_oil"], 5);

        game.Send(player, CommandKind.Interact, door);
        game.World.BeaconLit.ShouldBeFalse();
        game.Messages.ShouldContain(message => message.Contains("in the evening"));

        game.State.Phase = DayPhase.Evening;
        player.Inventory.Remove("lamp_oil", 5);
        game.Send(player, CommandKind.Interact, door);
        game.World.BeaconLit.ShouldBeFalse();
        game.Messages.ShouldContain(message => message.Contains("wants fuel"));

        player.Inventory.Add(game.Services.Catalog.Items["lamp_oil"], 5);
        game.Send(player, CommandKind.Interact, door);
        game.World.BeaconLit.ShouldBeTrue();
        player.Inventory.CountOf("lamp_oil").ShouldBe(4);
        game.World.Total("beacons").ShouldBe(1);
        game.Messages.ShouldContain(message => message.Contains("lit the beacon"));

        game.Send(player, CommandKind.Interact, door);
        player.Inventory.CountOf("lamp_oil").ShouldBe(4);
        game.World.Total("beacons").ShouldBe(1);
    }

    /// <summary>Coal and sap burn as well, at a dearer rate, so no fuel is needed from the headland itself.</summary>
    [Test]
    public void OtherFuelsBurnToo()
    {
        Cell door = AtTheLighthouse();
        game.State.Phase = DayPhase.Evening;
        player.Inventory.Add(game.Services.Catalog.Items["coal"], 3);

        game.Send(player, CommandKind.Interact, door);

        game.World.BeaconLit.ShouldBeTrue();
        player.Inventory.CountOf("coal").ShouldBe(1);
    }

    /// <summary>A lit beacon guides tomorrow only: the fishing is easier through the next day and ordinary after it.</summary>
    [Test]
    public void ALitBeaconGuidesTheNextDay()
    {
        game.World.Kindle().ShouldBeTrue();
        game.World.Kindle().ShouldBeFalse();
        game.World.BeaconLit.ShouldBeTrue();
        game.World.Guided.ShouldBeFalse();

        game.World.Day++;
        game.World.BeaconLit.ShouldBeFalse();
        game.World.Guided.ShouldBeTrue();

        game.World.Day++;
        game.World.Guided.ShouldBeFalse();
        new WorldFacts().Guided.ShouldBeFalse();
    }

    /// <summary>The bite comes sooner and the fish fight less on a guided day.</summary>
    [Test]
    public void GuidedFishingIsEasier()
    {
        game.Stand(player, new Cell(35, 41));
        game.Clear(game.Farm, new Cell(34, 41), 2);
        game.Hold(player, "rod");

        int Fight()
        {
            game.Send(player, CommandKind.Use, new Cell(38, 41));
            game.Context.Events.Clear();
            game.Run(8);
            int value = game.Context.Events.Single(happened => happened.Kind == SimEventKind.FishBite).Value;
            game.Send(player, CommandKind.FishDone, number: 0);
            return value;
        }

        game.World.Day = 2;
        game.World.BeaconDay = 0;
        Fight().ShouldBeGreaterThan(0);

        game.World.BeaconDay = 1;
        game.World.Guided.ShouldBeTrue();
        Fight().ShouldBeGreaterThanOrEqualTo(5);
    }

    /// <summary>The ship comes about one night in three, whatever else, and the glass foretells it.</summary>
    [Test]
    public void ShipsComeAboutOneNightInThree()
    {
        int due = Enumerable.Range(1, 300).Count(day => game.Services.Lighthouse.ShipDue(game.Context, day));

        due.ShouldBeInRange(60, 140);
        game.Services.Lighthouse.ShipDue(game.Context, 5).ShouldBe(game.Services.Lighthouse.ShipDue(game.Context, 5));
    }

    /// <summary>A ship leaves a crate on the coast only after a lit night on which one was due, and it holds nothing that sells for money.</summary>
    [Test]
    public void AGuidedShipLeavesACrate()
    {
        int night = Enumerable.Range(1, 60).First(day => game.Services.Lighthouse.ShipDue(game.Context, day));
        int quiet = Enumerable.Range(1, 60).First(day => !game.Services.Lighthouse.ShipDue(game.Context, day));

        game.State.Drops.Clear();
        game.World.BeaconDay = quiet;
        game.World.Day = quiet + 1;
        game.Services.Lighthouse.NewDay(game.Context);
        game.State.Drops.ShouldBeEmpty();

        game.World.BeaconDay = 0;
        game.World.Day = night + 1;
        game.Services.Lighthouse.NewDay(game.Context);
        game.State.Drops.ShouldBeEmpty();

        game.World.BeaconDay = night;
        game.Services.Lighthouse.NewDay(game.Context);

        DropState crate = game.State.Drops.First(drop => drop.Item != "message_bottle");
        crate.Map.ShouldBe("coast");
        game.Services.Catalog.ShipGifts.ShouldContain(gift => gift.Item == crate.Item && gift.Count == crate.Count);
        game.World.Total("ships").ShouldBe(1);
        game.State.Drops.ShouldContain(drop => drop.Item == "message_bottle");
        game.Messages.ShouldContain(message => message.Contains("A ship found her way in"));

        foreach (Present gift in game.Services.Catalog.ShipGifts)
        {
            game.Services.Catalog.Items[gift.Item].Price.ShouldBeLessThanOrEqualTo(1, gift.Item);
        }
    }

    /// <summary>The bottle on the coast is one of the notes still unread, and none comes once they are all found.</summary>
    [Test]
    public void ABottleNeverOutlastsTheNotes()
    {
        int night = Enumerable.Range(1, 60).First(day => game.Services.Lighthouse.ShipDue(game.Context, day));
        game.World.Bottles = game.Services.Catalog.Bottles.Count;
        game.World.BeaconDay = night;
        game.World.Day = night + 1;
        game.State.Drops.Clear();

        game.Services.Lighthouse.NewDay(game.Context);

        game.State.Drops.ShouldNotBeEmpty();
        game.State.Drops.ShouldNotContain(drop => drop.Item == "message_bottle");
        game.Messages.ShouldNotContain(message => message.Contains("a bottle"));
    }

    /// <summary>A larger company is given a larger crate, though never more than twice the gift.</summary>
    [Test]
    public void ACrewIsGivenMore()
    {
        TestGame crew = new(7, "Ada", "Bo", "Cy", "Di", "Ed", "Flo", "Gus", "Hal");
        int night = Enumerable.Range(1, 60).First(day => crew.Services.Lighthouse.ShipDue(crew.Context, day));
        crew.World.BeaconDay = night;
        crew.World.Day = night + 1;
        crew.State.Drops.Clear();

        crew.Services.Lighthouse.NewDay(crew.Context);

        DropState crate = crew.State.Drops.First(drop => drop.Item != "message_bottle");
        Present gift = crew.Services.Catalog.ShipGifts.Single(known => known.Item == crate.Item);
        crate.Count.ShouldBe(gift.Count * 2);
    }

    /// <summary>The glass tells tomorrow's weather and which nights a ship is due.</summary>
    [Test]
    public void TheGlassForetellsTheWeather()
    {
        game.Stand(player, new Cell(28, 8), "headland");
        game.World.Forecast = Weather.Rain;

        game.Send(player, CommandKind.Interact, new Cell(28, 7));

        game.Messages.ShouldContain(message => message.Contains("Through the glass") && message.Contains("rain") && message.Contains("sail"));
    }

    /// <summary>The keeper's favor lights the beacon without fuel, once, for friends only.</summary>
    [Test]
    public void TheKeeperLightsTheBeaconAsAFavor()
    {
        Cell cell = game.Meet(player, "halvard");
        player.Relationship("halvard").Points = 2500;
        game.Send(player, CommandKind.Interact, cell);

        game.Send(player, CommandKind.Kindness, text: "halvard");

        game.World.BeaconLit.ShouldBeTrue();
        player.Kindnesses.ShouldContainKey("halvard");
    }

    /// <summary>The keeper is a companion who steadies the nerves in the dark.</summary>
    [Test]
    public void TheKeeperCarriesALantern()
    {
        game.Arrive("halvard");
        game.State.Villagers["halvard"].Following = player.Id;
        game.State.Villagers["halvard"].Map = player.Map;

        game.Context.Accompanied(player, CompanionKnack.Lantern).ShouldBeTrue();

        game.State.Villagers["halvard"].Map = "river";
        game.Context.Accompanied(player, CompanionKnack.Lantern).ShouldBeFalse();
    }

    /// <summary>The lantern only helps once it is dark or in the sea cave, and only while the keeper is along.</summary>
    [Test]
    public void TheLanternSoftensBlowsInTheDark()
    {
        int damage = game.Services.Catalog.Enemies["yeti"].Damage;
        game.Arrive("halvard");
        game.State.Villagers["halvard"].Following = player.Id;
        game.State.Villagers["halvard"].Map = player.Map;

        int Bitten(float minutes)
        {
            game.State.Minutes = minutes;
            player.Health = 100;
            player.Invulnerable = 0;
            game.State.Enemies.Clear();
            game.State.Enemies.Add(new EnemyState { Id = 901, Kind = "yeti", Map = player.Map, X = player.X, Y = player.Y, Health = 100 });
            game.Run(0.1f);
            return 100 - player.Health;
        }

        Bitten(720).ShouldBe(damage);
        Bitten(1200).ShouldBe(damage * 80 / 100);

        game.State.Villagers["halvard"].Following = null;
        Bitten(1200).ShouldBe(damage);
    }

    /// <summary>The headland's seams give lodestone and the rarer moonstone, which no skill multiplies.</summary>
    [Test]
    public void TheSeamsGiveTheirStone()
    {
        MapState headland = game.State.Maps["headland"];
        player.Perks.Add("miner");
        player.Enchants["pickaxe"] = "gleam";
        Cell cell = new(18, 10);

        game.Services.Quarry.Break(game.Context, player, headland, cell, new MapObject { Kind = ObjectKind.Ore, Item = "ore_lodestone" });
        game.Services.Quarry.Break(game.Context, player, headland, cell, new MapObject { Kind = ObjectKind.Ore, Item = "ore_moonstone" });

        game.State.Drops.Where(drop => drop.Item == "lodestone").Sum(drop => drop.Count).ShouldBeGreaterThanOrEqualTo(2);
        game.State.Drops.Where(drop => drop.Item == "moonstone").Sum(drop => drop.Count).ShouldBe(2);
        game.Services.Catalog.Collectibles.ShouldNotContain("moonstone");
    }

    /// <summary>The new world holds the headland and the cave with their own creatures.</summary>
    [Test]
    public void TheNewWorldHoldsThem()
    {
        game.State.Maps.ShouldContainKey("headland");
        game.State.Maps.ShouldContainKey("seacave");
        game.State.Enemies.Where(enemy => enemy.Map == "headland").Select(enemy => enemy.Kind).Distinct().Order().ShouldBe(["drowned", "petrel"]);
        game.State.Enemies.Where(enemy => enemy.Map == "seacave").Select(enemy => enemy.Kind).Distinct().Order().ShouldBe(["drowned", "wrackling"]);
        game.Services.Catalog.Fish.Where(fish => fish.Waters.Contains("headland") && fish.Id != "old_boot").Select(fish => fish.Id).Order().ShouldBe(["blenny", "cod", "conger", "wrasse"]);
    }

    /// <summary>The headland's goods are all real things with a hat, boots, food and a place to be placed.</summary>
    [Test]
    public void TheNewGoodsExist()
    {
        ICatalog catalog = game.Services.Catalog;

        catalog.Items["oilskin_hat"].Kind.ShouldBe(ItemKind.Hat);
        catalog.Items["keeper_cap"].Kind.ShouldBe(ItemKind.Hat);
        catalog.Items["sea_boots"].Kind.ShouldBe(ItemKind.Boots);
        catalog.Items["harbor_lamp"].Kind.ShouldBe(ItemKind.Placeable);
        catalog.Recipes.Where(recipe => recipe.Teacher == "halvard").Select(recipe => recipe.Output).Order().ShouldBe(["anchor", "buoy", "clifftop_omelet", "harbor_lamp", "lamp_oil", "oilskin_hat", "paper_lantern", "sea_boots", "seekers_needle", "starfish_mobile"]);
        catalog.Obstacles.Single(obstacle => obstacle.Id == "seastair").Area.ShouldBe("headland");
        catalog.Achievements.Select(goal => goal.Total).ShouldContain("beacons");
        catalog.Achievements.Select(goal => goal.Total).ShouldContain("headland_fish");
    }

    /// <summary>A fish landed on the headland counts toward its own achievement.</summary>
    [Test]
    public void HeadlandCatchesAreCounted()
    {
        MapState headland = game.State.Maps["headland"];
        Cell shore = Enumerable.Range(0, headland.Width * headland.Height).Select(headland.CellAt)
            .First(cell => headland.GroundAt(cell) == Ground.Shingle && !headland.IsBlocked(cell) && headland.GroundAt(new Cell(cell.X, cell.Y + 1)) == Ground.Water);
        game.State.Enemies.Clear();
        game.Stand(player, shore, "headland");
        game.Hold(player, "rod");

        game.Send(player, CommandKind.Use, new Cell(shore.X, shore.Y + 1));
        game.Run(10);
        game.Send(player, CommandKind.FishDone, number: 1);

        game.World.Total("headland_fish").ShouldBeGreaterThanOrEqualTo(1);
    }

    /// <summary>An old save gains the headland, the cave, the keeper, the trodden way up the coast and the stair that shuts it.</summary>
    [Test]
    public void AnOldSaveGainsTheHeadland()
    {
        GameState state = Old();

        game.Services.Upgrade.Apply(state);

        state.Maps.ShouldContainKey("headland");
        state.Maps.ShouldContainKey("seacave");
        state.Villagers.ShouldContainKey("halvard");
        state.Villagers["halvard"].Arrived.ShouldBeFalse();
        MapState coast = state.Maps["coast"];
        coast.Warps.ShouldContain(warp => warp.Map == "headland");
        coast.ObjectAt(new Cell(20, 1))!.Item.ShouldBe("seastair");
        coast.GroundAt(new Cell(20, 8)).ShouldBe(Ground.Path);
        coast.IsBlocked(new Cell(20, 8)).ShouldBeFalse();
        state.Maps["settlement"].Places.ShouldContainKey("door_halvard");
    }

    /// <summary>A save whose stair was already rebuilt keeps it open, and upgrading twice changes nothing.</summary>
    [Test]
    public void UpgradingIsSteady()
    {
        GameState state = Old();
        state.World.Cleared.Add("seastair");

        game.Services.Upgrade.Apply(state);

        state.Maps["coast"].ObjectAt(new Cell(20, 1)).ShouldBeNull();
        string once = game.Services.Json.Write(state);
        game.Services.Upgrade.Apply(state);
        game.Services.Json.Write(state).ShouldBe(once);
    }

    /// <summary>Which night the beacon was lit is saved and loaded, and the glow follows from it.</summary>
    [Test]
    public void TheBeaconSurvivesSaving()
    {
        game.World.Kindle();
        GameState loaded = game.Services.Json.Read<GameState>(game.Services.Json.Write(game.State));

        loaded.World.BeaconDay.ShouldBe(game.World.BeaconDay);
        loaded.World.BeaconLit.ShouldBeTrue();
        loaded.World.Total("beacons").ShouldBe(1);
    }

    /// <summary>Standing elsewhere on the headland tends nothing.</summary>
    [Test]
    public void TendingNeedsTheDoor()
    {
        game.State.Phase = DayPhase.Evening;
        game.Stand(player, new Cell(5, 5), "headland");
        player.Inventory.Add(game.Services.Catalog.Items["lamp_oil"], 2);

        game.Send(player, CommandKind.Interact, new Cell(33, 8));

        game.World.BeaconLit.ShouldBeFalse();
    }

    private Cell AtTheLighthouse()
    {
        BuildingState lighthouse = game.State.Maps["headland"].Buildings.Single(building => building.Id == "lighthouse");
        game.Stand(player, new Cell(lighthouse.Door.X, lighthouse.Door.Y + 1), "headland");
        game.State.Enemies.Clear();
        return lighthouse.Door;
    }

    private GameState Old()
    {
        GameState state = game.Services.Simulations.NewWorld(5);
        state.Maps.Remove("headland");
        state.Maps.Remove("seacave");
        state.Enemies.RemoveAll(enemy => enemy.Map is "headland" or "seacave");
        state.Villagers.Remove("halvard");
        state.Maps["settlement"].Places.Remove("door_halvard");
        state.Maps["settlement"].Places.Remove("work_halvard");
        MapState coast = state.Maps["coast"];
        coast.Warps.RemoveAll(warp => warp.Map == "headland");

        foreach (Cell cell in (Cell[])[new(20, 1), new(21, 1)])
        {
            coast.Objects.Remove(coast.Index(cell));
        }

        for (int y = 0; y <= 14; y++)
        {
            coast.SetGround(new Cell(20, y), Ground.Sand);
            coast.SetGround(new Cell(21, y), Ground.Sand);
        }

        return state;
    }

    private HashSet<Cell> Reach(MapState map, Cell start)
    {
        HashSet<Cell> seen = [start];
        Queue<Cell> open = new([start]);

        while (open.TryDequeue(out Cell at))
        {
            foreach (Cell next in (Cell[])[new(at.X + 1, at.Y), new(at.X - 1, at.Y), new(at.X, at.Y + 1), new(at.X, at.Y - 1)])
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
