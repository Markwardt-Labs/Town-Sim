namespace Markwardt.TownSim;

/// <summary>Smoke tests of the newer parts of the screens: calendar, rings, achievements, keys, pictures and the title.</summary>
internal sealed class NewScreensTests(Node testScene) : TestClass(testScene)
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

    /// <summary>The calendar lists the festivals ahead and the birthdays of those who live here.</summary>
    [Test]
    public void TheCalendarLooksAhead()
    {
        VillagerInfo rowan = game.Services.Catalog.Villager("rowan")!;
        game.Arrive("rowan");
        game.World.Day = ((int)rowan.BirthSeason * 28) + rowan.BirthDay;

        menu.Open(MenuPage.Calendar);
        Refresh();

        string words = menu.Words();
        words.ShouldContain("Today: Rowan's birthday");
        words.ShouldContain($"the {rowan.BirthSeason.Festival}");
        words.ShouldNotContain("Marigold's birthday");

        game.World.Day = 13;
        Refresh();
        menu.Words().ShouldContain("Tomorrow: the Blossom Dance");

        game.World.Day = 14;
        Refresh();
        menu.Words().ShouldContain("Today: the Blossom Dance");
    }

    /// <summary>The pack offers to wear a picked ring and to take off the one worn.</summary>
    [Test]
    public void ThePackWearsRings()
    {
        player.Inventory[20] = new ItemStack { Item = "ruby_ring", Count = 1 };
        menu.Open(MenuPage.Pack);
        Refresh();
        menu.Buttons("Take Off").ShouldBeEmpty();

        menu.All<SlotButton>().ElementAt(20).EmitSignal(BaseButton.SignalName.Pressed);
        Refresh();
        menu.Words().ShouldContain("Worn, your weapons hit harder.");
        menu.Press("Wear");

        sent.ShouldContain(command => command.Kind == CommandKind.Equip && command.Number == 20);

        player.Ring = "emerald_ring";
        menu.Open(MenuPage.Self);
        Refresh();
        menu.Words().ShouldContain("Wearing the emerald ring: you walk faster.");
        menu.Press("Take Off");
        sent.ShouldContain(command => command.Kind == CommandKind.Equip && command.Number == -1);
    }

    /// <summary>The journal counts achievements and marks those reached.</summary>
    [Test]
    public void TheJournalShowsAchievements()
    {
        game.World.Count("harvest", 20);
        menu.Open(MenuPage.Journal);
        Refresh();
        menu.Words().ShouldNotContain("Achievements");
        menu.Words().ShouldNotContain("Green Thumb");

        game.World.Count("harvest", 40);
        game.World.Achievements.Add("harvest");
        Refresh();

        menu.Words().ShouldContain("Achievements 1");
        menu.Words().ShouldContain("* Green Thumb: Harvest 50 crops");
        menu.Words().ShouldNotContain("(60/500, 2000g)");
    }

    /// <summary>K opens the calendar and shuts it again, and H asks for the horse only with the menu shut.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheNewKeysWork()
    {
        InputMap.EventIsAction(new InputEventKey { PhysicalKeycode = Key.K, Pressed = true }, "calendar").ShouldBeTrue();
        InputMap.EventIsAction(new InputEventKey { PhysicalKeycode = Key.H, Pressed = true }, "mount").ShouldBeTrue();
        FakeSession session = new() { State = game.State, PlayerId = player.Id, IsHost = true };
        GameScreen screen = new(screens, session, false);
        TestScene.AddChild(screen);
        screen.SetProcess(false);
        await TestScene.Frames();
        screen._Process(0.05);
        session.Sent.Clear();

        screen._UnhandledInput(new InputEventAction { Action = "mount", Pressed = true });
        session.Sent.ShouldHaveSingleItem().Kind.ShouldBe(CommandKind.Mount);

        screen._UnhandledInput(new InputEventAction { Action = "calendar", Pressed = true });
        screen.Menu.IsOpen.ShouldBeTrue();
        screen.Menu.Page.ShouldBe(MenuPage.Calendar);
        session.Sent.Clear();
        screen._UnhandledInput(new InputEventAction { Action = "mount", Pressed = true });
        session.Sent.ShouldBeEmpty();
        screen._UnhandledInput(new InputEventAction { Action = "calendar", Pressed = true });
        screen.Menu.IsOpen.ShouldBeFalse();

        screen.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>Riders, the waiting horse, lit bombs, the greenhouse and the deep floors are all drawn.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheNewThingsAreDrawn()
    {
        FakeSession session = new() { State = game.State, PlayerId = player.Id, IsHost = true };
        GameScreen screen = new(screens, session, false);
        TestScene.AddChild(screen);
        screen.SetProcess(false);
        await TestScene.Frames();
        game.World.Projects.Add("stable");
        game.Farm.Buildings.Add(new BuildingState { Id = "stable", Sprite = "stable", X = TestAt.Of("settlement", 2, 36).X, Y = TestAt.Of("settlement", 2, 36).Y, Width = 4, Height = 3 });
        game.Stand(player, TestAt.Of("settlement", 20, 44));
        screen._Process(0.05);
        int waiting = Sheets(screen);

        player.Mounted = true;
        screen._Process(0.05);
        await TestScene.Frames();
        Sheets(screen).ShouldBe(waiting, "the horse left the stable and went under the rider");

        player.Mounted = false;
        game.State.Bombs.Add(new BombState { Id = 800, Map = game.Farm.Id, X = 21, Y = 44, Fuse = 5, Owner = player.Id });
        screen._Process(0.05);
        await TestScene.Frames();
        Sheets(screen).ShouldBe(waiting + 1);
        game.State.Bombs.Clear();
        screen._Process(0.05);
        await TestScene.Frames();
        Sheets(screen).ShouldBe(waiting);

        game.Farm.Buildings.Add(new BuildingState { Id = "greenhouse", Sprite = "greenhouse", X = 2, Y = 28, Width = 5, Height = 3 });

        foreach (string map in (string[])["greenhouse", "mine11"])
        {
            game.Services.Actions.Travel(game.Context, player, map, null);
            session.MapRevision++;
            screen._Process(0.05);
            await TestScene.Frames();
            screen.All<WorldView>().Single().Map.ShouldBe(map);
        }

        screen.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>The sheet holds the pictures the newer features ask for by name.</summary>
    [Test]
    public void TheNewPicturesExist()
    {
        string[] names = ["horse", "bomb", "fx_blast", "greenhouse", "stable", "icon_festival", "icon_birthday", "deep_floor0", "deep_floor1", "deep_wall",
            "enemy_ember", "enemy_shade", "enemy_wyrm", "lamp_post", "crab_pot", "seed_maker", "kiln", "sawmill", "fish_smoker", "tapper"];

        names.Where(name => !screens.Art.Has(name)).ShouldBeEmpty();
    }

    /// <summary>Every page of the title screen fits the game's window, with many campaigns, the local model and a long error.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheTitleScreenFits()
    {
        string problem = string.Join(' ', Enumerable.Repeat("The game could not be started because the port is already in use.", 8));
        string[] saves = [.. Enumerable.Range(1, 9).Select(number => "A very long campaign name " + number)];

        foreach (TitlePage page in Enum.GetValues<TitlePage>())
        {
            MainMenu title = new(screens, saves, new Settings { Ai = new AiSettings { Provider = AiProvider.Local } }, "Fernhollow", problem, page);
            SubViewport window = new() { Size = new Vector2I(480, 270) };
            TestScene.AddChild(window);
            window.AddChild(title);
            await TestScene.Frames(3);

            Control panel = title.All<PanelContainer>().First();
            Control content = panel.GetParent<Control>().GetParent<Control>();
            new Rect2(0, 0, 480, 270).Encloses(content.GetGlobalRect()).ShouldBeTrue($"{page}: {content.GetGlobalRect()}");

            window.QueueFree();
            await TestScene.Frames();
        }
    }

    /// <summary>The name stays where the first page shows it, whether the page under it is shorter or taller, with a campaign to continue and without.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheNameStaysPutFromPageToPage()
    {
        foreach (string[] saves in (string[][])[["old"], []])
        {
            MainMenu title = new(screens, saves, new Settings(), "Fernhollow");
            SubViewport window = new() { Size = new Vector2I(480, 270) };
            TestScene.AddChild(window);
            window.AddChild(title);
            await TestScene.Frames(3);

            float Name()
                => title.All<Label>().Single(label => label.Text == "Fernhollow" && label.IsVisibleInTree()).GetGlobalRect().Position.Y;

            float home = Name();

            foreach (TitlePage page in (TitlePage[])[TitlePage.Start, TitlePage.Load, TitlePage.Join, TitlePage.Settings, TitlePage.Home])
            {
                title.Open(page);
                await TestScene.Frames(3);
                Name().ShouldBe(home, 0.6f, $"{page} with {saves.Length} campaigns");
            }

            window.QueueFree();
            await TestScene.Frames();
        }
    }

    /// <summary>A gamepad walks the title screen's buttons and presses them with A.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task AGamepadWorksTheTitleScreen()
    {
        List<string> resumed = [];
        List<Settings> joined = [];
        List<Settings> kept = [];
        MainMenu title = new(screens, ["old"], new Settings(), "Fernhollow") { Resuming = (save, _) => resumed.Add(save), Joining = (_, chosen) => joined.Add(chosen), Kept = chosen => { kept.Add(chosen); return ""; } };
        TestScene.AddChild(title);
        await TestScene.Frames();
        title.All<BaseButton>().ShouldAllBe(button => button.FocusMode == Control.FocusModeEnum.None);

        title._Input(new InputEventJoypadMotion { AxisValue = 0.9f });
        BaseButton focused = title.GetViewport().GuiGetFocusOwner().ShouldBeAssignableTo<BaseButton>().ShouldNotBeNull();
        title.IsAncestorOf(focused).ShouldBeTrue();

        title.Buttons("Continue")[0].GrabFocus();
        title._Input(Pad());
        resumed.ShouldBe(["old"]);

        title.Buttons("Settings")[0].GrabFocus();
        title._Input(Pad());
        CheckBox music = title.All<CheckBox>().Single(box => box.Text == "Music");
        music.GrabFocus();
        title._Input(Pad());
        music.ButtonPressed.ShouldBeFalse();
        title._Input(new InputEventJoypadButton { ButtonIndex = JoyButton.B, Pressed = true });
        title.Page.ShouldBe(TitlePage.Home);
        kept.ShouldHaveSingleItem().Music.ShouldBeFalse();

        title.Buttons("Join")[0].GrabFocus();
        title._Input(Pad());
        title.Buttons("Join")[0].GrabFocus();
        title._Input(Pad());
        joined.ShouldHaveSingleItem().Music.ShouldBeFalse();

        title._Input(new InputEventMouseButton { Pressed = true, ButtonIndex = MouseButton.Left });
        title.All<BaseButton>().ShouldAllBe(button => button.FocusMode == Control.FocusModeEnum.None);

        title.QueueFree();
        await TestScene.Frames();
    }

    private InputEventJoypadButton Pad()
        => new() { ButtonIndex = JoyButton.A, Pressed = true };

    // The sprites cut out of the sheet by region: the horse that waits and the bombs among them.
    private int Sheets(GameScreen screen)
        => screen.All<Sprite2D>().Count(sprite => sprite.RegionEnabled && sprite.IsVisibleInTree() && sprite.GetParent().Name != "Wildlife");

    private void Refresh()
        => menu.Refresh(game.State, player, "A test status.");
}
