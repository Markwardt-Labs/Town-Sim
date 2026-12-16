namespace Markwardt.TownSim;

/// <summary>Tests that old faults stay mended: walking, placing, falling, casting, night visitors and request rewards.</summary>
internal sealed class FixTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = TestAt.Of("settlement", 14, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Stands a player on a clear patch of the farm.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, spot, 7);
        game.Stand(player, spot);
    }

    /// <summary>A character shut in by something grown on top of them does not walk through the rest of the wall.</summary>
    [Test]
    public void TheStuckDoNotWalkThroughThings()
    {
        for (int x = spot.X; x <= spot.X + 3; x++)
        {
            game.Farm.Objects[game.Farm.Index(new Cell(x, spot.Y))] = new MapObject { Kind = ObjectKind.Rock, Item = "rock" };
        }

        game.Walk(player, 1, 0);
        game.Run(1);

        game.Services.Movement.Fits(game.Farm, player.X, player.Y).ShouldBeTrue();

        for (int x = spot.X; x <= spot.X + 3; x++)
        {
            game.Farm.ObjectAt(new Cell(x, spot.Y)).ShouldNotBeNull();
        }

        ((int)player.Y).ShouldNotBe(spot.Y);
    }

    /// <summary>A villager whose place at a gathering has been grown over stands beside it instead.</summary>
    [Test]
    public void ABlockedGatheringSpotIsStoodBeside()
    {
        game.Arrive("rowan");
        VillagerState rowan = game.State.Villagers["rowan"];
        Cell well = game.Farm.PlaceOf("settlement", "well");
        List<Cell> grown = [.. from y in Enumerable.Range(well.Y - 1, 3) from x in Enumerable.Range(well.X - 1, 3) select new Cell(x, y)];

        foreach (Cell cell in grown)
        {
            game.Farm.Objects[game.Farm.Index(cell)] = new MapObject { Kind = ObjectKind.Rock, Item = "rock" };
        }

        rowan.Schedule = [new ScheduleEntry { Phase = DayPhase.Morning, Place = "well" }];
        game.Services.Villagers.Update(game.Context, 0.1f);

        game.Farm.IsBlocked(rowan.Goal).ShouldBeFalse();
        Math.Max(Math.Abs(rowan.Goal.X - well.X), Math.Abs(rowan.Goal.Y - well.Y)).ShouldBeInRange(1, 5);
    }

    /// <summary>Villagers whose own tiles at a shared spot are built over or under water do not end up on one another.</summary>
    [Test]
    public void NoTwoGatherOnOneTile()
    {
        game.Arrive([.. game.State.Villagers.Keys]);
        game.Farm.Buildings.Add(new BuildingState { Id = "market35", Sprite = "market_stall", X = TestAt.Of("settlement", 35, 28).X, Y = TestAt.Of("settlement", 35, 28).Y, Width = 3, Height = 2 });
        game.Farm.Buildings.Add(new BuildingState { Id = "market38", Sprite = "market_stall", X = TestAt.Of("settlement", 38, 28).X, Y = TestAt.Of("settlement", 38, 28).Y, Width = 3, Height = 2 });

        foreach (string place in (string[])["plaza", "market", "pond", "well", "mine_entrance"])
        {
            foreach (VillagerState villager in game.State.Villagers.Values)
            {
                villager.Schedule = [new ScheduleEntry { Phase = DayPhase.Morning, Place = place }];
            }

            game.Services.Villagers.Update(game.Context, 0.1f);

            game.State.Villagers.Values.ShouldAllBe(villager => !game.Farm.IsBlocked(villager.Goal), place);
            game.State.Villagers.Values.Select(villager => villager.Goal).Distinct().Count().ShouldBe(game.State.Villagers.Count, place);
        }
    }

    /// <summary>Nothing solid or growing is put where any part of a player's feet are.</summary>
    [Test]
    public void NothingIsPutUnderFoot()
    {
        player.X = spot.X + 0.85f;
        Cell beside = new(spot.X + 1, spot.Y);
        player.Stands(beside).ShouldBeTrue();

        game.Hold(player, "keg");
        game.Use(player, beside);
        game.Farm.ObjectAt(beside).ShouldBeNull();
        player.Inventory.CountOf("keg").ShouldBe(1);

        game.Hold(player, "cherry_sapling");
        game.Use(player, beside);
        game.Farm.ObjectAt(beside).ShouldBeNull();
        player.Inventory.CountOf("cherry_sapling").ShouldBe(1);

        game.Hold(player, "path_stone");
        game.Use(player, beside);
        game.Farm.ObjectAt(beside)!.Item.ShouldBe("path_stone", "a path can be walked on");
    }

    /// <summary>A key let go while down does not leave them walking once helped up.</summary>
    [Test]
    public void ReleasingWhileDownedStopsThem()
    {
        game.Simulation.Join("Bo");
        game.Walk(player, 1, 0);
        player.Activity = PlayerActivity.Downed;
        player.ActivitySeconds = 25;

        game.Walk(player, 0, 0);
        player.Activity = PlayerActivity.Idle;
        float start = player.X;
        game.Run(0.5f);

        player.X.ShouldBe(start);
        player.Moving.ShouldBeFalse();
    }

    /// <summary>Casting at water out of reach does nothing, and nearer water ahead is fished.</summary>
    [Test]
    public void ACastNeedsWaterInReach()
    {
        Cell far = new(spot.X + 6, spot.Y);
        game.Farm.SetGround(far, Ground.Water);
        game.Hold(player, "rod");

        game.Send(player, CommandKind.Use, far);

        player.Activity.ShouldBe(PlayerActivity.Idle);
        game.Context.Events.ShouldNotContain(happened => happened.Text == "cast");

        Cell near = new(spot.X + 3, spot.Y);
        game.Farm.SetGround(near, Ground.Water);
        game.Send(player, CommandKind.Use, far);

        player.Activity.ShouldBe(PlayerActivity.Casting);
        player.Bobber.ShouldBe(near);
    }

    /// <summary>No slimes creep in while everyone is in a menu.</summary>
    [Test]
    public void NoNightVisitorsWhilePaused()
    {
        game.World.Day = 3;
        game.State.Phase = DayPhase.Evening;
        game.State.Enemies.Clear();
        player.InMenu = true;

        game.Run(60);

        game.State.Enemies.ShouldNotContain(enemy => game.State.AreaOf(enemy) == "settlement");

        player.InMenu = false;
        game.Run(30);
        game.State.Enemies.ShouldContain(enemy => game.State.AreaOf(enemy) == "settlement");
    }

    /// <summary>A request never pays more than a shop asks for the same goods.</summary>
    [Test]
    public void RequestsNeverOutpayTheShop()
    {
        game.Arrive("rowan");
        List<ShopItem> stocked = [.. game.Services.Catalog.Villagers.SelectMany(villager => villager.Stock)];
        int checkedItems = 0;

        foreach (string item in stocked.Select(offer => offer.Item).Distinct())
        {
            ItemInfo info = game.Services.Catalog.Items[item];

            if (info.Price <= 0 || info.Kind == ItemKind.Tool)
            {
                continue;
            }

            game.World.Requests.Clear();
            // Carried already, so that the board has no reason to refuse it.
            game.Player.Inventory[20] = new ItemStack { Item = item, Count = 1 };
            game.Services.Director.PostRequest(game.Context, "rowan", item, 5, "Please.").ShouldBe("Posted.");

            RequestState request = game.World.Requests.Single();
            int cheapest = stocked.Where(offer => offer.Item == item).Min(offer => offer.Price);
            request.Reward.ShouldBeLessThanOrEqualTo(cheapest * request.Count, item);
            checkedItems++;
        }

        checkedItems.ShouldBeGreaterThan(10);
    }

    /// <summary>Goods no shop sells still pay twice their price.</summary>
    [Test]
    public void UnstockedGoodsPayDouble()
    {
        game.Arrive("rowan");

        game.Player.Inventory[20] = new ItemStack { Item = "pumpkin", Count = 1 };
        game.Services.Director.PostRequest(game.Context, "rowan", "pumpkin", 2, "Please.").ShouldBe("Posted.");

        game.World.Requests.Single().Reward.ShouldBe(game.Services.Catalog.Items["pumpkin"].Price * 4);
    }
}
