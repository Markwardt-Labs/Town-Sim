namespace Markwardt.TownSim;

/// <summary>Tests of bringing a save from before the coast, the rancher and the tinker up to date.</summary>
internal sealed class WorldUpgradeTests(Node testScene) : TestClass(testScene)
{
    private readonly TestServices services = new();

    /// <summary>An old save gets the coast, the way to it, the new neighbors and their places.</summary>
    [Test]
    public void AnOldSaveGetsWhatIsNew()
    {
        GameState state = Old();
        MapState farm = state.Maps["settlement"];
        MapState river = state.Maps["river"];
        Cell door = services.Generator.DoorOf("hazel");
        farm.Objects[farm.Index(door)] = new MapObject { Kind = ObjectKind.Tree, Item = "tree_oak" };
        farm.Objects[farm.Index(new Cell(door.X - 1, door.Y))] = new MapObject { Kind = ObjectKind.Placed, Item = "chest" };
        river.Objects[river.Index(new Cell(44, 9))] = new MapObject { Kind = ObjectKind.Placed, Item = "scarecrow" };

        services.Upgrade.Apply(state);

        state.Maps.ShouldContainKey("coast");
        state.Villagers.ShouldContainKey("hazel");
        state.Villagers.ShouldContainKey("tamsin");
        state.Villagers["tamsin"].Map.ShouldBe("settlement");
        state.Villagers["hazel"].Arrived.ShouldBeFalse();
        farm.Places.ShouldContainKey("ranch");
        farm.Places.ShouldContainKey("door_hazel");
        farm.Places.ShouldContainKey("work_tamsin");
        farm.ObjectAt(door).ShouldBeNull();
        farm.ObjectAt(new Cell(door.X - 1, door.Y))!.Item.ShouldBe("chest");
        river.Warps.Count(warp => warp.Map == "coast").ShouldBe(2);
        river.ObjectAt(new Cell(46, 10))!.Item.ShouldBe("causeway");
        river.ObjectAt(new Cell(46, 11))!.Item.ShouldBe("causeway");
        river.ObjectAt(new Cell(47, 10)).ShouldBeNull();
        river.ObjectAt(new Cell(44, 9))!.Item.ShouldBe("scarecrow");
    }

    /// <summary>What was set down where the foot of a bed now lies is moved aside with all it holds.</summary>
    [Test]
    public void NothingIsLeftUnderTheFootOfABed()
    {
        GameState state = services.Simulations.NewWorld(5);
        MapState home = state.Maps["home"];
        Cell foot = new(1, 3);
        MapObject chest = new() { Kind = ObjectKind.Placed, Item = "chest", Contents = [new ItemStack { Item = "wood", Count = 3 }] };
        home.Objects[home.Index(foot)] = chest;

        services.Upgrade.Apply(state);

        home.ObjectAt(foot).ShouldBeNull();
        Cell moved = home.CellAt(home.Objects.Single(pair => pair.Value == chest).Key);
        home.BedAt(moved).ShouldBeNull();
        Math.Abs(moved.X - foot.X).ShouldBeLessThan(3);
        Math.Abs(moved.Y - foot.Y).ShouldBeLessThan(3);
        chest.Contents![0]!.Count.ShouldBe(3);
    }

    /// <summary>Applying the upgrade again, or to a new world, changes nothing.</summary>
    [Test]
    public void ApplyingTwiceChangesNothing()
    {
        GameState old = Old();
        services.Upgrade.Apply(old);
        string once = services.Json.Write(old);
        services.Upgrade.Apply(old);
        services.Json.Write(old).ShouldBe(once);

        GameState fresh = services.Simulations.NewWorld(5);
        string made = services.Json.Write(fresh);
        services.Upgrade.Apply(fresh);
        services.Json.Write(fresh).ShouldBe(made);
    }

    /// <summary>Running an old save upgrades it, and the new neighbors are planned for.</summary>
    [Test]
    public void LoadingAnOldSaveUpgradesIt()
    {
        GameState state = services.Json.Read<GameState>(services.Json.Write(Old()));

        ISimulation simulation = services.Simulations.Create(state);
        simulation.Join("Ada");
        simulation.Step(0.1f);

        state.Maps.ShouldContainKey("coast");
        state.Villagers.Count.ShouldBe(19);
    }

    /// <summary>A state with no settlement is left alone.</summary>
    [Test]
    public void AnEmptyStateIsLeftAlone()
    {
        GameState state = new();

        Should.NotThrow(() => services.Upgrade.Apply(state));

        state.Maps.ShouldBeEmpty();
        state.Villagers.ShouldBeEmpty();
    }

    private GameState Old()
    {
        GameState state = services.Simulations.NewWorld(5);
        state.Maps.Remove("coast");
        state.Enemies.RemoveAll(enemy => enemy.Map == "coast");
        MapState farm = state.Maps["settlement"];

        foreach (string id in (string[])["hazel", "tamsin"])
        {
            state.Villagers.Remove(id);
            farm.Places.Remove("door_" + id);
            farm.Places.Remove("work_" + id);
        }

        farm.Places.Remove("ranch");
        MapState river = state.Maps["river"];
        river.Warps.RemoveAll(warp => warp.Map == "coast");

        foreach (Cell cell in (Cell[])[new(46, 10), new(46, 11)])
        {
            river.Objects.Remove(river.Index(cell));
        }

        river.Objects[river.Index(new Cell(47, 10))] = new MapObject { Kind = ObjectKind.Scenery, Item = "tree_oak" };
        return state;
    }
}
