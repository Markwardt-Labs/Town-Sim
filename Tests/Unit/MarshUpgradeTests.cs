namespace Markwardt.TownSim;

/// <summary>Tests of bringing a save from before the marsh up to date.</summary>
internal sealed class MarshUpgradeTests(Node testScene) : TestClass(testScene)
{
    private readonly TestServices services = new();

    /// <summary>An old save gets the marsh and the way down with its sunken boardwalk.</summary>
    [Test]
    public void AnOldSaveGetsTheMarsh()
    {
        GameState state = Old();
        MapState forest = state.Maps["forest"];

        services.Upgrade.Apply(state);

        state.Maps.ShouldContainKey("marsh");
        forest.Warps.Where(warp => warp.Map == "marsh").Select(warp => warp.From).ShouldBe([new Cell(34, 39), new Cell(35, 39)]);
        forest.ObjectAt(new Cell(34, 38))!.Item.ShouldBe("boardwalk");
        forest.ObjectAt(new Cell(35, 38))!.Item.ShouldBe("boardwalk");

        foreach (Cell cell in Corridor())
        {
            forest.GroundAt(cell).ShouldBe(Ground.Path);

            if (cell.Y != 38)
            {
                forest.ObjectAt(cell).ShouldBeNull();
            }
        }
    }

    /// <summary>What players put or planted in the new corridor is set down beside it, with what is in it.</summary>
    [Test]
    public void ThingsInTheWayAreMovedAside()
    {
        GameState state = Old();
        MapState forest = state.Maps["forest"];
        MapObject chest = new() { Kind = ObjectKind.Placed, Item = "chest", Contents = [new ItemStack { Item = "coal", Count = 7 }] };
        MapObject torch = new() { Kind = ObjectKind.Placed, Item = "torch" };
        MapObject barrier = new() { Kind = ObjectKind.Placed, Item = "scarecrow" };
        MapObject tree = new() { Kind = ObjectKind.FruitTree, Item = "cherry", Age = 9 };
        forest.Objects[forest.Index(new Cell(34, 30))] = chest;
        forest.Objects[forest.Index(new Cell(35, 30))] = torch;
        forest.Objects[forest.Index(new Cell(34, 38))] = barrier;
        forest.Objects[forest.Index(new Cell(35, 25))] = tree;

        services.Upgrade.Apply(state);

        foreach (MapObject kept in (MapObject[])[chest, torch, barrier, tree])
        {
            int index = forest.Objects.Single(pair => ReferenceEquals(pair.Value, kept)).Key;
            forest.CellAt(index).X.ShouldNotBeInRange(34, 35, kept.Item);
        }

        chest.Contents!.CountOf("coal").ShouldBe(7);
        forest.ObjectAt(new Cell(34, 38))!.Item.ShouldBe("boardwalk");
    }

    /// <summary>The upgrade happens once, and the world then runs.</summary>
    [Test]
    public void ApplyingTwiceChangesNothing()
    {
        GameState state = Old();
        services.Upgrade.Apply(state);
        string once = services.Json.Write(state);

        services.Upgrade.Apply(state);
        services.Json.Write(state).ShouldBe(once);

        ISimulation simulation = services.Simulations.Create(services.Json.Read<GameState>(once));
        simulation.Join("Ada");
        Should.NotThrow(() => simulation.Step(0.1f));
    }

    private IEnumerable<Cell> Corridor()
        => from y in Enumerable.Range(21, 19) from x in Enumerable.Range(34, 2) select new Cell(x, y);

    private GameState Old()
    {
        GameState state = services.Simulations.NewWorld(5);
        state.Maps.Remove("marsh");
        state.Enemies.RemoveAll(enemy => enemy.Map == "marsh");
        MapState forest = state.Maps["forest"];
        forest.Warps.RemoveAll(warp => warp.Map == "marsh");

        foreach (Cell cell in Corridor())
        {
            forest.SetGround(cell, Ground.Grass);
            forest.Objects.Remove(forest.Index(cell));
        }

        foreach (Cell cell in Corridor().Where(cell => cell.Y == 39))
        {
            forest.Objects[forest.Index(cell)] = new MapObject { Kind = ObjectKind.Scenery, Item = "tree_pine" };
        }

        return state;
    }
}
