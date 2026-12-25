namespace Markwardt.TownSim;

/// <summary>Smoke tests of the title screen, the main scene and the composition of services.</summary>
internal sealed class MainTests(Node testScene) : TestClass(testScene)
{
    private ScreenServices screens = null!;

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
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>The title screen offers to continue the latest campaign, and each page passes on what was chosen.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheTitleScreenPassesOnChoices()
    {
        List<string> resumed = [];
        List<string> founded = [];
        List<string> passwords = [];
        List<Settings> joined = [];
        List<Settings> kept = [];
        MainMenu menu = new(screens, ["a", "b", "c", "d"], new Settings(), "Fernhollow", "Port in use.")
        {
            Resuming = (save, _) => resumed.Add(save),
            Founding = (name, _) => founded.Add(name),
            Joining = (secret, chosen) =>
            {
                passwords.Add(secret);
                joined.Add(chosen);
            },
            Kept = chosen =>
            {
                kept.Add(chosen);
                return "";
            },
        };
        TestScene.AddChild(menu);
        await TestScene.Frames();

        menu.Words().ShouldContain("Fernhollow");
        menu.Words().ShouldContain("Port in use.");
        menu.All<Button>().Select(button => button.Text).ShouldBe(["Continue", "Start", "Load", "Join", "Settings", "Quit"]);
        menu.Press("Continue");
        resumed.ShouldBe(["a"]);

        menu.Press("Load");
        menu.Words().ShouldNotContain("Port in use.");
        menu.Press("c");
        resumed.ShouldBe(["a", "c"]);
        menu.Press("Back");
        menu.Page.ShouldBe(TitlePage.Home);

        menu.Press("Start");
        LineEdit name = menu.All<LineEdit>().ShouldHaveSingleItem();
        name.Text.ShouldBe("Fernhollow");
        name.Text = " . ";
        menu.Press("Next");
        menu.Words().ShouldContain("A campaign needs a name.");
        name.Text = "B";
        menu.Press("Next");
        menu.Words().ShouldContain("There is already a campaign of that name.");
        founded.ShouldBeEmpty();
        name.Text = " My/New: Farm. ";
        menu.Press("Next");
        founded.ShouldBe(["MyNew Farm"]);
        menu.Press("Back");

        menu.Press("Join");
        menu.All<LineEdit>().First().Text = " 10.0.0.2 ";
        menu.All<LineEdit>().Last().Text = "kettle";
        menu.Press("Join");
        joined.ShouldHaveSingleItem().Address.ShouldBe("10.0.0.2");
        passwords.ShouldBe(["kettle"]);
        menu.Press("Back");
        kept.ShouldBeEmpty();

        menu.Press("Settings");
        menu.All<CheckBox>().Single(box => box.Text == "Music").ButtonPressed = false;
        List<AiProvider> seen = [];

        for (int turn = 0; turn < 4; turn++)
        {
            Button storyteller = menu.All<Button>().Single(button => button.Text.StartsWith("AI Storyteller", StringComparison.Ordinal));
            storyteller.EmitSignal(BaseButton.SignalName.Pressed);
            seen.Add(menu.Chosen().Ai.Provider);
        }

        seen.Distinct().Count().ShouldBe(4);
        menu.Press("Back");
        kept.ShouldHaveSingleItem().Music.ShouldBeFalse();
        kept[0].Address.ShouldBe("10.0.0.2");
        menu.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>With no campaign there is nothing to continue or load.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ContinueWaitsForACampaign()
    {
        MainMenu menu = new(screens, [], new Settings(), "Fernhollow");
        TestScene.AddChild(menu);
        await TestScene.Frames();

        menu.Buttons("Continue").ShouldBeEmpty();
        menu.Press("Load");

        menu.Words().ShouldContain("No campaigns yet.");
        menu.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>The command line starts games, failures return to the title, and leaving a game closes it.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheMainSceneStartsAndEndsGames()
    {
        Settings seeded = new() { Address = "127.0.0.1" };
        Mock<IGameLauncher> launcher = new Mock<IGameLauncher>();
        Mock<ISaveStore> saves = new Mock<ISaveStore>();
        Mock<ISettingsStore> preferences = new Mock<ISettingsStore>();
        preferences.Setup(store => store.Load()).Returns(seeded);
        saves.Setup(store => store.List()).Returns(["old"]);
        FakeSession joined = new();
        launcher.Setup(starter => starter.Join("host", The<string>.IsAnyValue, The<Settings>.IsAnyValue, The<Newcomer?>.IsAnyValue)).Returns((joined, ""));
        launcher.Setup(starter => starter.Join("127.0.0.1", The<string>.IsAnyValue, The<Settings>.IsAnyValue, The<Newcomer?>.IsAnyValue)).Returns((null, "No answer."));
        launcher.Setup(starter => starter.Host(The<string>.IsAnyValue, The<bool>.IsAnyValue, The<Settings>.IsAnyValue, The<Newcomer?>.IsAnyValue)).Returns((null, "Port in use."));
        launcher.Setup(starter => starter.Knows(The<string>.IsAnyValue, The<Settings>.IsAnyValue)).Returns(true);
        launcher.Setup(starter => starter.FreshName()).Returns("fresh");
        Main main = Scene(launcher.Object, saves.Object, preferences.Object);
        TestScene.AddChild(main);
        await TestScene.Frames();

        Settings offline = seeded with { Ai = new AiSettings { Provider = AiProvider.Off } };
        Start(main, "--new", "--name=Zed", "--ai=off");
        main.Words().ShouldContain("Port in use.");
        launcher.Assert(starter => starter.Host("fresh", true, offline, new Newcomer { Name = "Zed" }), Invoked.Once);
        Start(main, "--continue=old");
        launcher.Assert(starter => starter.Host("old", false, seeded, null), Invoked.Once);
        main.All<MainMenu>().Single().Page.ShouldBe(TitlePage.Load);

        Start(main);
        await TestScene.Frames();
        main.All<MainMenu>().Single().Press("Join");
        main.All<MainMenu>().Single().Press("Join");
        await TestScene.Frames();
        main.Words().ShouldContain("No answer.");
        main.All<MainMenu>().Single().Page.ShouldBe(TitlePage.Join);
        preferences.Assert(store => store.Save(seeded), Invoked.Once);
        main.All<MainMenu>().Single().Press("Back");
        main.All<MainMenu>().Single().Press("Continue");
        launcher.Assert(starter => starter.Host("old", false, seeded, null), Invoked.Exactly(2));

        Start(main, "--join=host");
        await TestScene.Frames();
        GameScreen game = main.All<GameScreen>().Single();
        joined.Failure = "The connection to the host was lost.";
        await TestScene.Frames(5);

        joined.Disposed.ShouldBeTrue();
        main.All<GameScreen>().ShouldBeEmpty();
        main.Words().ShouldContain("The connection to the host was lost.");
        main.All<MainMenu>().Single().Page.ShouldBe(TitlePage.Join);
        main.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>A new campaign is named, then its character is made, and only then is it started.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ANewCampaignIsNamedAndGivenACharacter()
    {
        Mock<IGameLauncher> launcher = new Mock<IGameLauncher>();
        Mock<ISaveStore> saves = new Mock<ISaveStore>();
        Mock<ISettingsStore> preferences = new Mock<ISettingsStore>();
        preferences.Setup(store => store.Load()).Returns(new Settings());
        saves.Setup(store => store.List()).Returns([]);
        launcher.Setup(starter => starter.Host(The<string>.IsAnyValue, The<bool>.IsAnyValue, The<Settings>.IsAnyValue, The<Newcomer?>.IsAnyValue)).Returns((null, "Port in use."));
        launcher.Setup(starter => starter.FreshName()).Returns("fresh");
        Main main = Scene(launcher.Object, saves.Object, preferences.Object);
        TestScene.AddChild(main);
        await TestScene.Frames();
        Start(main);
        await TestScene.Frames();

        main.All<MainMenu>().Single().Press("Start");
        main.All<MainMenu>().Single().All<LineEdit>().Single().Text = "Hollow Acre";
        main.All<MainMenu>().Single().Press("Next");
        await TestScene.Frames();

        CharacterCreator creator = main.All<CharacterCreator>().ShouldHaveSingleItem();
        main.All<MainMenu>().ShouldBeEmpty();
        creator.Press("Back");
        await TestScene.Frames();
        MainMenu title = main.All<MainMenu>().ShouldHaveSingleItem();
        title.Page.ShouldBe(TitlePage.Start);
        title.All<LineEdit>().Single().Text.ShouldBe("Hollow Acre");
        launcher.Assert(starter => starter.Host(The<string>.IsAnyValue, The<bool>.IsAnyValue, The<Settings>.IsAnyValue, The<Newcomer?>.IsAnyValue), Invoked.Never);

        title.Press("Next");
        await TestScene.Frames();
        creator = main.All<CharacterCreator>().ShouldHaveSingleItem();
        creator.All<LineEdit>().Single().Text = "Pip";
        creator.Editor.Update(Attires.Dressed(Appearances.Farmer(6)));
        creator.Press("Done");
        await TestScene.Frames();

        launcher.Assert(starter => starter.Host("Hollow Acre", true, new Settings(), new Newcomer { Name = "Pip", Look = Appearances.Farmer(6) }), Invoked.Once);
        main.Words().ShouldContain("Port in use.");
        main.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>A campaign with no character for this machine has one made before it is taken up.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ACampaignFromElsewhereAsksForACharacter()
    {
        Mock<IGameLauncher> launcher = new Mock<IGameLauncher>();
        Mock<ISaveStore> saves = new Mock<ISaveStore>();
        Mock<ISettingsStore> preferences = new Mock<ISettingsStore>();
        preferences.Setup(store => store.Load()).Returns(new Settings());
        saves.Setup(store => store.List()).Returns(["brought"]);
        launcher.Setup(starter => starter.Host(The<string>.IsAnyValue, The<bool>.IsAnyValue, The<Settings>.IsAnyValue, The<Newcomer?>.IsAnyValue)).Returns((null, "Port in use."));
        launcher.Setup(starter => starter.Knows(The<string>.IsAnyValue, The<Settings>.IsAnyValue)).Returns(false);
        launcher.Setup(starter => starter.FreshName()).Returns("fresh");
        Main main = Scene(launcher.Object, saves.Object, preferences.Object);
        TestScene.AddChild(main);
        await TestScene.Frames();
        Start(main);
        await TestScene.Frames();

        main.All<MainMenu>().Single().Press("Load");
        main.All<MainMenu>().Single().Press("brought");
        await TestScene.Frames();
        main.All<CharacterCreator>().ShouldHaveSingleItem().Press("Back");
        await TestScene.Frames();
        main.All<MainMenu>().Single().Page.ShouldBe(TitlePage.Load);

        main.All<MainMenu>().Single().Press("brought");
        await TestScene.Frames();
        CharacterCreator creator = main.All<CharacterCreator>().ShouldHaveSingleItem();
        creator.Editor.Update(Attires.Dressed(Appearances.Farmer(3)));
        creator.Press("Done");
        await TestScene.Frames();

        launcher.Assert(starter => starter.Host("brought", false, new Settings(), new Newcomer { Name = "Farmer", Look = Appearances.Farmer(3) }), Invoked.Once);
        main.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>A game joined for the first time has a character made while the connection waits.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task AJoinedCampaignAsksForACharacter()
    {
        Mock<IGameLauncher> launcher = new Mock<IGameLauncher>();
        Mock<ISaveStore> saves = new Mock<ISaveStore>();
        Mock<ISettingsStore> preferences = new Mock<ISettingsStore>();
        preferences.Setup(store => store.Load()).Returns(new Settings());
        saves.Setup(store => store.List()).Returns([]);
        FakeSession joined = new() { NeedsCharacter = true };
        launcher.Setup(starter => starter.Join("host", The<string>.IsAnyValue, The<Settings>.IsAnyValue, The<Newcomer?>.IsAnyValue)).Returns((joined, ""));
        launcher.Setup(starter => starter.FreshName()).Returns("fresh");
        Main main = Scene(launcher.Object, saves.Object, preferences.Object);
        TestScene.AddChild(main);
        await TestScene.Frames();

        Start(main, "--join=host");
        await TestScene.Frames(3);
        CharacterCreator creator = main.All<CharacterCreator>().ShouldHaveSingleItem();
        creator.All<LineEdit>().Single().Text = "Bo";
        creator.Editor.Update(Attires.Dressed(Appearances.Farmer(5)));
        creator.Press("Done");
        await TestScene.Frames(3);

        joined.Introduced.ShouldBe([new Newcomer { Name = "Bo", Look = Appearances.Farmer(5) }]);
        main.All<CharacterCreator>().ShouldBeEmpty();

        joined.NeedsCharacter = true;
        await TestScene.Frames(3);
        main.All<CharacterCreator>().ShouldHaveSingleItem().Press("Back");
        await TestScene.Frames(5);

        joined.Disposed.ShouldBeTrue();
        main.All<MainMenu>().ShouldHaveSingleItem();
        main.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>The services the game starts with can all be built, without touching the player's data.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task EveryServiceCanBeComposed()
    {
        GameServices services = new();
        TestScene.AddChild(services);
        await TestScene.Frames();
        typeof(ServiceManager).GetMethod("Setup", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(services, []);

        foreach (Type type in (Type[])[typeof(IArt), typeof(ICatalog), typeof(IUiKit), typeof(ISoundBank), typeof(IEconomy), typeof(ISettlement), typeof(IGameLauncher), typeof(ISaveStore), typeof(ISettingsStore), typeof(IPrompter)])
        {
            services.Provider.GetService(type).ShouldNotBeNull(type.Name);
        }

        IArt art = (IArt)services.Provider.GetService(typeof(IArt))!;
        await art.Load();
        art.Has("cursor").ShouldBeTrue();
        TestScene.RemoveChild(services);
        services.Free();
    }

    private void Start(Main main, params string[] args)
        => typeof(Main).GetMethod("Start", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(main, [args]);

    private Main Scene(IGameLauncher launcher, ISaveStore saves, ISettingsStore preferences)
        => new()
        {
            Art = screens.Art,
            Characters = screens.Characters,
            Catalog = screens.Catalog,
            Ui = screens.Ui,
            Bubbles = screens.Bubbles,
            Sounds = screens.Sounds,
            Economy = screens.Economy,
            Settlement = screens.Settlement,
            Ranch = screens.Ranch,
            Fleet = screens.Fleet,
            Pets = screens.Pets,
            Merchant = screens.Merchant,
            Alchemy = screens.Alchemy,
            Hutch = screens.Hutch,
            Displays = screens.Displays,
            Supper = screens.Supper,
            Shrine = screens.Shrine,
            Errands = screens.Errands,
            Neighbors = screens.Neighbors,
            Bonds = screens.Bonds,
            Timetable = screens.Timetable,
            Launcher = launcher,
            Saves = saves,
            Preferences = preferences,
        };
}
