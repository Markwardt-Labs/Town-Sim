namespace Markwardt.TownSim;

/// <summary>Tests of the water that lies on the paths on a wet day.</summary>
internal sealed class PuddlesTests(Node testScene) : TestClass(testScene)
{
    private readonly Rect2 everywhere = new(0, 0, 4000, 4000);
    private Node2D ground = null!;
    private Node2D layer = null!;
    private IArt art = null!;
    private TestGame game = null!;
    private Puddles puddles = null!;

    /// <summary>Loads the art.</summary>
    /// <returns>A task for the end of loading.</returns>
    [SetupAll]
    public async Task SetupAll()
        => art = (await TestScreens.Load()).Art;

    /// <summary>Starts a world on a rainy spring day, with empty layers.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        game.World.Weather = Weather.Rain;
        puddles = new Puddles(art);
        ground = new Node2D();
        layer = new Node2D();
        TestScene.AddChild(ground);
        TestScene.AddChild(layer);
    }

    /// <summary>Removes the layers.</summary>
    [Cleanup]
    public void Cleanup()
    {
        ground.Free();
        layer.Free();
    }

    /// <summary>Water lies on bare paths while it rains and under the rainbow after, and not otherwise, in snow or within doors.</summary>
    [Test]
    public void PuddlesLieOnWetDays()
    {
        Step(game.Farm);
        IReadOnlyList<Sprite2D> water = Water();
        water.ShouldNotBeEmpty();
        water.ShouldAllBe(puddle => game.Farm.GroundAt(At(puddle)) == Ground.Path || game.Farm.GroundAt(At(puddle)) == Ground.Dirt || game.Farm.GroundAt(At(puddle)) == Ground.Stone || game.Farm.GroundAt(At(puddle)) == Ground.Mud);
        ground.GetChildren().OfType<Effect>().ShouldNotBeEmpty();

        game.World.Weather = Weather.Sunny;
        Step(game.Farm);
        Water().ShouldBeEmpty();
        water.ShouldAllBe(puddle => puddle.IsQueuedForDeletion());

        game.World.Sky = SkyEvent.Rainbow;
        game.State.Phase = DayPhase.Afternoon;
        Step(game.Farm);
        Water().ShouldNotBeEmpty();

        game.World.Sky = SkyEvent.None;
        game.World.Weather = Weather.Rain;
        Step(game.Services.Actions.Map(game.Context, "home"));
        Water().ShouldBeEmpty();

        game.World.Day = 90;
        Step(game.Farm);
        Water().ShouldBeEmpty();
    }

    /// <summary>Stepping into a puddle splashes, every time it is stepped into.</summary>
    [Test]
    public void SteppingInSplashes()
    {
        Step(game.Farm).ShouldBeNull();
        Sprite2D puddle = Water().First();
        Cell cell = At(puddle);
        game.Player.Moving = true;

        for (int time = 0; time < 2; time++)
        {
            Stand(cell.X - 1, cell.Y);
            Step(game.Farm);
            Stand(cell.X, cell.Y);
            Step(game.Farm).ShouldBe(puddle.Position);
            Step(game.Farm).ShouldBeNull();
        }

        layer.GetChildren().OfType<Effect>().Count().ShouldBeGreaterThan(10);

        game.Farm.Objects[game.Farm.Index(cell)] = new MapObject { Kind = ObjectKind.Placed, Item = "bench", Health = 1 };
        Step(game.Farm);
        puddle.IsQueuedForDeletion().ShouldBeTrue();
    }

    /// <summary>A farmer flying over a puddle leaves it be.</summary>
    [Test]
    public void FliersDoNotSplash()
    {
        Step(game.Farm);
        Cell cell = At(Water().First());
        game.Player.Moving = true;
        (game.Player.Mounted, game.Player.Ride) = (true, "gyrocopter");

        Stand(cell.X, cell.Y);

        Step(game.Farm).ShouldBeNull();
    }

    private Vector2? Step(MapState map)
        => puddles.Step(ground, layer, game.State, map, map.Has("settlement") ? "settlement" : map.Id, everywhere, 0.2f);

    private void Stand(int x, int y)
        => (game.Player.X, game.Player.Y) = (x + 0.5f, y + 0.6f);

    private Cell At(Sprite2D puddle)
        => new((int)(puddle.Position.X / 16), (int)(puddle.Position.Y / 16));

    private IReadOnlyList<Sprite2D> Water()
        => [.. ground.GetChildren().OfType<Sprite2D>().Where(puddle => puddle is not Effect && !puddle.IsQueuedForDeletion())];
}
