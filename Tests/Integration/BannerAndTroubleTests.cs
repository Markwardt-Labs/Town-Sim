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

    /// <summary>The banner keeps below the calendar panel, however tall it grows.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheBannerKeepsBelowATallCalendar()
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
        session.Pending.Add(new SimEvent { Kind = SimEventKind.Announce, Text = "Big news!" });
        screen._Process(0.05);
        await TestScene.Frames(5);

        Hud hud = screen.All<Hud>().Single();
        Label banner = hud.GetChildren().OfType<Label>().Single(label => label.Text == "Big news!");
        PanelContainer corner = hud.GetChildren().OfType<PanelContainer>().Single(panel => panel.All<Label>().Any(label => label.Text.Contains("500g")));

        corner.Words().ShouldContain("Speed until");
        (corner.Position.Y + corner.Size.Y).ShouldBeGreaterThan(44f, "the panel is tall enough to matter");
        banner.Visible.ShouldBeTrue();
        banner.Position.Y.ShouldBeGreaterThanOrEqualTo(corner.Position.Y + corner.Size.Y);
        screen.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>The banner keeps below the goals when their words take many lines, and a race's clock stays clear of messages.</summary>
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
        screen.All<Label>().Single(label => label.Text.StartsWith('-')).Text = string.Join('\n', Enumerable.Repeat("- A goal with words enough to be wrapped on to a second line.", 3));
        await TestScene.Frames(5);
        screen.All<Hud>().Single()._Process(0.05);
        await TestScene.Frames();

        Label[] labels = [.. screen.All<Hud>().Single().GetChildren().OfType<Label>()];
        Label goals = labels.Single(label => label.Text.StartsWith('-'));
        Label banner = labels.Single(label => label.Text.StartsWith("The Anglers", StringComparison.Ordinal));
        Label clock = labels.Single(label => label.Text.StartsWith("Flag", StringComparison.Ordinal));
        VBoxContainer messages = screen.All<Hud>().Single().GetChildren().OfType<VBoxContainer>().Single();

        goals.Size.Y.ShouldBeGreaterThan(60f, "the goals are long enough to matter");
        banner.Position.Y.ShouldBeGreaterThanOrEqualTo(goals.Position.Y + goals.GetMinimumSize().Y);
        (messages.Position.Y + messages.Size.Y).ShouldBeLessThanOrEqualTo(clock.Position.Y);
        screen.QueueFree();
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
        FakeSession joined = new() { Trouble = "The game could not be saved." };
        launcher.Setup(starter => starter.Join("host", The<Settings>.IsAnyValue)).Returns((joined, ""));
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
