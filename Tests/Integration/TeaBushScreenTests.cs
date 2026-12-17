namespace Markwardt.TownSim;

/// <summary>Tests of what the screen says in front of a tea bush.</summary>
internal sealed class TeaBushScreenTests(Node testScene) : TestClass(testScene)
{
    private ScreenServices screens = null!;
    private TestGame game = null!;
    private GameScreen screen = null!;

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
        game = null!;
        screen = null!;
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>Shows a game.</summary>
    /// <returns>A task for the first frames.</returns>
    [Setup]
    public async Task Setup()
    {
        game = new TestGame();
        FakeSession session = new() { State = game.State, PlayerId = game.Player.Id, IsHost = true, IsShared = true };
        screen = new GameScreen(screens, session, true);
        TestScene.AddChild(screen);
        screen.SetProcess(false);
        await TestScene.Frames();
    }

    /// <summary>Removes the screen.</summary>
    /// <returns>A task for its removal.</returns>
    [Cleanup]
    public async Task Cleanup()
    {
        screen.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>A bare tea bush is called a bush, not a tree.</summary>
    [Test]
    public void ABareBushIsNotCalledATree()
    {
        Cell cell = TestAt.Of("settlement", 14, 33);
        game.Hold(game.Player, null);
        game.Clear(game.Farm, TestAt.Of("settlement", 14, 34));
        game.Farm.Objects[game.Farm.Index(cell)] = new MapObject { Kind = ObjectKind.FruitTree, Item = "tea" };
        game.Stand(game.Player, TestAt.Of("settlement", 14, 34));
        game.Player.Facing = Direction.Up;

        screen._Process(0.016);

        screen.Offered.ShouldContain("E: Check the bush");
    }
}
