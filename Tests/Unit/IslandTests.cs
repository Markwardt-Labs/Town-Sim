namespace Markwardt.TownSim;

/// <summary>Tests of the ships and the dangerous islands they sail to.</summary>
internal sealed class IslandTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;

    /// <summary>Starts a game.</summary>
    [Setup]
    public void Setup()
        => game = new TestGame();

    /// <summary>Every island has a hull that is an obstacle in its own area, a berth of its own on the beach, and ground to land on.</summary>
    [Test]
    public void EveryIslandHasAHullAndABerth()
    {
        ICatalog catalog = game.Services.Catalog;
        catalog.Islands.Select(island => island.Slip).Distinct().Count().ShouldBe(catalog.Islands.Count);

        foreach (IslandInfo island in catalog.Islands)
        {
            catalog.Obstacles.Single(obstacle => obstacle.Id == island.Hull).Area.ShouldBe(island.Id);
            island.Beasts.ShouldNotBeEmpty();
        }
    }

    /// <summary>Each island is laid out with a landing to stand on, a pier to leave by, and every chest within walking reach of it.</summary>
    [Test]
    public void EveryIslandCanBeWalked()
    {
        foreach (IslandInfo island in game.Services.Catalog.Islands)
        {
            MapState map = game.Services.Generator.Island(island, 7);
            Cell spawn = map.Places["spawn"];
            map.IsBlocked(spawn).ShouldBeFalse(island.Id);
            HashSet<Cell> reached = Reach(map, spawn);

            map.Warps.Count.ShouldBe(2);
            map.Warps.ShouldAllBe(warp => warp.Map == "sea" && warp.To.Y == island.Dock.Y && Math.Abs(warp.To.X - island.Dock.X) <= 1 && map.GroundAt(warp.From) == Ground.Bridge && reached.Contains(warp.From), island.Id);

            List<Cell> chests = [.. map.Objects.Where(pair => pair.Value.Kind == ObjectKind.Treasure).Select(pair => map.CellAt(pair.Key))];
            chests.Count.ShouldBeGreaterThan(0, island.Id);
            chests.ShouldAllBe(chest => chest != spawn && Math.Abs(chest.X - spawn.X) + Math.Abs(chest.Y - spawn.Y) >= 14 && NextTo(map, reached, chest), island.Id);
            reached.Count.ShouldBeGreaterThan(200, island.Id);
        }
    }

    /// <summary>The coast shows each hull on its slip until the ship is built.</summary>
    [Test]
    public void HullsStandOnTheBeach()
    {
        MapState coast = game.State.MapOf("coast")!;

        foreach (IslandInfo island in game.Services.Catalog.Islands)
        {
            coast.ObjectAt(coast.At("coast", island.Slip.X, island.Slip.Y)).ShouldNotBeNull().Item.ShouldBe(island.Hull);
            coast.ObjectAt(coast.At("coast", island.Slip.X + 1, island.Slip.Y)).ShouldNotBeNull().Item.ShouldBe(island.Hull);
        }
    }

    /// <summary>Paying for a hull leaves the finished ship moored on its berth.</summary>
    [Test]
    public void BuildingAHullMoorsTheShip()
    {
        IslandInfo island = game.Services.Catalog.Islands[0];
        game.State.Villagers["finn"].Arrived = true;
        game.World.Money += game.Services.Catalog.Obstacles.Single(obstacle => obstacle.Id == island.Hull).Gold;
        game.Stock(game.Player, island.Hull);

        game.Services.Settlement.Clear(game.Context, game.Player, island.Hull);

        MapState coast = game.State.MapOf("coast")!;
        game.World.Cleared.ShouldContain(island.Hull);
        coast.ObjectAt(coast.At("coast", island.Slip.X, island.Slip.Y)).ShouldNotBeNull().Item.ShouldBe("ship_" + island.Hull);
        coast.ObjectAt(coast.At("coast", island.Slip.X + 1, island.Slip.Y)).ShouldNotBeNull().Item.ShouldBe("ship_berth");
        coast.Objects.Values.ShouldNotContain(found => found.Kind == ObjectKind.Obstacle && found.Item == island.Hull);
    }

    /// <summary>Sailing needs a ship that is built, and takes the farmer to the open sea; an island is only reached by passage once its dock has been.</summary>
    [Test]
    public void SailingNeedsABuiltShip()
    {
        IslandInfo island = game.Services.Catalog.Islands[0];
        MapState coast = game.State.MapOf("coast")!;
        game.Services.Actions.Travel(game.Context, game.Player, "overworld", coast.At("coast", 3, 16));
        game.Send(game.Player, CommandKind.Sail, text: "sea");
        game.Player.Map.ShouldBe("overworld");

        game.World.Cleared.Add(island.Hull);
        game.Send(game.Player, CommandKind.Sail, text: island.Id);
        game.Player.Map.ShouldBe("overworld");

        game.Send(game.Player, CommandKind.Sail, text: "sea");
        game.Player.Map.ShouldBe("sea");
        game.State.MapOf("sea").ShouldNotBeNull();

        game.World.Count("dock_" + island.Id);
        game.Services.Actions.Travel(game.Context, game.Player, "overworld", coast.At("coast", 3, 16));
        game.Send(game.Player, CommandKind.Sail, text: island.Id);
        game.Player.Map.ShouldBe(island.Id);
        game.State.Enemies.Count(enemy => enemy.Map == island.Id).ShouldBeGreaterThan(0);
    }

    /// <summary>A ship only carries a farmer who is on the coast.</summary>
    [Test]
    public void SailingStartsOnTheCoast()
    {
        IslandInfo island = game.Services.Catalog.Islands[0];
        game.World.Cleared.Add(island.Hull);
        game.Send(game.Player, CommandKind.Sail, text: island.Id);
        game.Player.Map.ShouldNotBe(island.Id);
    }

    /// <summary>Each morning the beasts are out again and the chests are laid anew a week after they were opened.</summary>
    [Test]
    public void IslandsRefillEachDay()
    {
        IslandInfo island = game.Services.Catalog.Islands[0];
        MapState map = game.Services.Actions.Map(game.Context, island.Id);
        game.State.Enemies.Clear();

        game.Services.Islands.Populate(game.Context);
        game.State.Enemies.Count(enemy => enemy.Map == island.Id).ShouldBeGreaterThan(0);

        foreach (int chest in map.Objects.Where(pair => pair.Value.Kind == ObjectKind.Treasure).Select(pair => pair.Key).ToList())
        {
            map.Objects.Remove(chest);
        }

        game.World.Day = 20;
        game.World.Count($"looted_{island.Id}", 20);
        game.Services.Islands.Populate(game.Context);
        map.Objects.Values.ShouldNotContain(found => found.Kind == ObjectKind.Treasure);

        game.World.Day = 27;
        game.Services.Islands.Populate(game.Context);
        map.Objects.Values.Count(found => found.Kind == ObjectKind.Treasure).ShouldBeGreaterThan(0);
    }

    /// <summary>A cold island is snowbound all year and a warm one never sees snow.</summary>
    [Test]
    public void IslandsKeepTheirOwnClimate()
    {
        MapState glacier = game.Services.Actions.Map(game.Context, "glacier");
        MapState corsair = game.Services.Actions.Map(game.Context, "corsair");
        glacier.Snowbound(Season.Summer, "glacier").ShouldBeTrue();
        corsair.Snowbound(Season.Winter, "corsair").ShouldBeFalse();
        corsair.Falling(Weather.Snow, "corsair").ShouldBe(Weather.Sunny);
        glacier.Falling(Weather.Rain, "glacier").ShouldBe(Weather.Snow);
    }

    private HashSet<Cell> Reach(MapState map, Cell from)
    {
        HashSet<Cell> reached = [from];
        Queue<Cell> next = new([from]);

        while (next.TryDequeue(out Cell at))
        {
            foreach (Cell side in (Cell[])[new(at.X - 1, at.Y), new(at.X + 1, at.Y), new(at.X, at.Y - 1), new(at.X, at.Y + 1)])
            {
                if (map.Contains(side) && !map.IsBlocked(side) && reached.Add(side))
                {
                    next.Enqueue(side);
                }
            }
        }

        return reached;
    }

    private bool NextTo(MapState map, HashSet<Cell> reached, Cell chest)
        => ((Cell[])[new(chest.X - 1, chest.Y), new(chest.X + 1, chest.Y), new(chest.X, chest.Y - 1), new(chest.X, chest.Y + 1)]).Any(reached.Contains);
}
