namespace Markwardt.TownSim;

/// <summary>Smoke tests of the screens of hats and errands.</summary>
internal sealed class KeepsakeScreensTests(Node testScene) : TestClass(testScene)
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

    /// <summary>Makes a town, its menu and its screen.</summary>
    /// <returns>A task for the first frames.</returns>
    [Setup]
    public async Task Setup()
    {
        sent.Clear();
        game = new TestGame();
        player = game.Player;
        game.Arrive("rowan");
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

    /// <summary>Every hat has a frame for each way faced.</summary>
    [Test]
    public void EveryHatHasItsFrames()
    {
        foreach (ItemInfo hat in screens.Catalog.Items.Values.Where(item => item.Kind == ItemKind.Hat))
        {
            screens.Art.Has("hat_" + hat.Id).ShouldBeTrue(hat.Id);
            screens.Art.Region("hat_" + hat.Id).Size.ShouldBe(new Vector2(64, 20), hat.Id);
        }
    }

    /// <summary>The pack offers to wear a hat and to take off the one worn.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ThePackWearsAndRemovesHats()
    {
        player.Inventory[20] = new ItemStack { Item = "straw_hat", Count = 1 };
        menu.Open(MenuPage.Pack);
        Refresh();
        menu.Words().ShouldNotContain("Wearing the");

        menu.All<SlotButton>().ElementAt(20).EmitSignal(BaseButton.SignalName.Pressed);
        Refresh();
        menu.Words().ShouldContain("Straw Hat");
        menu.Words().ShouldNotContain("sells for");
        menu.Buttons("Throw away").ShouldBeEmpty();
        menu.Press("Wear");
        sent.ShouldHaveSingleItem().ShouldBe(new PlayerCommand { Kind = CommandKind.Equip, Number = 20 });

        sent.Clear();
        player.Inventory[20] = null;
        player.Hat = "straw_hat";
        await TestScene.Frames(1);
        Refresh();
        menu.Words().ShouldContain("Wearing the straw hat.");
        menu.Press("Take off");
        sent.ShouldHaveSingleItem().ShouldBe(new PlayerCommand { Kind = CommandKind.Equip, Number = -2 });
    }

    /// <summary>The journal says how to be asked, then lists what is open and how many are done.</summary>
    [Test]
    public void TheJournalListsErrands()
    {
        menu.Open(MenuPage.Journal);
        Refresh();
        menu.Words().ShouldContain($"Errands 0/{game.Services.Catalog.Errands.Count}");
        menu.Words().ShouldContain("A neighbor at 4 hearts will trust you with one.");

        player.Relationship("rowan").Points = 1000;
        Refresh();
        menu.Words().ShouldContain("- Rowan, A Proper Frame:");
        menu.Words().ShouldNotContain("A neighbor at 4 hearts");

        player.Errands.UnionWith(screens.Catalog.Errands.Select(errand => errand.Villager));
        Refresh();
        menu.Words().ShouldContain($"Errands {screens.Catalog.Errands.Count}/{screens.Catalog.Errands.Count}");
        menu.Words().ShouldNotContain("A neighbor at 4 hearts");
        menu.Words().ShouldNotContain("A Proper Frame");
    }

    /// <summary>The errand page shows what is wanted, hands it over only when all is carried, and then thanks.</summary>
    [Test]
    public void TheErrandPageHandsItOver()
    {
        menu.Open(MenuPage.Errand, "rowan");
        Refresh();
        menu.Words().ShouldContain("Rowan's errand");
        menu.Words().ShouldContain("Nothing is asked of you.");
        menu.Buttons("Hand it over").ShouldBeEmpty();

        player.Relationship("rowan").Points = 1000;
        player.Inventory[20] = new ItemStack { Item = "wood", Count = 150 };
        Refresh();
        menu.Words().ShouldContain("A Proper Frame");
        menu.Words().ShouldContain("Wood 100/100");
        menu.Words().ShouldContain("Stone 0/50");
        menu.Words().ShouldContain("For it: the carpenter's cap, 300g and their friendship.");
        menu.Buttons("Hand it over").Single().Disabled.ShouldBeTrue();

        player.Inventory[21] = new ItemStack { Item = "stone", Count = 50 };
        player.Inventory[22] = new ItemStack { Item = "copper_bar", Count = 2 };
        Refresh();
        menu.Buttons("Hand it over").Single().Disabled.ShouldBeFalse();
        menu.Press("Hand it over");
        sent.ShouldHaveSingleItem().ShouldBe(new PlayerCommand { Kind = CommandKind.Errand, Text = "rowan" });

        player.Errands.Add("rowan");
        Refresh();
        menu.Words().ShouldContain("Would you look at that joint.");
        menu.Buttons("Hand it over").ShouldBeEmpty();
    }

    /// <summary>A talk with a good friend offers their errand, which opens its page.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ATalkOpensTheErrand()
    {
        player.Conversation = new Conversation { Villager = "rowan", Line = "Hello.", Ticket = 1 };
        Tick();
        DialoguePanel panel = screen.All<DialoguePanel>().Single();
        panel.Buttons("Errand: A Proper Frame").ShouldBeEmpty();

        player.Relationship("rowan").Points = 1000;
        player.Conversation = new Conversation { Villager = "rowan", Line = "Friend.", Ticket = 2 };
        Tick();
        await TestScene.Frames();
        session.Sent.Clear();
        panel.Press("Errand: A Proper Frame");

        session.Sent.ShouldContain(command => command.Kind == CommandKind.EndTalk);
        screen.Menu.IsOpen.ShouldBeTrue();
        screen.Menu.Page.ShouldBe(MenuPage.Errand);

        player.Conversation = null;
        Tick();
        screen.Words().ShouldContain("Rowan's errand");
    }

    /// <summary>A worn hat is drawn on the head, turns with the wearer and rides with them.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task AHatIsDrawnOnTheHead()
    {
        ActorSprite actor = new(screens.Art, "char_player0");
        TestScene.AddChild(actor);
        Sprite2D body = actor.All<Sprite2D>().Single(sprite => sprite.GetChildCount() == 3);
        Sprite2D hat = body.GetChild<Sprite2D>(1);
        Rect2 region = screens.Art.Region("hat_crown");

        actor.Pose(Vector2.Zero, Direction.Down, false, "", "", 1);
        actor.Wear(null);
        hat.Visible.ShouldBeFalse();

        foreach (Direction facing in Enum.GetValues<Direction>())
        {
            actor.Pose(Vector2.Zero, facing, false, "", "", 1);
            actor.Wear("crown");

            hat.Visible.ShouldBeTrue();
            hat.RegionRect.ShouldBe(new Rect2(region.Position + new Vector2((int)facing * 16, 0), new Vector2(16, 20)));
            hat.Offset.ShouldBe(body.Offset + new Vector2(0, -4));
        }

        // Every other step the head dips.
        actor.Pose(Vector2.Zero, Direction.Down, true, "", "", 0.15f);
        actor.Wear("crown");
        hat.Offset.ShouldBe(body.Offset + new Vector2(0, -3));

        actor.Ride(true, Direction.Left);
        actor.Wear("crown");
        hat.Offset.ShouldBe(new Vector2(-8, -36));
        hat.RegionRect.Position.ShouldBe(region.Position + new Vector2((int)Direction.Left * 16, 0));

        actor.Wear(null);
        hat.Visible.ShouldBeFalse();

        actor.QueueFree();
        await TestScene.Frames();
    }

    private void Refresh()
        => menu.Refresh(game.State, player, "A test status.");

    private void Tick()
        => screen._Process(0.05);
}
