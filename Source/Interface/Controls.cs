namespace Markwardt.TownSim;

/// <summary>The keys and buttons that do things, as the player has set them. A binding is written as text: <c>key:65</c>, <c>mouse:2</c>, <c>pad:3</c> or <c>axis:0:-1</c>; a slot holds one, or a few joined by <c>|</c>.</summary>
internal interface IControls
{
    /// <summary>Gets how many bindings an action has: two for the keyboard or mouse, then one for the gamepad.</summary>
    int Slots { get; }

    /// <summary>Gets every action that can be set, in the order they are listed.</summary>
    IReadOnlyList<ControlAction> Actions { get; }

    /// <summary>Gets what an action does when nothing is set.</summary>
    /// <param name="action">The action.</param>
    /// <returns>A binding for each slot, empty for none.</returns>
    IReadOnlyList<string> Defaults(string action);

    /// <summary>Gets what an action does now.</summary>
    /// <param name="settings">The settings holding the player's choices.</param>
    /// <param name="action">The action.</param>
    /// <returns>A binding for each slot, empty for none.</returns>
    IReadOnlyList<string> Of(Settings settings, string action);

    /// <summary>Gets the words for a binding.</summary>
    /// <param name="binding">The binding.</param>
    /// <returns>Its name, or a dash for none.</returns>
    string Name(string binding);

    /// <summary>Gets the few letters a key cap shows for what an action answers to now, on the keyboard or on the gamepad.</summary>
    /// <param name="action">The action.</param>
    /// <param name="pad">Whether a gamepad is in use.</param>
    /// <returns>The key's or button's short name, or empty when the action has none there.</returns>
    string Cap(string action, bool pad);

    /// <summary>Tells whether a binding fits a slot: the keyboard's slots take keys and mouse buttons, the gamepad's takes buttons and sticks.</summary>
    /// <param name="slot">The slot.</param>
    /// <param name="binding">The binding.</param>
    /// <returns>True when it does.</returns>
    bool Fits(int slot, string binding);

    /// <summary>Finds which other action already uses a binding.</summary>
    /// <param name="settings">The settings.</param>
    /// <param name="action">The action about to take it.</param>
    /// <param name="binding">The binding.</param>
    /// <returns>The name of the action using it, or null when none does.</returns>
    string? Taken(Settings settings, string action, string binding);

    /// <summary>Sets one slot of an action.</summary>
    /// <param name="settings">The settings.</param>
    /// <param name="action">The action.</param>
    /// <param name="slot">The slot.</param>
    /// <param name="binding">The binding, or empty for none.</param>
    /// <returns>The settings with it set.</returns>
    Settings Bind(Settings settings, string action, int slot, string binding);

    /// <summary>Gives every action back its own keys.</summary>
    /// <param name="settings">The settings.</param>
    /// <returns>The settings with no choices.</returns>
    Settings Reset(Settings settings);

    /// <summary>Makes the input map follow the settings.</summary>
    /// <param name="settings">The settings.</param>
    void Apply(Settings settings);

    /// <summary>Reads a binding from what the player pressed.</summary>
    /// <param name="input">The event.</param>
    /// <returns>The binding, or null when it is not a press that can be one.</returns>
    string? Capture(InputEvent input);
}

/// <inheritdoc />
internal sealed class Controls : IControls
{
    private readonly string[] buttons = ["A", "B", "X", "Y", "Select", "Guide", "Start", "Left stick", "Right stick", "Left bumper", "Right bumper", "Pad up", "Pad down", "Pad left", "Pad right"];
    private readonly string[] sticks = ["Left stick", "Left stick", "Right stick", "Right stick", "Left trigger", "Right trigger"];
    private readonly string[] buttonCaps = ["A", "B", "X", "Y", "Se", "Gd", "St", "L3", "R3", "LB", "RB", "D↑", "D↓", "D←", "D→"];

    /// <inheritdoc />
    public int Slots { get; } = 3;

