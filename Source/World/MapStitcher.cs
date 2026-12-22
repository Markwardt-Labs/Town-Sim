namespace Markwardt.TownSim;

/// <summary>Lays places out side by side on one map and cuts the map into areas along what lies between them.</summary>
internal interface IMapStitcher
{
    /// <summary>Joins places into one map.</summary>
    /// <param name="id">The identifier of the map.</param>
    /// <param name="pieces">The places, each laid out on a map of its own, whose identifiers name regions of the catalog.</param>
    /// <param name="seed">The world seed, which shapes the borders.</param>
    /// <returns>The map, cut into one area for each place, with the ways between them left open.</returns>
    MapState Stitch(string id, IReadOnlyList<MapState> pieces, int seed);
}

/// <inheritdoc />
internal sealed class MapStitcher(ICatalog catalog, IMapGrower grower) : IMapStitcher
{
    private readonly int[] stepX = [1, -1, 0, 0];

    private readonly int[] stepY = [0, 0, 1, -1];

    /// <inheritdoc />
    public MapState Stitch(string id, IReadOnlyList<MapState> pieces, int seed)
    {
        List<RegionInfo> regions = [.. pieces.Select(piece => catalog.Region(piece.Id)!)];
        List<MapState> grown = [.. pieces.Select(piece => grower.Grow(piece, seed))];
        int width = regions.Max(region => region.AreaX + region.AreaWidth) + 2;
        int height = regions.Max(region => region.AreaY + region.AreaHeight) + 2;
        MapState map = new() { Id = id, Width = width, Height = height, Tiles = [.. Enumerable.Repeat((byte)Ground.Void, width * height)] };
        int[] inside = [.. Enumerable.Repeat(-1, width * height)];

        for (int index = 0; index < grown.Count; index++)
        {
            Place(map, inside, grown[index], regions[index], index);
        }

        foreach ((int from, int to) in Pairs(grown, id))
        {
            Carve(map, grown, regions, from, to);
        }

        Fill(map, pieces, regions, inside, seed);
        Cut(map, grown, regions, inside, seed);
        map.TrimSmallRock();
        map.PaveStrayDecks();
        map.Thin();
        return map;
    }

    private int Noise(int x, int y, int seed)
    {
        unchecked
        {
            int hash = (x * 73856093) ^ (y * 19349663) ^ (seed * 83492791);
            hash ^= hash >>> 13;
            hash *= 1274126177;
            return (hash ^ (hash >>> 16)) & 0x7fffffff;
        }
    }

    private void Place(MapState map, int[] inside, MapState piece, RegionInfo region, int number)
    {
        for (int index = 0; index < piece.Tiles.Length; index++)
        {
            Cell at = piece.CellAt(index);
            int target = ((region.AreaY + at.Y) * map.Width) + region.AreaX + at.X;
            map.Tiles[target] = piece.Tiles[index];
            inside[target] = number;

            if (piece.Objects.TryGetValue(index, out MapObject? found))
            {
                map.Objects[target] = found;
            }

            if (piece.Soil.TryGetValue(index, out SoilState? soil))
            {
                map.Soil[target] = soil;
            }
        }

        foreach (BuildingState building in piece.Buildings)
        {
            building.X += region.AreaX;
            building.Y += region.AreaY;
            map.Buildings.Add(building);
        }

        foreach (Warp warp in piece.Warps.Where(warp => warp.Map != map.Id))
        {
            warp.From = new Cell(warp.From.X + region.AreaX, warp.From.Y + region.AreaY);
            map.Warps.Add(warp);
        }

        foreach ((string name, Cell cell) in piece.Places)
        {
            map.Places[$"{piece.Id}:{name}"] = new Cell(cell.X + region.AreaX, cell.Y + region.AreaY);
        }
    }

