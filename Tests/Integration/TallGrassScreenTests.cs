namespace Markwardt.TownSim;

/// <summary>Tests of how tall grass shows and rustles.</summary>
internal sealed class TallGrassScreenTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = new(45, 36);
    private ScreenServices screens = null!;

    /// <summary>Loads the art.</summary>
    /// <returns>A task for the loading.</returns>
    [SetupAll]
    public async Task Load()
        => screens = await TestScreens.Load();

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
        Rect2 region = screens.Art.Region("tall_grass");
        Sprite2D tuft = screen.All<Sprite2D>().First(sprite => (sprite.Texture as AtlasTexture)?.Region == region);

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
        screen.All<Sprite2D>().Any(sprite => (sprite.Texture as AtlasTexture)?.Region == screens.Art.Region("tall_grass_winter")).ShouldBeTrue();

        screen.QueueFree();
        await TestScene.Frames();
    }
}
