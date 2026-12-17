namespace Markwardt.TownSim;

/// <summary>Tests of what the screen says about the second festivals and lists in the calendar.</summary>
internal sealed class FestivalScreensTests(Node testScene) : TestClass(testScene)
{
    private ScreenServices screens = null!;
    private TestGame game = null!;
    private PlayerState player = null!;
    private GameScreen screen = null!;

    /// <summary>Loads the art.</summary>
    /// <returns>A task for the loading.</returns>
    [SetupAll]
    public async Task Load()
        => screens = await TestScreens.Load();

    /// <summary>Shows a game with a player beside the carpenter.</summary>
    /// <returns>A task for the first frames.</returns>
    [Setup]
    public async Task Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Meet(player, "rowan");
        game.Hold(player, null);
        FakeSession session = new() { State = game.State, PlayerId = player.Id, IsHost = true };
        screen = new GameScreen(screens, session, false);
        TestScene.AddChild(screen);
        screen.SetProcess(false);
        await TestScene.Frames();
        screen._Process(0.02);
    }

    /// <summary>Lets the art go while the engine is still up, which otherwise may crash as it quits.</summary>
    [CleanupAll]
    public void Release()
    {
        screens = null!;
        screen = null!;
        game = null!;
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>Removes the screen.</summary>
    /// <returns>A task for its removal.</returns>
    [Cleanup]
    public async Task Cleanup()
    {
        screen.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>The potluck offers to take a dish, and the exchange to trade a present, but not a bouquet.</summary>
    [Test]
    public void PromptsFollowTheFestival()
    {
        game.State.Phase = DayPhase.Evening;
        game.World.Day = 52;
        game.World.Festival = "Potluck";
        game.Hold(player, "bread");
        Offered().ShouldContain("E: Add it to the pot");

        game.World.FestivalClosed = true;
        Offered().ShouldContain("E: Give to Rowan");

        game.World.Day = 108;
        game.World.Festival = "Gift Exchange";
        game.World.FestivalClosed = false;
        Offered().ShouldContain("E: Trade presents with Rowan");

        game.Hold(player, "bouquet");
        Offered().ShouldContain("E: Give to Rowan");

        game.World.Day = 5;
        game.Hold(player, "hoe");
        Offered().ShouldContain("E: Celebrate with Rowan");
    }

    /// <summary>The calendar lists both festivals of the season.</summary>
    [Test]
    public void TheCalendarListsBothFestivals()
    {
        screen.Menu.Open(MenuPage.Calendar);
        string words = Words();

        words.ShouldContain("the Blossom Dance");
        words.ShouldContain("the Egg Hunt");
    }

    /// <summary>Lantern Night offers to send a held lantern up with a neighbor, and is listed in the calendar from before the day.</summary>
    [Test]
    public void LanternNightIsOfferedAndListed()
    {
        game.State.Phase = DayPhase.Evening;
        game.World.Day = 47;
        game.World.Festival = "Lantern Night";
        game.Hold(player, "paper_lantern");
        Offered().ShouldContain("E: Send a lantern up with Rowan");

        game.World.Attended.Add(player.Id);
        Offered().ShouldContain("E: Talk to Rowan");

        game.World.Day = 40;
        game.World.Festival = "";
        screen.Menu.Open(MenuPage.Calendar);
        Words().ShouldContain("Lantern Night");
    }

    private string Words()
    {
        screen._Process(0.02);
        return screen.Words();
    }

    private string Offered()
    {
        screen._Process(0.02);
        return screen.Offered;
    }
}
