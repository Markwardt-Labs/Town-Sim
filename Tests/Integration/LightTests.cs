namespace Markwardt.TownSim;

/// <summary>Tests of the light of each part of the day.</summary>
internal sealed class LightTests(Node testScene) : TestClass(testScene)
{
    private ScreenServices screens = null!;
    private TestGame game = null!;
    private WorldView world = null!;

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
        world = null!;
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>Shows a new game.</summary>
    /// <returns>A task for the frames.</returns>
    [Setup]
    public async Task Setup()
    {
        game = new TestGame();
        game.World.Weather = Weather.Sunny;
        world = new WorldView(screens.Art, screens.Catalog, screens.Characters);
        TestScene.AddChild(world);
        await TestScene.Frames();
    }

    /// <summary>Takes the view down.</summary>
    /// <returns>A task for the frames.</returns>
    [Cleanup]
    public async Task Cleanup()
    {
        world.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>Morning is cool, afternoon golden and evening far darker than either, though a wet evening can still be seen in.</summary>
    [Test]
    public void EachPartOfTheDayHasALightOfItsOwn()
    {
        Color morning = Light(DayPhase.Morning);
        Color afternoon = Light(DayPhase.Afternoon);
        Color evening = Light(DayPhase.Evening);

        (morning.B - morning.R).ShouldBeGreaterThan(0.1f, "cool");
        (afternoon.R - afternoon.B).ShouldBeGreaterThan(0.35f, "golden");
        evening.Luminance.ShouldBeLessThan(0.3f);
        evening.B.ShouldBeGreaterThan(evening.R, "blue");

        game.World.Weather = Weather.Rain;
        Color wet = Light(DayPhase.Evening);
        wet.Luminance.ShouldBeLessThan(evening.Luminance);
        wet.Luminance.ShouldBeGreaterThan(0.2f);
    }

    /// <summary>Lamps stay unlit by day, and only after dark does a farmer out of doors carry a pool of light.</summary>
    [Test]
    public void FarmersCarryALightAfterDark()
    {
        Light(DayPhase.Morning);
        world.Night.ShouldBe(0f);
        Glow().Energy.ShouldBe(0f);

        Light(DayPhase.Afternoon);
        world.Night.ShouldBe(0f);
        Glow().Energy.ShouldBe(0f);

        Light(DayPhase.Evening);
        world.Night.ShouldBeGreaterThan(0.8f);
        Glow().Energy.ShouldBeGreaterThan(0.2f);

        game.Stand(game.Player, new Cell(3, 4), "home");
        Light(DayPhase.Evening);
        world.Night.ShouldBe(0f);
        Glow().Energy.ShouldBe(0f);
    }

    /// <summary>A room is bright by day and left to its lamps and hearth in the evening.</summary>
    [Test]
    public void RoomsDimInTheEvening()
    {
        game.Stand(game.Player, new Cell(3, 4), "home");

        Color morning = Light(DayPhase.Morning);
        Color evening = Light(DayPhase.Evening);

        morning.Luminance.ShouldBeGreaterThan(0.85f);
        evening.Luminance.ShouldBeLessThan(0.5f);
    }

    private PointLight2D Glow()
        => world.All<PointLight2D>().Single(lamp => lamp.Name == "Glow");

    // Long steps, so that the light has arrived; the second one sets what was made during the first.
    private Color Light(DayPhase phase)
    {
        game.State.Phase = phase;

        for (int step = 0; step < 2; step++)
        {
            world.Refresh(game.State, game.Player.Id, 1, 10);
        }

        return world.GetChildren().OfType<CanvasModulate>().Single().Color;
    }
}
