namespace Markwardt.TownSim;

/// <summary>Smoke tests of the screens of trade runs and of tidying packs and chests.</summary>
internal sealed class TradeScreensTests(Node testScene) : TestClass(testScene)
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

    /// <summary>Makes a town, its menu and its screen.</summary>
    /// <returns>A task for the first frames.</returns>
    [Setup]
    public async Task Setup()
    {
        sent.Clear();
        game = new TestGame();
        player = game.Player;
        game.Arrive("samira");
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

    /// <summary>A talk with the caravan master opens the routes.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ATalkOpensTheRoutes()
    {
        player.Conversation = new Conversation { Villager = "samira", Line = "Hello.", Ticket = 1 };
        screen._Process(0.05);
        await TestScene.Frames();
        DialoguePanel panel = screen.All<DialoguePanel>().Single();
        session.Sent.Clear();
        panel.Press("Trade runs");

        session.Sent.ShouldContain(command => command.Kind == CommandKind.EndTalk);
        screen.Menu.Page.ShouldBe(MenuPage.Expedition);

        player.Conversation = null;
        screen._Process(0.05);
        screen.Words().ShouldContain("the market round");
    }

    /// <summary>A route can be sent once the goods are carried, and the wagons are then reported away.</summary>
    [Test]
    public void ARouteIsSentFromItsPage()
    {
        menu.Open(MenuPage.Expedition, "samira");
        Refresh();
        menu.Buttons("Send").Count.ShouldBe(screens.Catalog.Routes.Count);
        menu.Buttons("Send").ShouldAllBe(button => button.Disabled);

        player.Inventory[20] = new ItemStack { Item = "potato", Count = 20 };
        Refresh();
        Button send = menu.Buttons("Send").Single(button => !button.Disabled);
        send.EmitSignal(BaseButton.SignalName.Pressed);
        sent.ShouldHaveSingleItem().ShouldBe(new PlayerCommand { Kind = CommandKind.Expedition, Text = "market_round" });

        game.World.Expedition = new ExpeditionState { Route = "market_round", Back = 3 };
        Refresh();
        menu.Words().ShouldContain("The wagons are away to the village stalls");
        menu.Buttons("Send").ShouldBeEmpty();
    }

    /// <summary>The pack and a chest offer to tidy themselves.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task PacksAndChestsAreTidied()
    {
        menu.Open(MenuPage.Pack);
        Refresh();
        menu.Press("Sort pack (hotbar stays)");
        sent.ShouldHaveSingleItem().Kind.ShouldBe(CommandKind.Sort);

        Cell post = TestAt.Of("settlement", 15, 34);
        game.Clear(game.Farm, post, 2);
        game.Farm.Objects[game.Farm.Index(post)] = new MapObject { Kind = ObjectKind.Placed, Item = "chest", Contents = [.. Enumerable.Repeat<ItemStack?>(null, 36)] };
        sent.Clear();
        menu.Open(MenuPage.Chest, "", post);
        Refresh();
        await TestScene.Frames();
        menu.Press("Add to stacks");
        menu.Press("Sort chest");

        sent.ShouldContain(command => command.Kind == CommandKind.ChestStack && command.Cell == post);
        sent.ShouldContain(command => command.Kind == CommandKind.Sort && command.Cell == post && command.Number == 1);
    }

    private void Refresh()
        => menu.Refresh(game.State, player, "A test status.");
}
