namespace Markwardt.TownSim;

/// <summary>Tests of the game table on screen: the prompt, the frame, and what the keys send.</summary>
internal sealed class TablePanelTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell table = new(30, 30);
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
        screen.Words().ShouldContain("Play Acorns and Berries");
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

    private async Task Press(string action)
    {
        InputEvent pressed = InputMap.ActionGetEvents(action).OfType<InputEventKey>().First();
        InputEventKey key = (InputEventKey)pressed.Duplicate();
        key.Pressed = true;
        TestScene.GetViewport().PushInput(key);
        await TestScene.Frames(2);
    }
}