    // Between two places and round them all lies country of the same kind as their edges, walled as they are, so that the places are parted by a stretch of cliff, wood or sea rather than by an edge.
    private void Fill(MapState map, IReadOnlyList<MapState> pieces, List<RegionInfo> regions, int[] inside, int seed)
    {
        List<(Ground Ground, string? Wall)> rims = [.. pieces.Select(Rim)];
        bool Land(int index) => map.Tiles[index] != (byte)Ground.Void;
        int[] near = [.. Enumerable.Range(0, inside.Length).Select(index => inside[index] >= 0 || !Land(index) ? inside[index] : Closest(regions, index % map.Width, index / map.Width))];
        int[] reach = [.. Enumerable.Range(0, inside.Length).Select(index => Land(index) ? 0 : -1)];
        Queue<int> queue = new(Enumerable.Range(0, inside.Length).Where(Land));

        while (queue.Count > 0)
        {
            int index = queue.Dequeue();
            (int x, int y) = (index % map.Width, index / map.Width);

            for (int side = 0; side < 4; side++)
            {
                (int nx, int ny) = (x + stepX[side], y + stepY[side]);

                if (nx < 0 || ny < 0 || nx >= map.Width || ny >= map.Height || reach[(ny * map.Width) + nx] >= 0)
                {
                    continue;
                }

                int next = (ny * map.Width) + nx;
                reach[next] = reach[index] + 1;
                near[next] = near[index];
                queue.Enqueue(next);
            }
        }

        for (int index = 0; index < inside.Length; index++)
        {
            if (Land(index) || reach[index] > 4 + (Noise(index % map.Width, index / map.Width, seed) & 1))
            {
                continue;
            }

            (Ground ground, string? wall) = rims[near[index]];
            map.Tiles[index] = (byte)(wall is null && ground is not (Ground.Water or Ground.Wall or Ground.Void or Ground.CaveWall or Ground.SandWall or Ground.Chasm or Ground.Crag or Ground.Lava or Ground.Cliff or Ground.Bluff or Ground.Bulkhead) ? Ground.Cliff : ground);

            if (wall is not null)
            {
                map.Objects[index] = new MapObject { Kind = ObjectKind.Scenery, Item = wall, Health = 1 };
            }
        }
    }

    private int Closest(List<RegionInfo> regions, int x, int y)
        => Enumerable.Range(0, regions.Count).MinBy(index => Math.Max(0, Math.Max(regions[index].AreaX - x, x - (regions[index].AreaX + regions[index].AreaWidth - 1))) + Math.Max(0, Math.Max(regions[index].AreaY - y, y - (regions[index].AreaY + regions[index].AreaHeight - 1))));

    // What walls a place in: the ground round its edge and, where trees or rock stand there, what they are.
    private (Ground Ground, string? Wall) Rim(MapState piece)
    {
        List<Cell> ring = [.. Enumerable.Range(0, piece.Tiles.Length).Select(piece.CellAt).Where(cell => cell.X == 0 || cell.Y == 0 || cell.X == piece.Width - 1 || cell.Y == piece.Height - 1)];
        string? wall = ring.Select(piece.ObjectAt).OfType<MapObject>().Where(found => found.Kind == ObjectKind.Scenery).GroupBy(found => found.Item).OrderByDescending(group => group.Count()).Select(group => group.Key).FirstOrDefault();
        Ground ground = ring.GroupBy(piece.GroundAt).OrderByDescending(group => group.Count()).Select(group => group.Key).First();
        return (ground, wall);
    }

    // The ways between two places of the same map: each is an exit of one that leads to an exit of the other.
    private List<(int From, int To)> Pairs(IReadOnlyList<MapState> pieces, string id)
    {
        List<(int, int)> found = [];

        for (int from = 0; from < pieces.Count; from++)
        {
            foreach (int to in pieces[from].Warps.Where(warp => warp.Map == id).Select(warp => Owner(pieces, warp.To)).Where(to => to > from).Distinct())
            {
                found.Add((from, to));
            }
        }

        return found;
    }

    private int Owner(IReadOnlyList<MapState> pieces, Cell cell)
        => Enumerable.Range(0, pieces.Count).First(index => catalog.Region(pieces[index].Id) is { } region && cell.X >= region.AreaX && cell.Y >= region.AreaY && cell.X < region.AreaX + region.AreaWidth && cell.Y < region.AreaY + region.AreaHeight);

