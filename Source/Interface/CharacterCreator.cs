namespace Markwardt.TownSim;

/// <summary>The screen where a player makes their character for a campaign that does not have one of theirs.</summary>
/// <param name="services">What screens draw on.</param>
/// <param name="name">The name to begin with.</param>
/// <param name="start">How the character looks to begin with.</param>
internal sealed partial class CharacterCreator(ScreenServices services, string name, Attires start) : Control
{
    private readonly float margin = 24;
    private AppearanceEditor? editor;
    private PanelContainer panel = null!;
    private FocusHint hint = null!;
    private bool pointing;

    /// <summary>Gets or sets what is done with the character made.</summary>
    public Action<Newcomer>? Done { get; set; }

    /// <summary>Gets or sets what goes back without making one.</summary>
    public Action? Back { get; set; }

    /// <summary>Gets the controls and the preview.</summary>
    public AppearanceEditor Editor => editor!;

    /// <summary>Gets what the box beside the button in hand says of it, or empty when it is not showing.</summary>
    public string Hinting => hint.Text;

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
        panel = ui.Panel();
        center.AddChild(panel);
        VBoxContainer column = ui.Column(4);
        panel.AddChild(column);

        // Larger text can make the choices taller than the screen, and then the editor scrolls them rather than push the buttons off it.
        AppearanceEditor made = new(services, start, "Done", () => Back?.Invoke(), name) { Most = GetViewportRect().Size.Y - margin };
        made.Accepted = look => Done?.Invoke(new Newcomer { Name = made.Called.Length > 0 ? made.Called : name, Look = look });
        editor = made;
        column.AddChild(made);
        hint = new FocusHint(ui);
        AddChild(hint);
    }

    /// <inheritdoc />
    public override void _Notification(int what)
    {
        // A window pulled to another shape has another height to fit.
        if (what == NotificationResized)
        {
            editor?.Most = Size.Y - margin;
        }
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        // The mouse shows its own tooltips, so the box stands aside until a button or key is pressed again.
        hint.Point(Editor.Walked && !pointing ? GetViewport().GuiGetFocusOwner() : null, panel);
    }

    /// <inheritdoc />
    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventMouseButton or InputEventMouseMotion { Relative: not { X: 0, Y: 0 } })
        {
            pointing = true;
        }
        else if (@event is InputEventKey { Pressed: true } or InputEventJoypadButton { Pressed: true } or InputEventJoypadMotion { AxisValue: > 0.5f or < -0.5f })
        {
            pointing = false;
        }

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
        else if (@event is InputEventKey { Pressed: true, Echo: false, Keycode: >= Key.Key1 and <= Key.Key9 } number && Editor.Go((int)(number.Keycode - Key.Key1)))
        {
            GetViewport().SetInputAsHandled();
        }
    }
}
