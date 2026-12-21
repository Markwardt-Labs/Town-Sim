namespace Markwardt.TownSim;

/// <summary>Tests of what each season leaves lying about to be walked through.</summary>
internal sealed class ScatteringsTests(Node testScene) : TestClass(testScene)
{
    private Node2D layer = null!;
    private IArt art = null!;
    private TestGame game = null!;
    private Scatterings piles = null!;

    /// <summary>Loads the art.</summary>
    /// <returns>A task for the end of loading.</returns>
    [SetupAll]
    public async Task SetupAll()
        => art = (await TestScreens.Load()).Art;

    /// <summary>Starts a world in the fall with a row of oaks, and an empty layer.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        game.World.Day = 60;
        game.Clear(game.Farm, TestAt.Of("settlement", 20, 30), 10);

        for (int x = 12; x <= 28; x++)
        {
            game.Farm.Objects[game.Farm.Index(new Cell(x, 26))] = new MapObject { Kind = ObjectKind.Tree, Item = "tree_oak", Health = 6 };

            for (int y = 27; y <= 28; y++)
            {
                game.Farm.SetGround(new Cell(x, y), Ground.Grass);
            }
        }

        piles = new Scatterings(art);
        layer = new Node2D();
        TestScene.AddChild(layer);
    }

    /// <summary>Removes the layer.</summary>
    [Cleanup]
    public void Cleanup()
        => layer.Free();

    /// <summary>Somebody walking into a heap sends the leaves flying once, and it stays scattered until another day.</summary>
    [Test]
    public void WalkingThroughAHeapScattersIt()
    {
        piles.Step(layer, game.State, game.Farm, "settlement").ShouldBeNull();
        Sprite2D heap = Pictures("leaf_pile").First(picture => picture.Position.Y > 27 * 16 && picture.Position.Y < 28 * 16);

        game.Player.X = heap.Position.X / 16;
        game.Player.Y = 27.6f;
        game.Player.Moving = false;
        piles.Step(layer, game.State, game.Farm, "settlement").ShouldBeNull();
        game.Player.Moving = true;
        piles.Step(layer, game.State, game.Farm, "settlement").ShouldNotBeNull();

        art.Looks("leaf_pile").Select(look => art.Get(look + "_scatter")).ShouldContain(heap.Texture);
        layer.GetChildren().OfType<Effect>().Count().ShouldBeGreaterThan(5);
        piles.Step(layer, game.State, game.Farm, "settlement").ShouldBeNull();

        game.World.Season.ShouldBe(Season.Fall);
        game.World.Day = 61;
        piles.Step(layer, game.State, game.Farm, "settlement");
        Pictures("leaf_pile_scatter").ShouldAllBe(picture => picture.IsQueuedForDeletion());
    }

    /// <summary>Each season leaves something of its own lying about out of doors, and nothing within.</summary>
    [Test]
    public void EverySeasonHasItsOwn()
    {
        foreach ((int day, string sprite) in (ReadOnlySpan<(int, string)>)[(1, "dandelions"), (30, "meadow_tuft"), (60, "leaf_pile"), (90, "snow_drift")])
        {
            game.World.Day = day;
            piles.Step(layer, game.State, game.Farm, "settlement");
            Pictures(sprite).ShouldNotBeEmpty(sprite);
        }

        piles.Step(layer, game.State, game.Services.Actions.Map(game.Context, "home"), "home").ShouldBeNull();

        Pictures("snow_drift").ShouldAllBe(picture => picture.IsQueuedForDeletion());
    }

    /// <summary>There are no heaps out of the fall, and whatever is set down where one lay takes its place.</summary>
    [Test]
    public void HeapsComeWithTheFallAndMakeWay()
    {
        game.World.Day = 10;
        piles.Step(layer, game.State, game.Farm, "settlement");
        Pictures("leaf_pile").ShouldBeEmpty();

        game.World.Day = 60;
        piles.Step(layer, game.State, game.Farm, "settlement");
        Sprite2D heap = Pictures("leaf_pile").First();
        Cell cell = new((int)(heap.Position.X / 16), (int)(heap.Position.Y / 16));

        game.Farm.Objects[game.Farm.Index(cell)] = new MapObject { Kind = ObjectKind.Placed, Item = "bench", Health = 1 };
        piles.Step(layer, game.State, game.Farm, "settlement");

        heap.IsQueuedForDeletion().ShouldBeTrue();
    }

    /// <summary>On a large map only what is near the view is laid, and what the view leaves behind is cleared away.</summary>
    [Test]
    public void OnlyTheViewIsLaid()
    {
        game.Farm.Objects[game.Farm.Index(new Cell(101, 26))] = new MapObject { Kind = ObjectKind.Tree, Item = "tree_oak", Health = 6 };

        for (int x = 100; x <= 102; x++)
        {
            game.Farm.SetGround(new Cell(x, 27), Ground.Grass);
        }

        piles.Step(layer, game.State, game.Farm, "settlement", new Rect2(12 * 16, 20 * 16, 480, 270));
        Pictures("leaf_pile").ShouldNotBeEmpty();
        Pictures("leaf_pile").ShouldAllBe(picture => picture.Position.X < 70 * 16);

        piles.Step(layer, game.State, game.Farm, "settlement", new Rect2(92 * 16, 20 * 16, 480, 270));
        Pictures("leaf_pile").Where(picture => picture.Position.X < 70 * 16).ShouldAllBe(picture => picture.IsQueuedForDeletion());
        Pictures("leaf_pile").ShouldContain(picture => picture.Position.X > 90 * 16 && !picture.IsQueuedForDeletion());
    }

    private IReadOnlyList<Sprite2D> Pictures(string sprite)
        => [.. layer.GetChildren().OfType<Sprite2D>().Where(picture => Looks(sprite).Any(look => picture.Texture == art.Get(look)))];

    // The scattered pictures are named for the look that lay there, so the looks of one are those of its heap with "_scatter" after.
    private IEnumerable<string> Looks(string sprite)
        => sprite.EndsWith("_scatter", StringComparison.Ordinal) ? art.Looks(sprite[..^"_scatter".Length]).Select(look => look + "_scatter") : art.Looks(sprite);
}
