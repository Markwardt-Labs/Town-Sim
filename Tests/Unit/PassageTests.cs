namespace Markwardt.TownSim;

/// <summary>Tests of the ways that open and close with the seasons and the weather.</summary>
internal sealed class PassageTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a world in spring.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame(7, "Ada", "Ben");
        player = game.Player;
        game.World.Day = 3;
        game.World.Weather = Weather.Sunny;
        game.Services.Passages.NewDay(game.Context);
    }

    /// <summary>There are at least four rules, each with words and a real area.</summary>
    [Test]
    public void TheRulesAreContent()
    {
        ICatalog catalog = game.Services.Catalog;
        catalog.Passages.Count.ShouldBeGreaterThanOrEqualTo(4);
        catalog.Passages.Select(rule => rule.Id).Distinct().Count().ShouldBe(catalog.Passages.Count);
        catalog.Passages.ShouldAllBe(rule => catalog.Regions.Any(region => region.Area == rule.Area) && rule.Words.Length > 0);
        catalog.Passages.Select(rule => rule.Season).Distinct().Count().ShouldBeGreaterThanOrEqualTo(3);
    }

    /// <summary>The river is water in spring, ice in winter and a dry bed in the heat of summer, and each change marks the map.</summary>
    [Test]
    public void TheRiverFollowsTheSeasons()
    {
        MapState map = game.State.MapOf("river")!;
        IReadOnlyList<int> tiles = game.Services.Passages.Crossing(game.Context, "river");
        tiles.ShouldNotBeEmpty();
        Grounds(map, tiles).ShouldBe([Ground.Water]);

        Turn(86);
        Grounds(map, tiles).ShouldBe([Ground.Ice]);
        game.Context.ChangedCells.ShouldContain((map.Id, tiles[0]));
        game.Messages.ShouldContain("The river is frozen over: ice crosses it.");

        Turn(46);
        Grounds(map, tiles).ShouldBe([Ground.Mud]);

        Turn(30);
        Grounds(map, tiles).ShouldBe([Ground.Water]);

        Turn(3);
        Grounds(map, tiles).ShouldBe([Ground.Water]);
    }

    /// <summary>The low ford of the marsh floods in spring and is firm ground the rest of the year.</summary>
    [Test]
    public void TheFordFloodsInSpring()
    {
        MapState map = game.State.MapOf("marsh")!;
        IReadOnlyList<int> tiles = game.Services.Passages.Crossing(game.Context, "marsh");
        tiles.ShouldNotBeEmpty();
        Grounds(map, tiles).ShouldBe([Ground.Water]);

        Turn(46);
        Grounds(map, tiles).ShouldBe([Ground.Mud]);

        Turn(3);
        Grounds(map, tiles).ShouldBe([Ground.Water]);
    }

    /// <summary>Nobody is left standing in the water when the ground closes under them.</summary>
    [Test]
    public void ANewSeasonNeverTrapsAnyone()
    {
        MapState map = game.State.MapOf("river")!;
        Turn(86);
        IReadOnlyList<int> tiles = game.Services.Passages.Crossing(game.Context, "river");
        Cell middle = map.CellAt(tiles[tiles.Count / 2]);
        game.Stand(player, middle, "river");
        EnemyState slime = new() { Kind = "slime", Map = map.Id, X = middle.X + 0.5f, Y = middle.Y + 0.5f, Health = 3 };
        game.State.Enemies.Add(slime);

        Turn(3);

        map.IsBlocked(new Cell((int)player.X, (int)player.Y)).ShouldBeFalse();
        map.IsBlocked(new Cell((int)slime.X, (int)slime.Y)).ShouldBeFalse();
    }

    /// <summary>Snow closes the highlands pass with drifts that a pick can break, and it opens again by itself.</summary>
    [Test]
    public void SnowClosesThePassAndItOpensAgain()
    {
        game.World.Cleared.Add("rockfall");
        MapState map = game.State.MapOf("highlands")!;
        Turn(86, Weather.Snow);

        game.World.DriftDay.ShouldBe(86);
        List<int> drifts = [.. map.Objects.Where(pair => pair.Value.Item == "snowdrift").Select(pair => pair.Key)];
        drifts.Count.ShouldBeInRange(1, 2);
        drifts.ShouldAllBe(index => map.Objects[index].Health == 3 && map.Objects[index].Kind == ObjectKind.Rock);
        game.State.Barred(game.Services.Catalog.Stops.Single(stop => stop.Id == "highland_wagon")).ShouldBe("The pass is snowed in.");

        Turn(88, Weather.Sunny);
        game.World.DriftDay.ShouldBe(86);
        Turn(90, Weather.Sunny);
        game.World.DriftDay.ShouldBe(0);
        map.Objects.Values.ShouldNotContain(thing => thing.Item == "snowdrift");
        game.State.Barred(game.Services.Catalog.Stops.Single(stop => stop.Id == "highland_wagon")).ShouldBeNull();
    }

    /// <summary>Breaking the drifts opens the pass at once, and a season that ends does too.</summary>
    [Test]
    public void BreakingTheDriftsOpensThePass()
    {
        game.World.Cleared.Add("rockfall");
        MapState map = game.State.MapOf("highlands")!;
        Turn(86, Weather.Snow);

        foreach (int index in map.Objects.Where(pair => pair.Value.Item == "snowdrift").Select(pair => pair.Key).ToList())
        {
            map.Objects.Remove(index);
        }

        Turn(87, Weather.Sunny);
        game.World.DriftDay.ShouldBe(0);
    }

    /// <summary>Nothing closes before the rockfall is cleared or outside winter snow.</summary>
    [Test]
    public void TheDriftsComeOnlyWhenTheyShould()
    {
        MapState map = game.State.MapOf("highlands")!;
        Turn(86, Weather.Snow);
        game.World.DriftDay.ShouldBe(0);

        game.World.Cleared.Add("rockfall");
        Turn(46, Weather.Snow);
        game.World.DriftDay.ShouldBe(0);
        Turn(87, Weather.Rain);
        game.World.DriftDay.ShouldBe(0);
        map.Objects.Values.ShouldNotContain(thing => thing.Item == "snowdrift");
    }

    /// <summary>Winter snow stops the ferry as a storm does, and the caravan runs through snow.</summary>
    [Test]
    public void WeatherStopsTheFerries()
    {
        StopInfo ferry = game.Services.Catalog.Stops.Single(stop => stop.Id == "river_dock");
        StopInfo wagon = game.Services.Catalog.Stops.Single(stop => stop.Id == "gate_wagon");
        game.World.Day = 86;
        game.World.Weather = Weather.Snow;
        game.State.ServiceOf(ferry).Words.ShouldBe("Not sailing today.");
        game.State.ServiceOf(wagon).Running.ShouldBeTrue();

        game.World.Day = 3;
        game.World.Weather = Weather.Rain;
        game.State.ServiceOf(ferry).Running.ShouldBeTrue();
    }

    /// <summary>A walled crossing and the drifts come back whole from a save.</summary>
    [Test]
    public void TheStateRoundTrips()
    {
        game.World.Cleared.Add("rockfall");
        Turn(86, Weather.Snow);
        GameState back = game.Services.Json.Read<GameState>(game.Services.Json.Write(game.State));

        back.World.Crossings.Keys.ShouldBe(game.World.Crossings.Keys, ignoreOrder: true);
        back.World.DriftDay.ShouldBe(86);
        back.MapOf("highlands")!.Objects.Values.Count(thing => thing.Item == "snowdrift").ShouldBeGreaterThan(0);
    }

    private List<Ground> Grounds(MapState map, IReadOnlyList<int> tiles)
        => [.. tiles.Select(index => (Ground)map.Tiles[index]).Distinct()];

    private void Turn(int day, Weather weather = Weather.Sunny)
    {
        game.World.Day = day;
        game.World.Weather = weather;
        game.Services.Passages.NewDay(game.Context);
    }
}
