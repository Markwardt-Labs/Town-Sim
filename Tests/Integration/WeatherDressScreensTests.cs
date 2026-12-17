namespace Markwardt.TownSim;

/// <summary>Tests of how villagers and farmers dress for the weather on screen.</summary>
internal sealed class WeatherDressScreensTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = TestAt.Of("settlement", 30, 30);
    private ScreenServices screens = null!;
    private TestGame game = null!;
    private FakeSession session = null!;
    private PlayerState player = null!;
    private GameScreen screen = null!;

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
        game = null!;
        session = null!;
        player = null!;
        screen = null!;
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>Shows a farmer with an umbrella beside one villager who has their own and one who goes without.</summary>
    /// <returns>A task for the first frames.</returns>
    [Setup]
    public async Task Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Arrive("finn", "rowan");
        game.Clear(game.Farm, spot, 5);
        game.Stand(player, spot);

        foreach ((string id, int across) in (ReadOnlySpan<(string, int)>)[("finn", -2), ("rowan", 2)])
        {
            game.State.Villagers[id].X = spot.X + across + 0.5f;
            game.State.Villagers[id].Y = spot.Y + 0.6f;
        }

        game.Hold(player, "umbrella");
        session = new FakeSession { State = game.State, PlayerId = player.Id, IsHost = true };
        screen = new GameScreen(screens, session, false);
        TestScene.AddChild(screen);
        session.MapRevision++;
        await TestScene.Frames(10);
    }

    /// <summary>Removes the screen.</summary>
    /// <returns>A task for its removal.</returns>
    [Cleanup]
    public async Task Cleanup()
    {
        screen.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>Rain opens the farmer's umbrella and those of the villagers who own one, and a clear sky shuts them all.</summary>
    /// <returns>A task for the test.</returns>
    [Test]
    public async Task UmbrellasOpenInTheRain()
    {
        game.World.Weather = Weather.Sunny;
        await TestScene.Frames(10);
        Sheltered().ShouldBe(0);

        game.World.Weather = Weather.Rain;
        await TestScene.Frames(10);

        Sheltered().ShouldBe(2);
        screen.Offered.ShouldNotContain("Share your umbrella");

        game.State.Villagers["finn"].X = player.X + 1;
        player.Facing = Direction.Right;
        await TestScene.Frames(10);

        screen.Offered.ShouldContain("Share your umbrella with Finn");
    }

    /// <summary>Where snow lies, a villager who wears no accessory is pictured anew in a muffler.</summary>
    /// <returns>A task for the test.</returns>
    [Test]
    public async Task WinterBringsOutWarmThings()
    {
        List<ActorSprite> before = Actors();
        game.World.Day = 90;
        await TestScene.Frames(15);

        game.World.Season.ShouldBe(Season.Winter);
        Actors().ShouldContain(actor => !before.Contains(actor));
    }

    private List<ActorSprite> Actors()
        => [.. screen.FindChildren("*", "", true, false).OfType<ActorSprite>().Where(actor => !actor.IsQueuedForDeletion())];

    private int Sheltered()
        => Actors().Count(actor => actor.Sheltered);
}