    /// <inheritdoc />
    public IReadOnlyList<ControlAction> Actions { get; } =
    [
        new("move_up", "Move up", "Movement"),
        new("move_down", "Move down", "Movement"),
        new("move_left", "Move left", "Movement"),
        new("move_right", "Move right", "Movement"),
        new("sprint", "Sprint", "Movement"),
        new("use_tool", "Use tool", "Actions"),
        new("interact", "Interact", "Actions"),
        new("next_item", "Next item", "Actions"),
        new("previous_item", "Previous item", "Actions"),
        new("mount", "Mount", "Actions"),
        new("next_ride", "Next ride", "Actions"),
        new("move_on", "Move on", "Actions"),
        new("tile_marker", "Tile marker", "Actions"),
        new("emote", "Emote wheel", "Actions"),
        new("combat_attire", "Combat attire", "Actions"),
        new("dodge", "Dodge roll", "Actions"),
        new("orders", "Orders", "Actions"),
        new("chat", "Chat", "Actions"),
        new("inventory", "Pack", "Pages"),
        new("character", "Character", "Pages"),
        new("journal", "Journal", "Pages"),
        new("map", "Map", "Pages"),
        new("calendar", "Calendar", "Pages"),
        new("songs", "Songs", "Pages"),
        new("mission", "Mission", "Pages"),
        new("menu_close", "Back or pause", "Pages"),
        .. Enumerable.Range(1, 12).Select(number => new ControlAction($"slot_{number}", $"Slot {number}", "Hotbar")),
        .. Enumerable.Range(1, 6).Select(number => new ControlAction($"gesture_{number}", $"Gesture {number}", "Gestures")),
    ];

    /// <inheritdoc />
    public IReadOnlyList<string> Defaults(string action)
    {
        List<string> keys = [];
        List<string> pad = [];

        if (Godot.ProjectSettings.HasSetting($"input/{action}") && Godot.ProjectSettings.GetSetting($"input/{action}").AsGodotDictionary() is { } found && found.ContainsKey("events"))
        {
            foreach (Variant each in found["events"].AsGodotArray())
            {
                if (Capture(each.As<InputEvent>(), true) is { } binding)
                {
                    (Fits(2, binding) ? pad : keys).Add(binding);
                }
            }
        }

        return [keys.ElementAtOrDefault(0) ?? "", keys.ElementAtOrDefault(1) ?? "", string.Join('|', pad)];
    }

    /// <inheritdoc />
    public IReadOnlyList<string> Of(Settings settings, string action)
        => settings.Bindings.TryGetValue(action, out IReadOnlyList<string>? chosen) && chosen.Count == Slots ? chosen : Defaults(action);

    /// <inheritdoc />
    public string Name(string binding)
    {
        string[] parts = binding.Split('|', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length == 0)
        {
            return "-";
        }

        return parts.Length > 1 ? $"{Describe(parts[0])} +" : Describe(parts[0]);
    }

    /// <inheritdoc />
    public string Cap(string action, bool pad)
    {
        if (!InputMap.HasAction(action))
        {
            return "";
        }

        foreach (InputEvent input in InputMap.ActionGetEvents(action))
        {
            string? cap = input switch
            {
                InputEventKey key when !pad => OS.GetKeycodeString(key.PhysicalKeycode),
                InputEventJoypadButton button when pad => (int)button.ButtonIndex is var number && number >= 0 && number < buttonCaps.Length ? buttonCaps[number] : $"{number}",
                InputEventJoypadMotion stick when pad => stick.Axis switch
                {
                    JoyAxis.TriggerLeft => "LT",
                    JoyAxis.TriggerRight => "RT",
                    JoyAxis.LeftX => stick.AxisValue < 0 ? "L←" : "L→",
                    JoyAxis.LeftY => stick.AxisValue < 0 ? "L↑" : "L↓",
                    JoyAxis.RightX => stick.AxisValue < 0 ? "R←" : "R→",
                    JoyAxis.RightY => stick.AxisValue < 0 ? "R↑" : "R↓",
                    _ => $"{(int)stick.Axis}",
                },
                _ => null,
            };

            if (cap is not null)
            {
                return cap;
            }
        }

        return "";
    }

    /// <inheritdoc />
    public bool Fits(int slot, string binding)
        => binding.Length == 0 || binding.Split('|').All(part => slot >= Slots - 1 ? part.StartsWith("pad:", StringComparison.Ordinal) || part.StartsWith("axis:", StringComparison.Ordinal) : part.StartsWith("key:", StringComparison.Ordinal) || part.StartsWith("mouse:", StringComparison.Ordinal));

