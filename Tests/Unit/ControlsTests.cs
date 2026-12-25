namespace Markwardt.TownSim;

/// <summary>Tests of the keys and buttons the player can set.</summary>
internal sealed class ControlsTests(Node testScene) : TestClass(testScene)
{
    private readonly IControls controls = new Controls();

    /// <summary>Every action the game reads is listed to be set, by a plain name, and has a key of its own to start with.</summary>
    [Test]
    public void EveryActionIsListed()
    {
        HashSet<string> listed = [.. controls.Actions.Select(action => action.Id)];
        listed.Count.ShouldBe(controls.Actions.Count);

        foreach (string action in InputMap.GetActions().Select(name => name.ToString()).Where(name => !name.StartsWith("ui_", StringComparison.Ordinal) && !name.StartsWith("spatial_editor", StringComparison.Ordinal) && !name.StartsWith("scene_", StringComparison.Ordinal)))
        {
            if (Godot.ProjectSettings.HasSetting($"input/{action}"))
            {
                listed.ShouldContain(action);
            }
        }

        foreach (ControlAction action in controls.Actions)
        {
            action.Name.ShouldNotContain("_");
            controls.Defaults(action.Id).Count.ShouldBe(controls.Slots);
            controls.Defaults(action.Id).ShouldContain(slot => slot.Length > 0, action.Id);
        }
    }

    /// <summary>The keys the game starts with share nothing between one action and another, so that the defaults are not a conflict.</summary>
    [Test]
    public void TheDefaultsDoNotCollide()
    {
        Settings plain = new();

        foreach (ControlAction action in controls.Actions)
        {
            foreach (string slot in controls.Of(plain, action.Id).Where(slot => slot.Length > 0))
            {
                controls.Taken(plain, action.Id, slot).ShouldBeNull($"{action.Id} {slot}");
            }
        }
    }

    /// <summary>Everything play needs has a button, stick or trigger of its own to start with, no two actions share one, and each has letters for a key cap.</summary>
    [Test]
    public void TheGamepadReachesEverythingPlayNeeds()
    {
        List<string> used = [];

        foreach (string action in (string[])["move_up", "move_down", "move_left", "move_right", "sprint", "use_tool", "interact", "next_item", "previous_item", "inventory", "journal", "map", "menu_close", "mount", "dodge", "orders", "emote", "move_on", "mission", "combat_attire"])
        {
            string[] pad = controls.Defaults(action)[controls.Slots - 1].Split('|', StringSplitOptions.RemoveEmptyEntries);
            pad.ShouldNotBeEmpty(action);
            used.AddRange(pad);
        }

        used.ShouldBeUnique();
        controls.Defaults("dodge")[2].ShouldBe("axis:5:1");
        controls.Defaults("sprint")[2].ShouldBe("axis:4:1");
        controls.Apply(new Settings());
        controls.Cap("mission", false).ShouldBe("Q");
        controls.Cap("mission", true).ShouldBe("R↓");
        controls.Cap("combat_attire", true).ShouldBe("R→");
        controls.Cap("dodge", true).ShouldBe("RT");
        controls.Cap("tile_marker", true).ShouldBeEmpty();
    }

    /// <summary>A stick or trigger pushed out presses once until it comes back, and a slanting push only the way it leans furthest.</summary>
    [Test]
    public void AStickPressesOnceAPush()
    {
        Flicks flicks = new();
        bool Tilt(JoyAxis axis, float value)
            => flicks.Read(new InputEventJoypadMotion { Axis = axis, AxisValue = value });

        Tilt(JoyAxis.RightY, 0.5f).ShouldBeFalse("not far enough");
        Tilt(JoyAxis.RightY, 0.7f).ShouldBeTrue();
        Tilt(JoyAxis.RightY, 1).ShouldBeFalse();
        Tilt(JoyAxis.RightY, 0.5f).ShouldBeFalse();
        Tilt(JoyAxis.RightY, 0.9f).ShouldBeFalse("a waver is the same push");
        Tilt(JoyAxis.RightX, 0.7f).ShouldBeFalse("the stick leans down more than across");
        Tilt(JoyAxis.RightY, -0.9f).ShouldBeTrue("thrown to the other side");
        Tilt(JoyAxis.RightY, 0).ShouldBeFalse();
        Tilt(JoyAxis.RightY, -0.9f).ShouldBeTrue();
        Tilt(JoyAxis.TriggerRight, 0.8f).ShouldBeTrue();
        Tilt(JoyAxis.TriggerRight, 1).ShouldBeFalse();
    }

