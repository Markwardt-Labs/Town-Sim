namespace Markwardt.TownSim;

/// <summary>Tests of the birds that came to the feeders later.</summary>
internal sealed class NewBirdTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = TestAt.Of("settlement", 40, 36);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a spring morning with a feeder on cleared ground.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, spot, 4);
        game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = ObjectKind.Placed, Item = "bird_feeder", Health = 1 };
        game.Stand(player, new Cell(spot.X, spot.Y + 1));
        game.State.Phase = DayPhase.Morning;
    }

    /// <summary>Each eats real things, and the puffin and kingfisher take fish.</summary>
    [Test]
    public void EachEatsRealFood()
    {
        ICatalog catalog = game.Services.Catalog;

        foreach (string id in (ReadOnlySpan<string>)["crow", "magpie", "kingfisher", "puffin", "nuthatch", "swallow", "heron", "hoopoe"])
        {
            BirdInfo bird = catalog.Birds.Single(known => known.Id == id);
            bird.Diet.ShouldAllBe(food => catalog.Items.ContainsKey(food));
            bird.Trinkets.ShouldAllBe(found => catalog.Items.ContainsKey(found));
        }

        Visit("sunfish").ShouldBe("kingfisher");
    }

    /// <summary>A magpie now and then leaves something shiny, and other birds never do.</summary>
    [Test]
    public void AMagpieLeavesShinyThings()
    {
        IReadOnlyList<string> trinkets = game.Services.Catalog.Birds.Single(known => known.Id == "magpie").Trinkets;
        int shiny = 0;

        for (int visit = 0; visit < 60; visit++)
        {
            int before = trinkets.Sum(player.Inventory.CountOf);
            Watch("magpie");
            shiny += trinkets.Sum(player.Inventory.CountOf) - before;
        }

        shiny.ShouldBeInRange(5, 45);

        int held = trinkets.Sum(player.Inventory.CountOf);

        for (int visit = 0; visit < 30; visit++)
        {
            Watch("crow");
        }

        trinkets.Sum(player.Inventory.CountOf).ShouldBe(held);
    }

    private void Watch(string kind)
    {
        game.State.Birds.Clear();
        game.State.Birds.Add(new BirdState { Id = 1, Kind = kind, Map = game.Farm.Id, X = spot.X, Y = spot.Y, Phase = DayPhase.Morning });
        player.Stowed = true;
        game.Send(player, CommandKind.Interact, spot);
    }

    private string Visit(string food)
    {
        MapObject feeder = game.Farm.ObjectAt(spot)!;
        (feeder.Text, feeder.Yield) = (food, 10);

        for (int step = 0; step < 4000 && game.State.Birds.Count == 0; step++)
        {
            game.Services.Birds.Update(game.Context, 0.1f);
        }

        return game.State.Birds.ShouldHaveSingleItem().Kind;
    }
}
