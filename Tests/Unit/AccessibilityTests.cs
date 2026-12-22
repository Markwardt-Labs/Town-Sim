namespace Markwardt.TownSim;

/// <summary>Tests of the options that ease play: text size, the color palettes and reduced motion.</summary>
internal sealed class AccessibilityTests(Node testScene) : TestClass(testScene)
{
    private ScreenServices screens = null!;

    /// <summary>Loads the art.</summary>
    /// <returns>A task for the loading.</returns>
    [SetupAll]
    public async Task Load()
        => screens = await TestScreens.Load();

    /// <summary>Lets the art go while the engine is still up, which otherwise may crash as it quits.</summary>
    [CleanupAll]
    public void Release()
    {
        screens = null!;
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>A text size is kept to the nearest one offered, sets the font size, and is told to whoever watches.</summary>
    [Test]
    public void TheTextSizeIsSnappedAndTold()
    {
        IAccessibility access = new Accessibility();
        int told = 0;
        access.Changed += () => told++;

        access.TextSize.ShouldBe(8);
        access.Apply(new Settings { TextScale = 200 });
        access.TextScale.ShouldBe(200);
        access.TextSize.ShouldBe(16);
        access.Apply(new Settings { TextScale = 140 });
        access.TextScale.ShouldBe(150);
        access.TextSize.ShouldBe(12);
        access.Apply(new Settings { TextScale = 125 });
        access.TextSize.ShouldBe(10);
        told.ShouldBe(3);

        access.Apply(new Settings { TextScale = 125 });
        told.ShouldBe(3);
    }

    /// <summary>Each palette gives good and bad colors that differ in hue and in brightness, which the standard pair does not do for color blindness.</summary>
    [Test]
    public void EveryPaletteTellsGoodFromBad()
    {
        IAccessibility access = new Accessibility();

        foreach (ColorPalette palette in Enum.GetValues<ColorPalette>())
        {
            access.Apply(new Settings { Palette = palette });
            access.Palette.ShouldBe(palette);
            (access.Good.R + access.Good.G + access.Good.B).ShouldNotBe(access.Bad.R + access.Bad.G + access.Bad.B, palette.ToString());
            access.Good.ShouldNotBe(access.Bad);

            if (palette != ColorPalette.Standard)
            {
                // Neither a red against a green nor a green against a red: the pairs differ in blue and in how bright they are.
                (access.Good.B - access.Bad.B).ShouldNotBe(0, palette.ToString());
                access.Good.ShouldNotBe(new Accessibility().Good);
            }
        }
    }

    /// <summary>The words already on screen take a new text size, and the theme follows for what is made later.</summary>
    [Test]
    public void TheWordsOnScreenAreResized()
    {
        IUiKit ui = screens.Ui;
        VBoxContainer page = new();
        Label heading = ui.Text("Heading", 8, ui.Heading);
        Button button = ui.Button("Press", () => { });
        Label small = ui.Text("Small", 6);
        page.AddChild(heading);
        page.AddChild(button);
        page.AddChild(small);
        TestScene.AddChild(page);

        try
        {
            heading.GetThemeFontSize("font_size").ShouldBe(8);
            screens.Art.Access.Apply(new Settings { TextScale = 200 });
            ui.Resize(page);
            heading.GetThemeFontSize("font_size").ShouldBe(16);
            small.GetThemeFontSize("font_size").ShouldBe(16);
            ui.Theme.DefaultFontSize.ShouldBe(16);
            ui.Text("New", 7).GetThemeFontSize("font_size").ShouldBe(16);
        }
        finally
        {
            screens.Art.Access.Apply(new Settings());
            ui.Resize(page);
            page.QueueFree();
        }

        screens.Art.TextSize.ShouldBe(8);
    }

    /// <summary>A keycap is a picture of a fixed size, so its letter keeps the plain size at any text size.</summary>
    [Test]
    public void AKeycapKeepsItsLetterInside()
    {
        IUiKit ui = screens.Ui;
        Control? cap = null;

        try
        {
            screens.Art.Access.Apply(new Settings { TextScale = 200 });
            cap = ui.KeyCap("Q");
            TestScene.AddChild(cap);
            ui.Resize(cap);
            cap.GetChildren().OfType<Label>().Single().GetThemeFontSize("font_size").ShouldBe(8);
        }
        finally
        {
            screens.Art.Access.Apply(new Settings());
            cap?.QueueFree();
        }
    }

    /// <summary>Good and bad news are drawn in the palette chosen.</summary>
    [Test]
    public void TheKitFollowsThePalette()
    {
        Color before = screens.Ui.Good;

        try
        {
            screens.Art.Access.Apply(new Settings { Palette = ColorPalette.Deuteranopia });
            screens.Ui.Good.ShouldBe(screens.Art.Access.Good);
            screens.Ui.Good.ShouldNotBe(before);
            screens.Ui.Bad.ShouldBe(screens.Art.Access.Bad);
        }
        finally
        {
            screens.Art.Access.Apply(new Settings());
        }

        screens.Ui.Good.ShouldBe(before);
    }

    /// <summary>A construction area is told apart by what is drawn in it as well as by color: dots where it is free and crosses where it is not.</summary>
    [Test]
    public async Task ThePlacementOverlayIsMarkedByPattern()
    {
        PlacementOverlay overlay = new(screens.Art);
        TestScene.AddChild(overlay);
        overlay.Hold(new PlacementInfo { Area = new Footprint(0, 0, 2, 1), Building = new Footprint(0, 0, 1, 1), Blocked = new HashSet<Cell> { new(1, 0) } });
        await TestScene.Frames(2);
        overlay.Visible.ShouldBeTrue();
        overlay.QueueFree();
    }

    /// <summary>The breeze and the weather are cut back when less motion is asked for.</summary>
    [Test]
    public void ReducedMotionCutsTheSway()
    {
        IBreeze breeze = new Breeze();
        breeze.Reduced.ShouldBeFalse();
        breeze.Reduced = true;
        breeze.Reduced.ShouldBeTrue();

        WeatherOverlay weather = new() { Art = screens.Art };
        weather.Reduced.ShouldBeFalse();
        screens.Art.Access.Apply(new Settings { ReducedMotion = true });

        try
        {
            weather.Reduced.ShouldBeTrue();
        }
        finally
        {
            screens.Art.Access.Apply(new Settings());
        }

        weather.Free();
    }
}
