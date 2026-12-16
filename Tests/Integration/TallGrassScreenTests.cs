namespace Markwardt.TownSim;

/// <summary>Tests of how tall grass shows and rustles.</summary>
internal sealed class TallGrassScreenTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = TestAt.Of("settlement", 45, 36);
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

    /// <summary>A tuft is drawn for the season, and leans over when a farmer steps into it.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ATuftRustlesUnderfoot()
    {
        TestGame game = new();
        game.Clear(game.Farm, spot, 6);
        game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = ObjectKind.Weed, Item = "tall_grass", Health = 1 };
        game.Stand(game.Player, new Cell(spot.X - 2, spot.Y));
        FakeSession session = new() { State = game.State, PlayerId = game.Player.Id, IsHost = true };
        GameScreen screen = new(screens, session, false);
        TestScene.AddChild(screen);
        screen._Process(0.05);
        await TestScene.Frames();
        Sprite2D tuft = screen.All<Sprite2D>().Where(sprite => screens.Art.IsLookOf(sprite.Texture, "tall_grass")).MinBy(sprite => sprite.Position.DistanceTo(new Vector2((spot.X * 16) + 8, (spot.Y * 16) + 16)))!;

        game.Player.X = spot.X + 0.5f;
        float most = 0;

        for (int frame = 0; frame < 12; frame++)
        {
            screen._Process(0.03);
            most = MathF.Max(most, MathF.Abs(tuft.Skew));
        }

        most.ShouldBeGreaterThan(0.08f);

        game.World.Day = 90;
        screen._Process(0.05);
        await TestScene.Frames();
        screen.All<Sprite2D>().Any(sprite => screens.Art.IsLookOf(sprite.Texture, "tall_grass_winter")).ShouldBeTrue();

        screen.QueueFree();
        await TestScene.Frames();
    }
}
