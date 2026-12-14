namespace Markwardt.TownSim;

/// <summary>Keys, gamepad and mouse used at random, the way a player with all three to hand might.</summary>
/// <param name="random">The source of chance.</param>
/// <param name="root">The screen whose buttons the mouse aims at.</param>
internal sealed class InputDice(Random random, Node root)
{
    private readonly Key[] keys = [Key.Escape, Key.Escape, Key.Enter, Key.KpEnter, Key.Space, Key.Tab, Key.Up, Key.Down, Key.Left, Key.Right, Key.Up, Key.Down, Key.W, Key.A, Key.S, Key.D, Key.E, Key.X, Key.C, Key.I, Key.R, Key.B, Key.J, Key.K, Key.M, Key.N, Key.H, Key.T, Key.F1, Key.F3, Key.F5, Key.Key1, Key.Key2, Key.Key3, Key.Key9, Key.Key0, Key.Minus, Key.Equal, Key.Shift, Key.Backspace, Key.Delete, Key.Home, Key.Q];
    private readonly JoyButton[] buttons = [JoyButton.A, JoyButton.A, JoyButton.A, JoyButton.B, JoyButton.B, JoyButton.X, JoyButton.Y, JoyButton.Back, JoyButton.Start, JoyButton.LeftStick, JoyButton.RightStick, JoyButton.LeftShoulder, JoyButton.RightShoulder, JoyButton.DpadUp, JoyButton.DpadDown, JoyButton.DpadLeft, JoyButton.DpadRight, JoyButton.DpadUp, JoyButton.DpadDown, JoyButton.DpadLeft, JoyButton.DpadRight];
    private readonly JoyAxis[] axes = [JoyAxis.LeftX, JoyAxis.LeftY, JoyAxis.RightX, JoyAxis.RightY, JoyAxis.TriggerLeft, JoyAxis.TriggerRight];
    private readonly List<InputEvent> held = [];

    /// <summary>Does one thing with one of the three.</summary>
    /// <returns>What was done, for the story of a fault.</returns>
    public string Roll()
    {
        // Whatever is held is let go of sooner or later.
        if (held.Count > 0 && random.Next(4) == 0)
        {
            InputEvent up = held[0];
            held.RemoveAt(0);
            Release(up);
            return "release " + up.AsText();
        }

        return random.Next(20) switch
        {
            < 7 => Type(keys[random.Next(keys.Length)]),
            < 12 => Pad(buttons[random.Next(buttons.Length)]),
            12 => Tilt(axes[random.Next(axes.Length)], random.Next(2) == 0 ? -1 : 1),
            13 => Wheel(),
            14 => Move(Somewhere()),
            15 => Click(Somewhere()),
            _ => ClickSomething(),
        };
    }

    /// <summary>Presses a key, and sometimes holds on to it.</summary>
    /// <param name="key">The key.</param>
    /// <param name="keep">Whether it may be held.</param>
    /// <returns>What was done.</returns>
    public string Type(Key key, bool keep = true)
    {
        InputEventKey down = new() { Keycode = key, PhysicalKeycode = key, KeyLabel = key, Pressed = true, Unicode = key is >= Key.Space and <= Key.Z ? (long)key : 0, ShiftPressed = random.Next(20) == 0 };
        Feed(down);
        return Keep((InputEventKey)down.Duplicate(), keep, "key " + key);
    }

    /// <summary>Presses a button of the gamepad, and sometimes holds on to it.</summary>
    /// <param name="button">The button.</param>
    /// <param name="keep">Whether it may be held.</param>
    /// <returns>What was done.</returns>
    public string Pad(JoyButton button, bool keep = true)
    {
        InputEventJoypadButton down = new() { ButtonIndex = button, Pressed = true };
        Feed(down);
        return Keep((InputEventJoypadButton)down.Duplicate(), keep, "pad " + button);
    }

    /// <summary>Lets go of everything.</summary>
    public void LetGo()
    {
        foreach (InputEvent up in held)
        {
            Release(up);
        }

        held.Clear();

        foreach (StringName action in InputMap.GetActions())
        {
            Input.ActionRelease(action);
        }
    }

    private string Keep(InputEvent down, bool keep, string what)
    {
        if (keep && random.Next(8) == 0)
        {
            held.Add(down);
            return what + " held";
        }

        Release(down);
        return what;
    }

    private void Release(InputEvent down)
    {
        switch (down)
        {
            case InputEventKey key:
                key.Pressed = false;
                break;
            case InputEventJoypadButton button:
                button.Pressed = false;
                break;
            case InputEventJoypadMotion motion:
                motion.AxisValue = 0;
                break;
            default:
                break;
        }

        Feed(down);
    }

    private string Tilt(JoyAxis axis, float value)
    {
        InputEventJoypadMotion motion = new() { Axis = axis, AxisValue = value };
        Feed(motion);
        return Keep((InputEventJoypadMotion)motion.Duplicate(), true, $"tilt {axis} {value}");
    }

    private void Feed(InputEvent input)
    {
        Input.ParseInputEvent(input);
        Input.FlushBufferedEvents();
    }

    private Vector2 Somewhere()
        => new(random.Next(480), random.Next(270));

    private string Move(Vector2 to)
    {
        root.GetViewport().PushInput(new InputEventMouseMotion { Position = to, GlobalPosition = to, Relative = new Vector2(1, 1) }, true);
        return $"mouse to {to}";
    }

    private string Click(Vector2 at, MouseButton button = MouseButton.Left)
    {
        Move(at);

        if (random.Next(5) == 0)
        {
            button = MouseButton.Right;
        }

        root.GetViewport().PushInput(new InputEventMouseButton { Position = at, GlobalPosition = at, ButtonIndex = button, Pressed = true, ButtonMask = button == MouseButton.Left ? MouseButtonMask.Left : MouseButtonMask.Right }, true);
        root.GetViewport().PushInput(new InputEventMouseButton { Position = at, GlobalPosition = at, ButtonIndex = button, Pressed = false }, true);
        return $"click {button} at {at}";
    }

    private string Wheel()
    {
        Vector2 at = Somewhere();
        MouseButton way = random.Next(2) == 0 ? MouseButton.WheelUp : MouseButton.WheelDown;
        root.GetViewport().PushInput(new InputEventMouseButton { Position = at, GlobalPosition = at, ButtonIndex = way, Pressed = true, Factor = 1 }, true);
        root.GetViewport().PushInput(new InputEventMouseButton { Position = at, GlobalPosition = at, ButtonIndex = way, Pressed = false, Factor = 1 }, true);
        return $"wheel {way} at {at}";
    }

    private string ClickSomething()
    {
        List<Control> found = [.. root.All<Control>().Where(control => control is BaseButton or LineEdit && control.IsVisibleInTree() && control.GetViewportRect().HasPoint(control.GetGlobalRect().GetCenter()))];

        if (found.Count == 0)
        {
            return Click(Somewhere());
        }

        Control target = found[random.Next(found.Count)];
        string what = target switch { Button button => button.Text, LineEdit => "a text box", _ => target.GetType().Name };
        return $"{Click(target.GetGlobalRect().GetCenter())} on '{what}'";
    }
}
