namespace Markwardt.TownSim;

/// <summary>Tests of how the maps of the world connect, and which of them are loaded for the players.</summary>
internal sealed class AreasTests(Node testScene) : TestClass(testScene)
{
    private readonly IAreas areas = new Areas();
    private TestGame game = null!;

    /// <summary>Starts a world.</summary>
    [Setup]
    public void Setup()
        => game = new TestGame();

    /// <summary>A way out leads both ways: a map is next to where its warps lead and to every map whose warps lead to it.</summary>
    [Test]
    public void WarpsConnectBothWays()
    {
        MapState settlement = game.Farm;
        IReadOnlySet<string> next = areas.Neighbors(game.State, "settlement");

        settlement.Warps.Select(warp => warp.Map).Where(game.State.Maps.ContainsKey).Where(map => map != "settlement").ShouldBeSubsetOf(next);
        game.State.Maps.Values.Where(map => map.Warps.Any(warp => warp.Map == "settlement")).Select(map => map.Id).ShouldBeSubsetOf(next);
    }

    /// <summary>Whatever one map is next to has it as a neighbor too, and nothing is its own neighbor or lacks a map.</summary>
    [Test]
    public void ConnectionsAreMutual()
    {
        game.Services.Actions.Map(game.Context, "mine2");
        game.Services.Actions.Map(game.Context, "mine3");
        game.Services.Actions.Map(game.Context, "barrow1");
        game.Services.Actions.Map(game.Context, "house_rowan");

        foreach (string map in game.State.Maps.Keys)
        {
            IReadOnlySet<string> next = areas.Neighbors(game.State, map);

            next.ShouldNotContain(map);
            next.ShouldBeSubsetOf(game.State.Maps.Keys);

            foreach (string other in next)
            {
                areas.Neighbors(game.State, other).ShouldContain(map, $"{other} should lead back to {map}");
            }
        }
    }

    /// <summary>The floors of a dungeon run one into the next, but only those that exist count.</summary>
    [Test]
    public void FloorsLeadToTheOnesBesideThem()
    {
        game.Services.Actions.Map(game.Context, "mine2");
        game.Services.Actions.Map(game.Context, "mine3");

        areas.Neighbors(game.State, "mine2").ShouldContain("mine3");
        areas.Neighbors(game.State, "mine3").ShouldContain("mine2");
        areas.Neighbors(game.State, "mine3").ShouldNotContain("mine4");
        areas.Neighbors(game.State, "mine3").ShouldNotContain("mine1");
    }

    /// <summary>A building's inside is next to the map it stands on once it has been made, as are the sky isles to the settlement.</summary>
    [Test]
    public void DoorsConnectToWhatIsInside()
    {
        game.Farm.Buildings.Add(new BuildingState { Id = "greenhouse", Sprite = "greenhouse", X = 10, Y = 10, Width = 4, Height = 3 });
        game.Services.Actions.Map(game.Context, "greenhouse");
        game.Services.Actions.Map(game.Context, "skyholm");

        areas.Neighbors(game.State, "greenhouse").ShouldContain("settlement");
        areas.Neighbors(game.State, "skyholm").ShouldContain("settlement");
        areas.Neighbors(game.State, "settlement").ShouldContain("skyholm");
    }

    /// <summary>A map is loaded when someone is on it or it is next to one with someone on it, and a far map is not.</summary>
    [Test]
    public void OnlyTheMapsNearAPlayerAreLoaded()
    {
        IReadOnlySet<string> loaded = areas.Loaded(game.State, ["settlement"]);

        loaded.ShouldContain("settlement");
        loaded.ShouldBeSubsetOf(game.State.Maps.Keys);
        areas.Neighbors(game.State, "settlement").ShouldBeSubsetOf(loaded);
        loaded.Count.ShouldBeLessThan(game.State.Maps.Count);
        loaded.ShouldNotContain("frostpeak");

        IReadOnlySet<string> both = areas.Loaded(game.State, ["settlement", "frostpeak"]);

        loaded.ShouldBeSubsetOf(both);
        both.ShouldContain("frostpeak");
        areas.Neighbors(game.State, "frostpeak").ShouldBeSubsetOf(both);
        areas.Loaded(game.State, ["nowhere"]).ShouldBeEmpty();
        areas.Loaded(game.State, []).ShouldBeEmpty();
    }

    /// <summary>A waystone on a map a player does not hold is still on their list, from the facts the host keeps, while one on a map they hold is found where it stands.</summary>
    [Test]
    public void WaystonesOnMapsNotHeldAreStillKnown()
    {
        game.Farm.Objects[game.Farm.Index(new Cell(20, 20))] = new MapObject { Kind = ObjectKind.Placed, Item = "waystone" };
        game.World.Stones = ["far|3|4", "settlement|1|1", "far|2|9"];

        game.State.Waystones().ShouldBe([("far", new Cell(3, 4)), ("far", new Cell(2, 9)), ("settlement", new Cell(20, 20))]);
    }

    /// <summary>News of something lying underground names the place, not the floor.</summary>
    [Test]
    public void UndergroundFloorsAreNamedByTheirPlace()
    {
        new MapState { Id = "mine12" }.Whereabouts.ShouldBe("in the mine");
        new MapState { Id = "barrow3" }.Whereabouts.ShouldBe("in the Sunken Barrow");
        new MapState { Id = "vault2" }.Whereabouts.ShouldBe("in the Undervault");
    }
}
