namespace Markwardt.TownSim;

/// <summary>Tests of the small animals that live on the maps.</summary>
internal sealed class WildlifeTests(Node testScene) : TestClass(testScene)
{
    private readonly Node2D layer = new();
    private IArt art = null!;
    private TestGame game = null!;

    /// <summary>Loads the art and puts an empty layer in the scene.</summary>
    /// <returns>A task for the end of loading.</returns>
    [SetupAll]
    public async Task SetupAll()
    {
        art = (await TestScreens.Load()).Art;
        TestScene.AddChild(layer);
    }

    /// <summary>Removes the layer.</summary>
    [CleanupAll]
    public void CleanupAll()
        => layer.QueueFree();

    /// <summary>Starts a world with the player far from the middle.</summary>
    [Setup]
    public void Setup()
        => game = new TestGame();

    /// <summary>Animals come out all day, and the birds are gone in the evening.</summary>
    [Test]
    public void BirdsRoostInTheEvening()
    {
        MapState map = game.Farm;
        Wildlife wildlife = new(art);
        game.State.Phase = DayPhase.Afternoon;
        wildlife.Step(layer, game.State, map, 0.1f);
        wildlife.Count.ShouldBeGreaterThan(0);

        for (int step = 0; step < 100; step++)
        {
            wildlife.Step(layer, game.State, map, 0.1f);
        }

        game.State.Phase = DayPhase.Evening;
        wildlife.Step(layer, game.State, map, 0.1f);
        wildlife.Count.ShouldBeLessThanOrEqualTo(5);
        wildlife.Clear();
        wildlife.Count.ShouldBe(0);
    }

    /// <summary>Walking up to one sends it off.</summary>
    [Test]
    public void FleesFromPeople()
    {
        MapState map = game.Farm;
        Wildlife wildlife = new(art);
        game.State.Phase = DayPhase.Afternoon;
        int before = layer.GetChildCount();
        wildlife.Step(layer, game.State, map, 0.1f);
        Sprite2D first = layer.GetChild<Sprite2D>(before);
        game.Player.X = first.Position.X / 16;
        game.Player.Y = first.Position.Y / 16;
        int count = wildlife.Count;

        for (int step = 0; step < 20; step++)
        {
            wildlife.Step(layer, game.State, map, 0.1f);
        }

        wildlife.Count.ShouldBeLessThan(count);
    }

    /// <summary>Indoors there are none.</summary>
    [Test]
    public void NoneIndoors()
    {
        game.Stand(game.Player, new Cell(2, 3), "home");
        Wildlife wildlife = new(art);
        wildlife.Step(layer, game.State, game.State.Maps["home"], 0.1f);

        wildlife.Count.ShouldBe(0);
    }
}
