namespace Markwardt.TownSim;

/// <summary>Tests of the islets above the clouds, the updrafts between them and the storm bell.</summary>
internal sealed class SkyholmTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a world.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
    }

    /// <summary>Whatever the seed, every open tile, the chest, the ore and the way down can be walked and ridden to.</summary>
    [Test]
    public void EveryIsletCanBeReached()
    {
        for (int seed = 0; seed < 10; seed++)
        {
            MapState map = game.Services.Generator.Skyholm(seed);
            HashSet<Cell> reached = Reach(map, map.Places["spawn"]);
            string where = $"seed {seed}";

            Cell[] cells = [.. Enumerable.Range(0, map.Width * map.Height).Select(map.CellAt)];
            cells.ShouldAllBe(cell => map.IsBlocked(cell) || reached.Contains(cell), where);
            map.Warps.ShouldAllBe(warp => reached.Contains(warp.From), where);
            map.Warps.Count(warp => warp.Map == "overworld").ShouldBe(2, where);
            map.Warps.Where(warp => warp.Map == map.Id).ShouldAllBe(warp => reached.Contains(warp.To) && map.Warps.All(other => other.From != warp.To), where);
            cells.Count(cell => map.GroundAt(cell) == Ground.Water).ShouldBeGreaterThan(8, where);

            foreach ((int index, MapObject found) in map.Objects.Where(pair => pair.Value.Kind == ObjectKind.Treasure || pair.Value.Item == "ore_skystone"))
            {
                Beside(map.CellAt(index)).ShouldContain(cell => reached.Contains(cell), $"{found.Item} {where}");
            }
        }
    }

    /// <summary>The lift takes a farmer up only once there is an airship and from its mast, and the balloon brings them down.</summary>
    [Test]
    public void TheBalloonGoesUpAndDown()
    {
        game.Stand(player, TestAt.Of("settlement", 59, 31));
        game.Send(player, CommandKind.Ascend);
        game.State.AreaOf(player).ShouldBe("settlement");

        game.World.Works.Add("airship");
        player.Visiting = null;
        game.Simulation.Apply(player.Id, new PlayerCommand { Kind = CommandKind.Ascend });
        game.State.AreaOf(player).ShouldBe("settlement");

        game.Send(player, CommandKind.Ascend);
        player.Map.ShouldBe("skyholm");
        game.State.Enemies.ShouldContain(enemy => enemy.Map == "skyholm" && enemy.Kind == "weathercock");

        MapState sky = game.State.Maps["skyholm"];
        Cell balloon = sky.CellAt(sky.Objects.First(pair => pair.Value.Item == "lift_balloon").Key);
        game.State.Enemies.Clear();
        game.Stand(player, new Cell(balloon.X + 1, balloon.Y), "skyholm");
        game.Send(player, CommandKind.Interact, balloon);
        game.State.AreaOf(player).ShouldBe("settlement");
    }

    /// <summary>Stepping into an updraft sets a farmer down on the islet it blows to.</summary>
    [Test]
    public void AnUpdraftCarriesAcross()
    {
        MapState sky = game.Services.Actions.Map(game.Context, "skyholm");
        game.State.Enemies.Clear();
        Warp draft = sky.Warps.First(warp => warp.Map == "skyholm" && warp.From == new Cell(17, 24));
        game.Stand(player, new Cell(draft.From.X + 1, draft.From.Y), "skyholm");
        game.State.Pets.Add(new PetState { Id = 900, Kind = "dog", Follows = player.Id, Map = "skyholm", X = player.X, Y = player.Y });

        game.Walk(player, -1, 0);
        game.Run(0.4f);

        player.Map.ShouldBe("skyholm");
        ((int)player.X).ShouldBeLessThan(14);
        game.World.Total("updrafts").ShouldBe(1);
        game.State.Pets.Single(pet => pet.Id == 900).X.ShouldBeLessThan(14);
    }

    /// <summary>A skystone rung at the bell turns tomorrow from fair to wet, once a day.</summary>
    [Test]
    public void TheStormBellTurnsTomorrowsWeather()
    {
        game.World.Forecast = Weather.Sunny;
        game.Services.Skyward.Ring(game.Context, player);
        game.World.Forecast.ShouldBe(Weather.Sunny);

        game.Hold(player, "skystone", 2);
        game.Services.Skyward.Ring(game.Context, player);
        game.World.Forecast.ShouldBe(Weather.Rain);
        player.Inventory.CountOf("skystone").ShouldBe(1);

        game.Services.Skyward.Ring(game.Context, player);
        game.World.Forecast.ShouldBe(Weather.Rain);
        player.Inventory.CountOf("skystone").ShouldBe(1);

        // What a bell has cleared, the Rain Song does not bring back.
        game.World.ForecastSung = 0;
        game.World.Forecast = Weather.Rain;
        game.Hold(player, "skystone", 3);
        game.Services.Skyward.Ring(game.Context, player);
        game.World.Forecast.ShouldBe(Weather.Sunny);
        game.World.Songs.Add("rain");
        game.Send(player, CommandKind.PlaySong, text: "rain");
        game.World.Forecast.ShouldBe(Weather.Sunny);
        game.Messages.ShouldContain(message => message.Contains("asked once today"));

        // The last day of the fall rings in a winter morning.
        game.World.Day = 84;
        game.World.Forecast = Weather.Sunny;
        game.Services.Skyward.Ring(game.Context, player);
        game.World.Forecast.ShouldBe(Weather.Snow);
    }

    /// <summary>No rain or snow reaches Skyholm, and what grows there comes back overnight.</summary>
    [Test]
    public void ItIsAlwaysSpringAboveTheClouds()
    {
        MapState sky = game.Services.Actions.Map(game.Context, "skyholm");

        sky.Falling(Weather.Storm, "skyholm").ShouldBe(Weather.Sunny);
        sky.Snowbound(Season.Winter, "skyholm").ShouldBeFalse();
        Enumerable.Range(0, sky.Width * sky.Height).Select(sky.CellAt).ShouldAllBe(cell => !sky.SnowLies(cell, Season.Winter));

        foreach (int index in sky.Objects.Where(pair => pair.Value.Kind == ObjectKind.Forage).Select(pair => pair.Key).ToList())
        {
            sky.Objects.Remove(index);
        }

        game.Sleep();

        sky.Objects.Values.ShouldContain(found => found.Kind == ObjectKind.Forage);
    }

    private IEnumerable<Cell> Beside(Cell cell)
        => [new(cell.X - 1, cell.Y), new(cell.X + 1, cell.Y), new(cell.X, cell.Y - 1), new(cell.X, cell.Y + 1)];

    private HashSet<Cell> Reach(MapState map, Cell from)
    {
        HashSet<Cell> reached = [from];
        Queue<Cell> next = new([from]);

        while (next.TryDequeue(out Cell cell))
        {
            IEnumerable<Cell> ways = Beside(cell).Concat(map.Warps.Where(warp => warp.From == cell && warp.Map == map.Id).Select(warp => warp.To));

            foreach (Cell side in ways)
            {
                if (!map.IsBlocked(side) && reached.Add(side))
                {
                    next.Enqueue(side);
                }
            }
        }

        return reached;
    }
}
