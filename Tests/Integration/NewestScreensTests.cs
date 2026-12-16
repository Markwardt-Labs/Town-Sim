namespace Markwardt.TownSim;

/// <summary>Smoke tests of the screens of confidences, the founders' pages and handing things over.</summary>
internal sealed class NewestScreensTests(Node testScene) : TestClass(testScene)
{
    private ScreenServices screens = null!;
    private TestGame game = null!;
    private PlayerState player = null!;
    private PlayerState friend = null!;
    private GameMenu menu = null!;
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
        friend = null!;
        menu = null!;
        session = null!;
        screen = null!;
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>Makes a town of two, its menu and its screen.</summary>
    /// <returns>A task for the first frames.</returns>
    [Setup]
    public async Task Setup()
    {
        game = new TestGame(7, "Ada", "Bo");
        player = game.Player;
        friend = game.State.Players.Values.Last();
        game.Arrive("rowan");
        menu = new GameMenu(screens, _ => { }) { IsHost = true };
        TestScene.AddChild(menu);
        session = new FakeSession { State = game.State, PlayerId = player.Id, IsHost = true };
        screen = new GameScreen(screens, session, false);
        TestScene.AddChild(screen);
        screen.SetProcess(false);
        await TestScene.Frames();
    }

    /// <summary>Removes them.</summary>
    /// <returns>A task for their removal.</returns>
    [Cleanup]
    public async Task Cleanup()
    {
        menu.QueueFree();
        screen.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>The journal says where pages are found, then shows those found in order.</summary>
    [Test]
    public void TheJournalShowsThePagesFound()
    {
        menu.Open(MenuPage.Journal);
        Refresh();
        menu.Words().ShouldNotContain("Founders' journal");

        game.World.Pages = 2;
        Refresh();

        menu.Words().ShouldContain("Founders' journal 2/12");
        menu.Words().ShouldContain(screens.Catalog.Pages[0]);
        menu.Words().ShouldContain(screens.Catalog.Pages[1]);
        menu.Words().ShouldNotContain(screens.Catalog.Pages[2]);
        menu.Words().ShouldNotContain("left pages behind");
    }

    /// <summary>The journal's neighbor list counts the secrets heard.</summary>
    [Test]
    public void TheNeighborsPageCountsSecrets()
    {
        menu.Open(MenuPage.Journal);
        Refresh();
        menu.Words().ShouldNotContain("secrets");

        player.Relationship("rowan").Heard = 1;
        menu.Open(MenuPage.Journal);
        Refresh();

        menu.Words().ShouldContain("has told you 1 of 2 secrets");
    }

    /// <summary>A friend standing beside is offered what is held, but only what stacks.</summary>
    [Test]
    public void ThePromptOffersToHandOver()
    {
        Cell spot = TestAt.Of("settlement", 14, 34);
        game.Clear(game.Farm, spot);
        game.State.Pets.Clear();
        game.Stand(player, new Cell(spot.X - 1, spot.Y));
        game.Stand(friend, spot);
        player.Facing = Direction.Right;
        game.Hold(player, "parsnip", 2);
        Tick();
        screen.Words().ShouldContain("E: Give parsnip to Bo");

        game.Hold(player, "hoe");
        Tick();
        screen.Words().ShouldNotContain("E: Give");

        game.Hold(player, "parsnip", 2);
        friend.Activity = PlayerActivity.Downed;
        Tick();
        screen.Words().ShouldNotContain("E: Give");
    }

    /// <summary>A companion is offered only where their own tile has nothing that would answer first.</summary>
    [Test]
    public void ThePromptPutsAChestBeforeACompanion()
    {
        Cell spot = TestAt.Of("settlement", 14, 34);
        game.Clear(game.Farm, spot);
        game.State.Pets.Clear();
        game.Stand(player, new Cell(spot.X - 1, spot.Y));
        game.Stand(friend, new Cell(2, 3), "home");
        player.Facing = Direction.Up;
        VillagerState rowan = game.State.Villagers["rowan"];
        rowan.Following = player.Id;
        rowan.Map = "overworld";
        rowan.X = spot.X + 0.5f;
        rowan.Y = spot.Y + 1.6f;
        Tick();
        screen.Words().ShouldContain("E: Talk to Rowan");

        // Off to a corner, out of the tiles beside the farmer, but standing on a chest.
        rowan.X = spot.X + 0.5f;
        game.Farm.Objects[game.Farm.Index(new Cell(spot.X, spot.Y + 1))] = new MapObject { Kind = ObjectKind.Placed, Item = "chest" };
        rowan.Y = spot.Y + 1.6f;
        Tick();
        screen.Words().ShouldNotContain("E: Talk to Rowan");
    }

    private void Refresh()
        => menu.Refresh(game.State, player, "A test status.");

    private void Tick()
        => screen._Process(0.05);
}
