namespace Markwardt.TownSim;

/// <summary>Regression tests for what is offered on screen inside an animal shelter.</summary>
internal sealed class ShelterScreenTests(Node testScene) : TestClass(testScene)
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

    /// <summary>Whoever faces the hay rack is offered the rack, though an animal stands behind them.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheHayRackIsOfferedPastAnAnimal()
    {
        TestGame game = new();
        PlayerState player = game.Player;
        game.Farm.Buildings.Add(new BuildingState { Id = "coop", Sprite = "coop", X = 51, Y = 39, Width = 4, Height = 3 });
        game.Stand(player, new Cell(1, 3), "coop");
        player.Facing = Direction.Up;
        game.Hold(player, "hay");
        game.State.Animals.Add(new AnimalState { Id = 900, Kind = "chicken", Name = "Clover", Map = "coop", X = 1.5f, Y = 4.6f });
        FakeSession session = new() { State = game.State, PlayerId = player.Id, IsHost = true };
        GameScreen screen = new(screens, session, false);
        TestScene.AddChild(screen);
        await TestScene.Frames(3);

        screen.Words().ShouldContain("E: Store the hay");

        // Turned away from the rack, the animal is the thing at hand again.
        player.Facing = Direction.Down;
        await TestScene.Frames(3);
        screen.Words().ShouldContain("E: Pet Clover");

        screen.QueueFree();
        await TestScene.Frames();
    }
}
