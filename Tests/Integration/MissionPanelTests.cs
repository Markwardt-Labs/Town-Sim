namespace Markwardt.TownSim;

/// <summary>Tests of the mission panel in the top left corner and of what is no longer shown over the world.</summary>
internal sealed class MissionPanelTests(Node testScene) : TestClass(testScene)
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

    /// <summary>The panel names the mission in hand with its count and its words, beside the key that folds it away.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ThePanelShowsTheCurrentMission()
    {
        TestGame game = new();
        game.State.World.Mission = 1;
        game.State.World.Totals["wood"] = 7;
        Hud hud = new(screens, _ => { });
        TestScene.AddChild(hud);
        await TestScene.Frames();
        hud.Refresh(game.State, game.Player);
        hud._Process(0.1);
        await TestScene.Frames(2);
        MissionInfo mission = screens.Catalog.Missions[1];
        Control key = hud.GetChildren().OfType<Control>().Single(child => child.Name == "MissionKey");

        hud.Words().ShouldContain($"{mission.Title} (7/{mission.Target})");
        key.All<Label>().Single().Text.ShouldBe("Q");
        key.GetGlobalRect().Position.X.ShouldBeLessThan(12);
        key.GetGlobalRect().Position.Y.ShouldBeLessThan(12);

        game.State.World.Totals["wood"] = 99;
        hud._Process(1);
        hud.Refresh(game.State, game.Player);
        hud.Words().ShouldContain($"{mission.Title} ({mission.Target}/{mission.Target})");

        game.State.World.Mission = 2;
        hud.Refresh(game.State, game.Player);
        hud.Words().ShouldContain(screens.Catalog.Missions[2].Title);
        hud.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>Folding the panel leaves only the key, in the corner where the panel's own began.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task FoldingLeavesOnlyTheKey()
    {
        TestGame game = new();
        game.State.World.Mission = 0;
        Hud hud = new(screens, _ => { });
        TestScene.AddChild(hud);
        await TestScene.Frames();
        hud.Refresh(game.State, game.Player);
        hud._Process(0.1);
        await TestScene.Frames(2);
        Control key = hud.GetChildren().OfType<Control>().Single(child => child.Name == "MissionKey");
        PanelContainer panel = hud.GetChildren().OfType<PanelContainer>().First();
        Vector2 corner = key.GetGlobalRect().Position;

        panel.IsVisibleInTree().ShouldBeTrue();
        panel.GetGlobalRect().Encloses(key.GetGlobalRect()).ShouldBeTrue("the key sits on the panel");

        hud.ToggleMission();
        hud._Process(0.1);
        await TestScene.Frames(2);

        hud.MissionShut.ShouldBeTrue();
        panel.IsVisibleInTree().ShouldBeFalse();
        key.IsVisibleInTree().ShouldBeTrue();
        key.GetGlobalRect().Position.ShouldBe(corner);

        key.EmitSignal(Control.SignalName.GuiInput, new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = true });
        hud._Process(0.1);
        hud.MissionShut.ShouldBeFalse();
        panel.IsVisibleInTree().ShouldBeTrue();
        key.GetGlobalRect().Position.ShouldBe(corner);
        hud.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>At the largest text a notice keeps clear of the panel in the corner.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task NoticesKeepClearOfThePanelAtLargeText()
    {
        screens.Art.Access.Apply(new Settings { TextScale = 200 });
        TestGame game = new();
        game.State.World.Mission = 0;
        Hud hud = new(screens, _ => { });
        TestScene.AddChild(hud);
        await TestScene.Frames();
        hud.Refresh(game.State, game.Player);
        hud.Notice("The Mountain Path Is Open");
        await TestScene.Frames(2);
        hud._Process(0.1);
        await TestScene.Frames(2);
        screens.Art.Access.Apply(new Settings());

        Rect2 panel = hud.GetChildren().OfType<PanelContainer>().First().GetGlobalRect();
        Label notice = hud.All<Label>().Single(label => label.Text == "The Mountain Path Is Open");
        notice.GetGlobalRect().Intersects(panel).ShouldBeFalse();
        hud.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>The mission key folds the panel in a game, and neither the key nor the panel is shown over a page, a talk, or once every mission is done.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheKeyFoldsItAndPagesPutItAway()
    {
        TestGame game = new();
        game.State.World.Mission = 0;
        FakeSession session = new() { State = game.State, PlayerId = game.Player.Id, IsHost = true };
        GameScreen screen = new(screens, session, false);
        TestScene.AddChild(screen);
        await TestScene.Frames(3);
        Hud hud = screen.All<Hud>().Single();
        Control key = hud.GetChildren().OfType<Control>().Single(child => child.Name == "MissionKey");

        key.IsVisibleInTree().ShouldBeTrue();
        screen._UnhandledInput(new InputEventAction { Action = "mission", Pressed = true });
        hud.MissionShut.ShouldBeTrue();
        session.Sent.ShouldBeEmpty();
        screen._UnhandledInput(new InputEventAction { Action = "mission", Pressed = true });
        hud.MissionShut.ShouldBeFalse();

        screen.Menu.Open(MenuPage.Pack);
        await TestScene.Frames(3);
        key.IsVisibleInTree().ShouldBeFalse("a page is over the screen");
        screen.Menu.Close();
        await TestScene.Frames(3);
        key.IsVisibleInTree().ShouldBeTrue();

        game.State.World.Mission = screens.Catalog.Missions.Count;
        await TestScene.Frames(3);
        key.IsVisibleInTree().ShouldBeFalse("there is nothing left to do");
        screen.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>What is gained, and the news, show nothing over the world.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task GainsAndNewsShowNothing()
    {
        TestGame game = new();
        FakeSession session = new() { State = game.State, PlayerId = game.Player.Id, IsHost = true };
        GameScreen screen = new(screens, session, false);
        TestScene.AddChild(screen);
        screen.SetProcess(false);
        await TestScene.Frames();
        game.Player.Inventory[20] = new ItemStack { Item = "wood", Count = 3 };
        session.Pending.Add(new SimEvent { Kind = SimEventKind.Announce, Text = "The Anglers' Cup is on today!" });
        session.Pending.Add(new SimEvent { Kind = SimEventKind.Toast, Text = "Your pack is full." });
        session.Pending.Add(new SimEvent { Kind = SimEventKind.PhaseChanged, Text = "Afternoon" });
        session.Pending.Add(new SimEvent { Kind = SimEventKind.DayStarted, Text = "Day 2 of Spring" });
        screen._Process(0.05);
        await TestScene.Frames(3);

        screen.Words().ShouldNotContain("+3 Wood");
        screen.Words().ShouldNotContain("Anglers");
        screen.Words().ShouldNotContain("Your pack is full.");
        screen.Words().ShouldNotContain("Afternoon");
        screen.Words().ShouldNotContain("Day 2 of Spring");

        session.Pending.Add(new SimEvent { Kind = SimEventKind.Chat, Text = "Bo: hello" });
        screen._Process(0.05);
        await TestScene.Frames(2);
        screen.Words().ShouldContain("Bo: hello");
        screen.QueueFree();
        await TestScene.Frames();
    }
}
