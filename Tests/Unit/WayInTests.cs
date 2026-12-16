namespace Markwardt.TownSim;

/// <summary>Tests that the ways into an area stay open, and that a floor thrown away is told of.</summary>
internal sealed class WayInTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;

    /// <summary>Starts a world.</summary>
    [Setup]
    public void Setup()
        => game = new TestGame();

    /// <summary>Nothing comes up overnight on the tile a walker arrives on.</summary>
    [Test]
    public void NothingSproutsWhereOneArrives()
    {
        Cell[] arrivals = [TestAt.Of("settlement", 31, 3), TestAt.Of("settlement", 59, 31), TestAt.Of("forest", 40, 9), TestAt.Of("dunes", 35, 6)];
        Pave(game.Farm, arrivals);

        for (int day = 0; day < 120; day++)
        {
            game.Services.Days.Advance(game.Context);

            foreach (Cell cell in arrivals)
            {
                game.Farm.ObjectAt(cell).ShouldBeNull($"{cell}, day {day}");
            }
        }
    }

    /// <summary>The storyteller drops nothing on a way in or a doorstep.</summary>
    [Test]
    public void TheStorytellerLeavesWaysClear()
    {
        game.World.Cleared.Add("bramble");
        Cell arrival = TestAt.Of("forest", 40, 9);
        Cell doorstep = TestAt.Of("settlement", 4, 31);
        game.Farm.Buildings.Add(new BuildingState { Id = "greenhouse", Sprite = "greenhouse", X = TestAt.Of("settlement", 2, 28).X, Y = TestAt.Of("settlement", 2, 28).Y, Width = 5, Height = 3 });
        Pave(game.Farm, arrival, doorstep);

        for (int call = 0; call < 200; call++)
        {
            game.NewsDay();
            game.Services.Director.Encounter(game.Context, "meteor", "forest", 5, "");
            game.Services.Director.Encounter(game.Context, "treasure", "settlement", 1, "");
            game.Farm.ObjectAt(arrival).ShouldBeNull();
            game.Farm.ObjectAt(doorstep).ShouldBeNull();
        }
    }

    /// <summary>A mine floor gone with the day is marked, so that joined players throw their copy away.</summary>
    [Test]
    public void FloorsThrownAwayAreMarked()
    {
        game.Services.Actions.Map(game.Context, "mine1");
        game.Context.ChangedMaps.Clear();

        game.Services.Days.Advance(game.Context);

        game.State.Maps.ShouldNotContainKey("mine1");
        game.Context.ChangedMaps.ShouldContain("mine1");
    }

    // Leaves one tile of grass on a map, so that whatever comes up has nowhere else to go.
    private void Pave(MapState map, params Cell[] spared)
    {
        map.Objects.Clear();
        map.Soil.Clear();
        Array.Fill(map.Tiles, (byte)Ground.Path);

        foreach (Cell cell in spared)
        {
            map.SetGround(cell, Ground.Grass);
        }
    }
}
