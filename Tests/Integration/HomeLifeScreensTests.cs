namespace Markwardt.TownSim;

/// <summary>Smoke tests of the screens of the family, the wardrobe, gestures, tallies, tackle and long talks.</summary>
internal sealed class HomeLifeScreensTests(Node testScene) : TestClass(testScene)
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

    /// <summary>A baby lies in a cradle; once older they stand about the home, named when near.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ChildrenAreDrawnAtHome()
    {
        game.Stand(player, new Cell(5, 5), "home");
        await Settle();
        int sprites = Sprites();
        int actors = screen.All<ActorSprite>().Count();
        ChildState child = new() { Id = 900, Name = "Fern", Player = player.Id, Villager = "rowan", Born = game.World.Day, X = 6.5f, Y = 5.6f };
        game.World.Children.Add(child);

        await Settle();
        Sprites().ShouldBe(sprites + 1);
        screen.All<ActorSprite>().Count().ShouldBe(actors);
        screen.All<Sprite2D>().ShouldContain(sprite => sprite.Texture == screens.Art.Get("child_baby"));

        game.World.Day += 14;
        await Settle();
        screen.All<Sprite2D>().ShouldNotContain(sprite => sprite.Texture == screens.Art.Get("child_baby"));
        screen.All<ActorSprite>().Count().ShouldBe(actors + 1);
        screen.Words().ShouldContain("Fern");

        game.Stand(player, TestAt.Of("settlement", 14, 34));
        await Settle();
        screen.Words().ShouldNotContain("Fern");
    }

    /// <summary>The journal lists a farmer's own children and the wardens' tallies.</summary>
    [Test]
    public void TheJournalShowsFamilyAndTallies()
    {
        menu.Open(MenuPage.Journal);
        Refresh();
        menu.Words().ShouldNotContain("Family");
        menu.Words().ShouldNotContain("Wardens' tallies");

        game.World.Count("slain_slime", 12);
        game.World.Children.Add(new ChildState { Id = 900, Name = "Fern", Player = player.Id, Villager = "rowan", Born = game.World.Day });
        game.World.Children.Add(new ChildState { Id = 901, Name = "Sage", Player = "someone else", Villager = "finn", Born = game.World.Day });
        Refresh();
        menu.Words().ShouldContain("Fern, your child with Rowan, a baby in the cradle");
        menu.Words().ShouldNotContain("Sage, your child");
        menu.Words().ShouldContain("12/40, slime cap");

        game.World.Day += 20;
        game.World.Count("slain_slime", 40);
        game.World.Hunted.Add("slime");
        Refresh();
        menu.Words().ShouldContain("20 days old");
        menu.Words().ShouldContain("done, slime cap");
        menu.Words().ShouldContain($"Wardens' tallies 1/{game.Services.Catalog.Hunts.Count}");
    }

    /// <summary>The wardrobe is offered away from home too, and opens the page for choosing how the farmer looks.</summary>
    [Test]
    public void TheWardrobeIsOfferedAnywhere()
    {
        game.Stand(player, TestAt.Of("settlement", 14, 34));
        menu.Open(MenuPage.Self);
        Refresh();
        menu.Press("Customize");
        Refresh();

        menu.Page.ShouldBe(MenuPage.Wardrobe);
        sent.ShouldBeEmpty();
    }

    /// <summary>A change of look redraws the farmer.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ANewLookIsDrawn()
    {
        game.Stand(player, new Cell(5, 5), "home");
        await Settle();
        int actors = screen.All<ActorSprite>().Count();
        ActorSprite before = screen.All<ActorSprite>().Single(actor => actor.Position.DistanceTo(new Vector2(player.X * 16, (player.Y * 16) + 2)) < 1);

        player.Appearance = Appearances.Farmer(5);
        await Settle();

        screen.All<ActorSprite>().Count().ShouldBe(actors);
        screen.All<ActorSprite>().ShouldNotContain(before);
    }

    /// <summary>The pack fits tackle to the rod and takes it off again.</summary>
    [Test]
    public void ThePackFitsTackle()
    {
        player.Inventory[20] = new ItemStack { Item = "spinner", Count = 1 };
        menu.Open(MenuPage.Pack);
        Refresh();
        menu.All<SlotButton>().ElementAt(20).EmitSignal(BaseButton.SignalName.Pressed);
        Refresh();
        menu.Words().ShouldContain("On the line, fish bite sooner.");
        menu.Press("Fit to rod");
        sent.ShouldHaveSingleItem().ShouldBe(new PlayerCommand { Kind = CommandKind.Equip, Number = 20 });

        sent.Clear();
        player.Tackle = "cork_bobber";
        menu.Open(MenuPage.Self);
        Refresh();
        menu.Words().ShouldContain("On your line, the cork bobber: fish fight less.");
        menu.Press("Take off");
        sent.ShouldHaveSingleItem().ShouldBe(new PlayerCommand { Kind = CommandKind.Equip, Number = -3 });

        player.Tackle = "treasure_hook";
        Refresh();
        menu.Words().ShouldContain("sunken chests come up far more often");
    }

    /// <summary>F1 to F5 make the gestures.</summary>
    [Test]
    public void GesturesAreAskedForByKey()
    {
        foreach (Key key in (Key[])[Key.F1, Key.F2, Key.F3, Key.F4, Key.F5])
        {
            screen._UnhandledInput(new InputEventKey { Pressed = true, Keycode = key });
        }

        screen._UnhandledInput(new InputEventKey { Pressed = true, Echo = true, Keycode = Key.F1 });
        session.Sent.Where(command => command.Kind == CommandKind.Emote).Select(command => command.Number).ShouldBe([0, 1, 2, 3, 4]);

    }

    /// <summary>The emote key opens a wheel of gestures, which a click, a number or the key again settles, and which Esc puts away.</summary>
    [Test]
    public void TheEmoteWheelOffersEveryGesture()
    {
        EmoteWheel wheel = screen.All<EmoteWheel>().ShouldHaveSingleItem();
        wheel.IsOpen.ShouldBeFalse();
        Action<string> press = action => screen._UnhandledInput(new InputEventAction { Action = action, Pressed = true });

        press("emote");
        wheel.IsOpen.ShouldBeTrue();
        wheel.All<Button>().Select(button => button.Text).ShouldBe(["1 Wave", "2 Heart", "3 Laugh", "4 Look out!", "5 Dance", "6 Angel"]);

        wheel.All<Button>().Single(button => button.Text == "2 Heart").EmitSignal(BaseButton.SignalName.Pressed);
        wheel.IsOpen.ShouldBeFalse();
        session.Sent.Last().ShouldBe(new PlayerCommand { Kind = CommandKind.Emote, Number = 1 });

        press("emote");
        screen._UnhandledInput(new InputEventKey { Pressed = true, Keycode = Key.Key5 });
        wheel.IsOpen.ShouldBeFalse();
        session.Sent.Last().ShouldBe(new PlayerCommand { Kind = CommandKind.Emote, Number = 4 });

        int sentBefore = session.Sent.Count;
        press("emote");
        press("inventory");
        screen.Menu.IsOpen.ShouldBeFalse("nothing else is done while the wheel is up");
        press("menu_close");
        wheel.IsOpen.ShouldBeFalse();
        press("emote");
        press("emote");
        wheel.IsOpen.ShouldBeFalse();
        session.Sent.Count.ShouldBe(sentBefore);
    }

    /// <summary>A dancer and whoever stands close by move together until the dancer walks off.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task NeighboursJoinADance()
    {
        game.Stand(player, TestAt.Of("settlement", 14, 34));
        VillagerState rowan = game.State.Villagers["rowan"];
        (rowan.Arrived, rowan.Map, rowan.X, rowan.Y) = (true, game.Farm.Id, player.X + 1.5f, player.Y);
        await Settle();
        session.Pending.Add(new SimEvent { Kind = SimEventKind.Emote, Text = player.Id, Value = 4 });
        Tick();
        Pass(0.2f);

        screen.All<ActorSprite>().Count(actor => actor.Animation == "cheer").ShouldBe(2);

        player.Moving = true;
        Pass(0.2f);

        screen.All<ActorSprite>().Count(actor => actor.Animation == "cheer").ShouldBe(0);
    }

    /// <summary>A villager's gesture in a scene is drawn as a farmer's is, a laugh and a dance each in their own way, for a moment.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task AVillagerGesturesInAScene()
    {
        game.Stand(player, TestAt.Of("settlement", 14, 34));
        VillagerState rowan = game.State.Villagers["rowan"];
        (rowan.Arrived, rowan.Map, rowan.X, rowan.Y) = (true, game.Farm.Id, player.X + 1.5f, player.Y);
        await Settle();
        ActorSprite them = screen.All<ActorSprite>().Single(actor => actor.Position.DistanceTo(new Vector2(rowan.X * 16, (rowan.Y * 16) + 2)) < 1);

        session.Pending.Add(new SimEvent { Kind = SimEventKind.Emote, Text = "v:rowan", Value = 2 });
        Tick();

        them.Animation.ShouldBe("laugh");

        session.Pending.Add(new SimEvent { Kind = SimEventKind.Emote, Text = "v:rowan", Value = 4 });
        Tick();

        them.Animation.ShouldBe("cheer");

        Pass(5);
        them.Animation.ShouldNotBe("cheer");
    }

    /// <summary>A gesture is shown by the farmer's pose alone, for a moment, with nothing drawn over their head.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task AGestureShowsForAMoment()
    {
        game.Stand(player, TestAt.Of("settlement", 14, 34));
        await Settle();
        ActorSprite farmer = screen.All<ActorSprite>().Single(actor => actor.Position.DistanceTo(new Vector2(player.X * 16, (player.Y * 16) + 2)) < 1);
        int parts = Parts(farmer);
        session.Pending.Add(new SimEvent { Kind = SimEventKind.Emote, Text = player.Id, Value = 1 });
        Tick();

        farmer.Animation.ShouldBe("cheer");
        Parts(farmer).ShouldBe(parts);

        Pass(2);
        farmer.Animation.ShouldBe("cheer");
        Pass(1);
        farmer.Animation.ShouldNotBe("cheer");
    }

    /// <summary>What has been learned in an event goes up as a small notice for a few seconds, which then fades away.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ALessonPutsUpANoticeForAMoment()
    {
        await Settle();
        session.Pending.Add(new SimEvent { Kind = SimEventKind.Learned, Player = player.Id, Text = "Wood Recipes Learned" });
        Tick();
        screen.Words().ShouldContain("Wood Recipes Learned");

        screen.All<Hud>().Single()._Process(5);
        await TestScene.Frames(2);
        screen.Words().ShouldNotContain("Wood Recipes Learned");
    }

    /// <summary>Walking or turning to a task ends a gesture for good, so it does not start up again once they stop.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task MovingOrActingEndsAGesture()
    {
        game.Stand(player, TestAt.Of("settlement", 14, 34));
        await Settle();
        ActorSprite farmer = screen.All<ActorSprite>().Single(actor => actor.Position.DistanceTo(new Vector2(player.X * 16, (player.Y * 16) + 2)) < 1);

        foreach (Action<bool> interrupt in new Action<bool>[] { on => player.Moving = on, on => player.Act = on ? PlayerAct.Using : PlayerAct.None, on => player.Activity = on ? PlayerActivity.Swinging : PlayerActivity.Idle })
        {
            session.Pending.Add(new SimEvent { Kind = SimEventKind.Emote, Text = player.Id, Value = 0 });
            Tick();
            farmer.Animation.ShouldBe("wave");

            interrupt(true);
            Tick();
            farmer.Animation.ShouldNotBe("wave");

            interrupt(false);
            Pass(0.5f);
            farmer.Animation.ShouldNotBe("wave", "it is over, not paused");
        }
    }

    /// <summary>In a scene the talk shows whoever speaks, is out of the way while people walk and gesture, and offers gestures to answer a question.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ASceneShowsWhoSpeaksAndStepsAsideForAction()
    {
        game.Arrive("rowan", "bram");
        DialoguePanel panel = new(screens, sent.Add);
        TestScene.AddChild(panel);
        player.Conversation = new Conversation { Villager = "rowan", Staged = true, Line = "", Ticket = 1 };

        panel.Refresh(game.State, player);
        await TestScene.Frames(3);
        panel.Visible.ShouldBeFalse("nothing is said while they walk");

        player.Conversation = new Conversation { Villager = "rowan", Speaker = "bram", Staged = true, Line = "Mind the hammer.", Choices = ["Continue"], Ticket = 2 };
        panel.Refresh(game.State, player);
        await TestScene.Frames(3);
        panel.Visible.ShouldBeTrue();
        panel.Words().ShouldContain("Bram");
        panel.Words().ShouldContain("Mind the hammer.");
        panel.Shift.ShouldBe(130, "the view is held the same for every line");
        panel.Covering.ShouldBeLessThan(130, "a line with nothing to answer takes less of the screen");
        panel.All<Button>().Select(button => button.Text).ShouldNotContain(text => text.Contains("Continue", StringComparison.Ordinal));
        panel._Input(new InputEventMouseButton { Pressed = true, ButtonIndex = MouseButton.Left, Position = new Vector2(3, 3) });
        panel._Input(new InputEventMouseButton { Pressed = true, ButtonIndex = MouseButton.Left, Position = new Vector2(4, 4) });
        sent.Count(command => command.Kind == CommandKind.Reply && command.Text == "Continue").ShouldBe(1, "a click anywhere steps on, once for each line");

        player.Conversation = new Conversation { Villager = "rowan", Staged = true, Line = "Well?", Choices = ["Heart", "Laugh"], Ticket = 3 };
        panel.Refresh(game.State, player);
        await TestScene.Frames(3);
        panel.Shift.ShouldBe(130);
        panel.Press("1. Heart");
        sent.ShouldContain(command => command.Kind == CommandKind.Reply && command.Text == "Heart");

        panel.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>A neighbor who knows the player well enough offers a personal task, which then shows what is carried toward it.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ATalkOffersAPersonalTaskWhenTheyAreReady()
    {
        game.Arrive("rowan");
        player.Relationship("rowan").Level = 1;
        DialoguePanel panel = new(screens, sent.Add);
        TestScene.AddChild(panel);
        player.Conversation = new Conversation { Villager = "rowan", Line = "Hello.", Choices = [], Ticket = 1 };

        panel.Refresh(game.State, player);
        await TestScene.Frames(3);
        panel.All<Button>().Select(button => button.Text).ShouldNotContain(text => text.StartsWith("Personal task", StringComparison.Ordinal));

        player.Relationship("rowan").Points = screens.Catalog.Bonds[2].Regard;
        PersonalTask task = screens.Errands.Personal(screens.Catalog, player, "rowan")!;
        string item = screens.Catalog.Items[task.Item].Name.ToLowerInvariant();
        panel.Refresh(game.State, player);
        await TestScene.Frames(3);
        panel.Press($"Personal task: bring {task.Count} {item}");
        sent.ShouldContain(command => command.Kind == CommandKind.Personal && command.Text == "rowan");

        player.Relationship("rowan").Task = task;
        panel.Refresh(game.State, player);
        await TestScene.Frames(3);
        panel.All<Button>().Select(button => button.Text).ShouldContain($"Bring {task.Count} {item}: 0/{task.Count}");

        panel.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>A task is not handed over in a talk: once it is complete the talk has a button named for it, which tells the villager to hold its event.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ATalkOffersAFinishedTask()
    {
        game.Arrive("rowan");
        TaskInfo favor = screens.Catalog.Task("rowan_bridge")!;
        game.World.Tasks.Remove(favor.Id);
        game.World.Ready.Remove(favor.Id);

        DialoguePanel panel = new(screens, sent.Add);
        TestScene.AddChild(panel);
        player.Conversation = new Conversation { Villager = "rowan", Line = "Hello.", Choices = [], Ticket = 1 };

        panel.Refresh(game.State, player);
        await TestScene.Frames(3);
        panel.Buttons(favor.Title).ShouldBeEmpty();
        panel.Buttons($"Favor: {favor.Title}").ShouldBeEmpty();

        game.World.Ready.Add(favor.Id);
        panel.Refresh(game.State, player);
        await TestScene.Frames(3);
        panel.Press(favor.Title);
        sent.ShouldContain(command => command.Kind == CommandKind.Tell && command.Text == favor.Id);

        panel.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>The longest talk, with every button, stays on a small screen.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ALongTalkStaysOnScreen()
    {
        VillagerInfo info = screens.Catalog.Villagers.First(villager => villager.Stock.Count > 0 && screens.Catalog.Errands.Any(errand => errand.Villager == villager.Id));
        game.Arrive(info.Id);
        player.Relationship(info.Id).Points = 2500;
        player.Relationship(info.Id).Level = 5;
        SubViewport small = new() { Size = new Vector2I(480, 270) };
        TestScene.AddChild(small);
        DialoguePanel panel = new(screens, sent.Add);
        small.AddChild(panel);
        player.Conversation = new Conversation { Villager = info.Id, Line = Wordy(400), Choices = [Wordy(80), Wordy(80), Wordy(80)], Ticket = 1 };

        panel.Refresh(game.State, player);
        await TestScene.Frames(8);

        PanelContainer box = panel.All<PanelContainer>().First();
        box.GetGlobalRect().Position.Y.ShouldBeGreaterThanOrEqualTo(0);
        box.GetGlobalRect().End.Y.ShouldBeLessThanOrEqualTo(270);
        panel.Buttons("Browse wares").ShouldHaveSingleItem();
        panel.All<Button>().Count(button => button.Text.StartsWith("Errand: ", StringComparison.Ordinal)).ShouldBe(1);
        panel.All<Button>().Single(button => button.ThemeTypeVariation == "Close").GetGlobalRect().End.X.ShouldBeLessThanOrEqualTo(480);

        small.QueueFree();
        await TestScene.Frames();
    }

    private string Wordy(int length)
        => string.Concat(Enumerable.Repeat("some words ", (length / 11) + 1))[..length];

    private int Parts(ActorSprite actor)
        => actor.All<Sprite2D>().Count(sprite => sprite.Visible && sprite.Texture is not null);

    private void Refresh()
        => menu.Refresh(game.State, player, "A test status.");

    private void Tick()
        => screen._Process(0.05);

    private void Pass(float seconds)
    {
        for (float left = seconds; left > 0.001f; left -= 0.05f)
        {
            Tick();
        }
    }

    private async Task Settle()
    {
        Tick();
        await TestScene.Frames(3);
        Tick();
    }

    private int Sprites()
        => screen.All<Sprite2D>().Count(sprite => sprite is not Effect && sprite.IsVisibleInTree() && sprite.GetParent().Name != "Wildlife" && sprite.Name != "WildShadow");
}
