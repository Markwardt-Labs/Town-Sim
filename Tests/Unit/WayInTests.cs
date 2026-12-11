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
        (string Map, Cell Cell)[] arrivals = [("ruins", new Cell(3, 17)), ("forest", new Cell(45, 21)), ("river", new Cell(45, 10))];

        foreach ((string map, Cell cell) in arrivals)
        {
            Pave(game.State.Maps[map], cell);
        }

        for (int day = 0; day < 120; day++)
        {
            game.Services.Days.Advance(game.Context, false);

            foreach ((string map, Cell cell) in arrivals)
            {
                game.State.Maps[map].ObjectAt(cell).ShouldBeNull($"{map}, day {day}");
            }
        }
    }

    /// <summary>The storyteller drops nothing on a way in or a doorstep.</summary>
    [Test]
    public void TheStorytellerLeavesWaysClear()
    {
        game.World.Cleared.Add("bramble");
        MapState ruins = game.State.Maps["ruins"];
        Cell arrival = new(3, 17);
        Pave(ruins, arrival);

        // The tile below the greenhouse door, where one comes out of it.
        Cell doorstep = new(4, 31);
        game.Farm.Buildings.Add(new BuildingState { Id = "greenhouse", Sprite = "greenhouse", X = 2, Y = 28, Width = 5, Height = 3 });
        Pave(game.Farm, doorstep);

        for (int call = 0; call < 200; call++)
        {
            game.NewsDay();
            game.Services.Director.Encounter(game.Context, "meteor", "ruins", 5, "");
            game.Services.Director.Encounter(game.Context, "treasure", "settlement", 1, "");
            ruins.ObjectAt(arrival).ShouldBeNull();
            game.Farm.ObjectAt(doorstep).ShouldBeNull();
        }
    }

    /// <summary>A mine floor gone with the day is marked, so that joined players throw their copy away.</summary>
    [Test]
    public void FloorsThrownAwayAreMarked()
    {
        game.Services.Actions.Map(game.Context, "mine1");
        game.Context.ChangedMaps.Clear();

        game.Services.Days.Advance(game.Context, false);

        game.State.Maps.ShouldNotContainKey("mine1");
        game.Context.ChangedMaps.ShouldContain("mine1");
    }

    // Leaves one tile of grass on a map, so that whatever comes up has nowhere else to go.
    private void Pave(MapState map, Cell spared)
    {
        map.Objects.Clear();
        map.Soil.Clear();
        Array.Fill(map.Tiles, (byte)Ground.Path);
        map.SetGround(spared, Ground.Grass);
    }
}
