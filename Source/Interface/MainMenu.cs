namespace Markwardt.TownSim;

/// <summary>The title screen: start, continue or join a game and choose the storyteller.</summary>
internal sealed partial class MainMenu(ScreenServices services, IReadOnlyList<string> saves, Settings settings, string problem) : Control
{
    private AiProvider provider = settings.Ai.Provider;
    private LineEdit name = null!;
    private Button founding = null!;
    private LineEdit address = null!;
    private LineEdit model = null!;
    private LineEdit server = null!;
    private CheckBox open = null!;
    private CheckBox music = null!;
    private CheckBox sounds = null!;
    private HBoxContainer local = null!;
    private Label about = null!;

    /// <summary>Gets or sets what hosts a game: the save to continue (null for a new one) and the settings chosen.</summary>
    public Action<string?, Settings>? Hosting { get; set; }

    /// <summary>Gets or sets what joins a game with the settings chosen.</summary>
    public Action<Settings>? Joining { get; set; }

    /// <summary>Gets or sets what opens the character creator with the settings chosen.</summary>
    public Action<Settings>? Customizing { get; set; }

    /// <inheritdoc />
    public override void _Ready()
    {
        IUiKit ui = services.Ui;
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        Theme = ui.Theme;
        Backdrop();

        CenterContainer center = new();
        center.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        AddChild(center);
        VBoxContainer stack = ui.Column(2);
        center.AddChild(stack);
        Logo(stack);
        PanelContainer panel = ui.Panel();
        stack.AddChild(panel);
        VBoxContainer column = ui.Column(3);
        column.CustomMinimumSize = new Vector2(360, 0);
        panel.AddChild(column);

        HBoxContainer who = ui.Row();
        column.AddChild(who);
        who.AddChild(ui.Text("Your name"));
        name = Field(settings.Name, 16);
        who.AddChild(name);

        if (settings.Look is { } look)
        {
            who.AddChild(ui.Picture(services.Characters.Portrait(look), new Vector2(20, 20)));
        }

        who.AddChild(ui.Button(settings.Look is null ? "Make character" : "Character", () => Customizing?.Invoke(Chosen())));

        HBoxContainer columns = ui.Row(12);
        column.AddChild(columns);
        VBoxContainer hosting = ui.Column();
        hosting.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        columns.AddChild(hosting);
        hosting.AddChild(ui.Text("Play (and host)", 8, ui.Heading));
        founding = ui.Button("New settlement", () => Hosting?.Invoke(null, Chosen()));
        hosting.AddChild(founding);

        VBoxContainer list = ui.Column();
        list.SizeFlagsHorizontal = SizeFlags.ExpandFill;

        foreach (string save in saves)
        {
            Button resume = ui.Button("Continue " + save, () => Hosting?.Invoke(save, Chosen()));
            // A long name is cut short rather than widen the panel off the screen.
            resume.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
            resume.ClipText = true;
            resume.TooltipText = save;
            list.AddChild(resume);
        }

        // Two and a half fit on the screen; older settlements are a scroll away.
        if (saves.Count > 3)
        {
            ScrollContainer older = new() { CustomMinimumSize = new Vector2(0, 46), HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled, FollowFocus = true };
            older.AddChild(list);
            hosting.AddChild(older);
        }
        else
        {
            hosting.AddChild(list);
        }

        VBoxContainer joining = ui.Column();
        joining.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        columns.AddChild(joining);
        joining.AddChild(ui.Text("Join a friend", 8, ui.Heading));
        address = Field(settings.Address, 64);
        joining.AddChild(address);
        joining.AddChild(ui.Button("Join", () => Joining?.Invoke(Chosen())));
        HBoxContainer toggles = ui.Row(6);
        joining.AddChild(toggles);
        open = Toggle("Let friends join", settings.Open);
        toggles.AddChild(open);
        music = Toggle("Music", settings.Music);
        toggles.AddChild(music);
        sounds = Toggle("Sounds", settings.Sounds);
        toggles.AddChild(sounds);
        // Told outright, as the engine's own choice passes over the box beside and leaves the first one out of reach.
        Beside(open, music);
        Beside(music, sounds);

        Button storyteller = null!;
        storyteller = ui.Button("", () =>
        {
            provider = (AiProvider)(((int)provider + 1) % Enum.GetValues<AiProvider>().Length);
            Describe(storyteller);
        });
        storyteller.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        HBoxContainer bottom = ui.Row();
        column.AddChild(bottom);
        bottom.AddChild(storyteller);
        bottom.AddChild(ui.Button("Quit", () => GetTree().Root.PropagateNotification((int)NotificationWMCloseRequest)));
        local = ui.Row();
        column.AddChild(local);
        local.AddChild(ui.Text("Model", 7));
        model = Field(settings.Ai.LocalModel, 64);
        local.AddChild(model);
        local.AddChild(ui.Text("Server", 7));
        server = Field(settings.Ai.LocalServer, 128);
        local.AddChild(server);
        about = ui.Text("", 6);
        about.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        column.AddChild(about);
        Describe(storyteller);

        if (problem.Length > 0)
        {
            Label error = ui.Text(problem, 7, ui.Bad);
            // A long error is cut short rather than push the rest off the screen.
            error.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            error.MaxLinesVisible = 2;
            error.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
            error.TooltipText = problem;
            column.AddChild(error);
        }
    }

