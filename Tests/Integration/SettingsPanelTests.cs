namespace Markwardt.TownSim;

/// <summary>Tests of the settings screen: its sections, setting a key, and getting to every button with a gamepad.</summary>
internal sealed class SettingsPanelTests(Node testScene) : TestClass(testScene)
{
    private ScreenServices screens = null!;

    /// <summary>Loads the art.</summary>
    /// <returns>A task for the loading.</returns>
    [SetupAll]
    public async Task Load()
        => screens = await TestScreens.Load();

    /// <summary>Lets the art go while the engine is still up.</summary>
    [CleanupAll]
    public void Release()
    {
        screens = null!;
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>The tabs show one section at a time, and the display choices are kept in what the panel chooses.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheSectionsAreShownOneAtATime()
    {
        SettingsPanel panel = new(screens, new Settings()) { Height = 90 };
        TestScene.AddChild(panel);
        await TestScene.Frames(2);

        try
        {
            panel.Controls.IsVisibleInTree().ShouldBeFalse();
            panel.Controls.IsVisibleInTree().ShouldBeFalse();
            panel.Open(2);
            await TestScene.Frames(1);
            panel.Section.ShouldBe(2);
            panel.Controls.IsVisibleInTree().ShouldBeTrue();

            panel.Open(1);
            panel.Press("Text Size: 100%");
            panel.Press("Colors: Standard");
            panel.Press("Reduced Motion");
            Settings chosen = panel.Chosen();
            chosen.TextScale.ShouldBe(125);
            chosen.Palette.ShouldBe(ColorPalette.Deuteranopia);
            screens.Art.Access.TextScale.ShouldBe(125);
            panel.All<CheckBox>().First(box => box.Text == "Reduced Motion").ButtonPressed = true;
            panel.Chosen().ReducedMotion.ShouldBeTrue();
            screens.Art.Access.ReducedMotion.ShouldBeTrue();
            panel.All<CheckBox>().First(box => box.Text == "Fullscreen").ButtonPressed = true;
            panel.Chosen().Fullscreen.ShouldBeTrue();
            ((FakeDisplayMode)screens.DisplayMode).Full.ShouldBe(true);
            panel.All<CheckBox>().First(box => box.Text == "Fullscreen").ButtonPressed = false;
            ((FakeDisplayMode)screens.DisplayMode).Full.ShouldBe(false);
        }
        finally
        {
            screens.Art.Access.Apply(new Settings());
            panel.QueueFree();
        }
    }

    /// <summary>A key pressed after choosing a slot is set there, one in use is refused with the owner named, Escape gives up and Defaults sets everything back.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task AKeyIsSetRefusedAndReset()
    {
        SettingsPanel panel = new(screens, new Settings());
        TestScene.AddChild(panel);
        await TestScene.Frames(2);

        try
        {
            ControlsPanel list = panel.Controls;
            list.Listen("tile_marker", 0);
            list.Listening.ShouldBe("tile_marker");
            list.Take(new InputEventKey { PhysicalKeycode = Key.W, Pressed = true }).ShouldBeTrue();
            list.Listening.ShouldBeNull();
            panel.Chosen().Bindings.ShouldBeEmpty();
            list.All<Label>().Any(label => label.Text == "W is Move up").ShouldBeTrue();

            list.Listen("tile_marker", 0);
            list.Take(new InputEventKey { PhysicalKeycode = Key.Z, Pressed = true }).ShouldBeTrue();
            screens.Controls.Name(screens.Controls.Of(panel.Chosen(), "tile_marker")[0]).ShouldBe("Z");
            new InputEventKey { PhysicalKeycode = Key.Z, Pressed = true }.IsActionPressed("tile_marker").ShouldBeTrue();
            list.All<Button>().Any(button => button.Text == "Z").ShouldBeTrue();

            list.Listen("chat", 1);
            list.Take(new InputEventKey { PhysicalKeycode = Key.Escape, Pressed = true }).ShouldBeTrue();
            list.Listening.ShouldBeNull();

            list.Listen("chat", 1);
            list.Take(new InputEventKey { PhysicalKeycode = Key.Backspace, Pressed = true }).ShouldBeTrue();
            screens.Controls.Of(panel.Chosen(), "chat")[1].ShouldBe("");

            list.Listen("emote", 2);
            list.Take(new InputEventKey { PhysicalKeycode = Key.A, Pressed = true }).ShouldBeTrue();
            screens.Controls.Of(panel.Chosen(), "emote")[2].ShouldBe(screens.Controls.Defaults("emote")[2]);
            list.Take(new InputEventJoypadButton { ButtonIndex = JoyButton.Guide, Pressed = true }).ShouldBeTrue();
            screens.Controls.Of(panel.Chosen(), "emote")[2].ShouldBe("pad:5");

            list.Press("Defaults");
            panel.Chosen().Bindings.ShouldBeEmpty();
            new InputEventKey { PhysicalKeycode = Key.V, Pressed = true }.IsActionPressed("tile_marker").ShouldBeTrue();
            new InputEventKey { PhysicalKeycode = Key.Z, Pressed = true }.IsActionPressed("tile_marker").ShouldBeFalse();
        }
        finally
        {
            screens.Controls.Apply(new Settings());
            panel.QueueFree();
        }
    }

    /// <summary>With a gamepad every button of every section can be reached from the tabs by moving the focus.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    [Timeout(120000)]
    public async Task EverySectionIsReachedByFocus()
    {
        MainMenu title = new(screens, ["old"], new Settings(), "Fernhollow", "", TitlePage.Settings);
        TestScene.AddChild(title);
        await TestScene.Frames(3);
        SettingsPanel panel = title.All<SettingsPanel>().First();
        screens.Ui.Navigate(title, true);

        try
        {
            foreach (int section in (int[])[0, 1, 2])
            {
                panel.Open(section);
                await TestScene.Frames(2);
                List<Button> wanted = [.. panel.All<BaseButton>().OfType<Button>().Where(button => button.IsVisibleInTree() && !button.Disabled)];
                wanted.Count.ShouldBeGreaterThan(3);
                HashSet<Control> reached = [wanted[0]];
                Queue<Control> queue = new([wanted[0]]);

                while (queue.Count > 0)
                {
                    Control from = queue.Dequeue();

                    foreach (Side side in Enum.GetValues<Side>())
                    {
                        if (from.FindValidFocusNeighbor(side) is { } next && next.IsVisibleInTree() && reached.Add(next))
                        {
                            queue.Enqueue(next);
                        }
                    }
                }

                foreach (Button button in wanted)
                {
                    reached.ShouldContain(button, $"section {section}: {button.Text}");
                }
            }
        }
        finally
        {
            title.QueueFree();
        }
    }
}