    // A road is trodden from each exit of one place to the matching exit of the other, bending once where they do not lie level.
    private void Carve(MapState map, IReadOnlyList<MapState> pieces, List<RegionInfo> regions, int from, int to)
    {
        List<Cell> starts = [.. pieces[from].Warps.Where(warp => warp.Map == map.Id && Owner(pieces, warp.To) == to).Select(warp => warp.From)];
        List<Cell> ends = [.. pieces[to].Warps.Where(warp => warp.Map == map.Id && Owner(pieces, warp.To) == from).Select(warp => warp.From)];
        RegionInfo here = regions[from];
        RegionInfo there = regions[to];

        for (int index = 0; index < Math.Min(starts.Count, ends.Count); index++)
        {
            Cell start = new(starts[index].X + here.AreaX, starts[index].Y + here.AreaY);
            Cell end = new(ends[index].X + there.AreaX, ends[index].Y + there.AreaY);
            (int dx, int dy) = start.X == here.AreaX ? (-1, 0) : start.X == here.AreaX + here.AreaWidth - 1 ? (1, 0) : start.Y == here.AreaY ? (0, -1) : (0, 1);
            Cell at = new(start.X + dx, start.Y + dy);
            Cell goal = new(end.X - dx, end.Y - dy);
            Trod(map, at);

            if (dx != 0)
            {
                int bend = at.X + ((goal.X - at.X) / 2) + index;

                while (at.X != bend && at.X != goal.X)
                {
                    at = new Cell(at.X + Math.Sign(goal.X - at.X), at.Y);
                    Trod(map, at);
                }

                while (at.Y != goal.Y)
                {
                    at = new Cell(at.X, at.Y + Math.Sign(goal.Y - at.Y));
                    Trod(map, at);
                }

                while (at.X != goal.X)
                {
                    at = new Cell(at.X + Math.Sign(goal.X - at.X), at.Y);
                    Trod(map, at);
                }
            }
            else
            {
                int bend = at.Y + ((goal.Y - at.Y) / 2) + index;

                while (at.Y != bend && at.Y != goal.Y)
                {
                    at = new Cell(at.X, at.Y + Math.Sign(goal.Y - at.Y));
                    Trod(map, at);
                }

                while (at.X != goal.X)
                {
                    at = new Cell(at.X + Math.Sign(goal.X - at.X), at.Y);
                    Trod(map, at);
                }

                while (at.Y != goal.Y)
                {
                    at = new Cell(at.X, at.Y + Math.Sign(goal.Y - at.Y));
                    Trod(map, at);
                }
            }

            Trod(map, goal);
        }
    }

    private void Trod(MapState map, Cell cell)
    {
        map.SetGround(cell, Ground.Path);
        map.Remove(cell);
    }

    // Each place claims what lies nearest it, by a reckoning that the lie of the land bends, so that borders wander rather than run straight.
    private void Cut(MapState map, IReadOnlyList<MapState> pieces, List<RegionInfo> regions, int[] inside, int seed)
    {
        int[] owner = [.. inside];
        int[] cost = [.. inside.Select(piece => piece >= 0 ? 0 : int.MaxValue)];
        PriorityQueue<int, int> queue = new();

        for (int index = 0; index < inside.Length; index++)
        {
            if (inside[index] >= 0)
            {
                queue.Enqueue(index, 0);
            }
        }

        while (queue.TryDequeue(out int index, out int paid))
        {
            if (paid > cost[index])
            {
                continue;
            }

            (int x, int y) = (index % map.Width, index / map.Width);

            for (int side = 0; side < 4; side++)
            {
                (int nx, int ny) = (x + stepX[side], y + stepY[side]);

                if (nx < 0 || ny < 0 || nx >= map.Width || ny >= map.Height)
                {
                    continue;
                }

                int next = (ny * map.Width) + nx;
                // Dear and cheap ground comes in clumps, or the noise would even out and leave the borders ruler straight.
                int total = paid + (inside[next] >= 0 ? 1 : 1 + (Noise(nx / 4, ny / 4, seed + 7) % 6) + (Noise(nx, ny, seed + 7) % 2));

                if (total < cost[next])
                {
                    cost[next] = total;
                    owner[next] = owner[index];
                    queue.Enqueue(next, total);
                }
            }
        }

        map.AreaTiles = [.. owner.Select(piece => (byte)Math.Max(0, piece))];

        for (int index = 0; index < pieces.Count; index++)
        {
            map.Areas.Add(new AreaState { Id = pieces[index].Id, Origin = new Cell(regions[index].X, regions[index].Y) });
        }

        List<HashSet<int>> borders = [.. pieces.Select(_ => new HashSet<int>())];

        for (int index = 0; index < owner.Length; index++)
        {
            if (index % map.Width + 1 < map.Width && owner[index] != owner[index + 1])
            {
                borders[owner[index]].Add(owner[index + 1]);
                borders[owner[index + 1]].Add(owner[index]);
            }

            if (index + map.Width < owner.Length && owner[index] != owner[index + map.Width])
            {
                borders[owner[index]].Add(owner[index + map.Width]);
                borders[owner[index + map.Width]].Add(owner[index]);
            }
        }

        for (int index = 0; index < pieces.Count; index++)
        {
            map.Areas[index].Borders = [.. borders[index].Order().Select(other => pieces[other].Id)];
        }
    }
}
