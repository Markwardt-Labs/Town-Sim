namespace Markwardt.TownSim;

/// <summary>The screen where a player makes their character for a campaign that does not have one of theirs.</summary>
/// <param name="services">What screens draw on.</param>
/// <param name="name">The name to begin with.</param>
/// <param name="start">How the character looks to begin with.</param>
internal sealed partial class CharacterCreator(ScreenServices services, string name, Appearance start) : Control
{
    private AppearanceEditor editor = null!;

    /// <summary>Gets or sets what is done with the character made.</summary>
    public Action<Newcomer>? Done { get; set; }

    /// <summary>Gets or sets what goes back without making one.</summary>
    public Action? Back { get; set; }

    /// <summary>Gets the controls and the preview.</summary>
    public AppearanceEditor Editor => editor;

    /// <inheritdoc />
    public override void _Ready()
    {
        IUiKit ui = services.Ui;
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        Theme = ui.Theme;
        AddChild(new TitleBackdrop(services.Art.Title));

        CenterContainer center = new();
        center.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        AddChild(center);
        PanelContainer panel = ui.Panel();
        center.AddChild(panel);
        VBoxContainer column = ui.Column(4);
        panel.AddChild(column);

        editor = new AppearanceEditor(services, start, "Done", () => Back?.Invoke(), name, AppearancePart.Body) { Accepted = look => Done?.Invoke(new Newcomer { Name = editor.Called.Length > 0 ? editor.Called : name, Look = look }) };
        column.AddChild(editor);
    }

    /// <inheritdoc />
    public override void _Input(InputEvent @event)
    {
        // A box being typed in takes Escape for itself, so it is answered before the box sees it.
        if (@event is InputEventKey && @event.IsActionPressed("menu_close") && GetViewport().GuiGetFocusOwner() is LineEdit)
        {
            GetViewport().SetInputAsHandled();
            Back?.Invoke();
        }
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
        else if (@event is InputEventKey { Pressed: true, Echo: false, Keycode: >= Key.Key1 and <= Key.Key9 } number && editor.Go((int)(number.Keycode - Key.Key1)))
        {
            GetViewport().SetInputAsHandled();
        }
    }
}
