namespace Markwardt.TownSim;

/// <summary>The settings screen, the same on the title screen and in the pause menu: sound, the storyteller, how text and colors are shown and what the keys do.</summary>
/// <param name="services">What screens draw on.</param>
/// <param name="start">What is chosen now.</param>
internal sealed partial class SettingsPanel(ScreenServices services, Settings start) : VBoxContainer
{
    private readonly int[] scales = [100, 125, 150, 200];
    private readonly List<(Button Tab, Control Page)> sections = [];
    private Settings chosen = start;
    private LineEdit model = null!;
    private LineEdit server = null!;
    private ControlsPanel controls = null!;
    private AiProvider provider = start.Ai.Provider;

    /// <summary>Gets how wide the panel is at least.</summary>
    public float Width { get; init; } = 360;

    /// <summary>Gets how tall the lists of a section are at most before they scroll.</summary>
    public float Height { get; init; } = 150;

    /// <summary>Gets the actions left out of the list of keys, for what the player has not come to yet.</summary>
    public IReadOnlyList<string> Without { get; init; } = [];

    /// <summary>Gets or sets what is told when a switch or the storyteller is changed.</summary>
    public Action? Changed { get; set; }

    /// <summary>Gets the section shown: 0 for sound and the storyteller, 1 for sight and motion, 2 for the keys.</summary>
    public int Section { get; private set; }

    /// <summary>Gets the list of keys and buttons.</summary>
    public ControlsPanel Controls => controls;

    /// <summary>Gets the settings as the panel holds them now.</summary>
    /// <returns>The settings.</returns>
    public Settings Chosen()
        => controls.Chosen() with
        {
            Music = chosen.Music,
            Sounds = chosen.Sounds,
            Ambience = chosen.Ambience,
            TextScale = chosen.TextScale,
            Palette = chosen.Palette,
            ReducedMotion = chosen.ReducedMotion,
            Ai = new AiSettings { Provider = provider, LocalModel = model.Text.Trim(), LocalServer = server.Text.Trim() },
        };

    /// <summary>Shows a section.</summary>
    /// <param name="section">0 for sound and the storyteller, 1 for sight and motion, 2 for the keys.</param>
    public void Open(int section)
    {
        Section = Math.Clamp(section, 0, sections.Count - 1);

        for (int index = 0; index < sections.Count; index++)
        {
            sections[index].Page.Visible = index == Section;
            sections[index].Tab.ThemeTypeVariation = index == Section ? "TabSelected" : "Tab";
        }
    }

    /// <inheritdoc />
    public override void _Ready()
    {
        IUiKit ui = services.Ui;
        AddThemeConstantOverride("separation", 3);
        CustomMinimumSize = new Vector2(Width, 0);
        Label heading = ui.Text("Settings", 8, ui.Heading);
        heading.HorizontalAlignment = HorizontalAlignment.Center;
        AddChild(heading);
        HBoxContainer leaves = ui.Row(2);
        AddChild(leaves);
        controls = new ControlsPanel(services, chosen) { Changed = Tell, Without = Without };
        (string Name, Control Page)[] pages = [("Sound", Sound()), ("Display", Display()), ("Controls", controls)];

        for (int index = 0; index < pages.Length; index++)
        {
            int which = index;
            Button tab = ui.Tab(pages[index].Name, () => Open(which));
            leaves.AddChild(tab);
            ScrollContainer scroll = new() { HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled, FollowFocus = true, CustomMinimumSize = new Vector2(Width, MathF.Max(56, Height - ((services.Art.TextSize - 8) * 4))) };
            pages[index].Page.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            scroll.AddChild(pages[index].Page);
            AddChild(scroll);
            sections.Add((tab, scroll));
        }

        Open(0);
    }

    private void Tell()
    {
        services.Art.Access.Apply(Chosen());
        services.Controls.Apply(Chosen());
        services.Ui.Resize(GetTree().Root);
        Changed?.Invoke();
    }

    private VBoxContainer Sound()
    {
        IUiKit ui = services.Ui;
        VBoxContainer page = ui.Column(3);
        HBoxContainer toggles = ui.Row(8);
        toggles.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
        page.AddChild(toggles);
        CheckBox music = Toggle("Music", chosen.Music, on => chosen = chosen with { Music = on });
        CheckBox sounds = Toggle("Sounds", chosen.Sounds, on => chosen = chosen with { Sounds = on });
        CheckBox ambience = Toggle("Ambience", chosen.Ambience, on => chosen = chosen with { Ambience = on });
        toggles.AddChild(music);
        toggles.AddChild(sounds);
        toggles.AddChild(ambience);
        // Told outright, as the engine's own choice passes over the box beside and leaves the first one out of reach.
        music.FocusNeighborRight = music.GetPathTo(sounds);
        sounds.FocusNeighborLeft = sounds.GetPathTo(music);
        sounds.FocusNeighborRight = sounds.GetPathTo(ambience);
        ambience.FocusNeighborLeft = ambience.GetPathTo(sounds);

        Button storyteller = ui.Button("", () => { });
        page.AddChild(storyteller);
        HBoxContainer local = ui.Row();
        page.AddChild(local);
        local.AddChild(ui.Text("Model", 7));
        model = Field(chosen.Ai.LocalModel, 64);
        local.AddChild(model);
        local.AddChild(ui.Text("Server", 7));
        server = Field(chosen.Ai.LocalServer, 128);
        local.AddChild(server);
        Label about = ui.Text("", 6);
        about.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        about.CustomMinimumSize = new Vector2(Width - 14, 0);
        page.AddChild(about);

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
            Changed?.Invoke();
        };
        Describe();
        return page;
    }

    private VBoxContainer Display()
    {
        IUiKit ui = services.Ui;
        VBoxContainer page = ui.Column(3);
        Button size = ui.Button("", () => { });
        Button palette = ui.Button("", () => { });
        CheckBox motion = Toggle("Reduced motion", chosen.ReducedMotion, on => chosen = chosen with { ReducedMotion = on });
        page.AddChild(size);
        page.AddChild(palette);
        page.AddChild(motion);

        void Describe()
        {
            size.Text = $"Text size: {chosen.TextScale}%";
            palette.Text = $"Colors: {chosen.Palette}";
        }

        size.Pressed += () =>
        {
            chosen = chosen with { TextScale = scales[(Math.Max(0, Array.IndexOf(scales, chosen.TextScale)) + 1) % scales.Length] };
            Describe();
            Tell();
        };
        palette.Pressed += () =>
        {
            chosen = chosen with { Palette = (ColorPalette)(((int)chosen.Palette + 1) % Enum.GetValues<ColorPalette>().Length) };
            Describe();
            Tell();
        };
        Describe();
        return page;
    }

    private LineEdit Field(string text, int length)
        => new LineEdit { Text = text, MaxLength = length, SizeFlagsHorizontal = SizeFlags.ExpandFill }.ShutMenuOnBack();

    private CheckBox Toggle(string text, bool on, Action<bool> set)
    {
        CheckBox box = new() { Text = text, ButtonPressed = on, FocusMode = FocusModeEnum.None };
        box.Toggled += pressed =>
        {
            set(pressed);
            Tell();
        };
        return box;
    }
}
