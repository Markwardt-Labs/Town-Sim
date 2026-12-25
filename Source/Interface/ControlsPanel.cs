namespace Markwardt.TownSim;

/// <summary>The list of everything that can be done with a key or button, each with the keys and button that do it, to be pressed and then set by pressing another.</summary>
/// <param name="services">What screens draw on.</param>
/// <param name="settings">What is chosen now.</param>
internal sealed partial class ControlsPanel(ScreenServices services, Settings settings) : VBoxContainer
{
    private readonly Dictionary<(string Action, int Slot), Button> cells = [];
    private Settings chosen = settings;
    private (string Action, int Slot)? listening;
    private float waited;
    private Label note = null!;
    private bool stacked;

    /// <summary>Gets the actions left out of the list, for what the player has not come to yet.</summary>
    public IReadOnlyList<string> Without { get; init; } = [];

    /// <summary>Gets or sets what is told when a binding is changed.</summary>
    public Action? Changed { get; set; }

    /// <summary>Gets the settings as the list holds them now.</summary>
    /// <returns>The settings.</returns>
    public Settings Chosen()
        => chosen;

    /// <summary>Gets the action that waits for a key or button, or null for none.</summary>
    public string? Listening => listening?.Action;

    /// <summary>Starts waiting for a key or button for one slot of an action.</summary>
    /// <param name="action">The action.</param>
    /// <param name="slot">The slot.</param>
    public void Listen(string action, int slot)
    {
        Stop();
        listening = (action, slot);
        waited = 0;
        note.Text = "";
        cells[(action, slot)].Text = "...";
    }

    /// <summary>Gives a pressed key or button to what is waiting for one.</summary>
    /// <param name="input">The event.</param>
    /// <returns>True when it was taken, which keeps the game from also acting on it.</returns>
    public bool Take(InputEvent input)
    {
        if (listening is not { } slot)
        {
            return false;
        }

        if (input is InputEventKey { Pressed: true, Echo: false, PhysicalKeycode: Key.Escape })
        {
            Stop();
            return true;
        }

        // A gamepad has nothing to give a keyboard's slot, so its button leaves the slot as it was rather than doing nothing until the wait runs out.
        if (input is InputEventJoypadButton { Pressed: true } && slot.Slot < services.Controls.Slots - 1)
        {
            Stop();
            return true;
        }

        string? binding = input is InputEventKey { Pressed: true, Echo: false, PhysicalKeycode: Key.Backspace or Key.Delete } ? "" : services.Controls.Capture(input);

        if (binding is null)
        {
            return input is InputEventKey or InputEventJoypadButton or InputEventMouseButton;
        }

        if (!services.Controls.Fits(slot.Slot, binding))
        {
            return true;
        }

        if (binding.Length > 0 && services.Controls.Taken(chosen, slot.Action, binding) is { } other)
        {
            Stop();
            note.Text = $"{services.Controls.Name(binding)} is {other}";
            return true;
        }

        chosen = services.Controls.Bind(chosen, slot.Action, slot.Slot, binding);
        Stop();
        Relabel();
        services.Controls.Apply(chosen);
        Changed?.Invoke();
        return true;
    }

    /// <summary>Lays the list out again once the text size chosen wants the keys beside their names where they were under them, or the other way.</summary>
    public void Arrange()
    {
        if (stacked == services.Art.Access.TextScale > 100)
        {
            return;
        }

        Stop();

        foreach (Node row in GetChildren().Skip(1))
        {
            RemoveChild(row);
            row.QueueFree();
        }

        cells.Clear();
        Fill();
    }

    /// <inheritdoc />
    public override void _Ready()
    {
        IUiKit ui = services.Ui;
        AddThemeConstantOverride("separation", 2);
        HBoxContainer top = ui.Row(4);
        AddChild(top);
        top.AddChild(ui.Button("Defaults", () =>
        {
            chosen = services.Controls.Reset(chosen);
            services.Controls.Apply(chosen);
            Stop();
            Relabel();
            Changed?.Invoke();
        }));
        note = ui.Text("", 6, ui.Bad);
        note.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        top.AddChild(note);
        Fill();
    }

    /// <inheritdoc />
    public override void _Input(InputEvent @event)
    {
        if (Take(@event))
        {
            GetViewport().SetInputAsHandled();
        }
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        waited += (float)delta;

        if (listening is not null && waited > 8)
        {
            Stop();
        }
    }

    private void Stop()
    {
        if (listening is { } slot && cells.TryGetValue(slot, out Button? cell) && IsInstanceValid(cell))
        {
            cell.Text = services.Controls.Name(services.Controls.Of(chosen, slot.Action)[slot.Slot]);
        }

        listening = null;
    }

    private string Tip(string action, string binding)
        => $"{action}: {string.Join(" / ", binding.Split('|', StringSplitOptions.RemoveEmptyEntries).Select(part => services.Controls.Name(part)))}";

    private void Relabel()
    {
        foreach (((string action, int slot), Button cell) in cells)
        {
            string binding = services.Controls.Of(chosen, action)[slot];
            cell.Text = services.Controls.Name(binding);
            cell.TooltipText = Tip(services.Controls.Actions.First(each => each.Id == action).Name, binding);
        }
    }

    // Larger text leaves no room for three keys beside a name, so they go under it, across the whole width.
    private void Fill()
    {
        IUiKit ui = services.Ui;
        string group = "";
        stacked = services.Art.Access.TextScale > 100;

        foreach (ControlAction action in services.Controls.Actions.Where(each => !Without.Contains(each.Id)))
        {
            if (action.Group != group)
            {
                group = action.Group;
                Label heading = ui.Text(group, 7, ui.Heading);
                AddChild(heading);
            }

            HBoxContainer row = ui.Row(2);
            Label name = ui.Text(action.Name, 7);

            if (stacked)
            {
                AddChild(name);
                AddChild(row);
            }
            else
            {
                AddChild(row);
                name.CustomMinimumSize = new Vector2(70, 0);
                name.SizeFlagsHorizontal = SizeFlags.ExpandFill;
                row.AddChild(name);
            }

            IReadOnlyList<string> bindings = services.Controls.Of(chosen, action.Id);

            for (int slot = 0; slot < services.Controls.Slots; slot++)
            {
                int which = slot;
                Button cell = ui.Button(services.Controls.Name(bindings[slot]), () => Listen(action.Id, which));
                cell.CustomMinimumSize = new Vector2(slot == services.Controls.Slots - 1 ? 80 : 46, 0);
                cell.SizeFlagsHorizontal = stacked ? SizeFlags.ExpandFill : SizeFlags.Fill;
                cell.SizeFlagsStretchRatio = cell.CustomMinimumSize.X;
                cell.ClipText = true;
                cell.TooltipText = Tip(action.Name, bindings[slot]);
                row.AddChild(cell);
                cells[(action.Id, slot)] = cell;
            }
        }
    }
}
