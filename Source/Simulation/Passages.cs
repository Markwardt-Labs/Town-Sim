namespace Markwardt.TownSim;

/// <summary>The ways across the land that the seasons and the weather change: ice on the river in winter, a dry bed in the late summer, the spring flood over the low ford, and the snow that closes the highlands pass.</summary>
internal interface IPassages
{
    /// <summary>Gets the tiles of a water crossing, finding them the first time they are asked for.</summary>
    /// <param name="context">The game.</param>
    /// <param name="crossing">"river" or "marsh".</param>
    /// <returns>The tile indexes, or none when the area has no place for one.</returns>
    IReadOnlyList<int> Crossing(ISimContext context, string crossing);

    /// <summary>Changes the ground to what the day asks of it, as the morning comes, and sets snow on the pass or has it cleared.</summary>
    /// <param name="context">The game, on the morning of the new day.</param>
    void NewDay(ISimContext context);
}

/// <inheritdoc />
internal sealed class Passages : IPassages
{
    private readonly (string Crossing, string Area, string Place)[] crossings = [("river", "river", "dock"), ("marsh", "marsh", "spawn")];

    /// <inheritdoc />
    public IReadOnlyList<int> Crossing(ISimContext context, string crossing)
    {
        WorldFacts world = context.State.World;

        if (world.Crossings.TryGetValue(crossing, out List<int>? known))
        {
            return known;
        }

        (string _, string area, string place) = crossings.First(found => found.Crossing == crossing);

        if (context.State.MapOf(area) is not { } map || !map.HoldsArea(area) || Find(map, area, place) is not { Count: > 0 } found)
        {
            return [];
        }

        return world.Crossings[crossing] = found;
    }

    /// <inheritdoc />
    public void NewDay(ISimContext context)
    {
        WorldFacts world = context.State.World;

        foreach ((string crossing, string area, string _) in crossings)
        {
            Ground wanted = world.CrossingToday(crossing);

            if (context.State.MapOf(area) is not { } map || Crossing(context, crossing) is not { Count: > 0 } tiles || tiles.All(index => map.Tiles[index] == (byte)wanted))
            {
                continue;
            }

            foreach (int index in tiles)
            {
                Cell cell = map.CellAt(index);
                map.SetGround(cell, wanted);
                context.Touch(map, cell);
                Lift(context, map, cell);
            }

            foreach (PassageInfo info in context.Catalog.Passages.Where(info => info.Area == area && world.IsSo(info)))
            {
                world.Record(info.Words);
                context.Toast(null, info.Words);
            }
        }

        Drift(context);
    }

    // Snow closes the pass on the first fall of winter, and it is cleared by a neighbor who ploughs, or goes with the season. Whoever swings a pick at it clears it sooner.
    private void Drift(ISimContext context)
    {
        WorldFacts world = context.State.World;

        if (context.State.MapOf("highlands") is not { } map || !map.HoldsArea("highlands"))
        {
            return;
        }

        List<int> drifts = [.. map.Objects.Where(pair => pair.Value.Item == "snowdrift").Select(pair => pair.Key)];

        if (world.DriftDay > 0)
        {
            bool ploughed = world.Day - world.DriftDay >= (context.State.Villagers.TryGetValue("orrin", out VillagerState? plough) && plough.Arrived ? 2 : 4);

            if (drifts.Count == 0 || world.Season != Season.Winter || ploughed)
            {
                foreach (int index in drifts)
                {
                    map.Objects.Remove(index);
                    context.Touch(map, map.CellAt(index));
                }

                world.DriftDay = 0;
                world.Record("The highlands pass is open again.");
                context.Toast(null, "The highlands pass is open again.");
            }

            return;
        }

        if (world.Season != Season.Winter || world.Weather != Weather.Snow || !world.Cleared.Contains("rockfall") || Pass(map) is not { } pass)
        {
            return;
        }

        foreach (Cell cell in pass)
        {
            map.Objects[map.Index(cell)] = new MapObject { Kind = ObjectKind.Rock, Item = "snowdrift", Health = 3 };
            context.Touch(map, cell);
            Lift(context, map, cell);
        }

        world.DriftDay = world.Day;
        world.Record("Snow has closed the highlands pass.");
        context.Toast(null, "Snow has closed the highlands pass.");
    }

