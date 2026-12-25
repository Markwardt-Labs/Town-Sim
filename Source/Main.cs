namespace Markwardt.TownSim;

/// <summary>
/// The main scene: shows the title screen and runs the games started from it. The command line after
/// <c>--</c> can start one at once: <c>--new</c>, <c>--continue=SAVE</c> or <c>--join=ADDRESS</c>, with
/// <c>--name=NAME</c>, <c>--ai=off|claude|codex|local</c> and <c>--open[=PORT]</c>.
/// </summary>
internal sealed partial class Main : Node
{
    private readonly float pixelScale = 4f;
    private Node? shown;
    private bool closing;

    /// <summary>Gets the sprites.</summary>
    [Inject]
    public required IArt Art { get; init; }

    /// <summary>Gets the pictures of characters.</summary>
    [Inject]
    public required ICharacterArt Characters { get; init; }

    /// <summary>Gets the content.</summary>
    [Inject]
    public required ICatalog Catalog { get; init; }

    /// <summary>Gets the widgets.</summary>
    [Inject]
    public required IUiKit Ui { get; init; }

    /// <summary>Gets the sound.</summary>
    [Inject]
    public required ISoundBank Sounds { get; init; }

    /// <summary>Gets the prices.</summary>
    [Inject]
    public required IEconomy Economy { get; init; }

    /// <summary>Gets the farm animals' rules.</summary>
    [Inject]
    public required IRanch Ranch { get; init; }

    /// <summary>Gets the pet rules.</summary>
    [Inject]
    public required IPets Pets { get; init; }

    /// <summary>Gets the travelling merchant.</summary>
    [Inject]
    public required IMerchant Merchant { get; init; }

    /// <summary>Gets the shrine's rules.</summary>
    [Inject]
    public required IShrine Shrine { get; init; }

    /// <summary>Gets the errand rules.</summary>
    [Inject]
    public required IErrands Errands { get; init; }

    /// <summary>Gets the sums of speech bubbles.</summary>
    [Inject]
    public required IBubbleLayout Bubbles { get; init; }

    /// <summary>Gets the rules of favors.</summary>
    [Inject]
    public required INeighbors Neighbors { get; init; }

    /// <summary>Gets the ties between villagers.</summary>
    [Inject]
    public required IBonds Bonds { get; init; }

    /// <summary>Gets the hours and occasions of the day.</summary>
    [Inject]
    public required ITimetable Timetable { get; init; }

    /// <summary>Gets the rules of things set on show.</summary>
    [Inject]
    public required IDisplays Displays { get; init; }

    /// <summary>Gets the rules of brewing.</summary>
    [Inject]
    public required IAlchemy Alchemy { get; init; }

    /// <summary>Gets the keeping of slimes.</summary>
    [Inject]
    public required IHutch Hutch { get; init; }

    /// <summary>Gets the supper service.</summary>
    [Inject]
    public required ISupper Supper { get; init; }

    /// <summary>Gets the trade ships' rules.</summary>
    [Inject]
    public required IFleet Fleet { get; init; }

    /// <summary>Gets the progression.</summary>
    [Inject]
    public required ISettlement Settlement { get; init; }

    /// <summary>Gets what starts games.</summary>
    [Inject]
    public required IGameLauncher Launcher { get; init; }

    /// <summary>Gets the saved games.</summary>
    [Inject]
    public required ISaveStore Saves { get; init; }

    /// <summary>Gets this machine's settings.</summary>
    [Inject]
    public required ISettingsStore Preferences { get; init; }

    private ScreenServices Screens => new() { Art = Art, Characters = Characters, Catalog = Catalog, Ui = Ui, Bubbles = Bubbles, Sounds = Sounds, Economy = Economy, Settlement = Settlement, Ranch = Ranch, Fleet = Fleet, Pets = Pets, Merchant = Merchant, Shrine = Shrine, Errands = Errands, Neighbors = Neighbors, Bonds = Bonds, Timetable = Timetable, Alchemy = Alchemy, Hutch = Hutch, Supper = Supper, Displays = Displays, Preferences = Preferences };

    /// <inheritdoc />
    public override async void _Ready()
    {
#if DEBUG
        if (TestEnvironment.From(OS.GetCmdlineArgs()).ShouldRunTests)
        {
            return;
        }
#endif

        GetTree().AutoAcceptQuit = false;
        GetWindow().SizeChanged += FitPixelScale;
        FitPixelScale();
        await Art.Load();
        Start(OS.GetCmdlineUserArgs());
    }

    /// <inheritdoc />
    public override async void _Notification(int what)
    {
        if (what == NotificationWMCloseRequest && !closing)
        {
            closing = true;

            try
            {
                // What was changed on the title screen is kept, though no game was started with it.
                if (shown is MainMenu menu)
                {
                    Keep(menu.Chosen());
                }

                await End();
            }
            finally
            {
                GetTree().Quit();
            }
        }
    }

    private void FitPixelScale()
    {
        Window window = GetWindow();
        float fit = Math.Min(window.Size.X / 480f, window.Size.Y / 270f);
        window.ContentScaleFactor = fit > pixelScale ? pixelScale / fit : 1f;
    }

