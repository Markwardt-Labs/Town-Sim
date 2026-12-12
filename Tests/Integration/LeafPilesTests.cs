namespace Markwardt.TownSim;

/// <summary>Tests of the heaps of leaves that lie under the trees in the fall.</summary>
internal sealed class LeafPilesTests(Node testScene) : TestClass(testScene)
{
    private Node2D layer = null!;
    private IArt art = null!;
    private TestGame game = null!;
    private LeafPiles piles = null!;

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
        game.Clear(game.Farm, new Cell(20, 30), 10);

        for (int x = 12; x <= 28; x++)
        {
            game.Farm.Objects[game.Farm.Index(new Cell(x, 26))] = new MapObject { Kind = ObjectKind.Tree, Item = "tree_oak", Health = 6 };

            for (int y = 27; y <= 28; y++)
            {
                game.Farm.SetGround(new Cell(x, y), Ground.Grass);
            }
        }

        piles = new LeafPiles(art);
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
        piles.Step(layer, game.State, game.Farm).ShouldBeNull();
        Sprite2D heap = Pictures("leaf_pile").First(picture => picture.Position.Y > 27 * 16 && picture.Position.Y < 28 * 16);

        game.Player.X = heap.Position.X / 16;
        game.Player.Y = 27.6f;
        game.Player.Moving = false;
        piles.Step(layer, game.State, game.Farm).ShouldBeNull();
        game.Player.Moving = true;
        piles.Step(layer, game.State, game.Farm).ShouldNotBeNull();

        heap.Texture.ShouldBe(art.Get("leaf_scatter"));
        layer.GetChildren().OfType<Effect>().Count().ShouldBeGreaterThan(5);
        piles.Step(layer, game.State, game.Farm).ShouldBeNull();

        game.World.Season.ShouldBe(Season.Fall);
        game.World.Day = 61;
        piles.Step(layer, game.State, game.Farm);
        Pictures("leaf_scatter").ShouldAllBe(picture => picture.IsQueuedForDeletion());
    }

    /// <summary>There are no heaps out of the fall, and whatever is set down where one lay takes its place.</summary>
    [Test]
    public void HeapsComeWithTheFallAndMakeWay()
    {
        game.World.Day = 10;
        piles.Step(layer, game.State, game.Farm);
        Pictures("leaf_pile").ShouldBeEmpty();

        game.World.Day = 60;
        piles.Step(layer, game.State, game.Farm);
        Sprite2D heap = Pictures("leaf_pile").First();
        Cell cell = new((int)(heap.Position.X / 16), (int)(heap.Position.Y / 16));

        game.Farm.Objects[game.Farm.Index(cell)] = new MapObject { Kind = ObjectKind.Placed, Item = "bench", Health = 1 };
        piles.Step(layer, game.State, game.Farm);

        heap.IsQueuedForDeletion().ShouldBeTrue();
    }

    private IReadOnlyList<Sprite2D> Pictures(string sprite)
        => [.. layer.GetChildren().OfType<Sprite2D>().Where(picture => picture.Texture == art.Get(sprite))];
}
