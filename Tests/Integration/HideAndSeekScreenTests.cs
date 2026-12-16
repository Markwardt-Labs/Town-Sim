namespace Markwardt.TownSim;

/// <summary>Tests of how hide and seek is shown: the hidden peeking out, the offer of a game, the clock line and the prompt.</summary>
internal sealed class HideAndSeekScreenTests(Node testScene) : TestClass(testScene)
{
    private ScreenServices screens = null!;
    private TestGame game = null!;
    private FakeSession session = null!;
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
        screen = null!;
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>Shows a fair morning with playful neighbors about.</summary>
    /// <returns>A task for the first frames.</returns>
    [Setup]
    public async Task Setup()
    {
        game = new TestGame();
        game.World.Weather = Weather.Sunny;
        game.State.Phase = DayPhase.Morning;
        game.Arrive("finn", "marigold", "tamsin");
        session = new FakeSession { State = game.State, PlayerId = game.Player.Id, IsHost = true, IsShared = true };
        screen = new GameScreen(screens, session, false);
        TestScene.AddChild(screen);
        await TestScene.Frames();
    }

    /// <summary>Removes the screen.</summary>
    /// <returns>A task for its removal.</returns>
    [Cleanup]
    public async Task Cleanup()
    {
        screen.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>A talk with a playful neighbor offers a game, and only while one can be had.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ATalkOffersAGame()
    {
        game.Player.Conversation = new Conversation { Villager = "finn", Line = "Hello." };
        await TestScene.Frames();
        screen.Press("Play hide and seek");
        PlayerCommand asked = session.Sent.Last(command => command.Kind == CommandKind.HideAndSeek);
        asked.Text.ShouldBe("finn");

        game.State.Seek.Day = game.World.Day;
        await TestScene.Frames();
        screen.Buttons("Play hide and seek").ShouldBeEmpty();
    }

    /// <summary>After the count every neighbor hidden on the map shown peeks out, on every kind of hiding place, and the screen says how the game stands.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheHiddenPeekOut()
    {
        IReadOnlyList<HiderState> spots = game.Services.HideAndSeek.Spots(game.Context);
        WorldView view = screen.All<WorldView>().First();

        foreach (HiderState spot in spots.DistinctBy(spot => (spot.Place, spot.Side)))
        {
            spot.Villager = "finn";
            game.State.Seek = new SeekState { Day = game.World.Day, Phase = game.State.Phase, Total = 1, Count = 3, Hiders = [spot] };
            game.State.Villagers["finn"].Map = "hiding";
            game.Stand(game.Player, spot.Spot);
            game.Player.Facing = Direction.Down;
            session.MapRevision++;
            await TestScene.Frames(3);

            view.Peeking.ShouldBeEmpty();
            screen.Words().ShouldContain("No peeking...");

            game.State.Seek.Count = 0;
            session.Pending.Add(new SimEvent { Kind = SimEventKind.Effect, Text = "hide_giggle", Map = "overworld", X = spot.Cover.X, Y = spot.Cover.Y });
            session.Pending.Add(new SimEvent { Kind = SimEventKind.Effect, Text = "hide_rustle", Map = "overworld", X = spot.Cover.X, Y = spot.Cover.Y });
            await TestScene.Frames(3);

            Rect2 seen = view.Peeking["finn"];
            seen.Size.X.ShouldBeGreaterThanOrEqualTo(5);
            seen.Size.Y.ShouldBeGreaterThanOrEqualTo(9);
            seen.GetCenter().DistanceTo(new Vector2((spot.Cover.X * 16) + 8, (spot.Cover.Y * 16) + 8)).ShouldBeLessThan(64);
            screen.Words().ShouldContain("Found 0 of 1");
            screen.Words().ShouldContain("Hot!");
            screen.Words().ShouldContain("E: Found you!");

            game.State.Seek.Hiders[0].Found = true;
            await TestScene.Frames(2);
            view.Peeking.ShouldBeEmpty();
        }

        session.Pending.Add(new SimEvent { Kind = SimEventKind.Effect, Text = "found", Map = "overworld", X = game.Player.X, Y = game.Player.Y });
        await TestScene.Frames();
    }

    /// <summary>The journal keeps count of who has been found and where, once somebody has been.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheJournalKeepsTheFinds()
    {
        GameMenu menu = new(screens, _ => { }) { IsHost = true };
        TestScene.AddChild(menu);
        menu.Open(MenuPage.Journal);
        menu.Refresh(game.State, game.Player, "A test status.");
        menu.Words().ShouldNotContain("Neighbors found:");

        game.World.Count("hiders_found", 2);
        game.World.HidingPlaces.Add("bush");
        game.World.HidingPlaces.Add("tree");
        menu.Open(MenuPage.Journal);
        menu.Refresh(game.State, game.Player, "A test status.");
        await TestScene.Frames();
        menu.Words().ShouldContain("Hide and seek");
        menu.Words().ShouldContain("Neighbors found: 2.");
        menu.Words().ShouldContain("bush, tree");

        menu.QueueFree();
        await TestScene.Frames();
    }
}
