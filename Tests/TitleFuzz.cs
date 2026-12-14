namespace Markwardt.TownSim;

/// <summary>One seeded run of random use of the title screen, the character creator and the games started from them.</summary>
internal sealed class TitleFuzz
{
    private readonly ScreenServices screens;
    private readonly Node scene;
    private readonly Random random;
    private readonly TitleChaos chaos;
    private readonly ErrorCatcher errors = new();
    private readonly Dictionary<string, string> faults = [];
    private readonly Queue<string> trail = new();
    private Main main = null!;
    private int step;

    /// <summary>Makes a run.</summary>
    /// <param name="screens">What screens draw on.</param>
    /// <param name="scene">Where the screen is shown.</param>
    /// <param name="seed">The seed of every choice.</param>
    public TitleFuzz(ScreenServices screens, Node scene, int seed)
    {
        this.screens = screens;
        this.scene = scene;
        random = new(seed);
        chaos = new(random);
    }

    /// <summary>Gets what was found wrong, the first time each fault showed.</summary>
    public IReadOnlyList<string> Faults => [.. faults.Values];

    private Control? Focus => scene.GetViewport().GuiGetFocusOwner();

    /// <summary>Uses the screens at random for a while.</summary>
    /// <param name="steps">How many things are done.</param>
    /// <returns>A task for the run.</returns>
    public async Task Play(int steps)
    {
        await scene.Frames();
        double orphans = Performance.GetMonitor(Performance.Monitor.ObjectOrphanNodeCount);
        double nodes = Performance.GetMonitor(Performance.Monitor.ObjectNodeCount);
        main = new Main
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
            Launcher = chaos,
            Saves = chaos,
            Preferences = chaos,
        };

        // Quit asks the whole tree to close, which must not take the tests with it.
        typeof(Main).GetField("closing", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(main, true);
        scene.AddChild(main);
        typeof(Main).GetMethod("Start", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(main, [Array.Empty<string>()]);
        InputDice dice = new(random, main);
        await scene.Frames();
        errors.Clear();

        for (step = 0; step < steps && faults.Count <= 8; step++)
        {
            // The one button that is left alone: it would close the game the tests run in.
            foreach (Button quit in main.Buttons("Quit"))
            {
                foreach (Godot.Collections.Dictionary connection in quit.GetSignalConnectionList(BaseButton.SignalName.Pressed))
                {
                    quit.Disconnect(BaseButton.SignalName.Pressed, connection["callable"].AsCallable());
                }
            }

            try
            {
                Note(Act(dice));
            }
            catch (Exception failure)
            {
                Fault(failure.GetType().Name, $"threw: {failure}");
            }

            // After a hitch, several presses arrive in one frame.
            if (random.Next(5) == 0)
            {
                Heed();
                continue;
            }

            await scene.Frames(random.Next(8) == 0 ? 3 : 1);
            Heed();
            Check();

            if (step % 40 == 39)
            {
                await Escape(dice);
            }
        }

        dice.LetGo();
        main.QueueFree();
        await scene.Frames(3);

        if (Performance.GetMonitor(Performance.Monitor.ObjectNodeCount) > nodes || Performance.GetMonitor(Performance.Monitor.ObjectOrphanNodeCount) > orphans)
        {
            Fault("leak", $"{Performance.GetMonitor(Performance.Monitor.ObjectNodeCount) - nodes} nodes are left behind, {Performance.GetMonitor(Performance.Monitor.ObjectOrphanNodeCount) - orphans} outside the tree");
        }

        Heed();
    }

    private string Act(InputDice dice)
    {
        int roll = random.Next(100);
        FakeSession? running = chaos.Sessions.LastOrDefault(session => !session.Disposed);

        if (roll < 90)
        {
            return dice.Roll();
        }

        if (roll < 92)
        {
            chaos.Unwritable = !chaos.Unwritable;
            return chaos.Unwritable ? "the disk fills" : "the disk clears";
        }

        if (running is null)
        {
            return dice.Roll();
        }

        if (roll < 94)
        {
            running.Failure = "The connection to the host was lost.";
            return "the host is lost";
        }

        if (roll < 97)
        {
            running.State ??= new TestGame().State;
            running.PlayerId = running.State.Players.Keys.First();
            running.NeedsCharacter = false;
            return "the game arrives";
        }

        running.Pending.Add(new SimEvent { Kind = random.Next(2) == 0 ? SimEventKind.OpenBoard : SimEventKind.OpenCrafting });
        return "the host opens a page";
    }

    // There is always exactly one screen to be seen, every game left is closed, and the focus is in sight.
    private void Check()
    {
        List<Node> shown = [.. main.GetChildren().Where(child => !child.IsQueuedForDeletion())];

        if (shown.Count != 1)
        {
            Fault("screens " + shown.Count, $"{shown.Count} screens are up: {string.Join(", ", shown.Select(child => child.GetType().Name))}");
            return;
        }

        int open = chaos.Sessions.Count(session => !session.Disposed);

        if (open != (shown[0] is GameScreen ? 1 : 0))
        {
            Fault("sessions " + open, $"{open} sessions are open on the {shown[0].GetType().Name}");
        }

        if (Focus is { } owner && !owner.IsVisibleInTree())
        {
            Fault("hidden focus", $"the focus is on a hidden {owner.GetType().Name}");
        }

        if (shown[0] is MainMenu menu && (bool)typeof(MainMenu).GetField("walking", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(menu)! && (Focus is not { } held || !menu.IsAncestorOf(held)))
        {
            Fault("lost focus " + menu.Page, $"the buttons of the {menu.Page} page are being walked, but none has the focus");
        }
    }

    // Every screen has a way back to the home page.
    private async Task Escape(InputDice dice)
    {
        dice.LetGo();
        bool pad = random.Next(2) == 0;

        for (int press = 0; press < 8; press++)
        {
            Node? shown = main.GetChildren().FirstOrDefault(child => !child.IsQueuedForDeletion());

            if (shown is MainMenu { Page: TitlePage.Home } or GameScreen)
            {
                return;
            }

            Note(pad ? dice.Pad(JoyButton.B, false) : dice.Type(Key.Escape, false));
            await scene.Frames(1);
            Heed();
            Check();
        }

        Fault("stuck", $"eight presses of {(pad ? "B" : "Escape")} did not come home from {main.GetChildren().FirstOrDefault()?.GetType().Name}");
    }

    private void Heed()
    {
        foreach (string error in errors.Errors)
        {
            Fault("error " + error.Split('\n')[0], error);
        }

        errors.Clear();
    }

    private void Note(string what)
    {
        trail.Enqueue($"{step}: {what}");

        while (trail.Count > 25)
        {
            trail.Dequeue();
        }
    }

    private void Fault(string key, string what)
        => faults.TryAdd(key, $"{what}\n  after {string.Join("; ", trail)}");
}
