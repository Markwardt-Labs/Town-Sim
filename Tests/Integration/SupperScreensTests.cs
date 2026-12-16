namespace Markwardt.TownSim;

/// <summary>Smoke tests of what the screens show of the supper service.</summary>
internal sealed class SupperScreensTests(Node testScene) : TestClass(testScene)
{
    private readonly List<PlayerCommand> sent = [];

    private ScreenServices screens = null!;
    private TestGame game = null!;
    private PlayerState player = null!;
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
        menu = null!;
        session = null!;
        screen = null!;
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>Makes a town with a tavern in the evening, its menu and its screen.</summary>
    /// <returns>A task for the first frames.</returns>
    [Setup]
    public async Task Setup()
    {
        sent.Clear();
        game = new TestGame();
        player = game.Player;
        game.Arrive("rowan", "juniper");
        game.World.Projects.Add("tavern");
        game.State.Phase = DayPhase.Evening;
        game.State.Supper.MenuDay = game.World.Day;
        game.State.Supper.Menu = ["salad"];
        game.Stand(player, new Cell(9, 11), "tavern_room");
        menu = new GameMenu(screens, sent.Add) { IsHost = true };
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

    /// <summary>The journal tells the tavern's standing and the night's bill of fare, once the tavern stands.</summary>
    [Test]
    public void TheJournalShowsTheTavern()
    {
        menu.Open(MenuPage.Journal);
        Refresh();
        menu.Words().ShouldContain("Roadside Table");
        menu.Words().ShouldContain("Spring Salad");

        game.World.Count("supper_renown", 20);
        menu.Open(MenuPage.Journal);
        Refresh();
        menu.Words().ShouldContain("Local Favorite");

        game.World.Projects.Remove("tavern");
        menu.Open(MenuPage.Journal);
        Refresh();
        menu.Words().ShouldNotContain("Local Favorite");
    }

    /// <summary>Juniper's counter offers the supper and says why not when it cannot be.</summary>
    [Test]
    public void TheCounterOffersTheSupper()
    {
        menu.Open(MenuPage.Shop, "juniper");
        Refresh();
        menu.Words().ShouldContain("Counter");
        menu.Press("Open the supper service");
        sent.ShouldHaveSingleItem().Kind.ShouldBe(CommandKind.Supper);

        game.State.Phase = DayPhase.Morning;
        menu.Open(MenuPage.Shop, "juniper");
        Refresh();
        menu.Words().ShouldContain("Supper is served in the evening.");
        menu.Buttons("Open the supper service").ShouldHaveSingleItem().Disabled.ShouldBeTrue();
    }

    /// <summary>The room shows the orders, the clock line the night's count and the prompt what a diner wants.</summary>
    /// <returns>A task for the frames drawn.</returns>
    [Test]
    public async Task TheRoomShowsTheOrders()
    {
        game.Send(player, CommandKind.Supper);
        game.Run(3.5f);
        DinerState diner = game.State.Supper.Diners.ShouldHaveSingleItem();
        Cell seat = game.State.Maps["tavern_room"].Places["seat_" + diner.Seat];
        game.Stand(player, new Cell(seat.X, seat.Y + 1), "tavern_room");
        player.Facing = Direction.Up;

        Tick();
        await TestScene.Frames();
        screen.Words().ShouldContain("Supper 0/6 fed");
        screen.Words().ShouldContain($"E: {diner.Name} wants Spring Salad");

        player.Inventory.Add(screens.Catalog.Items["salad"]);
        Tick();
        await TestScene.Frames();
        screen.Words().ShouldContain($"E: Serve Spring Salad to {diner.Name}");

        game.Stand(player, new Cell(14, 34));
        Tick();
        screen.Words().ShouldContain("Supper is on at the tavern: 1 waiting");
    }

    /// <summary>Standing between a waiting diner and the counter, the prompt is for whichever the farmer faces.</summary>
    /// <returns>A task for the frames drawn.</returns>
    [Test]
    public async Task ThePromptFollowsWhatIsFaced()
    {
        game.Send(player, CommandKind.Supper);
        game.Run(3.5f);
        DinerState diner = game.State.Supper.Diners.ShouldHaveSingleItem();
        diner.Seat = 1;
        game.Stand(player, new Cell(6, 4), "tavern_room");
        player.Facing = Direction.Up;

        Tick();
        await TestScene.Frames();
        screen.Words().ShouldContain("E: Visit the counter");
        screen.Words().ShouldNotContain($"E: {diner.Name} wants Spring Salad");

        player.Facing = Direction.Down;
        Tick();
        await TestScene.Frames();
        screen.Words().ShouldContain($"E: {diner.Name} wants Spring Salad");
    }

    private void Refresh()
        => menu.Refresh(game.State, player, "A test status.");

    private void Tick()
        => screen._Process(0.05);
}
