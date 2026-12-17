namespace Markwardt.TownSim;

/// <summary>Tests of the health and energy icons above the hotbar.</summary>
internal sealed class VitalsTests(Node testScene) : TestClass(testScene)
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

    /// <summary>Nothing shows above two thirds, yellow icons show between a third and two thirds, and red ones below a third.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task IconsShowOnlyWhenAResourceRunsLow()
    {
        TestGame game = new();
        Hud hud = new(screens, _ => { });
        TestScene.AddChild(hud);
        await TestScene.Frames();
        Control vitals = hud.GetChildren().OfType<Control>().Single(child => child.Name == "Vitals");
        TextureRect[] icons = [.. vitals.GetChildren().OfType<TextureRect>()];
        PlayerState player = game.Player;

        Show(hud, game, 1.0, 1.0);
        vitals.Visible.ShouldBeFalse("both are full");

        Show(hud, game, 0.67, 1.0);
        vitals.Visible.ShouldBeFalse("two thirds and over is shown nothing");

        Show(hud, game, 0.66, 1.0);
        vitals.Visible.ShouldBeTrue();
        icons[0].Visible.ShouldBeTrue();
        icons[0].Texture.ShouldBe(screens.Art.Get("ui_health_warn"));
        icons[1].Visible.ShouldBeFalse("energy is full");

        Show(hud, game, 0.2, 0.5);
        icons[0].Texture.ShouldBe(screens.Art.Get("ui_health_low"));
        icons[1].Texture.ShouldBe(screens.Art.Get("ui_energy_warn"));

        Show(hud, game, 1.0, 0.1);
        icons[0].Visible.ShouldBeFalse();
        icons[1].Texture.ShouldBe(screens.Art.Get("ui_energy_low"));

        hud.Covered = true;
        Show(hud, game, 0.1, 0.1);
        vitals.Visible.ShouldBeFalse("a page is over the screen");
        hud.QueueFree();
        await TestScene.Frames();
        player.Health.ShouldBeGreaterThan(0);
    }

    /// <summary>The icons are centered above the hotbar, or below it when it rides at the top.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task IconsStayWithTheHotbar()
    {
        TestGame game = new();
        SubViewport port = new() { Size = new Vector2I(480, 270) };
        TestScene.AddChild(port);
        Hud hud = new(screens, _ => { });
        port.AddChild(hud);
        await TestScene.Frames(2);
        Control vitals = hud.GetChildren().OfType<Control>().Single(child => child.Name == "Vitals");
        SlotButton slot = hud.All<SlotButton>().First();
        Show(hud, game, 0.2, 0.2);
        await TestScene.Frames(2);

        Math.Abs(vitals.GetGlobalRect().GetCenter().X - 240).ShouldBeLessThan(1.5f);
        vitals.GetGlobalRect().End.Y.ShouldBeLessThanOrEqualTo(slot.GetGlobalRect().Position.Y);

        hud.Raised = true;
        await TestScene.Frames(2);

        Math.Abs(vitals.GetGlobalRect().GetCenter().X - 240).ShouldBeLessThan(1.5f);
        vitals.GetGlobalRect().Position.Y.ShouldBeGreaterThanOrEqualTo(slot.GetGlobalRect().End.Y);
        port.QueueFree();
        await TestScene.Frames();
    }

    private void Show(Hud hud, TestGame game, double health, double energy)
    {
        game.Player.Health = (int)Math.Round(game.Player.MaxHealth * health, MidpointRounding.AwayFromZero);
        game.Player.Energy = (int)Math.Round(game.Player.MaxEnergy * energy, MidpointRounding.AwayFromZero);
        hud.Refresh(game.State, game.Player);
    }
}
