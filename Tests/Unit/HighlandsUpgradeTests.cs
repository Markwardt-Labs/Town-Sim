namespace Markwardt.TownSim;

/// <summary>Tests of bringing a save from before the highlands up to date.</summary>
internal sealed class HighlandsUpgradeTests(Node testScene) : TestClass(testScene)
{
    private readonly TestServices services = new();

    /// <summary>An old save gets the highlands, the way up with its rockfall and the new neighbors.</summary>
    [Test]
    public void AnOldSaveGetsTheHighlands()
    {
        GameState state = Old();
        MapState forest = state.Maps["forest"];

        services.Upgrade.Apply(state);

        state.Maps.ShouldContainKey("highlands");
        state.Villagers.ShouldContainKey("wren");
        state.Villagers.ShouldContainKey("orrin");
        state.Maps["settlement"].Places.ShouldContainKey("door_wren");
        state.Maps["settlement"].Places.ShouldContainKey("door_orrin");
        forest.Warps.Where(warp => warp.Map == "highlands").Select(warp => warp.From).ShouldBe([new Cell(24, 0), new Cell(25, 0)]);
        forest.ObjectAt(new Cell(24, 1))!.Item.ShouldBe("rockfall");
        forest.ObjectAt(new Cell(25, 1))!.Item.ShouldBe("rockfall");

        foreach (Cell cell in Corridor())
        {
            forest.GroundAt(cell).ShouldBe(Ground.Path);

            if (cell.Y != 1)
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
        forest.Objects[forest.Index(new Cell(24, 10))] = chest;
        forest.Objects[forest.Index(new Cell(25, 10))] = torch;
        forest.Objects[forest.Index(new Cell(24, 1))] = barrier;
        forest.Objects[forest.Index(new Cell(25, 5))] = tree;

        services.Upgrade.Apply(state);

        foreach (MapObject kept in (MapObject[])[chest, torch, barrier, tree])
        {
            int index = forest.Objects.Single(pair => ReferenceEquals(pair.Value, kept)).Key;
            forest.CellAt(index).X.ShouldNotBeInRange(24, 25, kept.Item);
        }

        chest.Contents!.CountOf("coal").ShouldBe(7);
        forest.ObjectAt(new Cell(24, 1))!.Item.ShouldBe("rockfall");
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
        => from y in Enumerable.Range(0, 19) from x in Enumerable.Range(24, 2) select new Cell(x, y);

    private GameState Old()
    {
        GameState state = services.Simulations.NewWorld(5);
        state.Maps.Remove("highlands");
        state.Enemies.RemoveAll(enemy => enemy.Map == "highlands");
        MapState farm = state.Maps["settlement"];

        foreach (string id in (string[])["wren", "orrin"])
        {
            state.Villagers.Remove(id);
            farm.Places.Remove("door_" + id);
            farm.Places.Remove("work_" + id);
        }

        MapState forest = state.Maps["forest"];
        forest.Warps.RemoveAll(warp => warp.Map == "highlands");

        foreach (Cell cell in Corridor())
        {
            forest.SetGround(cell, Ground.Grass);
            forest.Objects[forest.Index(cell)] = cell.Y == 0
                ? new MapObject { Kind = ObjectKind.Scenery, Item = "tree_pine" }
                : new MapObject { Kind = ObjectKind.Tree, Item = "tree_oak", Health = 6 };
        }

        foreach (Cell cell in Corridor().Where(cell => cell.Y > 1))
        {
            forest.Objects.Remove(forest.Index(cell));
        }

        return state;
    }
}
