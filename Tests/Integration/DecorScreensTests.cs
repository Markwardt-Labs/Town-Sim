namespace Markwardt.TownSim;

/// <summary>Smoke tests of the home's decor on the pack page.</summary>
internal sealed class DecorScreensTests(Node testScene) : TestClass(testScene)
{
    private readonly List<PlayerCommand> sent = [];
    private ScreenServices screens = null!;
    private TestGame game = null!;
    private PlayerState player = null!;
    private GameMenu menu = null!;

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
        menu = null!;
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>Makes a town and its menu.</summary>
    /// <returns>A task for the first frames.</returns>
    [Setup]
    public async Task Setup()
    {
        sent.Clear();
        game = new TestGame();
        player = game.Player;
        menu = new GameMenu(screens, sent.Add) { IsHost = true };
        TestScene.AddChild(menu);
        await TestScene.Frames();
    }

    /// <summary>Removes the menu.</summary>
    /// <returns>A task for its removal.</returns>
    [Cleanup]
    public async Task Cleanup()
    {
        menu.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>Floors and walls are offered only at home and step through them all.</summary>
    [Test]
    public void FloorsAndWallsAreChosenAtHome()
    {
        game.Stand(player, new Cell(14, 34));
        menu.Open(MenuPage.Pack);
        Refresh();
        menu.Buttons("Change Floor").ShouldBeEmpty();
        menu.Buttons("Change Walls").ShouldBeEmpty();

        game.Stand(player, new Cell(5, 5), "home");
        Refresh();
        // A tent has no boards until some are laid.
        menu.Words().ShouldContain("Floor: bare earth (1 of 22).");
        game.World.HomeTier = 1;
        Refresh();
        menu.Words().ShouldContain("Floor: oak boards (1 of 22).");
        menu.Press("Change Floor");

        game.World.FloorStyle = 21;
        game.World.WallStyle = 2;
        Refresh();
        menu.Words().ShouldContain("Floor: gold sunburst tiles (22 of 22).");
        menu.Words().ShouldContain("Walls: blue stripes (3 of 22).");
        menu.Press("Change Floor");
        menu.Press("Change Walls");

        sent.ShouldBe(
        [
            new PlayerCommand { Kind = CommandKind.Decorate, Text = "floor", Number = 1 },
            new PlayerCommand { Kind = CommandKind.Decorate, Text = "floor", Number = 0 },
            new PlayerCommand { Kind = CommandKind.Decorate, Text = "wall", Number = 3 },
        ]);
    }

    private void Refresh()
        => menu.Refresh(game.State, player, "A test status.");
}
