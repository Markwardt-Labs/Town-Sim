namespace Markwardt.TownSim;

/// <summary>Tests of the health and hunger icons above the hotbar.</summary>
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

    /// <summary>Health shows nothing above two thirds, yellow between a third and two thirds and red below a third; hunger shows only below a quarter, with a bar while the stomach is not full, and the day's meal effects show beside them.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task IconsShowOnlyWhenAResourceRunsLow()
    {
        TestGame game = new();
        Hud hud = new(screens, _ => { });
        TestScene.AddChild(hud);
        await TestScene.Frames();
        Control vitals = hud.GetChildren().OfType<Control>().Single(child => child.Name == "Vitals");
        TextureRect[] icons = [.. vitals.GetChildren().OfType<TextureRect>().Skip(1)];
        PlayerState player = game.Player;

        Show(hud, game, 1.0, 1.0);
        vitals.Visible.ShouldBeFalse("both are full");

        Show(hud, game, 0.67, 1.0);
        vitals.Visible.ShouldBeFalse("two thirds and over is shown nothing");

        Show(hud, game, 0.66, 1.0);
        vitals.Visible.ShouldBeTrue();
        icons[0].Visible.ShouldBeTrue();
        icons[0].Texture.ShouldBe(screens.Art.Get("ui_health_warn"));
        icons[1].Visible.ShouldBeFalse("the stomach is full");

        Show(hud, game, 0.2, 0.5);
        icons[0].Texture.ShouldBe(screens.Art.Get("ui_health_low"));
        icons[1].Visible.ShouldBeFalse("half full is not hungry");

        Show(hud, game, 1.0, 0.2);
        icons[0].Visible.ShouldBeFalse();
        icons[1].Texture.ShouldBe(screens.Art.Get("ui_hunger_warn"));

        Show(hud, game, 1.0, 0);
        icons[1].Texture.ShouldBe(screens.Art.Get("ui_hunger_low"));

        Show(hud, game, 1.0, 1.0);
        player.Feed(BuffKind.Guard, 1);
        hud.Refresh(game.State, player);
        vitals.Visible.ShouldBeTrue("a meal's effect is at work");
        icons[0].Visible.ShouldBeFalse();
        icons[1].Visible.ShouldBeFalse("the stomach is full");
        Control buffs = vitals.GetChildren().OfType<Control>().Single(child => child.Name == "MealBuffs");
        buffs.GetChildren().OfType<TextureRect>().Select(icon => icon.Texture).ShouldBe([screens.Art.Get("ui_buff_guard")]);
        buffs.GetChildren().OfType<Label>().Select(label => label.Text).ShouldBe(["I"]);

        player.Feed(BuffKind.Might, 3);
        hud.Refresh(game.State, player);
        buffs.GetChildren().OfType<Label>().Select(label => label.Text).ShouldBe(["I", "III"]);
        player.Buffs.Clear();
        Show(hud, game, 1.0, 0.5);
        vitals.Visible.ShouldBeTrue("a half empty stomach shows its bar");
        Show(hud, game, 1.0, 1.0);
        vitals.Visible.ShouldBeFalse("nothing is at work");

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

    private void Show(Hud hud, TestGame game, double health, double fullness)
    {
        game.Player.Health = (int)Math.Round(game.Player.MaxHealth * health, MidpointRounding.AwayFromZero);
        game.Player.Fullness = (int)Math.Round(game.Player.MaxFullness * fullness, MidpointRounding.AwayFromZero);
        hud.Refresh(game.State, game.Player);
    }
}
