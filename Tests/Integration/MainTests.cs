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

    /// <summary>The title screen offers the latest saves and passes on what was chosen.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheTitleScreenPassesOnChoices()
    {
        List<(string? Save, Settings Chosen)> hosted = [];
        List<Settings> joined = [];
        MainMenu menu = new(screens, ["a", "b", "c", "d"], new Settings(), "Port in use.")
        {
            Hosting = (save, chosen) => hosted.Add((save, chosen)),
            Joining = joined.Add,
        };
        TestScene.AddChild(menu);
        await TestScene.Frames();

        menu.Words().ShouldContain("Fernhollow");
        menu.Words().ShouldContain("Port in use.");
        menu.Buttons("Continue c").Count.ShouldBe(1);
        menu.Buttons("Continue d").Count.ShouldBe(1);
        menu.All<ScrollContainer>().ShouldHaveSingleItem().IsAncestorOf(menu.Buttons("Continue d")[0]).ShouldBeTrue("older saves are a scroll away");

        menu.All<LineEdit>().First().Text = "  ";
        menu.Press("New settlement");
        menu.All<LineEdit>().First().Text = "Bo";
        menu.Press("Continue b");
        menu.Press("Join");

        hosted[0].Save.ShouldBeNull();
        hosted[0].Chosen.Name.ShouldBe("Farmer");
        hosted[1].Save.ShouldBe("b");
        hosted[1].Chosen.Name.ShouldBe("Bo");
        joined.ShouldHaveSingleItem().Address.ShouldBe("127.0.0.1");

        List<AiProvider> seen = [];

        for (int turn = 0; turn < 4; turn++)
        {
            Button storyteller = menu.All<Button>().Single(button => button.Text.StartsWith("AI storyteller", StringComparison.Ordinal));
            storyteller.EmitSignal(BaseButton.SignalName.Pressed);
            menu.Press("New settlement");
            seen.Add(hosted[^1].Chosen.Ai.Provider);
        }

        seen.Distinct().Count().ShouldBe(4);
        menu.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>The command line starts games, failures return to the title, and leaving a game closes it.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheMainSceneStartsAndEndsGames()
    {
        Settings seeded = new() { Look = Appearances.Farmer(4) };
        Mock<IGameLauncher> launcher = new Mock<IGameLauncher>();
        Mock<ISaveStore> saves = new Mock<ISaveStore>();
        Mock<ISettingsStore> preferences = new Mock<ISettingsStore>();
        preferences.Setup(store => store.Load()).Returns(seeded);
        saves.Setup(store => store.List()).Returns(["old"]);
        FakeSession joined = new();
        launcher.Setup(starter => starter.Join("host", The<Settings>.IsAnyValue)).Returns((joined, ""));
        launcher.Setup(starter => starter.Join("127.0.0.1", The<Settings>.IsAnyValue)).Returns((null, "No answer."));
        launcher.Setup(starter => starter.Host(The<string>.IsAnyValue, The<bool>.IsAnyValue, The<Settings>.IsAnyValue)).Returns((null, "Port in use."));
        launcher.Setup(starter => starter.FreshName()).Returns("fresh");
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
        void Start(params string[] args)
            => typeof(Main).GetMethod("Start", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(main, [args]);

        Start("--new", "--name=Zed", "--ai=off", "--closed");
        main.Words().ShouldContain("Port in use.");
        launcher.Assert(starter => starter.Host("fresh", true, new Settings { Look = seeded.Look, Name = "Zed", Open = false, Ai = new AiSettings { Provider = AiProvider.Off } }), Invoked.Once);
        Start("--continue=old");
        launcher.Assert(starter => starter.Host("old", false, seeded), Invoked.Once);

        Start();
        await TestScene.Frames();
        MainMenu title = main.All<MainMenu>().Single();
        title.Press("Join");
        await TestScene.Frames();
        main.Words().ShouldContain("No answer.");
        preferences.Assert(store => store.Save(seeded), Invoked.Once);
        main.All<MainMenu>().Single().Press("New settlement");
        main.All<MainMenu>().Single().Press("Continue old");
        launcher.Assert(starter => starter.Host("fresh", true, seeded), Invoked.Once);
        launcher.Assert(starter => starter.Host("old", false, seeded), Invoked.Exactly(2));

        Start("--join=host");
        await TestScene.Frames();
        GameScreen game = main.All<GameScreen>().Single();
        joined.Failure = "The connection to the host was lost.";
        await TestScene.Frames(5);

        joined.Disposed.ShouldBeTrue();
        main.All<GameScreen>().ShouldBeEmpty();
        main.Words().ShouldContain("The connection to the host was lost.");
        main.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>A machine that has never made a character is asked to before its first game, and can make or change one from the title screen.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheCreatorComesBeforeTheFirstGame()
    {
        Mock<IGameLauncher> launcher = new Mock<IGameLauncher>();
        Mock<ISaveStore> saves = new Mock<ISaveStore>();
        Mock<ISettingsStore> preferences = new Mock<ISettingsStore>();
        preferences.Setup(store => store.Load()).Returns(new Settings());
        saves.Setup(store => store.List()).Returns([]);
        launcher.Setup(starter => starter.Host(The<string>.IsAnyValue, The<bool>.IsAnyValue, The<Settings>.IsAnyValue)).Returns((null, "Port in use."));
        launcher.Setup(starter => starter.Join(The<string>.IsAnyValue, The<Settings>.IsAnyValue)).Returns((null, "No answer."));
        launcher.Setup(starter => starter.FreshName()).Returns("fresh");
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
        typeof(Main).GetMethod("Start", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(main, [Array.Empty<string>()]);
        await TestScene.Frames();

        main.All<MainMenu>().Single().Buttons("Make character").ShouldHaveSingleItem();
        main.All<MainMenu>().Single().All<LineEdit>().First().Text = "Pip";
        main.All<MainMenu>().Single().Press("New settlement");
        await TestScene.Frames();

        // Closing the window from the creator must not lose what was changed on the title screen.
        preferences.Assert(store => store.Save(new Settings { Name = "Pip" }), Invoked.Once);

        CharacterCreator creator = main.All<CharacterCreator>().ShouldHaveSingleItem();
        main.All<MainMenu>().ShouldBeEmpty();
        launcher.Assert(starter => starter.Host(The<string>.IsAnyValue, The<bool>.IsAnyValue, The<Settings>.IsAnyValue), Invoked.Never);

        creator.Press("Back");
        await TestScene.Frames();
        main.All<CharacterCreator>().ShouldBeEmpty();
        main.All<MainMenu>().ShouldHaveSingleItem();

        main.All<MainMenu>().Single().Press("Join");
        await TestScene.Frames();
        creator = main.All<CharacterCreator>().ShouldHaveSingleItem();
        launcher.Assert(starter => starter.Join(The<string>.IsAnyValue, The<Settings>.IsAnyValue), Invoked.Never);

        creator.Editor.Update(Appearances.Farmer(6));
        creator.Press("Done");
        await TestScene.Frames();

        launcher.Assert(starter => starter.Join("127.0.0.1", new Settings { Look = Appearances.Farmer(6) }), Invoked.Once);
        preferences.Assert(store => store.Save(new Settings { Look = Appearances.Farmer(6) }), Invoked.Once);
        main.Words().ShouldContain("No answer.");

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
}
