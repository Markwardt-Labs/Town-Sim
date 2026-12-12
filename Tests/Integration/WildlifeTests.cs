namespace Markwardt.TownSim;

/// <summary>Tests of the small animals that live on the maps.</summary>
internal sealed class WildlifeTests(Node testScene) : TestClass(testScene)
{
    private readonly Node2D layer = new();

    // Water with no banks, where only the tiles of the map say what may swim.
    private readonly Waters waters = new(_ => 16);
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
        wildlife.Step(layer, game.State, map, waters, 0.1f);
        wildlife.Count.ShouldBeGreaterThan(0);

        for (int step = 0; step < 100; step++)
        {
            wildlife.Step(layer, game.State, map, waters, 0.1f);
        }

        game.State.Phase = DayPhase.Evening;
        wildlife.Step(layer, game.State, map, waters, 0.1f);
        // Five on land at most, and the ducks on the water are counted apart from them.
        wildlife.Count.ShouldBeLessThanOrEqualTo(8);
        layer.GetChildren().OfType<Sprite2D>().Where(node => !node.IsQueuedForDeletion()).ShouldNotContain(node => art.Region("wild_bird").Encloses(node.RegionRect));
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
        wildlife.Step(layer, game.State, map, waters, 0.1f);
        Sprite2D first = layer.GetChild<Sprite2D>(before);
        game.Player.X = first.Position.X / 16;
        game.Player.Y = first.Position.Y / 16;
        int count = wildlife.Count;

        for (int step = 0; step < 20; step++)
        {
            wildlife.Step(layer, game.State, map, waters, 0.1f);
        }

        wildlife.Count.ShouldBeLessThan(count);
    }

    /// <summary>What lives on land has a shadow under it, which a bird leaves behind as it takes to the air.</summary>
    [Test]
    public void LandAnimalsHaveShadows()
    {
        MapState map = game.State.Maps["coast"] = game.Services.Generator.Coast(3);
        Wildlife wildlife = new(art);
        game.State.Phase = DayPhase.Afternoon;
        wildlife.Step(layer, game.State, map, waters, 0.1f);

        // The shore is stocked with crabs as well, and now and then with nothing else.
        for (int attempt = 0; attempt < 20 && !layer.GetChildren().OfType<Sprite2D>().Any(Gull); attempt++)
        {
            wildlife.Clear();
            wildlife.Step(layer, game.State, map, waters, 0.1f);
        }

        Sprite2D gull = layer.GetChildren().OfType<Sprite2D>().First(Gull);
        Sprite2D shadow = gull.GetNode<Sprite2D>("WildShadow");
        shadow.Visible.ShouldBeTrue();

        game.Player.Map = "coast";
        game.Player.X = gull.Position.X / 16;
        game.Player.Y = gull.Position.Y / 16;
        wildlife.Step(layer, game.State, map, waters, 0.1f);

        shadow.Visible.ShouldBeFalse();
        wildlife.Clear();
    }

    /// <summary>Indoors there are none.</summary>
    [Test]
    public void NoneIndoors()
    {
        game.Stand(game.Player, new Cell(2, 3), "home");
        Wildlife wildlife = new(art);
        wildlife.Step(layer, game.State, game.State.Maps["home"], waters, 0.1f);

        wildlife.Count.ShouldBe(0);
    }

    /// <summary>Ducks keep to open water, come in to whoever holds bread and are gone for the winter.</summary>
    [Test]
    public void DucksComeForBread()
    {
        MapState river = game.State.Maps["river"];
        Wildlife wildlife = new(art);
        game.State.Phase = DayPhase.Afternoon;
        int before = layer.GetChildCount();
        game.Player.Map = "river";
        game.Player.X = 0;
        game.Player.Y = 0;
        wildlife.Step(layer, game.State, river, waters, 0.1f);
        List<Sprite2D> ducks = [.. layer.GetChildren().OfType<Sprite2D>().Skip(before).Where(sprite => sprite.GetNodeOrNull("WildShadow") is null)];
        ducks.Count.ShouldBe(3);
        ducks.ShouldAllBe(duck => river.GroundAt(new Cell((int)(duck.Position.X / 16), (int)((duck.Position.Y - 4) / 16))) == Ground.Water);

        // Someone stands on the water's level, well along from the first duck, with a loaf held out.
        Vector2 start = ducks[0].Position;
        float aside = start.X > 160 ? -64 : 64;
        game.Player.X = (start.X + aside) / 16;
        game.Player.Y = start.Y / 16;
        game.Player.Inventory[11] = new ItemStack { Item = "bread", Count = 1 };
        game.Player.Selected = 11;

        for (int step = 0; step < 30; step++)
        {
            wildlife.Step(layer, game.State, river, waters, 0.1f);
        }

        ducks[0].Position.DistanceTo(start + new Vector2(aside, 0)).ShouldBeLessThan(MathF.Abs(aside));

        game.World.Day = 100;
        wildlife.Step(layer, game.State, river, waters, 0.1f);
        ducks.ShouldAllBe(duck => duck.IsQueuedForDeletion());
        wildlife.Clear();
    }

    private bool Gull(Sprite2D node)
        => !node.IsQueuedForDeletion() && art.Region("wild_gull").Encloses(node.RegionRect);

    /// <summary>Ducks come out and paddle only where the water, and not merely the tile, is all under them.</summary>
    [Test]
    public void DucksKeepOffTheBanks()
    {
        MapState river = game.Services.Generator.River(5);
        game.State.Maps[river.Id] = river;
        game.State.Phase = DayPhase.Afternoon;
        // As though a bank covered the upper half of every tile.
        Waters banked = new(at => (at.Y % 16) - 2);
        Wildlife wildlife = new(art);
        Node2D pond = new();
        layer.AddChild(pond);

        for (int step = 0; step < 200; step++)
        {
            wildlife.Step(pond, game.State, river, banked, 0.1f);
        }

        List<Sprite2D> ducks = [.. pond.GetChildren().OfType<Sprite2D>().Where(node => art.Region("wild_duck").Encloses(node.RegionRect) || art.Region("wild_whiteduck").Encloses(node.RegionRect))];
        ducks.ShouldNotBeEmpty();
        ducks.ShouldAllBe(node => banked.Holds(node.Position - new Vector2(0, 1), new Vector2(8, 4)));
        wildlife.Clear();
        pond.QueueFree();
    }
}
