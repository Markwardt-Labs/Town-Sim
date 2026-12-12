namespace Markwardt.TownSim;

/// <summary>The title screen: start, continue or join a game and choose the storyteller.</summary>
internal sealed partial class MainMenu(ScreenServices services, IReadOnlyList<string> saves, Settings settings, string problem) : Control
{
    private AiProvider provider = settings.Ai.Provider;
    private LineEdit name = null!;
    private LineEdit address = null!;
    private LineEdit model = null!;
    private LineEdit server = null!;
    private CheckBox open = null!;
    private CheckBox music = null!;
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
        VBoxContainer stack = ui.Column(0);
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
        hosting.AddChild(ui.Button("New settlement", () => Hosting?.Invoke(null, Chosen())));

        VBoxContainer list = ui.Column();
        list.SizeFlagsHorizontal = SizeFlags.ExpandFill;

        foreach (string save in saves)
        {
            list.AddChild(ui.Button("Continue " + save, () => Hosting?.Invoke(save, Chosen())));
        }

        // Three fit on the screen; older settlements are a scroll away.
        if (saves.Count > 3)
        {
            ScrollContainer older = new() { CustomMinimumSize = new Vector2(0, 62), HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled, FollowFocus = true };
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
    }

    private void Logo(VBoxContainer stack)
    {
        IUiKit ui = services.Ui;
        VBoxContainer rising = ui.Column(-4);
        rising.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
        stack.AddChild(rising);
        TextureRect sun = ui.Picture(services.Art.Get("ui_logo_sun"), new Vector2(60, 28));
        sun.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
        rising.AddChild(sun);
        PanelContainer sign = ui.Plank();
        sign.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
        sign.ZIndex = 1;
        rising.AddChild(sign);
        VBoxContainer lettering = ui.Column(0);
        sign.AddChild(lettering);
        HBoxContainer title = ui.Row(8);
        title.Alignment = BoxContainer.AlignmentMode.Center;
        lettering.AddChild(title);
        title.AddChild(ui.Picture(services.Art.Get("ui_fern"), new Vector2(44, 44)));
        Label name = ui.Text("Fernhollow", 22, ui.Light);
        name.AddThemeColorOverride("font_outline_color", new Color(0.29f, 0.13f, 0.03f));
        name.AddThemeConstantOverride("outline_size", 4);
        title.AddChild(name);
        TextureRect mirrored = ui.Picture(services.Art.Get("ui_fern"), new Vector2(44, 44));
        mirrored.FlipH = true;
        title.AddChild(mirrored);
        Label subtitle = ui.Text("A tent, a patch of ground, and whoever turns up.", 7, ui.Light);
        subtitle.HorizontalAlignment = HorizontalAlignment.Center;
        lettering.AddChild(subtitle);

        HBoxContainer ropes = ui.Row(200);
        ropes.Alignment = BoxContainer.AlignmentMode.Center;
        stack.AddChild(ropes);

        for (int rope = 0; rope < 2; rope++)
        {
            ropes.AddChild(new ColorRect { CustomMinimumSize = new Vector2(2, 6), Color = new Color(0.36f, 0.17f, 0.05f) });
        }
    }

    private Settings Chosen()
        => settings with
        {
            Name = name.Text.Trim().Length > 0 ? name.Text.Trim() : "Farmer",
            Address = address.Text.Trim(),
            Open = open.ButtonPressed,
            Music = music.ButtonPressed,
            Ai = new AiSettings { Provider = provider, LocalModel = model.Text.Trim(), LocalServer = server.Text.Trim() },
        };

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
            AddChild(new TextureRect { Texture = services.Art.Get(sprite), Position = new Vector2(x, y) });
        }
    }
}