    /// <inheritdoc />
    public string? Taken(Settings settings, string action, string binding)
    {
        string[] wanted = binding.Split('|', StringSplitOptions.RemoveEmptyEntries);

        foreach (ControlAction other in Actions.Where(other => other.Id != action))
        {
            if (Of(settings, other.Id).SelectMany(slot => slot.Split('|', StringSplitOptions.RemoveEmptyEntries)).Intersect(wanted).Any())
            {
                return other.Name;
            }
        }

        return null;
    }

    /// <inheritdoc />
    public Settings Bind(Settings settings, string action, int slot, string binding)
    {
        List<string> slots = [.. Of(settings, action)];
        slots[slot] = binding;
        Dictionary<string, IReadOnlyList<string>> bindings = new(settings.Bindings) { [action] = slots };
        return settings with { Bindings = bindings };
    }

    /// <inheritdoc />
    public Settings Reset(Settings settings)
        => settings with { Bindings = new Dictionary<string, IReadOnlyList<string>>() };

    /// <inheritdoc />
    public void Apply(Settings settings)
    {
        foreach (ControlAction action in Actions)
        {
            if (!InputMap.HasAction(action.Id))
            {
                InputMap.AddAction(action.Id, 0.3f);
            }

            InputMap.ActionEraseEvents(action.Id);

            foreach (string part in Of(settings, action.Id).SelectMany(slot => slot.Split('|', StringSplitOptions.RemoveEmptyEntries)))
            {
                if (Parse(part) is { } input)
                {
                    InputMap.ActionAddEvent(action.Id, input);
                }
            }
        }
    }

    /// <inheritdoc />
    public string? Capture(InputEvent input)
        => Capture(input, false);

    private string? Capture(InputEvent input, bool stored)
        => input switch
        {
            InputEventKey key when stored || key is { Pressed: true, Echo: false } => $"key:{(int)(key.PhysicalKeycode != Key.None ? key.PhysicalKeycode : key.Keycode)}",
            InputEventMouseButton click when stored || (click.Pressed && click.ButtonIndex != MouseButton.Left) => $"mouse:{(int)click.ButtonIndex}",
            InputEventJoypadButton pad when stored || pad.Pressed => $"pad:{(int)pad.ButtonIndex}",
            InputEventJoypadMotion stick when stored || MathF.Abs(stick.AxisValue) > 0.6f => $"axis:{(int)stick.Axis}:{(stick.AxisValue < 0 ? -1 : 1)}",
            _ => null,
        };

    private InputEvent? Parse(string binding)
    {
        string[] parts = binding.Split(':');

        if (parts.Length < 2 || !int.TryParse(parts[1], out int number))
        {
            return null;
        }

        return parts[0] switch
        {
            "key" => new InputEventKey { PhysicalKeycode = (Key)number },
            "mouse" => new InputEventMouseButton { ButtonIndex = (MouseButton)number },
            "pad" => new InputEventJoypadButton { ButtonIndex = (JoyButton)number },
            "axis" when parts.Length == 3 && int.TryParse(parts[2], out int sign) => new InputEventJoypadMotion { Axis = (JoyAxis)number, AxisValue = sign },
            _ => null,
        };
    }

    private string Describe(string binding)
    {
        string[] parts = binding.Split(':');

        if (parts.Length < 2 || !int.TryParse(parts[1], out int number))
        {
            return "-";
        }

        return parts[0] switch
        {
            "key" => OS.GetKeycodeString((Key)number),
            "mouse" => (MouseButton)number switch { MouseButton.Right => "Right click", MouseButton.Middle => "Middle click", MouseButton.WheelUp => "Wheel up", MouseButton.WheelDown => "Wheel down", _ => $"Mouse {number}" },
            "pad" => number >= 0 && number < buttons.Length ? buttons[number] : $"Button {number}",
            "axis" => $"{(number >= 0 && number < sticks.Length ? sticks[number] : $"Axis {number}")}{(number < 4 ? parts.ElementAtOrDefault(2) switch { "-1" => number % 2 == 0 ? " left" : " up", _ => number % 2 == 0 ? " right" : " down" } : "")}",
            _ => "-",
        };
    }
}
