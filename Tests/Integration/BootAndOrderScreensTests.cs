namespace Markwardt.TownSim;

/// <summary>Smoke tests of the screens of the settlement order, boots and the journal of fish.</summary>
internal sealed class BootAndOrderScreensTests(Node testScene) : TestClass(testScene)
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
        game.Arrive("rowan", "tamsin");
        menu = new GameMenu(screens, sent.Add) { IsHost = true };
        TestScene.AddChild(menu);
        await TestScene.Frames();
    }

    /// <summary>Removes it.</summary>
    /// <returns>A task for its removal.</returns>
    [Cleanup]
    public async Task Cleanup()
    {
        menu.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>The board shows the order, how far along it is, and offers to bring what is carried.</summary>
    [Test]
    public void TheBoardShowsTheOrder()
    {
        menu.Open(MenuPage.Board);
        Refresh();
        menu.Press("Requests");
        Refresh();
        menu.Words().ShouldNotContain("Settlement order");

        game.World.Order = new OrderState { Id = "beams" };
        Refresh();

        menu.Words().ShouldContain("Settlement order: Beams for the Valley");
        menu.Words().ShouldContain("Wood 0/150 for 1000g and a prize.");
        menu.Buttons("Bring").ShouldHaveSingleItem().Disabled.ShouldBeTrue();

        player.Inventory[15] = new ItemStack { Item = "wood", Count = 5 };
        Refresh();
        Button bring = menu.Buttons("Bring").ShouldHaveSingleItem();
        bring.Disabled.ShouldBeFalse();
        menu.Press("Bring");
        sent.ShouldHaveSingleItem().ShouldBe(new PlayerCommand { Kind = CommandKind.GiveOrder });

        game.World.Order.Given = 60;
        Refresh();
        menu.Words().ShouldContain("Wood 60/150");

        game.World.Order = null;
        Refresh();
        menu.Words().ShouldNotContain("Settlement order");
    }

    /// <summary>The pack wears boots, says what they do and takes them off.</summary>
    [Test]
    public void ThePackWearsBoots()
    {
        player.Inventory[20] = new ItemStack { Item = "ember_boots", Count = 1 };
        menu.Open(MenuPage.Pack);
        Refresh();
        menu.Words().ShouldNotContain("On your feet");

        menu.All<SlotButton>().ElementAt(20).EmitSignal(BaseButton.SignalName.Pressed);
        Refresh();
        menu.Words().ShouldContain("Worn, monsters and bombs hurt you a quarter less.");
        menu.Press("Wear");
        sent.ShouldHaveSingleItem().ShouldBe(new PlayerCommand { Kind = CommandKind.Equip, Number = 20 });

        sent.Clear();
        player.Inventory[20] = null;
        player.Boots = "wyrmscale_boots";
        menu.Open(MenuPage.Self);
        Refresh();
        menu.Words().ShouldContain("On your feet, the wyrmscale boots: monsters and bombs hurt you a third less and you walk faster.");
        menu.Press("Take off");
        sent.ShouldHaveSingleItem().ShouldBe(new PlayerCommand { Kind = CommandKind.Equip, Number = -4 });

        player.Boots = "springheel_boots";
        Refresh();
        menu.Words().ShouldContain("the springheel boots: you walk faster and are hurt a little less.");

        player.Boots = "leather_boots";
        Refresh();
        menu.Words().ShouldContain("the leather boots: monsters and bombs hurt you a little less.");
    }

    /// <summary>The journal hides the names of fish not yet landed and marks the great ones.</summary>
    [Test]
    public void TheJournalListsTheFish()
    {
        int kinds = screens.Catalog.Fish.Count - 1;
        menu.Open(MenuPage.Journal);
        Refresh();

        menu.Words().ShouldNotContain("Fish 0/");
        menu.Words().ShouldNotContain("Old Ironjaw:");

        game.World.Fish.Add("ironjaw");
        game.World.Fish.Add("sunfish");
        Refresh();

        menu.Words().ShouldContain($"Fish 2/{kinds}");
        menu.Words().ShouldContain("Old Ironjaw (a great fish): river; Winter");
        menu.Words().ShouldContain("Sunfish: farm, river; Spring/Summer");

        game.World.Records["sunfish"] = new FishRecord { Length = 21, Angler = "Ada" };
        Refresh();

        menu.Words().ShouldContain("Sunfish: farm, river; Spring/Summer; best 21 cm, Ada");
    }

    private void Refresh()
        => menu.Refresh(game.State, player, "A test status.");
}
