namespace Markwardt.TownSim;

/// <summary>Tests of the game table on screen: the prompt, the frame, and what the keys send.</summary>
internal sealed class TablePanelTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell table = TestAt.Of("settlement", 30, 30);
    private ScreenServices screens = null!;
    private TestGame game = null!;
    private FakeSession session = null!;
    private PlayerState player = null!;
    private GameScreen screen = null!;

    /// <summary>Loads the art.</summary>
    /// <returns>A task for the loading.</returns>
    [SetupAll]
    public async Task Load()
        => screens = await TestScreens.Load();

    /// <summary>Shows a farmer facing a game table.</summary>
    /// <returns>A task for the first frames.</returns>
    [Setup]
    public async Task Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, table);
        game.Farm.Objects[game.Farm.Index(table)] = new MapObject { Kind = ObjectKind.Placed, Item = "game_table", Health = 1 };
        game.Stand(player, new Cell(table.X, table.Y - 1));
        player.Facing = Direction.Down;
        session = new FakeSession { State = game.State, PlayerId = player.Id, IsHost = true };
        screen = new GameScreen(screens, session, false);
        TestScene.AddChild(screen);
        session.MapRevision++;
        await TestScene.Frames(5);
    }

    /// <summary>Lets the art go while the engine is still up, which otherwise may crash as it quits.</summary>
    [CleanupAll]
    public void Release()
    {
        screens = null!;
        screen = null!;
        session = null!;
        game = null!;
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>Removes the screen.</summary>
    /// <returns>A task for its removal.</returns>
    [Cleanup]
    public async Task Cleanup()
    {
        screen.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>The table is offered, the frame shows once seated, and the keys pick a column, drop into it and get up.</summary>
    /// <returns>A task for the test.</returns>
    [Test]
    public async Task TheFrameIsPlayedByKey()
    {
        TablePanel panel = screen.FindChildren("*", "", true, false).OfType<TablePanel>().Single();
        screen.Words().ShouldContain("Play a table game");
        panel.Visible.ShouldBeFalse();

        game.Send(player, CommandKind.Interact, table);
        await TestScene.Frames(3);
        panel.Visible.ShouldBeTrue();
        screen.Words().ShouldContain("Waiting for somebody to sit down.");

        await Press("interact");
        session.Sent.Last().ShouldBe(new PlayerCommand { Kind = CommandKind.Challenge, Text = "house" });
        game.Send(player, CommandKind.Challenge, text: "house");
        await TestScene.Frames(3);
        screen.Words().ShouldContain("Your turn.");

        await Press("move_right");
        panel.Column.ShouldBe(4);
        await Press("use_tool");
        session.Sent.Last().ShouldBe(new PlayerCommand { Kind = CommandKind.Drop, Number = 4 });
        game.Send(player, CommandKind.Drop, number: 4);
        // The piece takes its time to fall, however fast the frames go by.
        await TestScene.ToSignal(TestScene.GetTree().CreateTimer(0.6f), SceneTreeTimer.SignalName.Timeout);
        screen.Words().ShouldContain("The house is thinking...");

        await Press("menu_close");
        session.Sent.Last().Kind.ShouldBe(CommandKind.LeaveTable);
        game.Send(player, CommandKind.LeaveTable);
        await TestScene.Frames(3);
        panel.Visible.ShouldBeFalse();
    }

    /// <summary>Tab changes the game to the paddock, where the keys pick a rail and lay it.</summary>
    /// <returns>A task for the test.</returns>
    [Test]
    public async Task ThePaddockIsPlayedByKey()
    {
        TablePanel panel = screen.FindChildren("*", "", true, false).OfType<TablePanel>().Single();
        game.Send(player, CommandKind.Interact, table);
        game.Send(player, CommandKind.Challenge, text: "house");
        await TestScene.Frames(3);

        await Press("inventory");
        session.Sent.Last().Kind.ShouldBe(CommandKind.ChangeGame);
        game.Send(player, CommandKind.ChangeGame);
        await TestScene.Frames(3);
        screen.Words().ShouldContain("Fences and Fields");

        int first = panel.Rail;
        await Press("move_down");
        await Press("move_right");
        panel.Rail.ShouldNotBe(first);
        await Press("use_tool");
        session.Sent.Last().ShouldBe(new PlayerCommand { Kind = CommandKind.Drop, Number = panel.Rail });
    }

    /// <summary>While the frame is up, messages keep to its left side and the banner waits, so neither is hidden behind it.</summary>
    /// <returns>A task for the test.</returns>
    [Test]
    public async Task OnePushOfTheStickMovesOneColumn()
    {
        TablePanel panel = screen.FindChildren("*", "", true, false).OfType<TablePanel>().Single();
        game.Send(player, CommandKind.Interact, table);
        game.Send(player, CommandKind.Challenge, text: "house");
        await TestScene.Frames(3);

        foreach (float value in (float[])[0.5f, 0.8f, 1, 0.7f])
        {
            await Push(value);
        }

        panel.Column.ShouldBe(4);
        await Push(0);
        await Push(1);
        panel.Column.ShouldBe(5);
        await Push(0);
    }

    [Test]
    public async Task NewsKeepsClearOfTheFrame()
    {
        game.Send(player, CommandKind.Interact, table);
        await TestScene.Frames(3);
        string words = "Ada: I have been fishing all day long off the pier and caught nothing but boots.";
        session.Pending.Add(new SimEvent { Kind = SimEventKind.Chat, Text = words });
        session.Pending.Add(new SimEvent { Kind = SimEventKind.Announce, Text = "The sewing circle would like more blue dye than it has." });
        await TestScene.Frames(5);

        TablePanel panel = screen.FindChildren("*", "", true, false).OfType<TablePanel>().Single();
        float edge = panel.All<PanelContainer>().First().GlobalPosition.X;
        Label said = screen.All<Label>().Single(label => label.Text == words);
        said.GetGlobalRect().End.X.ShouldBeLessThanOrEqualTo(edge);
        List<Label> announced = [.. screen.All<Label>().Where(label => label.Text.StartsWith("The sewing circle", StringComparison.Ordinal) && label.IsVisibleInTree())];
        announced.Count.ShouldBe(1);
        announced[0].GetGlobalRect().End.X.ShouldBeLessThanOrEqualTo(edge);

        game.Send(player, CommandKind.LeaveTable);
        await TestScene.Frames(5);
        screen.All<Label>().Count(label => label.Text.StartsWith("The sewing circle", StringComparison.Ordinal) && label.IsVisibleInTree()).ShouldBe(2);
        said.Size.X.ShouldBeGreaterThan(edge);
    }

    private async Task Push(float across)
    {
        TestScene.GetViewport().PushInput(new InputEventJoypadMotion { Axis = JoyAxis.LeftX, AxisValue = across });
        await TestScene.Frames(2);
    }

    private async Task Press(string action)
    {
        InputEvent pressed = InputMap.ActionGetEvents(action).OfType<InputEventKey>().First();
        InputEventKey key = (InputEventKey)pressed.Duplicate();
        key.Pressed = true;
        TestScene.GetViewport().PushInput(key);
        await TestScene.Frames(2);
    }
}
