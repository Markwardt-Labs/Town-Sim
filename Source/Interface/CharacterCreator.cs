namespace Markwardt.TownSim;

/// <summary>The screen where a player makes their character before a game: first on a machine, or whenever they ask on the title screen.</summary>
/// <param name="services">What screens draw on.</param>
/// <param name="name">The player's name.</param>
/// <param name="start">How the character looks to begin with.</param>
internal sealed partial class CharacterCreator(ScreenServices services, string name, Appearance start) : Control
{
    private AppearanceEditor editor = null!;

    /// <summary>Gets or sets what is done with the look chosen.</summary>
    public Action<Appearance>? Done { get; set; }

    /// <summary>Gets or sets what goes back to the title screen without choosing.</summary>
    public Action? Back { get; set; }

    /// <summary>Gets the controls and the preview.</summary>
    public AppearanceEditor Editor => editor;

    /// <inheritdoc />
    public override void _Ready()
    {
        IUiKit ui = services.Ui;
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        Theme = ui.Theme;

        TextureRect ground = new() { Texture = ImageTexture.CreateFromImage(services.Art.Get("grass0").GetImage()), StretchMode = TextureRect.StretchModeEnum.Tile };
        ground.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        AddChild(ground);

        CenterContainer center = new();
        center.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        AddChild(center);
        PanelContainer panel = ui.Panel();
        center.AddChild(panel);
        VBoxContainer column = ui.Column(4);
        panel.AddChild(column);

        Label title = ui.Text("Make your character", 10, ui.Heading);
        title.HorizontalAlignment = HorizontalAlignment.Center;
        title.TooltipText = $"This is how {name} looks to everyone in the game.";
        column.AddChild(title);

        editor = new AppearanceEditor(services, start, "Done", () => Back?.Invoke()) { Accepted = look => Done?.Invoke(look) };
        column.AddChild(editor);
    }

    /// <inheritdoc />
    public override void _UnhandledInput(InputEvent @event)
    {
        // Esc, or B on a gamepad, goes back as it closes a menu in the game.
        if (@event.IsActionPressed("menu_close"))
        {
            GetViewport().SetInputAsHandled();
            Back?.Invoke();
        }
    }
}
