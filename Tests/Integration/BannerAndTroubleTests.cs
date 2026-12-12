namespace Markwardt.TownSim;

/// <summary>Tests of where the banner sits and of what the title screen says after a failed save.</summary>
internal sealed class BannerAndTroubleTests(Node testScene) : TestClass(testScene)
{
    private ScreenServices screens = null!;

    /// <summary>Loads the art.</summary>
    /// <returns>A task for the loading.</returns>
    [SetupAll]
    public async Task Load()
        => screens = await TestScreens.Load();

    /// <summary>The banner lies along the top, clear of the player, and stops short of the calendar however wide it grows.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheBannerKeepsToTheTopAndClearOfTheCalendar()
    {
        TestGame game = new();
        PlayerState player = game.Player;
        FakeSession session = new() { State = game.State, PlayerId = player.Id, IsHost = true };
        GameScreen screen = new(screens, session, false);
        TestScene.AddChild(screen);
        screen.SetProcess(false);
        await TestScene.Frames();
        game.World.Festival = "The Grand Festival of Lanterns";
        player.Buff = BuffKind.Speed;
        player.BuffUntil = game.State.Minutes + 120;
        string news = "The Anglers' Cup is on today: land the best catch today and win the prize!";
        session.Pending.Add(new SimEvent { Kind = SimEventKind.Announce, Text = news });
        screen._Process(0.05);
        await TestScene.Frames(5);

        Hud hud = screen.All<Hud>().Single();
        Label banner = hud.GetChildren().OfType<Label>().Single(label => label.Text == news);
        PanelContainer corner = hud.GetChildren().OfType<PanelContainer>().Single(panel => panel.All<Label>().Any(label => label.Text.Contains("500g")));

        corner.Words().ShouldContain("Speed until");
        banner.Visible.ShouldBeTrue();
        banner.GetGlobalRect().End.Y.ShouldBeLessThan(hud.Size.Y / 4);
        banner.GetGlobalRect().End.X.ShouldBeLessThanOrEqualTo(corner.GetGlobalRect().Position.X);
        banner.GetGlobalRect().Position.X.ShouldBeGreaterThanOrEqualTo(0f);
        screen.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>News raises the banner, while a new day or part of the day, which the calendar shows, is only noted with the short messages.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task OnlyNewsRaisesTheBanner()
    {
        TestGame game = new();
        FakeSession session = new() { State = game.State, PlayerId = game.Player.Id, IsHost = true };
        GameScreen screen = new(screens, session, false);
        TestScene.AddChild(screen);
        screen.SetProcess(false);
        await TestScene.Frames();
        session.Pending.Add(new SimEvent { Kind = SimEventKind.DayStarted, Text = "Day 2 of Spring" });
        session.Pending.Add(new SimEvent { Kind = SimEventKind.PhaseChanged, Text = "Afternoon" });
        screen._Process(0.05);
        await TestScene.Frames();
        Hud hud = screen.All<Hud>().Single();
        VBoxContainer messages = hud.GetChildren().OfType<VBoxContainer>().Single();

        messages.Words().ShouldContain("Day 2 of Spring");
        messages.Words().ShouldContain("Afternoon");
        hud.GetChildren().OfType<Label>().ShouldNotContain(label => label.Visible && (label.Text == "Day 2 of Spring" || label.Text == "Afternoon"));
        screen.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>The goals step aside while the banner shows, and a race's clock stays clear of messages.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheBannerAndTheClockKeepClear()
    {
        TestGame game = new();
        PlayerState player = game.Player;
        FakeSession session = new() { State = game.State, PlayerId = player.Id, IsHost = true };
        GameScreen screen = new(screens, session, false);
        TestScene.AddChild(screen);
        screen.SetProcess(false);
        await TestScene.Frames();
        player.Dash = new DashState { Course = "none", Map = "settlement", Flags = [new Cell(20, 30), new Cell(30, 30)], Mounted = false, Gold = 12 };
        session.Pending.Add(new SimEvent { Kind = SimEventKind.Announce, Text = "The Anglers' Cup is on today: land the best catch today!" });
        screen._Process(0.05);
        await TestScene.Frames(5);
        screen.All<Hud>().Single()._Process(0.05);
        await TestScene.Frames();

        Label[] labels = [.. screen.All<Hud>().Single().GetChildren().OfType<Label>()];
        Label banner = labels.Single(label => label.Text.StartsWith("The Anglers", StringComparison.Ordinal));
        Label clock = labels.Single(label => label.Text.StartsWith("Flag", StringComparison.Ordinal));
        VBoxContainer messages = screen.All<Hud>().Single().GetChildren().OfType<VBoxContainer>().Single();

        banner.Visible.ShouldBeTrue();
        screen.All<Hud>().Single().GoalsShown.ShouldBeFalse();
        (messages.Position.Y + messages.Size.Y).ShouldBeLessThanOrEqualTo(clock.Position.Y);

        screen.All<Hud>().Single().OpenChat();
        screen._Process(0.05);
        await TestScene.Frames();
        LineEdit chat = screen.All<Hud>().Single().GetChildren().OfType<LineEdit>().Single();
        chat.GetRect().Intersects(clock.GetRect()).ShouldBeFalse();
        screen.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>The goals sit on a board under a header, stay clear of the calendar, and are put away while a menu covers them.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheGoalsSitOnABoardThatMenusCover()
    {
        TestGame game = new();
        Hud hud = new(screens, _ => { });
        TestScene.AddChild(hud);
        await TestScene.Frames();
        hud.Refresh(game.State, game.Player, "");
        hud._Process(0.05);
        await TestScene.Frames();

        hud.GoalsShown.ShouldBeTrue();
        Label goals = hud.All<Label>().Single(label => label.Text.StartsWith('-'));
        Control board = goals.GetParent().GetParent<Control>();
        hud.All<Label>().Select(label => label.Text).ShouldContain("Goals");
        PanelContainer corner = hud.GetChildren().OfType<PanelContainer>().First(panel => panel != board);
        (board.Position.X + board.Size.X).ShouldBeLessThan(corner.Position.X);

        hud.Covered = true;
        hud._Process(0.05);
        hud.GoalsShown.ShouldBeFalse();
        hud.Covered = false;
        hud._Process(0.05);
        hud.GoalsShown.ShouldBeTrue();
        hud.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>Walking through a door puts the goals away or brings them back at once, not at the next time they are read.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheGoalsFollowTheDoorAtOnce()
    {
        TestGame game = new();
        Hud hud = new(screens, _ => { });
        TestScene.AddChild(hud);
        await TestScene.Frames();
        hud.Refresh(game.State, game.Player, "");
        hud._Process(0.05);
        hud.GoalsShown.ShouldBeTrue();

        game.Stand(game.Player, new Cell(9, 11), "tavern_room");
        hud.Refresh(game.State, game.Player, "");
        hud._Process(0.05);
        hud.GoalsShown.ShouldBeFalse();

        game.Stand(game.Player, new Cell(24, 20));
        hud.Refresh(game.State, game.Player, "");
        hud._Process(0.05);
        hud.GoalsShown.ShouldBeTrue();
        hud.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>Leaving a game whose save failed says so on the title screen.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheMainSceneShowsAFailedSave()
    {
        Mock<IGameLauncher> launcher = new Mock<IGameLauncher>();
        Mock<ISaveStore> saves = new Mock<ISaveStore>();
        Mock<ISettingsStore> preferences = new Mock<ISettingsStore>();
        preferences.Setup(store => store.Load()).Returns(new Settings());
        saves.Setup(store => store.List()).Returns([]);
        launcher.Setup(starter => starter.FreshName()).Returns("fresh");
        FakeSession joined = new() { Trouble = "The game could not be saved." };
        launcher.Setup(starter => starter.Join("host", The<Settings>.IsAnyValue, The<Newcomer?>.IsAnyValue)).Returns((joined, ""));
        Main main = new()
        {
            Art = screens.Art,
            Characters = screens.Characters,
            Catalog = screens.Catalog,
            Ui = screens.Ui,
            Sounds = screens.Sounds,
            Economy = screens.Economy,
            Settlement = screens.Settlement,
            Ranch = screens.Ranch,
            Pets = screens.Pets,
            Merchant = screens.Merchant,
            Alchemy = screens.Alchemy,
            Hutch = screens.Hutch,
            Displays = screens.Displays,
            Supper = screens.Supper,
            Shrine = screens.Shrine,
            Errands = screens.Errands,
            Neighbors = screens.Neighbors,
            Launcher = launcher.Object,
            Saves = saves.Object,
            Preferences = preferences.Object,
        };
        TestScene.AddChild(main);
        await TestScene.Frames();
        typeof(Main).GetMethod("Start", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(main, [(string[])["--join=host"]]);
        await TestScene.Frames();

        joined.Failure = "The connection to the host was lost.";
        await TestScene.Frames(5);

        main.All<GameScreen>().ShouldBeEmpty();
        main.Words().ShouldContain("The game could not be saved.");
        main.Words().ShouldNotContain("The connection to the host was lost.");
        main.QueueFree();
        await TestScene.Frames();
    }
}