    /// <inheritdoc />
    public override void _Input(InputEvent @event)
    {
        // As in the game's menus, buttons take focus only while a gamepad is in use.
        if (@event is InputEventJoypadButton or InputEventJoypadMotion { AxisValue: > 0.5f or < -0.5f })
        {
            bool first = services.Ui.Focused(this) < 0;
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
            services.Ui.Navigate(this, false);
        }
        else if (@event.IsArrow)
        {
            Walk(@event);
        }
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

        // The first arrow only shows where the focus is, on a new game, unless a text box already shows it.
        bool shown = owner is LineEdit || services.Ui.Focused(this) >= 0;
        services.Ui.Navigate(this, true);

        if (!shown)
        {
            founding.GrabFocus();
        }
        else if (owner?.FindValidFocusNeighbor(side) is { } next)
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
        Label subtitle = ui.Toast("A tent, a patch of ground, and whoever turns up.");
        subtitle.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
        subtitle.HorizontalAlignment = HorizontalAlignment.Center;
        stack.AddChild(subtitle);
    }

    /// <summary>Gets the settings as the title screen shows them now.</summary>
    /// <returns>The settings.</returns>
    public Settings Chosen()
        => settings with
        {
            Name = name.Text.Trim().Length > 0 ? name.Text.Trim() : "Farmer",
            Address = address.Text.Trim(),
            Open = open.ButtonPressed,
            Music = music.ButtonPressed,
            Sounds = sounds.ButtonPressed,
            Ai = new AiSettings { Provider = provider, LocalModel = model.Text.Trim(), LocalServer = server.Text.Trim() },
        };

    private void Beside(Control left, Control right)
    {
        left.FocusNeighborRight = left.GetPathTo(right);
        right.FocusNeighborLeft = right.GetPathTo(left);
    }

    private void Describe(Button storyteller)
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

    private LineEdit Field(string text, int length)
        => new() { Text = text, MaxLength = length, SizeFlagsHorizontal = SizeFlags.ExpandFill };

    private CheckBox Toggle(string text, bool on)
        => new() { Text = text, ButtonPressed = on, FocusMode = FocusModeEnum.None };

    private void Backdrop()
    {
        TextureRect ground = new() { Texture = ImageTexture.CreateFromImage(services.Art.Get("grass0").GetImage()), StretchMode = TextureRect.StretchModeEnum.Tile };
        ground.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        AddChild(ground);

        foreach ((string sprite, float x, float y) in (ReadOnlySpan<(string, float, float)>)[("house_player_0", 12, 200), ("tree_oak", 8, 20), ("tree_pine", 424, 12), ("tree_oak", 424, 184), ("campfire", 52, 236)])
        {
            Texture2D picture = services.Art.Get(sprite);
            TextureRect prop = new() { Texture = picture };
            AddChild(prop);
            // Placed for a window of the game's own shape, each keeps to its corner of a wider or taller one.
            (int right, int bottom) = (x > 240 ? 1 : 0, y > 135 ? 1 : 0);
            (prop.AnchorLeft, prop.AnchorRight, prop.AnchorTop, prop.AnchorBottom) = (right, right, bottom, bottom);
            (prop.OffsetLeft, prop.OffsetTop) = (x - (right * 480), y - (bottom * 270));
            (prop.OffsetRight, prop.OffsetBottom) = (prop.OffsetLeft + picture.GetWidth(), prop.OffsetTop + picture.GetHeight());
        }
    }
}
