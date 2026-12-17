namespace Markwardt.TownSim;

/// <summary>The settings screen, the same on the title screen and in the pause menu: music, sounds and the storyteller.</summary>
/// <param name="services">What screens draw on.</param>
/// <param name="settings">What is chosen now.</param>
internal sealed partial class SettingsPanel(ScreenServices services, Settings settings) : VBoxContainer
{
    private CheckBox music = null!;
    private CheckBox sounds = null!;
    private LineEdit model = null!;
    private LineEdit server = null!;
    private AiProvider provider = settings.Ai.Provider;

    /// <summary>Gets how wide the panel is at least.</summary>
    public float Width { get; init; } = 360;

    /// <summary>Gets or sets what is told when a switch or the storyteller is changed.</summary>
    public Action? Changed { get; set; }

    /// <summary>Gets the settings as the panel holds them now.</summary>
    /// <returns>The settings.</returns>
    public Settings Chosen()
        => settings with
        {
            Music = music.ButtonPressed,
            Sounds = sounds.ButtonPressed,
            Ai = new AiSettings { Provider = provider, LocalModel = model.Text.Trim(), LocalServer = server.Text.Trim() },
        };

    /// <inheritdoc />
    public override void _Ready()
    {
        IUiKit ui = services.Ui;
        AddThemeConstantOverride("separation", 3);
        CustomMinimumSize = new Vector2(Width, 0);
        Label heading = ui.Text("Settings", 8, ui.Heading);
        heading.HorizontalAlignment = HorizontalAlignment.Center;
        AddChild(heading);
        HBoxContainer toggles = ui.Row(8);
        toggles.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
        AddChild(toggles);
        music = Toggle("Music", settings.Music);
        toggles.AddChild(music);
        sounds = Toggle("Sounds", settings.Sounds);
        toggles.AddChild(sounds);
        // Told outright, as the engine's own choice passes over the box beside and leaves the first one out of reach.
        music.FocusNeighborRight = music.GetPathTo(sounds);
        sounds.FocusNeighborLeft = sounds.GetPathTo(music);
        music.Toggled += _ => Changed?.Invoke();
        sounds.Toggled += _ => Changed?.Invoke();

        Button storyteller = ui.Button("", () => { });
        AddChild(storyteller);
        HBoxContainer local = ui.Row();
        AddChild(local);
        local.AddChild(ui.Text("Model", 7));
        model = Field(settings.Ai.LocalModel, 64);
        local.AddChild(model);
        local.AddChild(ui.Text("Server", 7));
        server = Field(settings.Ai.LocalServer, 128);
        local.AddChild(server);
        Label about = ui.Text("", 6);
        about.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        AddChild(about);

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
    }

    private LineEdit Field(string text, int length)
        => new LineEdit { Text = text, MaxLength = length, SizeFlagsHorizontal = SizeFlags.ExpandFill }.ShutMenuOnBack();

    private CheckBox Toggle(string text, bool on)
        => new() { Text = text, ButtonPressed = on, FocusMode = FocusModeEnum.None };
}
