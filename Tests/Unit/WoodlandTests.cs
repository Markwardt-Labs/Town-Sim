namespace Markwardt.TownSim;

/// <summary>Tests of how many trees a map takes: no new saplings in full woods, and old overgrowth cut back.</summary>
internal sealed class WoodlandTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;

    /// <summary>Starts a world.</summary>
    [Setup]
    public void Setup()
        => game = new TestGame();

    /// <summary>Each map where trees come up has its own room, and the rest none.</summary>
    [Test]
    public void OnlySomeMapsHaveRoomForTrees()
    {
        game.State.Maps["settlement"].Woodland.ShouldBe(200);
        game.State.Maps["forest"].Woodland.ShouldBe(340);
        game.State.Maps["river"].Woodland.ShouldBe(100);
        game.State.Maps["ruins"].Woodland.ShouldBe(90);
        game.State.Maps["coast"].Woodland.ShouldBe(0);
        game.State.Maps["marsh"].Woodland.ShouldBe(0);
    }

    /// <summary>Wild saplings stop at the limit.</summary>
    [Test]
    public void FullWoodsSproutNothing()
    {
        MapState forest = game.State.Maps["forest"];
        Fill(forest, forest.Woodland - 2);

        for (int night = 0; night < 10; night++)
        {
            game.Services.Days.Advance(game.Context, false);
            forest.Woods.ShouldBeLessThanOrEqualTo(forest.Woodland);
        }

        forest.Woods.ShouldBe(forest.Woodland);
    }

    /// <summary>A save only a little over the limit is left alone.</summary>
    [Test]
    public void ALittleOvergrowthIsLeft()
    {
        MapState forest = game.State.Maps["forest"];
        Fill(forest, forest.Woodland + 60);
        game.World.Totals.Remove("thinned");

        game.Services.Upgrade.Apply(game.State);

        forest.Woods.ShouldBe(forest.Woodland + 60);
    }

    /// <summary>A badly overgrown one is cut back to the limit, sparing trees beside what was put there.</summary>
    [Test]
    public void BadOvergrowthIsCutBack()
    {
        MapState forest = game.State.Maps["forest"];
        Fill(forest, forest.Woodland + 61);
        List<Cell> trees = [.. forest.Objects.Where(pair => pair.Value.Kind == ObjectKind.Tree).Select(pair => forest.CellAt(pair.Key))];
        Cell kept = trees.First(cell => forest.Contains(new Cell(cell.X + 1, cell.Y)) && forest.ObjectAt(new Cell(cell.X + 1, cell.Y)) is null);
        forest.Objects[forest.Index(new Cell(kept.X + 1, kept.Y))] = new MapObject { Kind = ObjectKind.Placed, Item = "tapper", Health = 1 };
        MapObject tree = forest.ObjectAt(kept)!;
        game.World.Totals.Remove("thinned");

        game.Services.Upgrade.Apply(game.State);

        forest.Woods.ShouldBe(forest.Woodland);
        forest.ObjectAt(kept).ShouldBeSameAs(tree);
        string once = game.Services.Json.Write(game.State);
        game.Services.Upgrade.Apply(game.State);
        game.Services.Json.Write(game.State).ShouldBe(once);
    }

    /// <summary>The cut is made once, so trees sown afterwards stay however many there are.</summary>
    [Test]
    public void LaterTreesAreNeverCut()
    {
        MapState forest = game.State.Maps["forest"];
        game.World.Totals.Remove("thinned");
        game.Services.Upgrade.Apply(game.State);
        Fill(forest, forest.Woodland + 80);

        game.Services.Upgrade.Apply(game.State);

        forest.Woods.ShouldBe(forest.Woodland + 80);
    }

    private void Fill(MapState map, int count)
    {
        foreach (Cell cell in Enumerable.Range(0, map.Width * map.Height).Select(map.CellAt).Where(cell => !map.IsBlocked(cell) && map.ObjectAt(cell) is null).ToList())
        {
            if (map.Woods >= count)
            {
                return;
            }

            map.Objects[map.Index(cell)] = new MapObject { Kind = ObjectKind.Tree, Item = "tree_oak", Health = 6 };
        }

        map.Woods.ShouldBe(count, "the map is too small for the test");
    }
}
