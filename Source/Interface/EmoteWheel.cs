namespace Markwardt.TownSim;

/// <summary>A ring of gestures around the middle of the screen, opened with a key; one is picked with a click, its number or a gamepad.</summary>
/// <param name="ui">The widgets to draw with.</param>
/// <param name="picked">What is told the number of the gesture picked.</param>
internal sealed partial class EmoteWheel(IUiKit ui, Action<int> picked) : Control
{
    private readonly List<string> gestures = ["Wave", "Heart", "Laugh", "Look out!", "Dance", "Angel"];
    private readonly List<Button> buttons = [];

    /// <summary>Gets a value indicating whether the wheel is open.</summary>
    public bool IsOpen => Visible;

    /// <summary>Gets or sets a value indicating whether a gamepad is in use, which walks the buttons with the focus.</summary>
    public bool Pad { get; set; }

    /// <summary>Gets how many gestures the wheel holds.</summary>
    public int Count => gestures.Count;

    /// <inheritdoc />
    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        Theme = ui.Theme;
        MouseFilter = MouseFilterEnum.Stop;
        Visible = false;
        ZIndex = 2;
        Vector2 size = new(58, 18);

        for (int index = 0; index < gestures.Count; index++)
        {
            float angle = (-MathF.PI / 2) + (index * MathF.Tau / gestures.Count);
            int number = index;
            Button button = ui.Button($"{index + 1} {gestures[index]}", () => Pick(number));
            button.AnchorLeft = button.AnchorRight = button.AnchorTop = button.AnchorBottom = 0.5f;
            Vector2 centre = new(MathF.Round(MathF.Cos(angle) * 84), MathF.Round(MathF.Sin(angle) * 56));
            button.OffsetLeft = centre.X - (size.X / 2);
            button.OffsetRight = centre.X + (size.X / 2);
            button.OffsetTop = centre.Y - (size.Y / 2);
            button.OffsetBottom = centre.Y + (size.Y / 2);
            // Larger text widens a button about its own place on the ring, not away from it to one side.
            button.GrowHorizontal = button.GrowVertical = GrowDirection.Both;
            AddChild(button);
            buttons.Add(button);
        }
    }

    /// <inheritdoc />
    public override void _GuiInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton { Pressed: true })
        {
            Close();
            AcceptEvent();
        }
    }

    /// <summary>Opens the wheel.</summary>
    public void Open()
    {
        Visible = true;
        ui.Navigate(this, Pad);
    }

    /// <summary>Closes the wheel.</summary>
    public void Close()
        => Visible = false;

    /// <summary>Picks a gesture and closes the wheel.</summary>
    /// <param name="number">Which, from 0.</param>
    public void Pick(int number)
    {
        if (number >= 0 && number < gestures.Count)
        {
            Close();
            picked(number);
        }
    }
}
