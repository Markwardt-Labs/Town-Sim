namespace Markwardt.TownSim;

/// <summary>Tests of the song page, the ways to it and what is said when playing.</summary>
internal sealed class MinstrelScreensTests(Node testScene) : TestClass(testScene)
{
    private ScreenServices screens = null!;
    private TestGame game = null!;
    private PlayerState player = null!;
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
        player = null!;
        session = null!;
        screen = null!;
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>Shows a game.</summary>
    /// <returns>A task for the first frames.</returns>
    [Setup]
    public async Task Setup()
    {
        game = new TestGame();
        player = game.Player;
        session = new() { State = game.State, PlayerId = player.Id, IsHost = true };
        screen = new GameScreen(screens, session, false);
        TestScene.AddChild(screen);
        screen.SetProcess(false);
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

    /// <summary>N opens the songs, where learned ones can be played and the rest say how they are come by.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheSongPageListsThemAll()
    {
        InputMap.EventIsAction(new InputEventKey { PhysicalKeycode = Key.N, Pressed = true }, "songs").ShouldBeTrue();
        game.World.Songs.Add("homeward");
        game.World.Songs.Add("strider");
        game.Arrive("lark");
        player.Sung["strider"] = game.World.Day;
        screen._Process(0.05);
        screen._UnhandledInput(new InputEventAction { Action = "songs", Pressed = true });
        screen._Process(0.05);
        await TestScene.Frames();

        screen.Menu.Page.ShouldBe(MenuPage.Songs);
        screen.Words().ShouldContain("Homeward Tune: Carries you home.");
        screen.Words().ShouldContain("???: Close friend with Lark");
        screen.Words().ShouldNotContain("with Finn");
        screen.All<Button>().ShouldContain(button => button.Text == "Played" && button.Disabled);
        session.Sent.Clear();

        screen.All<Button>().First(button => button.Text == "Play").EmitSignal(BaseButton.SignalName.Pressed);

        session.Sent.ShouldContain(command => command.Kind == CommandKind.PlaySong && command.Text == "homeward");
        screen.Menu.IsOpen.ShouldBeFalse();
    }

    /// <summary>The journal and a talk with the teacher both lead to the songs.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheJournalAndTheTalkLeadThere()
    {
        game.World.Songs.Add("homeward");
        screen._Process(0.05);
        screen.Menu.Open(MenuPage.Journal);
        screen._Process(0.05);
        await TestScene.Frames();
        screen.All<Button>().First(button => button.Text == "Play a Song (N)").EmitSignal(BaseButton.SignalName.Pressed);
        screen.Menu.Page.ShouldBe(MenuPage.Songs);
        screen.Menu.Close();

        game.Arrive("lark");
        player.Conversation = new Conversation { Villager = "lark", Line = "Hum with me." };
        screen._Process(0.05);
        await TestScene.Frames();
        session.Sent.Clear();

        screen.All<Button>().First(button => button.Text == "Play a Song").EmitSignal(BaseButton.SignalName.Pressed);

        session.Sent.ShouldContain(command => command.Kind == CommandKind.EndTalk);
        screen.Menu.Page.ShouldBe(MenuPage.Songs);
    }
}
