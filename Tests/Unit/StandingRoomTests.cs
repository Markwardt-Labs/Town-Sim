namespace Markwardt.TownSim;

/// <summary>Tests that nobody ends up standing inside the furniture.</summary>
internal sealed class StandingRoomTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;

    /// <summary>Starts a world for two.</summary>
    [Setup]
    public void Setup()
        => game = new TestGame(7, "Ada", "Bo");

    /// <summary>Nothing solid is set down on a villager or a child, while a rug may be.</summary>
    [Test]
    public void NothingSolidGoesOnAVillagerOrAChild()
    {
        PlayerState player = game.Player;
        Cell spot = TestAt.Of("settlement", 14, 34);
        game.Clear(game.Farm, spot);
        game.Arrive("rowan");
        VillagerState rowan = game.State.Villagers["rowan"];
        (rowan.X, rowan.Y) = (spot.X + 0.5f, spot.Y + 0.6f);
        game.Stand(player, new Cell(spot.X, spot.Y + 1));
        game.Hold(player, "fence", 2);

        game.Use(player, spot);

        game.Farm.ObjectAt(spot).ShouldBeNull();
        player.Inventory.CountOf("fence").ShouldBe(2);

        game.Hold(player, "red_rug");
        game.Use(player, spot);
        game.Farm.ObjectAt(spot).ShouldNotBeNull();

        MapState home = game.Services.Actions.Map(game.Context, "home");
        Cell floor = TestAt.Of("settlement", 4, 4);
        game.World.Children.Add(new ChildState { Id = 1, Name = "Fern", Player = player.Id, Villager = "rowan", Born = 1, X = floor.X + 0.5f, Y = floor.Y + 0.6f });
        game.Stand(player, new Cell(floor.X, floor.Y + 1), "home");
        game.Hold(player, "fence");

        game.Use(player, floor);

        home.ObjectAt(floor).ShouldBeNull();
    }

    /// <summary>A villager coming indoors stands beside whatever fills the middle of the room.</summary>
    [Test]
    public void AVillagerComingInStandsBesideTheFurniture()
    {
        game.Arrive("rowan");
        MapState room = game.Services.Actions.Map(game.Context, "house_rowan");
        Fill(room, room.Places["middle"]);
        VillagerState rowan = game.State.Villagers["rowan"];
        rowan.Schedule = [new() { Phase = DayPhase.Morning, Place = "home", Activity = "at home" }];

        for (int step = 0; step < 100 && rowan.Map != "house_rowan"; step++)
        {
            game.Services.Villagers.Update(game.Context, 1);
        }

        rowan.Map.ShouldBe("house_rowan");
        room.IsBlocked(new Cell((int)rowan.X, (int)rowan.Y)).ShouldBeFalse();
    }

    /// <summary>Two spouses sharing one home do not stand on one another.</summary>
    [Test]
    public void TwoSpousesWakeApart()
    {
        game.Arrive("rowan", "marigold");
        game.Simulation.Join("Bo");
        MapState home = game.Services.Actions.Map(game.Context, "home");

        foreach ((PlayerState player, string villager) in game.State.Players.Values.Zip(["rowan", "marigold"]))
        {
            player.Relationship(villager).Status = RelationshipStatus.Married;
            game.State.Villagers[villager].Partner = player.Id;
        }

        game.Services.Days.Advance(game.Context);

        VillagerState rowan = game.State.Villagers["rowan"];
        VillagerState marigold = game.State.Villagers["marigold"];
        rowan.Map.ShouldBe("home");
        marigold.Map.ShouldBe("home");
        new Cell((int)rowan.X, (int)rowan.Y).ShouldNotBe(new Cell((int)marigold.X, (int)marigold.Y));
        home.IsBlocked(new Cell((int)marigold.X, (int)marigold.Y)).ShouldBeFalse();
    }

    /// <summary>A spouse and two farmers wake on open floor in a crowded home.</summary>
    [Test]
    public void ACrowdedHomeIsWokenInClear()
    {
        game.Arrive("rowan");
        PlayerState player = game.Player;
        player.Relationship("rowan").Status = RelationshipStatus.Married;
        game.State.Villagers["rowan"].Partner = player.Id;
        MapState home = game.Services.Actions.Map(game.Context, "home");
        Cell spawn = home.Places["spawn"];
        Fill(home, home.Places["middle"]);
        Fill(home, new Cell(spawn.X - 1, spawn.Y));

        game.Services.Days.Advance(game.Context);

        VillagerState rowan = game.State.Villagers["rowan"];
        rowan.Map.ShouldBe("home");
        home.IsBlocked(new Cell((int)rowan.X, (int)rowan.Y)).ShouldBeFalse();

        foreach (PlayerState sleeper in game.State.Players.Values)
        {
            game.Services.Movement.Fits(home, sleeper.X, sleeper.Y).ShouldBeTrue(sleeper.Name);
        }
    }

    private void Fill(MapState map, Cell cell)
        => map.Objects[map.Index(cell)] = new MapObject { Kind = ObjectKind.Placed, Item = "armchair", Health = 1 };
}
