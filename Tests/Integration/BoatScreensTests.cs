namespace Markwardt.TownSim;

/// <summary>Tests of what the screen offers around the rowboat.</summary>
internal sealed class BoatScreensTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell water = TestAt.Of("settlement", 38, 41);
    private readonly Cell bank = TestAt.Of("settlement", 35, 41);
    private ScreenServices screens = null!;

    /// <summary>Loads the art.</summary>
    /// <returns>A task for the loading.</returns>
    [SetupAll]
    public async Task Load()
        => screens = await TestScreens.Load();

    /// <summary>Lets the art go while the engine is still up, which otherwise may crash as it quits.</summary>
    [CleanupAll]
    public void Release()
    {
        screens = null!;
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>Launching is offered at the water, and from the boat only the bank and what floats.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheBoatIsOfferedAtTheWaterAndTheBankFromTheBoat()
    {
        TestGame game = new();
        PlayerState player = game.Player;
        game.Clear(game.Farm, bank, 2);
        game.Clear(game.Farm, water, 4);
        game.Stand(player, new Cell(water.X - 1, water.Y));

        while (game.Farm.GroundAt(new Cell((int)player.X + 1, (int)player.Y)) != Ground.Water)
        {
            player.X++;
        }

        while (game.Farm.GroundAt(new Cell((int)player.X, (int)player.Y)) == Ground.Water)
        {
            player.X--;
        }

        player.Facing = Direction.Right;
        game.Hold(player, "rowboat");
        FakeSession session = new() { State = game.State, PlayerId = player.Id, IsHost = true };
        GameScreen screen = new(screens, session, false);
        TestScene.AddChild(screen);
        screen._Process(0.05);
        await TestScene.Frames();
        screen.Offered.ShouldContain("Space: Launch the boat");

        game.Use(player, new Cell((int)player.X + 1, (int)player.Y));
        player.Afloat.ShouldBeTrue();
        player.Facing = Direction.Left;
        player.X = MathF.Floor(player.X) + 0.5f;
        screen._Process(0.05);
        await TestScene.Frames();
        screen.Offered.ShouldContain("E: Step ashore");

        player.Facing = Direction.Right;
        Cell ahead = new((int)player.X + 1, (int)player.Y);
        game.Farm.Objects[game.Farm.Index(ahead)] = new MapObject { Kind = ObjectKind.Forage, Item = "water_lily", Health = 1 };
        session.MapRevision++;
        screen._Process(0.05);
        await TestScene.Frames();
        screen.Offered.ShouldContain("E: Pick up");

        screen.QueueFree();
        await TestScene.Frames();
    }
}
