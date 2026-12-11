namespace Markwardt.TownSim;

/// <summary>Tests of bringing a save from before the shrine up to date.</summary>
internal sealed class ShrineUpgradeTests(Node testScene) : TestClass(testScene)
{
    private readonly TestServices services = new();

    /// <summary>An old forest gets the shrine and a cleared path to it.</summary>
    [Test]
    public void AnOldForestGetsTheShrine()
    {
        GameState state = Old();
        MapState forest = state.Maps["forest"];

        services.Upgrade.Apply(state);

        BuildingState shrine = forest.Buildings.Single(building => building.Id == "shrine");
        (shrine.X, shrine.Y, shrine.Width, shrine.Height).ShouldBe((9, 7, 4, 3));

        foreach (Cell cell in Footprint())
        {
            forest.ObjectAt(cell).ShouldBeNull();
            forest.GroundAt(cell).ShouldBe(Ground.Grass);
        }

        foreach (Cell cell in Path())
        {
            forest.ObjectAt(cell).ShouldBeNull();
            forest.GroundAt(cell).ShouldBe(Ground.Path);
            forest.IsBlocked(cell).ShouldBeFalse();
        }
    }

    /// <summary>What players put or planted in the way is set down beside it, with what is in it.</summary>
    [Test]
    public void ThingsInTheWayAreMovedAside()
    {
        GameState state = Old();
        MapState forest = state.Maps["forest"];
        MapObject chest = new() { Kind = ObjectKind.Placed, Item = "chest", Contents = [new ItemStack { Item = "coal", Count = 7 }] };
        MapObject torch = new() { Kind = ObjectKind.Placed, Item = "torch" };
        MapObject tree = new() { Kind = ObjectKind.FruitTree, Item = "cherry", Age = 9 };
        forest.Objects[forest.Index(new Cell(10, 8))] = chest;
        forest.Objects[forest.Index(new Cell(10, 14))] = torch;
        forest.Objects[forest.Index(new Cell(15, 19))] = tree;

        services.Upgrade.Apply(state);

        foreach (MapObject kept in (MapObject[])[chest, torch, tree])
        {
            int index = forest.Objects.Single(pair => ReferenceEquals(pair.Value, kept)).Key;
            Cell cell = forest.CellAt(index);
            Footprint().Concat(Path()).ShouldNotContain(cell, kept.Item);
        }

        chest.Contents!.CountOf("coal").ShouldBe(7);
    }

    /// <summary>The upgrade happens once, a new forest needs none, and the world then runs.</summary>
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

        GameState fresh = services.Simulations.NewWorld(5);
        string made = services.Json.Write(fresh);
        services.Upgrade.Apply(fresh);
        services.Json.Write(fresh).ShouldBe(made);
    }

    /// <summary>A save with no forest is not given a shrine.</summary>
    [Test]
    public void NoForestMeansNoShrine()
    {
        GameState state = Old();
        state.Maps.Remove("forest");
        state.Maps.Remove("highlands");

        Should.NotThrow(() => services.Upgrade.Apply(state));

        state.Maps.ShouldNotContainKey("forest");
    }

    /// <summary>A save from before the insects and arrows reads with none.</summary>
    [Test]
    public void OldSavesReadWithNothingNew()
    {
        GameState state = services.Json.Read<GameState>("{\"World\":{},\"Players\":{\"ada\":{\"Id\":\"ada\"}}}");

        state.Critters.ShouldBeEmpty();
        state.Arrows.ShouldBeEmpty();
        state.World.Boons.ShouldBeEmpty();
        state.World.Insects.ShouldBeEmpty();
        state.Players["ada"].Perks.ShouldBeEmpty();
    }

    /// <summary>What is new is kept in the save.</summary>
    [Test]
    public void TheNewStateIsSaved()
    {
        GameState state = services.Simulations.NewWorld(5);
        state.World.Boons.Add("sun");
        state.World.Insects.Add("ladybug");
        state.Critters.Add(new CritterState { Id = 1, Kind = "ladybug", Map = "settlement", X = 2.5f });
        state.Arrows.Add(new ArrowState { Id = 2, Map = "settlement", Power = 9, Owner = "ada" });

        GameState read = services.Json.Read<GameState>(services.Json.Write(state));

        read.World.Boons.ShouldBe(["sun"]);
        read.World.Insects.ShouldBe(["ladybug"]);
        read.Critters.ShouldHaveSingleItem().X.ShouldBe(2.5f);
        read.Arrows.ShouldHaveSingleItem().Power.ShouldBe(9);
    }

    private IEnumerable<Cell> Footprint()
        => from y in Enumerable.Range(7, 3) from x in Enumerable.Range(9, 4) select new Cell(x, y);

    private IEnumerable<Cell> Path()
        => (from y in Enumerable.Range(19, 2) from x in Enumerable.Range(10, 8) select new Cell(x, y))
            .Concat(from y in Enumerable.Range(10, 9) from x in Enumerable.Range(10, 2) select new Cell(x, y));

    private GameState Old()
    {
        GameState state = services.Simulations.NewWorld(5);
        MapState forest = state.Maps["forest"];
        forest.Buildings.RemoveAll(building => building.Id == "shrine");

        foreach (Cell cell in Footprint().Concat(Path()))
        {
            forest.SetGround(cell, Ground.Grass);
            forest.Objects[forest.Index(cell)] = new MapObject { Kind = ObjectKind.Tree, Item = "tree_oak", Health = 6 };
        }

        return state;
    }
}