    /// <summary>A key is set to one slot, a key already in use is refused by naming its owner, and a slot can be emptied.</summary>
    [Test]
    public void ABindingIsSetAndConflictsAreFound()
    {
        Settings plain = new();
        controls.Name(controls.Of(plain, "move_up")[0]).ShouldBe("W");
        string taken = controls.Of(plain, "move_down")[0];
        controls.Taken(plain, "move_up", taken).ShouldBe("Move down");
        controls.Taken(plain, "move_down", taken).ShouldBeNull();

        Settings changed = controls.Bind(plain, "move_up", 0, "key:84");
        controls.Of(changed, "move_up")[0].ShouldBe("key:84");
        controls.Of(changed, "move_up")[1].ShouldBe(controls.Of(plain, "move_up")[1]);
        controls.Of(changed, "move_left").ShouldBe(controls.Of(plain, "move_left"));
        controls.Taken(changed, "interact", "key:84").ShouldBe("Move up");

        Settings cleared = controls.Bind(changed, "move_up", 0, "");
        controls.Name(controls.Of(cleared, "move_up")[0]).ShouldBe("-");
        controls.Reset(changed).Bindings.ShouldBeEmpty();
    }

    /// <summary>Keys and mouse buttons go in the keyboard's slots and buttons and sticks in the gamepad's.</summary>
    [Test]
    public void SlotsTakeTheirOwnKindOfInput()
    {
        controls.Fits(0, "key:65").ShouldBeTrue();
        controls.Fits(1, "mouse:2").ShouldBeTrue();
        controls.Fits(2, "pad:3").ShouldBeTrue();
        controls.Fits(2, "axis:4:1").ShouldBeTrue();
        controls.Fits(2, "key:65").ShouldBeFalse();
        controls.Fits(0, "pad:3").ShouldBeFalse();

        controls.Capture(new InputEventKey { PhysicalKeycode = Key.G, Pressed = true }).ShouldBe($"key:{(int)Key.G}");
        controls.Capture(new InputEventKey { PhysicalKeycode = Key.G, Pressed = false }).ShouldBeNull();
        controls.Capture(new InputEventKey { PhysicalKeycode = Key.G, Pressed = true, Echo = true }).ShouldBeNull();
        controls.Capture(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = true }).ShouldBeNull();
        controls.Capture(new InputEventMouseButton { ButtonIndex = MouseButton.Right, Pressed = true }).ShouldBe("mouse:2");
        controls.Capture(new InputEventJoypadButton { ButtonIndex = JoyButton.X, Pressed = true }).ShouldBe("pad:2");
        controls.Capture(new InputEventJoypadMotion { Axis = JoyAxis.LeftX, AxisValue = -0.9f }).ShouldBe("axis:0:-1");
        controls.Capture(new InputEventJoypadMotion { Axis = JoyAxis.LeftX, AxisValue = 0.2f }).ShouldBeNull();
        controls.Name("axis:0:-1").ShouldBe("Left stick left");
        controls.Name("pad:0").ShouldBe("A");
    }

    /// <summary>Applying the choices changes what the engine answers to, and applying none gives the defaults back.</summary>
    [Test]
    public void ApplyingMovesTheInputMap()
    {
        Settings changed = controls.Bind(new Settings(), "tile_marker", 0, $"key:{(int)Key.Z}");

        try
        {
            controls.Apply(changed);
            InputMap.ActionHasEvent("tile_marker", new InputEventKey { PhysicalKeycode = Key.Z, Pressed = true }).ShouldBeTrue();
            InputMap.ActionHasEvent("tile_marker", new InputEventKey { PhysicalKeycode = Key.V, Pressed = true }).ShouldBeFalse();
            new InputEventKey { PhysicalKeycode = Key.Z, Pressed = true }.IsActionPressed("tile_marker").ShouldBeTrue();
        }
        finally
        {
            controls.Apply(controls.Reset(changed));
        }

        new InputEventKey { PhysicalKeycode = Key.V, Pressed = true }.IsActionPressed("tile_marker").ShouldBeTrue();
        new InputEventKey { PhysicalKeycode = Key.Key3, Pressed = true }.IsActionPressed("slot_3").ShouldBeTrue();
        new InputEventKey { PhysicalKeycode = Key.F2, Pressed = true }.IsActionPressed("gesture_2").ShouldBeTrue();
    }

    /// <summary>The choices are written with the settings and read back whole, and a settings file from before them still loads.</summary>
    [Test]
    public void TheChoicesAreKeptWithTheSettings()
    {
        using TempFolder folder = new();
        SettingsStore store = new(new GameJson(), folder.Data);
        Settings chosen = controls.Bind(new Settings { TextScale = 150, Palette = ColorPalette.Tritanopia, ReducedMotion = true, Ambience = false }, "emote", 2, "pad:3");
        store.Save(chosen);
        Settings loaded = store.Load();

        loaded.TextScale.ShouldBe(150);
        loaded.Palette.ShouldBe(ColorPalette.Tritanopia);
        loaded.ReducedMotion.ShouldBeTrue();
        loaded.Ambience.ShouldBeFalse();
        controls.Of(loaded, "emote")[2].ShouldBe("pad:3");
        controls.Of(loaded, "chat").ShouldBe(controls.Defaults("chat"));

        File.WriteAllText(Path.Combine(folder.Root, "settings.json"), "{\"Music\":false,\"Key\":\"abc\"}");
        Settings old = store.Load();
        old.Music.ShouldBeFalse();
        old.TextScale.ShouldBe(100);
        old.Palette.ShouldBe(ColorPalette.Standard);
        old.Bindings.ShouldBeEmpty();
    }
}
