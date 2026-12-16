namespace Markwardt.TownSim;

/// <summary>The title screen: continue, start, load or join a campaign, change the settings or quit.</summary>
/// <param name="services">What screens draw on.</param>
/// <param name="saves">The saved campaigns, the latest first.</param>
/// <param name="settings">What this machine remembers.</param>
/// <param name="suggestion">The name offered for a new campaign.</param>
/// <param name="problem">What went wrong to bring the player here, or empty.</param>
/// <param name="opening">The page shown first.</param>
internal sealed partial class MainMenu(ScreenServices services, IReadOnlyList<string> saves, Settings settings, string suggestion, string problem = "", TitlePage opening = TitlePage.Home) : Control
{
    private readonly CenterContainer center = new();
    private Settings current = settings;
    private Control? content;
    private Action? harvest;
    private bool walking;

    /// <summary>Gets or sets what starts a new campaign of a name with the settings chosen.</summary>
    public Action<string, Settings>? Founding { get; set; }

    /// <summary>Gets or sets what takes up a saved campaign with the settings chosen.</summary>
    public Action<string, Settings>? Resuming { get; set; }

    /// <summary>Gets or sets what joins a friend's game with the settings chosen.</summary>
    public Action<Settings>? Joining { get; set; }

    /// <summary>Gets or sets what remembers the settings once they have been changed, answering with what went wrong or nothing.</summary>
    public Func<Settings, string>? Kept { get; set; }

    /// <summary>Gets the page shown.</summary>
    public TitlePage Page { get; private set; } = opening;

