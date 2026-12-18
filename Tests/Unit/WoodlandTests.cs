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
        game.State.MapOf("settlement")!.Woodland("settlement").ShouldBe(450);
        game.State.MapOf("forest")!.Woodland("forest").ShouldBe(900);
        game.State.MapOf("river")!.Woodland("river").ShouldBe(250);
        game.State.MapOf("ruins")!.Woodland("ruins").ShouldBe(180);
        game.State.MapOf("coast")!.Woodland("coast").ShouldBe(0);
        game.State.MapOf("marsh")!.Woodland("marsh").ShouldBe(0);
    }

    /// <summary>Wild saplings stop at the limit.</summary>
    [Test]
    public void FullWoodsSproutNothing()
    {
        MapState forest = game.State.MapOf("forest")!;
        Fill(forest, forest.Woodland("forest") - 2);

        for (int night = 0; night < 10; night++)
        {
            game.Services.Days.Advance(game.Context);
            forest.Woods("forest").ShouldBeLessThanOrEqualTo(forest.Woodland("forest"));
        }

        forest.Woods("forest").ShouldBe(forest.Woodland("forest"));
    }

    private void Fill(MapState map, int count)
    {
        foreach (Cell cell in map.CellsOf("forest").Where(cell => !map.IsBlocked(cell) && map.ObjectAt(cell) is null).ToList())
        {
            if (map.Woods("forest") >= count)
            {
                return;
            }

            map.Objects[map.Index(cell)] = new MapObject { Kind = ObjectKind.Tree, Item = "tree_oak", Health = 6 };
        }

        map.Woods("forest").ShouldBe(count, "the area is too small for the test");
    }
}
