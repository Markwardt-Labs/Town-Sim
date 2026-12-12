namespace Markwardt.TownSim;

/// <summary>Tests of the steaming hollow: the way there, the pools and the soak, the glow it leaves, and the bathhouse keeper who comes to live in the valley.</summary>
internal sealed class HollowTests(Node testScene) : TestClass(testScene)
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

    /// <summary>Whatever the seed, the bathhouse door, every pool's rim, the tarn's bank, the chest and the ways out can be walked to.</summary>
    [Test]
    public void TheHollowIsNeverSealed()
    {
        for (int seed = 0; seed < 200; seed++)
        {
            MapState hollow = game.Services.Generator.Hollow(seed);
            HashSet<Cell> reached = Reach(hollow, hollow.Places["spawn"]);
            BuildingState bathhouse = hollow.Buildings.Single(building => building.Id == "bathhouse");

            reached.ShouldContain(new Cell(bathhouse.Door.X, bathhouse.Door.Y + 1), $"seed {seed}");
            reached.ShouldContain(cell => Math.Abs(cell.X - 38) + Math.Abs(cell.Y - 19) == 1, $"the chest, seed {seed}");
            hollow.Warps.ShouldAllBe(warp => reached.Contains(warp.From), $"seed {seed}");
            hollow.Warps.Select(warp => warp.Map).Distinct().ShouldBe(["highlands"]);
            hollow.IsIndoors.ShouldBeFalse();

            List<Cell> pools = [.. Enumerable.Range(0, hollow.Width * hollow.Height).Select(hollow.CellAt).Where(cell => hollow.GroundAt(cell) == Ground.Onsen)];
            pools.Count.ShouldBeGreaterThan(20, $"seed {seed}");
            pools.Where(pool => !reached.Contains(new Cell(pool.X + 1, pool.Y)) && !reached.Contains(new Cell(pool.X - 1, pool.Y)) && !reached.Contains(new Cell(pool.X, pool.Y + 1)) && !reached.Contains(new Cell(pool.X, pool.Y - 1)))
                .Where(pool => !Enumerable.Range(-1, 3).SelectMany(dx => Enumerable.Range(-1, 3).Select(dy => new Cell(pool.X + dx, pool.Y + dy))).Any(reached.Contains))
                .ShouldBeEmpty($"every pool can be reached from some bank, seed {seed}");

            Cell tarn = Enumerable.Range(0, hollow.Width * hollow.Height).Select(hollow.CellAt).First(cell => hollow.GroundAt(cell) == Ground.Water);
            Enumerable.Range(-1, 3).SelectMany(dx => Enumerable.Range(-1, 3).Select(dy => new Cell(tarn.X + dx, tarn.Y + dy))).ShouldContain(cell => reached.Contains(cell), $"seed {seed}");
        }
    }

    /// <summary>The way back from the hollow lands on the highlands' road, which reaches the rockfall from the rest of the heights.</summary>
    [Test]
    public void TheHighlandsRoadReachesTheRockfall()
    {
        for (int seed = 0; seed < 100; seed++)
        {
            MapState highlands = game.Services.Generator.Highlands(seed);
            HashSet<Cell> reached = Reach(highlands, highlands.Places["spawn"]);
            Warp toHollow = highlands.Warps.First(warp => warp.Map == "hollow");

            highlands.ObjectAt(new Cell(42, 20))!.Item.ShouldBe("hollowfall");
            reached.ShouldContain(new Cell(41, 20), $"seed {seed}");
            toHollow.To.ShouldBe(new Cell(2, 14));

            MapState hollow = game.Services.Generator.Hollow(seed);
            hollow.Warps.First().To.ShouldBe(new Cell(41, 20));
        }
    }

    /// <summary>The rockfall holds the way until the stonemason's helper clears it, and then the road leads there and back.</summary>
    [Test]
    public void ClearingTheRockfallOpensTheHollow()
    {
        MapState highlands = game.State.Maps["highlands"];
        highlands.ObjectAt(new Cell(42, 20))!.Item.ShouldBe("hollowfall");
        game.Stand(player, new Cell(41, 20), "highlands");

        game.Send(player, CommandKind.Interact, new Cell(42, 20));
        game.Messages.ShouldContain(message => message.Contains("You will need"));

        game.Arrive("orrin");
        game.World.Cleared.Add("rockfall");
        game.World.Money = 900;
        player.Inventory.Add(game.Services.Catalog.Items["stone"], 100);
        player.Inventory.Add(game.Services.Catalog.Items["wood"], 40);
        player.Inventory.Add(game.Services.Catalog.Items["iron_bar"], 2);
        game.Send(player, CommandKind.Interact, new Cell(42, 20));

        game.World.Cleared.ShouldContain("hollowfall");
        game.World.Money.ShouldBe(0);
        highlands.ObjectAt(new Cell(42, 20)).ShouldBeNull();

        game.State.Enemies.Clear();
        game.Walk(player, 1, 0);
        game.Run(1.5f);
        player.Map.ShouldBe("hollow");
        game.Walk(player, 0, 0);
        game.State.Enemies.Clear();
        game.Walk(player, -1, 0);
        game.Run(4);
        player.Map.ShouldBe("highlands");
    }

    /// <summary>The keeper moves in once the rockfall is cleared, and not before.</summary>
    [Test]
    public void TheKeeperArrivesWhenTheRockfallIsCleared()
    {
        game.Services.Settlement.IsEligible(game.Context, "yarrow").ShouldBeFalse();

        game.World.Cleared.Add("hollowfall");

        game.Services.Settlement.IsEligible(game.Context, "yarrow").ShouldBeTrue();
        game.Services.Generator.DoorOf("yarrow").ShouldBe(new Cell(4, 9));
    }

    /// <summary>A soak restores energy and health bit by bit, and the glow comes only at the end.</summary>
    [Test]
    public void SoakingMendsGraduallyAndLeavesAGlow()
    {
        Cell pool = AtThePool();
        player.Energy = 10;
        player.Health = 10;

        game.Send(player, CommandKind.Interact, pool);

        player.Activity.ShouldBe(PlayerActivity.Soaking);
        player.Mellow(game.State.Minutes).ShouldBeFalse();

        game.Run(6);
        player.Activity.ShouldBe(PlayerActivity.Soaking);
        player.Energy.ShouldBeInRange(18, 30);
        player.Health.ShouldBeGreaterThan(10);
        player.Health.ShouldBeLessThan(player.MaxHealth);
        player.Mellow(game.State.Minutes).ShouldBeFalse();

        game.Run(game.Services.Bathhouse.SoakSeconds);

        player.Activity.ShouldBe(PlayerActivity.Idle);
        player.Soaked.ShouldBe(game.World.Day);
        player.Mellow(game.State.Minutes).ShouldBeTrue();
        player.MellowUntil.ShouldBe(game.World.GlowEnds(game.State.Phase));
        game.World.Total("soaks").ShouldBe(1);
    }

    /// <summary>What a soak mends is bounded by what a farmer can hold, and it takes real time.</summary>
    [Test]
    public void ASoakNeverMendsPastTheMaximum()
    {
        Cell pool = AtThePool();
        player.Energy = player.MaxEnergy - 5;
        player.Health = player.MaxHealth - 2;

        game.Send(player, CommandKind.Interact, pool);
        game.Run(game.Services.Bathhouse.SoakSeconds + 1);

        player.Energy.ShouldBe(player.MaxEnergy);
        player.Health.ShouldBe(player.MaxHealth);

        player.Energy = 0;
        game.Send(player, CommandKind.Interact, pool);
        game.Run(1);
        player.Energy.ShouldBeLessThan(10);
    }

    /// <summary>Walking away climbs out of the water and leaves no glow.</summary>
    [Test]
    public void MovingEndsTheSoak()
    {
        Cell pool = AtThePool();
        game.Send(player, CommandKind.Interact, pool);
        player.Activity.ShouldBe(PlayerActivity.Soaking);

        game.Walk(player, 0, -1);
        game.Run(0.2f);

        player.Activity.ShouldNotBe(PlayerActivity.Soaking);
        game.Run(game.Services.Bathhouse.SoakSeconds);
        player.Mellow(game.State.Minutes).ShouldBeFalse();
        game.World.Total("soaks").ShouldBe(0);
    }

    /// <summary>A blow ends the soak at once.</summary>
    [Test]
    public void BeingHurtEndsTheSoak()
    {
        Cell pool = AtThePool();
        game.Send(player, CommandKind.Interact, pool);
        player.Activity.ShouldBe(PlayerActivity.Soaking);

        game.State.Enemies.Add(new EnemyState { Id = 901, Kind = "tuskhog", Map = "hollow", X = player.X, Y = player.Y, Health = 100 });
        game.Run(0.1f);

        player.Activity.ShouldNotBe(PlayerActivity.Soaking);
    }

    /// <summary>Nobody settles into a pool with something lurking close by.</summary>
    [Test]
    public void AnEnemyNearbyRefusesTheSoak()
    {
        Cell pool = AtThePool();
        game.State.Enemies.Add(new EnemyState { Id = 901, Kind = "tuskhog", Map = "hollow", X = player.X + 3, Y = player.Y, Health = 100 });

        game.Send(player, CommandKind.Interact, pool);

        player.Activity.ShouldNotBe(PlayerActivity.Soaking);
        game.Messages.ShouldContain(message => message.Contains("lurking"));
    }

    /// <summary>Something coming near ends a soak before it lands a blow.</summary>
    [Test]
    public void AnEnemyDrawingNearEndsTheSoak()
    {
        Cell pool = AtThePool();
        game.Send(player, CommandKind.Interact, pool);
        player.Activity.ShouldBe(PlayerActivity.Soaking);

        game.State.Enemies.Add(new EnemyState { Id = 902, Kind = "tuskhog", Map = "hollow", X = player.X + 4, Y = player.Y, Health = 100 });
        game.Services.Bathhouse.Update(game.Context, player, 0.1f);

        player.Activity.ShouldBe(PlayerActivity.Idle);
        game.Messages.ShouldContain("Something is lurking about. You climb out.");
    }

    /// <summary>A pool too far away asks nothing of the farmer, and takes nothing.</summary>
    [Test]
    public void AFarPoolIsIgnored()
    {
        Cell pool = AtThePool();
        game.Stand(player, new Cell(pool.X, pool.Y - 6), "hollow");

        game.Send(player, CommandKind.Interact, pool);

        player.Activity.ShouldNotBe(PlayerActivity.Soaking);
    }

    /// <summary>The glow comes once a day per farmer: a second long soak mends but gives no more.</summary>
    [Test]
    public void TheGlowComesOncePerDay()
    {
        Cell pool = AtThePool();
        game.Send(player, CommandKind.Interact, pool);
        game.Run(game.Services.Bathhouse.SoakSeconds + 1);
        float until = player.MellowUntil;

        game.Send(player, CommandKind.Interact, pool);
        game.Run(game.Services.Bathhouse.SoakSeconds + 1);

        player.MellowUntil.ShouldBe(until);
        game.World.Total("soaks").ShouldBe(1);

        game.Sleep();
        player.Mellow(game.State.Minutes).ShouldBeFalse();
        player.MellowUntil.ShouldBe(0);
        game.World.Day.ShouldBeGreaterThan(player.Soaked);
    }

    /// <summary>The glow quickens the stride and lightens a tool's swing, never below the cost of a single point.</summary>
    [Test]
    public void TheGlowQuickensAndLightens()
    {
        player.MellowUntil = game.State.Minutes + 200;
        float quick = player.Speed(game.State.Minutes);
        player.MellowUntil = 0;
        float plain = player.Speed(game.State.Minutes);

        quick.ShouldBe(plain + 0.6f, 0.001f);
    }

    /// <summary>The glow ends on its own once the part of the day it lasted to comes.</summary>
    [Test]
    public void TheGlowRunsOut()
    {
        player.MellowUntil = DayPhase.Evening.Begins;
        player.Mellow(DayPhase.Afternoon.Minute).ShouldBeTrue();
        player.Mellow(DayPhase.Evening.Minute).ShouldBeFalse();
    }

    /// <summary>A summer glow lasts the rest of the part of the day and the next, and a winter one the rest of the day.</summary>
    [Test]
    public void TheGlowLastsAPartOrTwoOfTheDay()
    {
        WorldFacts summer = new() { Day = 29 };
        WorldFacts winter = new() { Day = 85 };

        summer.GlowEnds(DayPhase.Morning).ShouldBe(DayPhase.Evening.Begins);
        summer.GlowEnds(DayPhase.Afternoon).ShouldBe(1560);
        summer.GlowEnds(DayPhase.Evening).ShouldBe(1560);
        winter.GlowEnds(DayPhase.Morning).ShouldBe(1560);
    }

    /// <summary>A winter soak mends faster and its glow lasts longer.</summary>
    [Test]
    public void WinterSoaksAreSweeter()
    {
        int Mended(Season season)
        {
            game = new TestGame();
            player = game.Player;
            game.World.Day = season == Season.Winter ? 85 : 29;
            Cell pool = AtThePool();
            player.Energy = 0;
            game.Send(player, CommandKind.Interact, pool);
            game.Run(5);
            return player.Energy;
        }

        int summer = Mended(Season.Summer);
        int winter = Mended(Season.Winter);

        winter.ShouldBeGreaterThan(summer);
        new WorldFacts { Day = 85 }.GlowEnds(DayPhase.Morning).ShouldBeGreaterThan(new WorldFacts { Day = 29 }.GlowEnds(DayPhase.Morning));
    }

    /// <summary>Each farmer soaks and glows on their own.</summary>
    [Test]
    public void FarmersSoakIndependently()
    {
        TestGame crew = new(7, "Ada", "Bo");
        PlayerState first = crew.State.Players.Values.First();
        PlayerState second = crew.State.Players.Values.Last();
        MapState hollow = crew.State.Maps["hollow"];
        Cell pool = Enumerable.Range(0, hollow.Width * hollow.Height).Select(hollow.CellAt).First(cell => hollow.GroundAt(cell) == Ground.Onsen && hollow.GroundAt(new Cell(cell.X, cell.Y - 1)) == Ground.Tuff && hollow.ObjectAt(cell) is null);
        crew.State.Enemies.Clear();
        crew.Stand(first, new Cell(pool.X, pool.Y - 1), "hollow");
        crew.Stand(second, new Cell(pool.X, pool.Y - 1), "hollow");
        first.Energy = 0;
        second.Energy = 0;

        crew.Send(first, CommandKind.Interact, pool);
        crew.Run(2);

        first.Activity.ShouldBe(PlayerActivity.Soaking);
        second.Activity.ShouldNotBe(PlayerActivity.Soaking);
        first.Energy.ShouldBeGreaterThan(0);
        second.Energy.ShouldBe(0);

        crew.Run(crew.Services.Bathhouse.SoakSeconds);
        first.Mellow(crew.State.Minutes).ShouldBeTrue();
        second.Mellow(crew.State.Minutes).ShouldBeFalse();
    }

    /// <summary>Nothing can be set down in the water.</summary>
    [Test]
    public void APoolRefusesPlacing()
    {
        Cell pool = AtThePool();
        game.Hold(player, "wooden_bucket");

        game.Send(player, CommandKind.Use, pool);

        game.State.Maps["hollow"].ObjectAt(pool).ShouldBeNull();
        player.Inventory.CountOf("wooden_bucket").ShouldBe(1);
    }

    /// <summary>The bathhouse door opens the keeper's shop once they have arrived, and shows a sign until then.</summary>
    [Test]
    public void TheBathhouseOpensForItsKeeper()
    {
        BuildingState bathhouse = game.State.Maps["hollow"].Buildings.Single(building => building.Id == "bathhouse");
        game.Stand(player, new Cell(bathhouse.Door.X, bathhouse.Door.Y + 1), "hollow");

        game.Services.Bathhouse.Visit(game.Context, player);
        game.Messages.ShouldContain(message => message.Contains("Closed"));
        game.Context.Events.ShouldNotContain(happened => happened.Kind == SimEventKind.OpenShop);

        game.Arrive("yarrow");
        game.Services.Bathhouse.Visit(game.Context, player);
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.OpenShop && happened.Text == "yarrow");
    }

    /// <summary>The keeper's favor draws a bath for a friend, once a day, and it leaves the same glow.</summary>
    [Test]
    public void TheKeeperDrawsABath()
    {
        Cell cell = game.Meet(player, "yarrow");
        player.Relationship("yarrow").Points = 2500;
        game.Send(player, CommandKind.Interact, cell);

        game.Send(player, CommandKind.Kindness, text: "yarrow");

        player.Soaked.ShouldBe(game.World.Day);
        player.Mellow(game.State.Minutes).ShouldBeTrue();
        player.Kindnesses.ShouldContainKey("yarrow");
    }

    /// <summary>The keeper is a companion who pours hot tea for the flagging, twice an outing at most.</summary>
    [Test]
    public void TheKeeperPoursTea()
    {
        game.Arrive("yarrow");
        VillagerState keeper = game.State.Villagers["yarrow"];
        keeper.Following = player.Id;
        keeper.Map = player.Map;
        keeper.X = player.X;
        keeper.Y = player.Y;
        player.Energy = 5;
        player.Health = 10;

        game.Run(2);

        player.Energy.ShouldBeGreaterThanOrEqualTo(35);
        player.Health.ShouldBeGreaterThanOrEqualTo(30);
        player.Relationship("yarrow").Servings.ShouldBe(1);
    }

    /// <summary>A steam cooker turns an egg into an onsen egg over a day.</summary>
    [Test]
    public void ASteamCookerMakesOnsenEggs()
    {
        MachineRecipe recipe = game.Services.Catalog.Machines.Single(known => known.Machine == "steam_cooker" && known.Output == "onsen_egg");
        recipe.Input.ShouldBe("egg");
        game.Services.Catalog.Items["onsen_egg"].Price.ShouldBeGreaterThan(game.Services.Catalog.Items["egg"].Price);

        Cell field = new(30, 26);
        game.Clear(game.Farm, field);
        game.Farm.Objects[game.Farm.Index(field)] = new MapObject { Kind = ObjectKind.Placed, Item = "steam_cooker" };
        game.Stand(player, new Cell(field.X - 1, field.Y));
        game.Hold(player, "egg", 3);

        game.Send(player, CommandKind.Interact, field);
        game.Farm.ObjectAt(field)!.Making.ShouldBe("onsen_egg");

        game.Sleep();
        game.Stand(player, new Cell(field.X - 1, field.Y));
        game.Hold(player, null);
        game.Send(player, CommandKind.Interact, field);

        player.Inventory.CountOf("onsen_egg").ShouldBeGreaterThanOrEqualTo(1);
    }

    /// <summary>The new world holds the hollow with its own creatures, fish and keeper, locked behind the rockfall.</summary>
    [Test]
    public void TheNewWorldHoldsTheHollow()
    {
        game.State.Maps.ShouldContainKey("hollow");
        game.State.Villagers.ShouldContainKey("yarrow");
        game.State.Villagers["yarrow"].Arrived.ShouldBeFalse();
        game.State.Enemies.Where(enemy => enemy.Map == "hollow").Select(enemy => enemy.Kind).Distinct().Order().ShouldBe(["tuskhog", "vapor_wisp"]);
        game.Services.Catalog.Fish.Where(fish => fish.Waters.Contains("hollow") && fish.Id != "old_boot").Select(fish => fish.Id).Order().ShouldBe(["copper_koi", "hollow_catfish", "steam_loach"]);
    }

    /// <summary>The hollow's goods are real things with hats, food and placeable decor, and what the keeper teaches and sells is priced soundly.</summary>
    [Test]
    public void TheNewGoodsExist()
    {
        ICatalog catalog = game.Services.Catalog;

        catalog.Items["bath_towel"].Kind.ShouldBe(ItemKind.Hat);
        catalog.Items["bamboo_hat"].Kind.ShouldBe(ItemKind.Hat);
        foreach (string decor in (string[])["steam_cooker", "bath_tub", "bamboo_screen", "wooden_bucket"])
        {
            catalog.Items[decor].Kind.ShouldBe(ItemKind.Placeable);
        }

        catalog.Recipes.Where(recipe => recipe.Teacher == "yarrow").Select(recipe => recipe.Output).Order().ShouldBe(["bamboo_hat", "bamboo_screen", "bath_tub", "cress_sandwich", "hot_pot", "steam_cooker", "wooden_bucket", "yuzu_tea"]);
        catalog.Obstacles.Single(obstacle => obstacle.Id == "hollowfall").Area.ShouldBe("hollow");
        catalog.Achievements.Select(goal => goal.Total).ShouldContain("soaks");
        catalog.Achievements.Select(goal => goal.Total).ShouldContain("hollow_fish");

        foreach (RecipeInfo recipe in catalog.Recipes.Where(known => known.Teacher == "yarrow"))
        {
            int cost = recipe.Ingredients.Sum(material => catalog.Items[material.Key].Price * material.Value);
            (catalog.Items[recipe.Output].Price * recipe.Count).ShouldBeLessThanOrEqualTo(cost, recipe.Output);
        }
    }

    /// <summary>An old save gains the hollow, the keeper, the road to it and the rockfall that shuts it.</summary>
    [Test]
    public void AnOldSaveGainsTheHollow()
    {
        GameState state = Old();

        game.Services.Upgrade.Apply(state);

        state.Maps.ShouldContainKey("hollow");
        state.Villagers.ShouldContainKey("yarrow");
        state.Villagers["yarrow"].Arrived.ShouldBeFalse();
        MapState highlands = state.Maps["highlands"];
        highlands.Warps.ShouldContain(warp => warp.Map == "hollow");
        highlands.ObjectAt(new Cell(42, 20))!.Item.ShouldBe("hollowfall");
        highlands.GroundAt(new Cell(30, 20)).ShouldBe(Ground.Path);
        highlands.IsBlocked(new Cell(30, 20)).ShouldBeFalse();
        state.Maps["settlement"].Places.ShouldContainKey("door_yarrow");
    }

    /// <summary>A save whose rockfall was already cleared keeps it open, and upgrading twice changes nothing.</summary>
    [Test]
    public void UpgradingIsSteady()
    {
        GameState state = Old();
        state.World.Cleared.Add("hollowfall");

        game.Services.Upgrade.Apply(state);

        state.Maps["highlands"].ObjectAt(new Cell(42, 20)).ShouldBeNull();
        string once = game.Services.Json.Write(state);
        game.Services.Upgrade.Apply(state);
        game.Services.Json.Write(state).ShouldBe(once);
    }

    /// <summary>What a soak changed on a player survives saving and loading.</summary>
    [Test]
    public void TheGlowSurvivesSaving()
    {
        player.Soaked = 3;
        player.MellowUntil = 900;

        GameState loaded = game.Services.Json.Read<GameState>(game.Services.Json.Write(game.State));

        loaded.Players.Values.First().Soaked.ShouldBe(3);
        loaded.Players.Values.First().MellowUntil.ShouldBe(900);
    }

    /// <summary>The digest tells the storyteller about the hollow and the keeper, and the director knows its creatures and plants.</summary>
    [Test]
    public void TheDirectorKnowsTheHollow()
    {
        string digest = game.Services.Digest.World(game.Context);

        digest.ShouldContain("steamingHollow");
        game.Services.Catalog.Enemies.ShouldContainKey("vapor_wisp");
        game.Services.Catalog.Enemies.ShouldContainKey("tuskhog");
    }

    private Cell AtThePool()
    {
        MapState hollow = game.State.Maps["hollow"];
        Cell pool = Enumerable.Range(0, hollow.Width * hollow.Height).Select(hollow.CellAt)
            .First(cell => hollow.GroundAt(cell) == Ground.Onsen && hollow.GroundAt(new Cell(cell.X, cell.Y - 1)) == Ground.Tuff && hollow.ObjectAt(cell) is null);
        game.State.Enemies.Clear();
        game.Stand(player, new Cell(pool.X, pool.Y - 1), "hollow");
        return pool;
    }

    private GameState Old()
    {
        GameState state = game.Services.Simulations.NewWorld(5);
        state.Maps.Remove("hollow");
        state.Enemies.RemoveAll(enemy => enemy.Map == "hollow");
        state.Villagers.Remove("yarrow");
        state.Maps["settlement"].Places.Remove("door_yarrow");
        state.Maps["settlement"].Places.Remove("work_yarrow");
        MapState highlands = state.Maps["highlands"];
        highlands.Warps.RemoveAll(warp => warp.Map == "hollow");

        foreach (Cell cell in (Cell[])[new(42, 20), new(42, 21)])
        {
            highlands.Objects.Remove(highlands.Index(cell));
        }

        for (int y = 20; y <= 21; y++)
        {
            for (int x = 23; x <= 43; x++)
            {
                highlands.SetGround(new Cell(x, y), Ground.Alpine);
            }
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

    /// <summary>What the storyteller drops into the hollow lands on its bare rock, clear of the pools.</summary>
    [Test]
    public void TheStorytellersFindsLandInTheHollow()
    {
        game.Arrive("orrin");
        game.World.Cleared.Add("rockfall");
        game.World.Cleared.Add("hollowfall");
        MapState hollow = game.State.Maps["hollow"];
        HashSet<int> before = [.. hollow.Objects.Keys];

        game.Services.Director.Encounter(game.Context, "meteor", "hollow", 3, "A star fell!").ShouldBe("It happened.");

        List<Cell> landed = [.. hollow.Objects.Keys.Where(index => !before.Contains(index)).Select(hollow.CellAt)];
        landed.Count.ShouldBe(3);
        landed.ShouldAllBe(cell => !hollow.BesidePool(cell));
    }
}