    // The two tiles of the road, in the highlands, that lie nearest the forest below them.
    private List<Cell>? Pass(MapState map)
    {
        List<Cell> forest = [.. map.CellsOf("forest")];
        List<Cell> road = [.. map.CellsOf("highlands").Where(cell => map.GroundAt(cell) == Ground.Path && map.ObjectAt(cell) is null)];

        if (forest.Count == 0 || road.Count == 0)
        {
            return null;
        }

        Cell best = road.MinBy(cell => forest.Min(other => Math.Abs(other.X - cell.X) + Math.Abs(other.Y - cell.Y)));
        List<Cell> pass = [best];

        foreach (Cell side in (Cell[])[new(best.X + 1, best.Y), new(best.X - 1, best.Y), new(best.X, best.Y + 1), new(best.X, best.Y - 1)])
        {
            if (road.Contains(side))
            {
                pass.Add(side);
                break;
            }
        }

        return pass;
    }

    // The shortest run of water in a row, with open ground at both ends, nearest to a landmark of the area, and the run below it too where that is water as well.
    private List<int>? Find(MapState map, string area, string place)
    {
        Cell near = map.TryPlace(area, place, out Cell reference) ? reference : map.Origin(area);
        List<(int Score, List<int> Tiles)> found = [];

        foreach (IGrouping<int, Cell> row in map.CellsOf(area).Where(cell => map.GroundAt(cell) == Ground.Water).GroupBy(cell => cell.Y))
        {
            HashSet<int> water = [.. row.Select(cell => cell.X)];

            foreach (int start in water.Where(x => !water.Contains(x - 1)))
            {
                int end = start;

                while (water.Contains(end + 1))
                {
                    end++;
                }

                if (end - start is < 1 or > 7 || !Bank(map, area, row.Key, start - 1) || !Bank(map, area, row.Key, end + 1))
                {
                    continue;
                }

                bool below = Enumerable.Range(start, end - start + 1).All(x => map.GroundAt(new Cell(x, row.Key + 1)) == Ground.Water) && Bank(map, area, row.Key + 1, start - 1) && Bank(map, area, row.Key + 1, end + 1);
                List<int> tiles = [.. Enumerable.Range(start, end - start + 1).SelectMany(x => below ? (int[])[map.Index(new Cell(x, row.Key)), map.Index(new Cell(x, row.Key + 1))] : [map.Index(new Cell(x, row.Key))])];
                found.Add((Math.Abs(((start + end) / 2) - near.X) + Math.Abs(row.Key - near.Y), tiles));
            }
        }

        return found.Count == 0 ? null : [.. found.OrderBy(pair => pair.Score).First().Tiles.Order()];
    }

    private bool Bank(MapState map, string area, int y, int x)
        => map.Contains(new Cell(x, y)) && map.AreaAt(new Cell(x, y)) == area && !map.IsBlocked(new Cell(x, y)) && map.GroundAt(new Cell(x, y)) is not (Ground.Water or Ground.Bridge);

    // Whoever stands where the ground has just closed is set on the nearest open tile, so that no change of season traps anyone.
    private void Lift(ISimContext context, MapState map, Cell cell)
    {
        if (!map.IsBlocked(cell))
        {
            return;
        }

        Cell safe = map.OpenNear(cell);

        foreach (PlayerState player in context.State.Players.Values.Where(player => On(player, map, cell)))
        {
            (player.X, player.Y) = (safe.X + 0.5f, safe.Y + 0.6f);
        }

        foreach (VillagerState villager in context.State.Villagers.Values.Where(villager => On(villager, map, cell)))
        {
            (villager.X, villager.Y) = (safe.X + 0.5f, safe.Y + 0.6f);
        }

        foreach (EnemyState enemy in context.State.Enemies.Where(enemy => On(enemy, map, cell)))
        {
            (enemy.X, enemy.Y) = (safe.X + 0.5f, safe.Y + 0.6f);
        }
    }

    private bool On(IPlaced placed, MapState map, Cell cell)
        => placed.Map == map.Id && (int)MathF.Floor(placed.X) == cell.X && (int)MathF.Floor(placed.Y) == cell.Y;
}
