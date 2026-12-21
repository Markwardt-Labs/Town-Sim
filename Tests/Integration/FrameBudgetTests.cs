namespace Markwardt.TownSim;

/// <summary>Tests that a walking player's frame, on the screen and in the simulation, stays within a modest allocation budget.</summary>
internal sealed class FrameBudgetTests(Node testScene) : TestClass(testScene)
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

    /// <summary>Once everything a walker meets has been made, a frame of the view and a step of the simulation each allocate well under the budgets, which are about half again what they take.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    [Timeout(120000)]
    public async Task AWalkingFrameStaysWithinItsAllocationBudget()
    {
        TestGame game = new();
        game.State.Phase = DayPhase.Morning;
        game.Stand(game.Player, new Cell(40, 40), "overworld");
        FakeSession session = new() { State = game.State, PlayerId = game.Player.Id, IsHost = true };
        GameScreen screen = new(screens, session, false) { Left = _ => { } };
        TestScene.AddChild(screen);
        screen.SetProcess(false);
        (float X, float Y)[] headings = [(1, 0), (0, 1), (-1, 0), (0, -1)];
        long view = 0;
        long sim = 0;
        int measured = 0;

        for (int frame = 0; frame < 260; frame++)
        {
            if (frame % 60 == 0)
            {
                (float x, float y) = headings[(frame / 60) % 4];
                game.Walk(game.Player, x, y);
            }

            long before = GC.GetAllocatedBytesForCurrentThread();
            game.Simulation.Step(1 / 60f);
            long middle = GC.GetAllocatedBytesForCurrentThread();
            screen._Process(1 / 60f);
            long after = GC.GetAllocatedBytesForCurrentThread();

            if (frame >= 140)
            {
                sim += middle - before;
                view += after - middle;
                measured++;
            }

            await TestScene.Frames();
        }

        (view / measured).ShouldBeLessThan(40 * 1024, "the view allocates too much each frame");
        (sim / measured).ShouldBeLessThan(28 * 1024, "the simulation allocates too much each step");
        screen.QueueFree();
        await TestScene.Frames();
    }
}
