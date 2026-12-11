namespace Markwardt.TownSim;

/// <summary>Tests of how birds at a feeder show.</summary>
internal sealed class BirdScreensTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = new(40, 36);
    private ScreenServices screens = null!;

    /// <summary>Loads the art.</summary>
    /// <returns>A task for the loading.</returns>
    [SetupAll]
    public async Task Load()
        => screens = await TestScreens.Load();

    /// <summary>A perched bird is drawn and offered to watch, and the journal tells of the birds.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task BirdsShowAndAreListed()
    {
        TestGame game = new();
        game.Clear(game.Farm, spot, 4);
        game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = ObjectKind.Placed, Item = "bird_feeder", Health = 1, Text = "birdseed", Yield = 5 };
        game.Stand(game.Player, new Cell(spot.X, spot.Y + 1));
        game.Player.Facing = Direction.Up;
        game.Hold(game.Player, null);
        game.State.Birds.Add(new BirdState { Id = 1, Kind = "sparrow", Map = "settlement", X = spot.X, Y = spot.Y, Phase = DayPhase.Morning });
        game.World.Birds.Add("robin");
        FakeSession session = new() { State = game.State, PlayerId = game.Player.Id, IsHost = true };
        GameScreen screen = new(screens, session, false);
        TestScene.AddChild(screen);
        screen._Process(0.05);
        await TestScene.Frames();

        screen.Words().ShouldContain("E: Watch the sparrow");
        screen.All<Sprite2D>().Any(sprite => (sprite.Texture as AtlasTexture)?.Region == screens.Art.Region("bird_sparrow")).ShouldBeTrue();

        screen.Menu.Open(MenuPage.Journal);
        screen._Process(0.05);
        await TestScene.Frames();
        screen.Words().ShouldContain($"Birds 1/{game.Services.Catalog.Birds.Count}");
        screen.Words().ShouldContain("Robin: ");
        screen.Words().ShouldContain("???: Any seed will do for the commonest of them.");

        screen.QueueFree();
        await TestScene.Frames();
    }
}