    private void Start(IReadOnlyList<string> args)
    {
        Settings settings = Preferences.Load();
        Apply(settings);
        string? Value(string key) => args.FirstOrDefault(arg => arg.StartsWith(key + "=", StringComparison.Ordinal))?[(key.Length + 1)..];
        Newcomer? character = Value("--name") is { } name ? new Newcomer { Name = name } : null;

        if (Enum.TryParse(Value("--ai"), true, out AiProvider provider))
        {
            settings = settings with { Ai = settings.Ai with { Provider = provider } };
        }

        (IGameSession? Session, string Problem) Shared((IGameSession? Session, string Problem) started)
        {
            if (started.Session is not null && (args.Contains("--open") || Value("--open") is not null)
                && started.Session.Share(int.TryParse(Value("--open"), out int port) ? port : Launcher.Port, Value("--password") ?? "") is { } refusal)
            {
                GD.PushWarning($"The game is not open to players: {refusal}");
            }

            return started;
        }

        if (Value("--join") is { } address)
        {
            Begin(Launcher.Join(address, Value("--password") ?? "", settings, character), settings, TitlePage.Join);
        }
        else if (Value("--continue") is { } save)
        {
            Begin(Shared(Launcher.Host(save, false, settings, character)), settings, TitlePage.Load);
        }
        else if (args.Contains("--new"))
        {
            Begin(Shared(Launcher.Host(Launcher.FreshName(), true, settings, character)), settings, TitlePage.Home);
        }
        else
        {
            ShowMenu("");
        }
    }

    private void ShowMenu(string problem, TitlePage page = TitlePage.Home, string? campaign = null)
    {
        MainMenu menu = new(Screens, Saves.List(), Preferences.Load(), campaign ?? Launcher.FreshName(), problem, page);
        menu.Kept = Keep;
        menu.Founding = (name, chosen) =>
        {
            Keep(chosen);
            Create(character => Begin(Launcher.Host(name, true, chosen, character), chosen, TitlePage.Home), () => ShowMenu("", TitlePage.Start, name));
        };
        menu.Resuming = (name, chosen) =>
        {
            Keep(chosen);
            TitlePage from = menu.Page;

            if (Launcher.Knows(name, chosen))
            {
                Begin(Launcher.Host(name, false, chosen, null), chosen, from);
            }
            else
            {
                // A campaign brought from another machine has no character of this one's yet.
                Create(character => Begin(Launcher.Host(name, false, chosen, character), chosen, from), () => ShowMenu("", from));
            }
        };
        menu.Joining = (password, chosen) =>
        {
            Keep(chosen);
            Begin(Launcher.Join(chosen.Address, password, chosen, null), chosen, TitlePage.Join);
        };
        Show(menu);
    }

    // A disk that will not take the settings costs only their being remembered, never the press that changed them.
    private string Keep(Settings settings)
    {
        Apply(settings);

        try
        {
            Preferences.Save(settings);
            return "";
        }
        catch (Exception failure) when (failure is IOException or UnauthorizedAccessException)
        {
            GD.PushWarning($"The settings could not be written: {failure.Message}");
            return "Your settings could not be saved, so they will not be remembered.";
        }
    }

    private void Apply(Settings settings)
    {
        Art.Access.Apply(settings);
        ScreenServices screens = Screens;
        screens.Controls.Apply(settings);
        screens.DisplayMode.Apply(settings);
    }

    private void Create(Action<Newcomer> made, Action back)
        => Show(new CharacterCreator(Screens, "Farmer", Attires.Dressed(Appearances.Pleasant(Random.Shared, [])))
        {
            Done = made,
            Back = back,
        });

    private void Begin((IGameSession? Session, string Problem) started, Settings settings, TitlePage from)
    {
        if (started.Session is null)
        {
            ShowMenu(started.Problem, from);
            return;
        }

        GameScreen screen = new(Screens, started.Session, settings.Music) { Effects = settings.Sounds, Preferences = settings, Exiting = () => Notification((int)NotificationWMCloseRequest) };
        screen.Configured = chosen =>
        {
            string trouble = Keep(chosen);

            if (trouble.Length > 0)
            {
                screen.Warn(trouble);
            }
        };
        screen.Left = async reason =>
        {
            bool hosted = screen.Session.IsHost;
            string trouble = await End();
            string problem = trouble.Length > 0 ? trouble : reason;
            // A friend's game that failed is tried again from the page it was joined on.
            ShowMenu(problem, hosted || problem.Length == 0 ? TitlePage.Home : TitlePage.Join);
        };
        Show(screen);
    }

    // Ends the game being played, which saves it when this machine hosts.
    private async Task<string> End()
    {
        if (shown is not GameScreen screen)
        {
            return "";
        }

        shown = null;
        screen.ProcessMode = ProcessModeEnum.Disabled;

        try
        {
            await screen.Session.DisposeAsync();
            return screen.Session.Trouble;
        }
        // Whatever goes wrong, there has to be a title screen to come back to.
        catch (Exception failure)
        {
            GD.PushWarning($"The game was not closed cleanly: {failure}");
            return $"The game was not closed cleanly: {failure.Message}";
        }
        finally
        {
            screen.QueueFree();
        }
    }

    private void Show(Node next)
    {
        // The screen left stays in the tree until the frame ends, so it is silenced, or a press already on its way could start a second game.
        if (shown is not null)
        {
            shown.ProcessMode = ProcessModeEnum.Disabled;

            if (shown is CanvasItem left)
            {
                left.Visible = false;
            }

            shown.QueueFree();
        }

        shown = next;
        AddChild(next);
    }
}
