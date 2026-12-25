namespace Markwardt.TownSim;

/// <summary>A ring of orders for the friend who is along, opened with a key; one is picked with a click, its number or a gamepad.</summary>
/// <param name="ui">The widgets to draw with.</param>
/// <param name="picked">What is told the number of the order picked.</param>
internal sealed partial class OrderWheel(IUiKit ui, Action<int> picked) : Control
{
    private readonly List<string> orders = ["Follow", "Attack", "Hold Fire", "Stay"];

    /// <summary>Gets a value indicating whether the wheel is open.</summary>
    public bool IsOpen => Visible;

    /// <summary>Gets or sets a value indicating whether a gamepad is in use, which walks the buttons with the focus.</summary>
    public bool Pad { get; set; }

    /// <summary>Gets how many orders the wheel holds.</summary>
    public int Count => orders.Count;

    /// <inheritdoc />
    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        Theme = ui.Theme;
        MouseFilter = MouseFilterEnum.Stop;
        Visible = false;
        ZIndex = 2;
        Vector2 size = new(58, 18);

        for (int index = 0; index < orders.Count; index++)
        {
            float angle = (-MathF.PI / 2) + (index * MathF.Tau / orders.Count);
            int number = index;
            Button button = ui.Button($"{index + 1} {orders[index]}", () => Pick(number));
            button.AnchorLeft = button.AnchorRight = button.AnchorTop = button.AnchorBottom = 0.5f;
            Vector2 centre = new(MathF.Round(MathF.Cos(angle) * 70), MathF.Round(MathF.Sin(angle) * 44));
            button.OffsetLeft = centre.X - (size.X / 2);
            button.OffsetRight = centre.X + (size.X / 2);
            button.OffsetTop = centre.Y - (size.Y / 2);
            button.OffsetBottom = centre.Y + (size.Y / 2);
            // Larger text widens a button about its own place on the ring, not away from it to one side.
            button.GrowHorizontal = button.GrowVertical = GrowDirection.Both;
            AddChild(button);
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

    /// <summary>Picks an order and closes the wheel.</summary>
    /// <param name="number">Which, from 0.</param>
    public void Pick(int number)
    {
        if (number >= 0 && number < orders.Count)
        {
            Close();
            picked(number);
        }
    }
}