    /// <inheritdoc />
    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        Theme = services.Ui.Theme;
        AddChild(new TitleBackdrop(services.Art.Title));
        center.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        AddChild(center);
        Build(problem);
    }

    /// <inheritdoc />
    public override void _Input(InputEvent @event)
    {
        // A box being typed in takes Escape for itself, so it is answered before the box sees it.
        if (Page != TitlePage.Home && @event is InputEventKey or InputEventJoypadButton && @event.IsActionPressed("menu_close"))
        {
            GetViewport().SetInputAsHandled();
            Open(TitlePage.Home);
            return;
        }

        // As in the game's menus, buttons take focus only while a gamepad is in use.
        if (@event is InputEventJoypadButton or InputEventJoypadMotion { AxisValue: > 0.5f or < -0.5f })
        {
            bool first = services.Ui.Focused(this) < 0;
            walking = true;
            services.Ui.Navigate(this, true);

            if (!first && @event is InputEventJoypadButton { Pressed: true, ButtonIndex: JoyButton.A } && GetViewport().GuiGetFocusOwner() is BaseButton focused)
            {
                if (focused.ToggleMode)
                {
                    focused.ButtonPressed = !focused.ButtonPressed;
                }
                else
                {
                    focused.EmitSignal(BaseButton.SignalName.Pressed);
                }

                GetViewport().SetInputAsHandled();
            }
        }
        else if (@event is InputEventMouseButton)
        {
            walking = false;
            services.Ui.Navigate(this, false);
        }
        else if (@event.IsArrow)
        {
            Walk(@event);
        }
    }

    /// <summary>Gets the settings as the title screen holds them now.</summary>
    /// <returns>The settings.</returns>
    public Settings Chosen()
    {
        harvest?.Invoke();
        return current;
    }

    /// <summary>Turns to a page.</summary>
    /// <param name="page">The page.</param>
    public void Open(TitlePage page)
    {
        Settings chosen = Chosen();
        harvest = null;

        string trouble = Page == TitlePage.Settings ? Kept?.Invoke(chosen) ?? "" : "";
        Page = page;
        Build(trouble);
    }

    private void Build(string trouble)
    {
        IUiKit ui = services.Ui;

        // The page being left is hidden at once, so that nothing on it can be walked to while it waits to be freed.
        if (content is not null)
        {
            content.Visible = false;
            content.QueueFree();
        }

        VBoxContainer stack = ui.Column(2);
        content = stack;
        center.AddChild(stack);
        Logo(stack);
        PanelContainer panel = ui.Panel();
        panel.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
        stack.AddChild(panel);
        VBoxContainer column = ui.Column(3);
        panel.AddChild(column);
        LineEdit? field = null;

        switch (Page)
        {
            case TitlePage.Start:
                field = Start(column);
                break;
            case TitlePage.Load:
                Load(column);
                break;
            case TitlePage.Join:
                field = Join(column);
                break;
            case TitlePage.Settings:
                Preferences(column);
                break;
            default:
                Home(column);
                break;
        }

        if (trouble.Length > 0)
        {
            Label error = ui.Text(trouble, 7, ui.Bad);
            // A long error is cut short rather than push the rest off the screen.
            error.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            error.CustomMinimumSize = new Vector2(220, 0);
            error.HorizontalAlignment = HorizontalAlignment.Center;
            error.MaxLinesVisible = 3;
            error.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
            error.TooltipText = trouble;
            column.AddChild(error);
        }

        if (walking)
        {
            services.Ui.Navigate(this, true);
        }
        else if (field is not null)
        {
            // Ready to type over what is offered.
            field.GrabFocus();
            field.Edit();
            field.SelectAll();
        }
    }

    private void Home(VBoxContainer column)
    {
        column.CustomMinimumSize = new Vector2(120, 0);

        if (saves.Count > 0)
        {
            Button resume = Entry(column, "Continue", () => Resuming?.Invoke(saves[0], Chosen()));
            resume.TooltipText = saves[0];
        }

        Entry(column, "Start", () => Open(TitlePage.Start));
        Entry(column, "Load", () => Open(TitlePage.Load));
        Entry(column, "Join", () => Open(TitlePage.Join));
        Entry(column, "Settings", () => Open(TitlePage.Settings));
        Entry(column, "Quit", () => GetTree().Root.PropagateNotification((int)NotificationWMCloseRequest));
    }

    private LineEdit Start(VBoxContainer column)
    {
        IUiKit ui = services.Ui;
        column.CustomMinimumSize = new Vector2(220, 0);
        Heading(column, "New campaign");
        column.AddChild(ui.Text("Name your campaign", 7));
        LineEdit field = Field(suggestion, 24);
        column.AddChild(field);
        Label refusal = ui.Text("", 7, ui.Bad);
        refusal.Visible = false;
        column.AddChild(refusal);

        void Found()
        {
            string name = Tidy(field.Text);
            refusal.Text = name.Length == 0 ? "A campaign needs a name."
                : saves.Contains(name, StringComparer.OrdinalIgnoreCase) ? "There is already a campaign of that name."
                : "";
            refusal.Visible = refusal.Text.Length > 0;

            if (!refusal.Visible)
            {
                Founding?.Invoke(name, Chosen());
            }
        }

        field.TextSubmitted += _ => Found();
        Ways(column, "Next", Found);
        return field;
    }

    private void Load(VBoxContainer column)
    {
        IUiKit ui = services.Ui;
        column.CustomMinimumSize = new Vector2(220, 0);
        Heading(column, "Load campaign");

        if (saves.Count == 0)
        {
            column.AddChild(ui.Text("No campaigns yet.", 7));
        }
        else
        {
            VBoxContainer list = ui.Column();
            list.SizeFlagsHorizontal = SizeFlags.ExpandFill;

            foreach (string save in saves)
            {
                Button resume = Entry(list, save, () => Resuming?.Invoke(save, Chosen()));
                // A long name is cut short rather than widen the panel off the screen.
                resume.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
                resume.ClipText = true;
                resume.TooltipText = save;
            }

            ScrollContainer older = new() { CustomMinimumSize = new Vector2(0, Math.Min(saves.Count, 5) * 19), HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled, FollowFocus = true };
            older.AddChild(list);
            column.AddChild(older);
        }

        Entry(column, "Back", () => Open(TitlePage.Home));
    }

    private LineEdit Join(VBoxContainer column)
    {
        IUiKit ui = services.Ui;
        column.CustomMinimumSize = new Vector2(220, 0);
        Heading(column, "Join a friend");
        column.AddChild(ui.Text("The host's address", 7));
        LineEdit field = Field(current.Address, 64);
        column.AddChild(field);
        harvest = () => current = current with { Address = field.Text.Trim() };
        field.TextSubmitted += _ => Joining?.Invoke(Chosen());
        Ways(column, "Join", () => Joining?.Invoke(Chosen()));
        return field;
    }

    private void Preferences(VBoxContainer column)
    {
        IUiKit ui = services.Ui;
        column.CustomMinimumSize = new Vector2(360, 0);
        Heading(column, "Settings");
        HBoxContainer toggles = ui.Row(8);
        toggles.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
        column.AddChild(toggles);
        CheckBox open = Toggle("Let friends join", current.Open);
        toggles.AddChild(open);
        CheckBox music = Toggle("Music", current.Music);
        toggles.AddChild(music);
        CheckBox sounds = Toggle("Sounds", current.Sounds);
        toggles.AddChild(sounds);
        CheckBox marker = Toggle("Tile marker", current.TileMarker);
        toggles.AddChild(marker);
        // Told outright, as the engine's own choice passes over the box beside and leaves the first one out of reach.
        Beside(open, music);
        Beside(music, sounds);
        Beside(sounds, marker);

        Button storyteller = Entry(column, "", () => { });
        HBoxContainer local = ui.Row();
        column.AddChild(local);
        local.AddChild(ui.Text("Model", 7));
        LineEdit model = Field(current.Ai.LocalModel, 64);
        local.AddChild(model);
        local.AddChild(ui.Text("Server", 7));
        LineEdit server = Field(current.Ai.LocalServer, 128);
        local.AddChild(server);
        Label about = ui.Text("", 6);
        about.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        column.AddChild(about);
        AiProvider provider = current.Ai.Provider;

        void Describe()
        {
            storyteller.Text = "AI storyteller: " + provider;
            local.Visible = provider == AiProvider.Local;
            about.Text = provider switch
            {
                AiProvider.Off => "Villagers follow their routines and say authored lines.",
                AiProvider.Claude => "Claude Code directs events and voices villagers. Needs the claude CLI signed in on the host; play counts against its usage.",
                AiProvider.Codex => "Codex directs events and voices villagers. Needs the codex CLI signed in on the host; play counts against its usage.",
                _ => "A local model through OpenCode. Needs the opencode CLI and a running model server on the host.",
            };
        }

        storyteller.Pressed += () =>
        {
            provider = (AiProvider)(((int)provider + 1) % Enum.GetValues<AiProvider>().Length);
            Describe();
        };
        Describe();
        harvest = () => current = current with
        {
            Open = open.ButtonPressed,
            Music = music.ButtonPressed,
            Sounds = sounds.ButtonPressed,
            TileMarker = marker.ButtonPressed,
            Ai = new AiSettings { Provider = provider, LocalModel = model.Text.Trim(), LocalServer = server.Text.Trim() },
        };
        Entry(column, "Back", () => Open(TitlePage.Home));
    }

    private Button Entry(VBoxContainer column, string text, Action pressed)
    {
        Button button = services.Ui.Button(text, pressed);
        column.AddChild(button);
        return button;
    }

    private void Heading(VBoxContainer column, string text)
    {
        Label heading = services.Ui.Text(text, 8, services.Ui.Heading);
        heading.HorizontalAlignment = HorizontalAlignment.Center;
        column.AddChild(heading);
    }

    private void Ways(VBoxContainer column, string onward, Action pressed)
    {
        IUiKit ui = services.Ui;
        HBoxContainer row = ui.Row();
        column.AddChild(row);
        Button back = ui.Button("Back", () => Open(TitlePage.Home));
        back.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        row.AddChild(back);
        Button next = ui.Button(onward, pressed);
        next.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        row.AddChild(next);
    }

    // A campaign's name is its file's too, so what no system could keep in one is taken out.
    private string Tidy(string name)
    {
        string kept = new string([.. name.Where(letter => !char.IsControl(letter) && !"/\\:*?\"<>|".Contains(letter))]).Trim(' ', '.');
        string[] devices = ["CON", "PRN", "AUX", "NUL", .. Enumerable.Range(1, 9).Select(number => "COM" + number), .. Enumerable.Range(1, 9).Select(number => "LPT" + number)];

        // Windows keeps these names for devices, whatever follows the first dot.
        return devices.Contains(kept.Split('.')[0].ToUpperInvariant()) ? kept + "_" : kept;
    }

    // The engine's text boxes hold on to the arrows, so the title screen walks them itself.
    private void Walk(InputEvent input)
    {
        Side side = input.IsActionPressed("ui_up", true) ? Side.Top
            : input.IsActionPressed("ui_down", true) ? Side.Bottom
            : input.IsActionPressed("ui_left", true) ? Side.Left
            : Side.Right;
        Control? owner = GetViewport().GuiGetFocusOwner();

        // Left and right are the caret's until it reaches the end of the line that way.
        if (owner is LineEdit typed && ((side == Side.Left && typed.CaretColumn > 0) || (side == Side.Right && typed.CaretColumn < typed.Text.Length)))
        {
            return;
        }

        // The first arrow only shows where the focus is, unless a text box already shows it.
        bool shown = owner is LineEdit || services.Ui.Focused(this) >= 0;
        walking = true;
        services.Ui.Navigate(this, true);

        if (shown && owner?.FindValidFocusNeighbor(side) is { } next)
        {
            next.GrabFocus();

            if (next is LineEdit field)
            {
                field.Edit();
                field.CaretColumn = field.Text.Length;
            }
        }

        GetViewport().SetInputAsHandled();
    }

    private void Logo(VBoxContainer stack)
    {
        IUiKit ui = services.Ui;
        HBoxContainer title = ui.Row(6);
        title.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
        stack.AddChild(title);
        TextureRect left = ui.Picture(services.Art.Get("ui_fern"), new Vector2(28, 28));
        left.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        title.AddChild(left);
        TextureRect lettering = ui.Picture(services.Art.Get("ui_logo"), new Vector2(176, 50));
        title.AddChild(lettering);
        // The words are drawn into the sprite; the label keeps them for anything that reads the screen as text.
        Label name = ui.Text("Fernhollow", 8, ui.Light);
        name.Modulate = Colors.Transparent;
        name.MouseFilter = MouseFilterEnum.Ignore;
        lettering.AddChild(name);
        TextureRect right = ui.Picture(services.Art.Get("ui_fern"), new Vector2(28, 28));
        right.FlipH = true;
        right.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        title.AddChild(right);
        Label subtitle = ui.Toast("A tent, a patch of ground, and old brass under the hill.");
        subtitle.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
        subtitle.HorizontalAlignment = HorizontalAlignment.Center;
        stack.AddChild(subtitle);
    }

    private void Beside(Control left, Control right)
    {
        left.FocusNeighborRight = left.GetPathTo(right);
        right.FocusNeighborLeft = right.GetPathTo(left);
    }

    private LineEdit Field(string text, int length)
        => new LineEdit { Text = text, MaxLength = length, SizeFlagsHorizontal = SizeFlags.ExpandFill }.ShutMenuOnBack();

    private CheckBox Toggle(string text, bool on)
        => new() { Text = text, ButtonPressed = on, FocusMode = FocusModeEnum.None };
}
