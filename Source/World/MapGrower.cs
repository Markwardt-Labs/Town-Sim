namespace Markwardt.TownSim;

/// <summary>Grows wild country round a place, so that it lies in a large, irregular stretch of land rather than a small box.</summary>
internal interface IMapGrower
{
    /// <summary>Wraps a place, laid out as authored, in the country round it.</summary>
    /// <param name="core">The place as authored, whose identifier names a region of the catalog.</param>
    /// <param name="seed">The world seed, which shapes the country.</param>
    /// <returns>A map of the whole area, with the place in the middle at the offset the region gives, its ways out carried to the edge of the area and trodden tracks leading to them; the place itself when there is nothing to grow round it.</returns>
    MapState Grow(MapState core, int seed);
}

/// <inheritdoc />
internal sealed class MapGrower(ICatalog catalog) : IMapGrower
{
    private readonly int[] stepX = [1, -1, 0, 0];

    private readonly int[] stepY = [0, 0, 1, -1];

    private readonly double[] erosion = [1, 0.85, 0.6, 0.35, 0.15];

    /// <inheritdoc />
    public MapState Grow(MapState core, int seed)
    {
        if (catalog.Region(core.Id) is not { } region || !catalog.Growths.TryGetValue(core.Id, out GrowthInfo? style))
        {
            return core;
        }

        Growing growing = new(core, region, style, unchecked((seed * 31) + core.Id.Aggregate(17, (hash, letter) => (hash * 31) + letter)));
        Copy(growing);
        Lay(growing);
        Lead(growing);
        Wear(growing);
        Clean(growing);
        growing.Map.TrimSmallRock();
        Stand(growing);
        Sow(growing);
        Unplug(growing);
        return growing.Map;
    }

    private double Wave(Growing growing, int x, int y, double scale, int salt)
    {
        double fx = x / scale;
        double fy = y / scale;
        int ix = (int)Math.Floor(fx);
        int iy = (int)Math.Floor(fy);
        double tx = fx - ix;
        double ty = fy - iy;
        tx = tx * tx * (3 - (2 * tx));
        ty = ty * ty * (3 - (2 * ty));
        double top = Lerp(Lattice(growing, ix, iy, salt), Lattice(growing, ix + 1, iy, salt), tx);
        double bottom = Lerp(Lattice(growing, ix, iy + 1, salt), Lattice(growing, ix + 1, iy + 1, salt), tx);
        return Lerp(top, bottom, ty);
    }

    private double Lerp(double from, double to, double at)
        => from + ((to - from) * at);

    private double Lattice(Growing growing, int x, int y, int salt)
        => Hash(growing, x, y, salt) / (double)0x7fffffff;

    private int Hash(Growing growing, int x, int y, int salt)
    {
        unchecked
        {
            int hash = (x * 73856093) ^ (y * 19349663) ^ (growing.Salt * 83492791) ^ (salt * 668265263);
            hash ^= hash >>> 13;
            hash *= 1274126177;
            return (hash ^ (hash >>> 16)) & 0x7fffffff;
        }
    }

    private void Copy(Growing growing)
    {
        MapState core = growing.Core;
        MapState map = growing.Map;

        for (int index = 0; index < core.Tiles.Length; index++)
        {
            Cell at = core.CellAt(index);
            int target = map.Index(new Cell(at.X + growing.Region.Left, at.Y + growing.Region.Top));
            map.Tiles[target] = core.Tiles[index];

            if (core.Objects.TryGetValue(index, out MapObject? found))
            {
                map.Objects[target] = found;
            }

            if (core.Soil.TryGetValue(index, out SoilState? soil))
            {
                map.Soil[target] = soil;
            }
        }

        foreach (BuildingState building in core.Buildings)
        {
            building.X += growing.Region.Left;
            building.Y += growing.Region.Top;
            map.Buildings.Add(building);
        }

        foreach (Warp warp in core.Warps)
        {
            warp.From = new Cell(warp.From.X + growing.Region.Left, warp.From.Y + growing.Region.Top);
            map.Warps.Add(warp);
        }

        foreach ((string name, Cell cell) in core.Places)
        {
            map.Places[name] = new Cell(cell.X + growing.Region.Left, cell.Y + growing.Region.Top);
        }
    }

    // The country is a lumpy blob round the place, rounded off at the corners and reaching further out in some directions than in others; where the place's own water runs off its edge it runs on a way.
    private void Lay(Growing growing)
    {
        RegionInfo region = growing.Region;
        MapState map = growing.Map;
        double baseline = growing.Style.Sea ? 0.78 : 0.6;

        for (int y = 0; y < map.Height; y++)
        {
            for (int x = 0; x < map.Width; x++)
            {
                int dx = x < region.Left ? region.Left - x : x >= region.Left + region.Width ? x - (region.Left + region.Width - 1) : 0;
                int dy = y < region.Top ? region.Top - y : y >= region.Top + region.Height ? y - (region.Top + region.Height - 1) : 0;

                if (dx == 0 && dy == 0)
                {
                    continue;
                }

                int reachX = x < region.Left ? region.Left : region.Right;
                int reachY = y < region.Top ? region.Top : region.Bottom;
                double fit = Math.Clamp(baseline + (0.34 * Wave(growing, x, y, 10, 1)) + (0.12 * Wave(growing, x, y, 4, 2)), 0.5, 0.97);
                double ex = reachX == 0 ? (dx == 0 ? 0 : 9) : dx / (reachX * fit);
                double ey = reachY == 0 ? (dy == 0 ? 0 : 9) : dy / (reachY * fit);
                Cell cell = new(x, y);
                Cell near = new(Math.Clamp(x, region.Left, region.Left + region.Width - 1), Math.Clamp(y, region.Top, region.Top + region.Height - 1));
                bool runs = growing.Style.Land != Ground.Water && map.GroundAt(near) == Ground.Water && Math.Sqrt((dx * dx) + (dy * dy)) <= 6 + (10 * Wave(growing, x, y, 6, 5));

                if (runs)
                {
                    map.SetGround(cell, Ground.Water);
                    growing.Open[map.Index(cell)] = true;
                }
                else if ((ex * ex) + (ey * ey) <= 1)
                {
                    map.SetGround(cell, growing.Style.Land);
                    growing.Open[map.Index(cell)] = true;
                }
            }
        }

        Feature(growing);

        if (growing.Style.Massif)
        {
            Back(growing);
        }
    }

    // Where the place as authored has rock along its edge, the country beyond rises into a mountain behind it, so that it is the face of something large rather than a strip of stone.
    private void Back(Growing growing)
    {
        RegionInfo region = growing.Region;
        MapState map = growing.Map;
        HashSet<Cell> homesteads = Homesteads(map);

        for (int index = 0; index < map.Tiles.Length; index++)
        {
            Cell cell = map.CellAt(index);
            Cell near = new(Math.Clamp(cell.X, region.Left, region.Left + region.Width - 1), Math.Clamp(cell.Y, region.Top, region.Top + region.Height - 1));

            if (growing.Open[index] && !growing.InCore(cell) && !homesteads.Contains(cell) && map.GroundAt(near).IsRockCliff
                && Math.Max(Math.Abs(cell.X - near.X), Math.Abs(cell.Y - near.Y)) <= 7 + (int)(9 * Wave(growing, cell.X, cell.Y, 9, 15)))
            {
                map.SetGround(cell, map.GroundAt(near));
            }
        }
    }

    // Knolls, pools and patches are the high and low points of two noises, thinned of scraps so that each is a body rather than speckle.
    private void Feature(Growing growing)
    {
        RegionInfo region = growing.Region;
        MapState map = growing.Map;
        GrowthInfo style = growing.Style;
        byte[] kind = new byte[map.Tiles.Length];
        HashSet<Cell> homesteads = Homesteads(map);

        for (int index = 0; index < kind.Length; index++)
        {
            Cell cell = map.CellAt(index);

            if (!growing.Open[index] || growing.InCore(cell) || map.GroundAt(cell) != style.Land || Near(growing, cell) < (style.Sea ? 4 : 4 + (int)(7 * Wave(growing, cell.X, cell.Y, 5, 16))))
            {
                continue;
            }

            // Mountains come of a broad noise, so that they are few and large, with a finer one to ruffle their outlines.
            if (style.Hills is not null && !homesteads.Contains(cell) && (0.8 * Wave(growing, cell.X, cell.Y, 24, 11)) + (0.2 * Wave(growing, cell.X, cell.Y, 6, 14)) > (style.Sea ? 0.72 : 0.62))
            {
                kind[index] = 1;
            }
            else if (style.Pond is not null && Wave(growing, cell.X, cell.Y, 9, 12) > 0.7)
            {
                kind[index] = 2;
            }
            else if (style.Patch is not null && (style.Sea ? Wave(growing, cell.X, cell.Y, 6, 13) > 0.6 : (0.75 * Wave(growing, cell.X, cell.Y, 6, 13)) + (0.25 * Wave(growing, cell.X, cell.Y, 2.5, 17)) > 0.58))
            {
                kind[index] = 3;
            }
        }

        for (int pass = 0; pass < 2; pass++)
        {
            byte[] kept = [.. kind];

            for (int index = 0; index < kind.Length; index++)
            {
                if (kind[index] == 0)
                {
                    continue;
                }

                Cell cell = map.CellAt(index);
                int same = Enumerable.Range(-1, 3).Sum(dy => Enumerable.Range(-1, 3).Count(dx => (dx != 0 || dy != 0) && map.Contains(new Cell(cell.X + dx, cell.Y + dy)) && kind[map.Index(new Cell(cell.X + dx, cell.Y + dy))] == kind[index]));

                if (same < 3)
                {
                    kept[index] = 0;
                }
            }

            kind = kept;
        }

        for (int index = 0; index < kind.Length; index++)
        {
            switch (kind[index])
            {
                case 1:
                    map.Tiles[index] = (byte)style.Hills!.Value;
                    break;
                case 2:
                    map.Tiles[index] = (byte)style.Pond!.Value;
                    break;
                case 3:
                    map.Tiles[index] = (byte)style.Patch!.Value;
                    break;
            }
        }
    }

    // How far a tile is from the place as authored.
    private int Near(Growing growing, Cell cell)
    {
        RegionInfo region = growing.Region;
        int dx = Math.Max(0, Math.Max(region.Left - cell.X, cell.X - (region.Left + region.Width - 1)));
        int dy = Math.Max(0, Math.Max(region.Top - cell.Y, cell.Y - (region.Top + region.Height - 1)));
        return Math.Max(dx, dy);
    }

    // Each way out of the place is carried to the edge of the area, with a winding track trodden from there to where it was, and a few more tracks lead off to clearings. The track is hemmed in by the rock or wood where it leaves, so that whatever stands in the way out cannot be walked round.
    private void Lead(Growing growing)
    {
        MapState map = growing.Map;
        RegionInfo region = growing.Region;
        List<List<Warp>> groups = [];

        foreach (Warp warp in map.Warps.ToList())
        {
            int side = Side(growing, warp.From);

            if (side < 0)
            {
                continue;
            }

            List<Warp>? group = groups.FirstOrDefault(found => Side(growing, found[0].From) == side && found.Any(other => Math.Abs(Lateral(side, other.From) - Lateral(side, warp.From)) == 1));

            if (group is null)
            {
                groups.Add([warp]);
            }
            else
            {
                group.Add(warp);
            }
        }

        foreach (List<Warp> group in groups)
        {
            int side = Side(growing, group[0].From);
            List<Warp> ordered = [.. group.OrderBy(warp => Lateral(side, warp.From))];
            Cell inner = ordered[0].From;
            (int outX, int outY) = side switch { 0 => (-1, 0), 1 => (1, 0), 2 => (0, -1), _ => (0, 1) };
            int depth = side switch { 0 => region.Left, 1 => region.Right, 2 => region.Top, _ => region.Bottom };
            Cell outer = new(inner.X + (outX * depth), inner.Y + (outY * depth));
            (int lateralX, int lateralY) = side < 2 ? (0, 1) : (1, 0);

            List<(Cell Was, MapObject Found)> blocks = [.. Enumerable.Range(1, 3).SelectMany(back => ordered.Select(warp => new Cell(warp.From.X - (outX * back), warp.From.Y - (outY * back))))
                .Select(cell => (Was: cell, Found: map.ObjectAt(cell))).Where(pair => pair.Found is { Kind: ObjectKind.Obstacle }).Select(pair => (pair.Was, pair.Found!))];

            foreach ((Cell was, _) in blocks)
            {
                map.Remove(was);
            }

            for (int index = 0; index < ordered.Count; index++)
            {
                map.Remove(ordered[index].From);
                ordered[index].From = new Cell(outer.X + (lateralX * index), outer.Y + (lateralY * index));
            }

            Cell goal = new(inner.X + outX, inner.Y + outY);
            int sway = (Hash(growing, inner.X, inner.Y, 3) % 15) - 7;
            Cell middle = side < 2
                ? new Cell((outer.X + goal.X) / 2, Math.Clamp(inner.Y + sway, 2, map.Height - 3))
                : new Cell(Math.Clamp(inner.X + sway, 2, map.Width - 3), (outer.Y + goal.Y) / 2);
            Cell stub = new(outer.X - (outX * 4), outer.Y - (outY * 4));
            List<Cell> track = [.. Enumerable.Range(0, 4).Select(step => new Cell(outer.X - (outX * step), outer.Y - (outY * step))), .. Route(growing, stub, middle), .. Route(growing, middle, goal).Skip(1)];

            for (int step = 0; step < track.Count; step++)
            {
                for (int index = 0; index < ordered.Count; index++)
                {
                    Tread(growing, new Cell(track[step].X + (lateralX * index), track[step].Y + (lateralY * index)), step < 4 ? 0 : 1);
                }
            }

            foreach ((Cell was, MapObject found) in blocks)
            {
                map.Objects[map.Index(new Cell(was.X + (outX * depth), was.Y + (outY * depth)))] = found;
            }
        }

        if (growing.Style.Sea)
        {
            return;
        }

        int clearings = 2 + (map.Width / 50);

        for (int attempt = 0; attempt < clearings * 30 && clearings > 0; attempt++)
        {
            Cell spot = new(Hash(growing, attempt, 1, 21) % map.Width, Hash(growing, attempt, 2, 22) % map.Height);

            if (!growing.Open[map.Index(spot)] || growing.InCore(spot) || Near(growing, spot) < 8 || map.GroundAt(spot) != growing.Style.Land || growing.Roads.Contains(spot))
            {
                continue;
            }

            Cell? joined = Join(growing, spot);

            if (joined is null)
            {
                continue;
            }

            for (int dy = -2; dy <= 2; dy++)
            {
                for (int dx = -2; dx <= 2; dx++)
                {
                    Cell cell = new(spot.X + dx, spot.Y + dy);

                    if (((dx * dx) + (dy * dy)) <= 5 && map.Contains(cell) && !growing.InCore(cell))
                    {
                        Clear(growing, cell);
                    }
                }
            }

            clearings--;
        }
    }

    // Lays a track from a spot to the nearest road already trodden.
    private Cell? Join(Growing growing, Cell from)
    {
        MapState map = growing.Map;
        int[] cost = Enumerable.Repeat(int.MaxValue, map.Tiles.Length).ToArray();
        int[] came = Enumerable.Repeat(-1, map.Tiles.Length).ToArray();
        PriorityQueue<int, int> queue = new();
        cost[map.Index(from)] = 0;
        queue.Enqueue(map.Index(from), 0);

        while (queue.TryDequeue(out int at, out int paid))
        {
            if (paid > cost[at])
            {
                continue;
            }

            Cell cell = map.CellAt(at);

            if (growing.Roads.Contains(cell))
            {
                for (int step = at; step >= 0; step = came[step])
                {
                    Tread(growing, map.CellAt(step), 0);
                }

                return cell;
            }

            for (int side = 0; side < 4; side++)
            {
                Cell next = new(cell.X + stepX[side], cell.Y + stepY[side]);

                if (!map.Contains(next) || (growing.InCore(next) && !growing.Roads.Contains(next)))
                {
                    continue;
                }

                int total = paid + Price(growing, next);

                if (total < cost[map.Index(next)])
                {
                    cost[map.Index(next)] = total;
                    came[map.Index(next)] = at;
                    queue.Enqueue(map.Index(next), total);
                }
            }
        }

        return null;
    }

    private List<Cell> Route(Growing growing, Cell from, Cell to)
    {
        MapState map = growing.Map;
        int[] cost = Enumerable.Repeat(int.MaxValue, map.Tiles.Length).ToArray();
        int[] came = Enumerable.Repeat(-1, map.Tiles.Length).ToArray();
        PriorityQueue<int, int> queue = new();
        cost[map.Index(from)] = 0;
        queue.Enqueue(map.Index(from), 0);

        while (queue.TryDequeue(out int at, out int paid))
        {
            if (paid > cost[at])
            {
                continue;
            }

            Cell cell = map.CellAt(at);

            if (cell == to)
            {
                break;
            }

            for (int side = 0; side < 4; side++)
            {
                Cell next = new(cell.X + stepX[side], cell.Y + stepY[side]);

                if (!map.Contains(next) || (growing.InCore(next) && next != to))
                {
                    continue;
                }

                int total = paid + Price(growing, next);

                if (total < cost[map.Index(next)])
                {
                    cost[map.Index(next)] = total;
                    came[map.Index(next)] = at;
                    queue.Enqueue(map.Index(next), total);
                }
            }
        }

        List<Cell> found = [];

        for (int step = map.Index(to); step >= 0; step = came[step])
        {
            found.Add(map.CellAt(step));
        }

        found.Reverse();
        return found;
    }

    private int Price(Growing growing, Cell cell)
    {
        int index = growing.Map.Index(cell);
        int wobble = Hash(growing, cell.X, cell.Y, 31) % 3;

        if (growing.Roads.Contains(cell))
        {
            return 1;
        }

        if (!growing.Open[index])
        {
            return 4 + wobble;
        }

        Ground ground = growing.Map.GroundAt(cell);
        return ground == growing.Style.Land ? 1 + wobble : ground == growing.Style.Hills ? 6 + wobble : ground == growing.Style.Pond || ground == Ground.Water ? 8 : 2 + wobble;
    }

    // Makes a tile part of a track: bridged where it is water, trodden otherwise, and cleared of what stood on it and of the country that stood in the way.
    private void Tread(Growing growing, Cell cell, int shoulder)
    {
        MapState map = growing.Map;

        if (!map.Contains(cell) || growing.InCore(cell))
        {
            return;
        }

        int index = map.Index(cell);
        growing.Open[index] = true;

        if (map.ObjectAt(cell) is not { Kind: ObjectKind.Obstacle })
        {
            map.Remove(cell);
        }

        map.SetGround(cell, map.GroundAt(cell) is Ground.Water or Ground.Chasm ? Ground.Bridge : Ground.Path);
        growing.Roads.Add(cell);

        for (int dy = -shoulder; dy <= shoulder; dy++)
        {
            for (int dx = -shoulder; dx <= shoulder; dx++)
            {
                Cell beside = new(cell.X + dx, cell.Y + dy);

                if (map.Contains(beside) && !growing.InCore(beside) && !growing.Roads.Contains(beside))
                {
                    Clear(growing, beside);
                }
            }
        }
    }

    // Opens a tile of the country to walk on, whatever stood or lay there.
    private void Clear(Growing growing, Cell cell)
    {
        MapState map = growing.Map;
        growing.Open[map.Index(cell)] = true;

        if (map.ObjectAt(cell) is not { Kind: ObjectKind.Obstacle })
        {
            map.Remove(cell);
        }

        growing.Kept.Add(cell);

        if (map.GroundAt(cell) == Ground.Void || map.GroundAt(cell) == growing.Style.Hills)
        {
            map.SetGround(cell, growing.Style.Land);
        }
    }

    private int Side(Growing growing, Cell cell)
    {
        RegionInfo region = growing.Region;
        Cell at = new(cell.X - region.Left, cell.Y - region.Top);

        if (at.X < 0 || at.Y < 0 || at.X >= region.Width || at.Y >= region.Height)
        {
            return -1;
        }

        return at.X == 0 && region.Left > 0 ? 0 : at.X == region.Width - 1 && region.Right > 0 ? 1 : at.Y == 0 && region.Top > 0 ? 2 : at.Y == region.Height - 1 && region.Bottom > 0 ? 3 : -1;
    }

    private int Lateral(int side, Cell cell)
        => side < 2 ? cell.Y : cell.X;

    // The edge of the place as authored is worn away where the country beyond it is open: the wall of trees or rock that closed it in thins out and breaks, so that the country runs into it.
    private void Wear(Growing growing)
    {
        MapState map = growing.Map;
        RegionInfo region = growing.Region;

        for (int y = region.Top; y < region.Top + region.Height; y++)
        {
            for (int x = region.Left; x < region.Left + region.Width; x++)
            {
                Cell cell = new(x, y);
                int[] depths = [x - region.Left, region.Left + region.Width - 1 - x, y - region.Top, region.Top + region.Height - 1 - y];
                int reach = depths.Min();

                if (reach >= erosion.Length)
                {
                    continue;
                }

                int side = Array.IndexOf(depths, reach);
                int margin = side switch { 0 => region.Left, 1 => region.Right, 2 => region.Top, _ => region.Bottom };

                if (margin == 0)
                {
                    continue;
                }

                (int outX, int outY) = side switch { 0 => (-1, 0), 1 => (1, 0), 2 => (0, -1), _ => (0, 1) };
                bool open = Enumerable.Range(-2, 5).Any(along => map.Contains(Beyond(cell, side, outX, outY, reach + 1, along)) && growing.Open[map.Index(Beyond(cell, side, outX, outY, reach + 1, along))]);

                if (!open || Hash(growing, x, y, 41) % 1000 >= erosion[reach] * 1000)
                {
                    continue;
                }

                MapObject? found = map.ObjectAt(cell);

                if (found is { Kind: ObjectKind.Scenery } && (found.Item.StartsWith("tree_", StringComparison.Ordinal) || found.Item is "cactus" or "bamboo" or "basalt_columns"))
                {
                    map.Remove(cell);
                }

                // A wall with a mountain behind it is that mountain's face, and stands, right up to a road cut through it.
                bool backed = Enumerable.Range(-2, 5).Any(along => map.Contains(Beyond(cell, side, outX, outY, reach + 1, along)) && map.GroundAt(Beyond(cell, side, outX, outY, reach + 1, along)).IsRockCliff);

                if (!backed && map.GroundAt(cell) is Ground.Cliff or Ground.Bluff or Ground.Crag or Ground.SandWall && map.GroundAt(cell) != growing.Style.Land)
                {
                    map.SetGround(cell, growing.Style.Land);
                }
            }
        }
    }

    private Cell Beyond(Cell cell, int side, int outX, int outY, int steps, int along)
        => new(cell.X + (outX * steps) + (side < 2 ? 0 : along), cell.Y + (outY * steps) + (side < 2 ? along : 0));

    private bool Walks(Growing growing, Cell cell)
    {
        MapState map = growing.Map;
        return map.Contains(cell) && growing.Open[map.Index(cell)] && map.BuildingAt(cell) is null && map.BedAt(cell) is null
            && map.GroundAt(cell) is not (Ground.Water or Ground.Wall or Ground.Void or Ground.CaveWall or Ground.SandWall or Ground.Chasm or Ground.Crag or Ground.Lava or Ground.Cliff or Ground.Bluff or Ground.Bulkhead)
            && (map.ObjectAt(cell) is not { } found || found.Kind is ObjectKind.Obstacle or ObjectKind.Weed or ObjectKind.Forage or ObjectKind.Sapling or ObjectKind.DigSpot or ObjectKind.Trap || found.Item == "desert_bones");
    }

    private HashSet<Cell> Reach(Growing growing)
    {
        MapState map = growing.Map;
        HashSet<Cell> reached = [.. map.Warps.Select(warp => warp.From), .. map.Places.Values];
        Queue<Cell> queue = new(reached);

        while (queue.TryDequeue(out Cell at))
        {
            for (int side = 0; side < 4; side++)
            {
                Cell next = new(at.X + stepX[side], at.Y + stepY[side]);

                if (Walks(growing, next) && reached.Add(next))
                {
                    queue.Enqueue(next);
                }
            }
        }

        return reached;
    }

    // Land that nothing leads to is flooded or raised, so that nothing grows where a walker cannot go.
    private void Clean(Growing growing)
    {
        MapState map = growing.Map;

        if (growing.Style.Sea)
        {
            return;
        }

        HashSet<Cell> reached = Reach(growing);

        Ground fill = growing.Style.Pond ?? growing.Style.Hills ?? growing.Style.Land;

        for (int index = 0; index < map.Tiles.Length; index++)
        {
            Cell cell = map.CellAt(index);

            if (growing.InCore(cell) || !growing.Open[index] || reached.Contains(cell) || map.GroundAt(cell) is Ground.Water or Ground.Void)
            {
                continue;
            }

            if (Walks(growing, cell))
            {
                map.Remove(cell);
                map.SetGround(cell, fill);
            }
        }
    }

    private void Stand(Growing growing)
    {
        if (!catalog.Landmarks.TryGetValue(growing.Core.Id, out IReadOnlyList<LandmarkInfo>? landmarks))
        {
            return;
        }

        MapState map = growing.Map;
        Random random = new(unchecked(growing.Salt * 7 + 3));
        HashSet<Cell> reached = Reach(growing);
        List<Cell> wild = [.. Enumerable.Range(0, map.Tiles.Length).Where(index => growing.Open[index]).Select(map.CellAt).Where(cell => !growing.InCore(cell))];

        for (int round = 0; round < landmarks.Max(landmark => landmark.Count); round++)
        {
            foreach (LandmarkInfo landmark in landmarks.Where(landmark => landmark.Count > round))
            {
                Ground on = landmark.On ?? growing.Style.Land;
                int width = landmark.Layout.Max(row => row.Length);
                int height = landmark.Layout.Count;

                for (int attempt = 0; attempt < 4000; attempt++)
                {
                    Cell origin = wild[random.Next(wild.Count)];

                    if (!Roomy(growing, origin, width, height, on) || !Linked(reached, origin, width, height))
                    {
                        continue;
                    }

                    List<int> laid = [];

                    for (int row = 0; row < height; row++)
                    {
                        for (int column = 0; column < landmark.Layout[row].Length; column++)
                        {
                            if (landmark.Legend.TryGetValue(landmark.Layout[row][column], out LandmarkPart? part))
                            {
                                int index = map.Index(new Cell(origin.X + column, origin.Y + row));
                                map.Objects[index] = new MapObject { Kind = part.Kind, Item = part.Item, Health = part.Health };
                                laid.Add(index);
                            }
                        }
                    }

                    HashSet<Cell> after = Reach(growing);

                    if (!reached.All(cell => after.Contains(cell) || laid.Contains(map.Index(map.Anchor(cell)))))
                    {
                        foreach (int index in laid)
                        {
                            map.Objects.Remove(index);
                        }

                        continue;
                    }

                    reached = after;

                    for (int y = origin.Y - 1; y <= origin.Y + height; y++)
                    {
                        for (int x = origin.X - 1; x <= origin.X + width; x++)
                        {
                            growing.Yards.Add(new Cell(x, y));
                        }
                    }

                    map.Places[$"{landmark.Name}_{round}"] = new Cell(origin.X + (width / 2), origin.Y + (height / 2));
                    break;
                }
            }
        }
    }

    // Scenery that stands alone in a gap, with open ground reached on one side and shut off on the other, goes, so that nothing is walled in.
    private void Unplug(Growing growing)
    {
        MapState map = growing.Map;

        for (int pass = 0; pass < 40; pass++)
        {
            HashSet<Cell> reached = Reach(growing);
            List<int> plugs = [];

            foreach ((int index, MapObject found) in map.Objects.Where(pair => pair.Value.Kind == ObjectKind.Scenery && (pair.Value.Item.StartsWith("tree_", StringComparison.Ordinal) || pair.Value.Item is "cactus" or "bamboo" or "basalt_columns")))
            {
                Cell at = map.CellAt(index);
                Cell[] sides = [new(at.X - 1, at.Y), new(at.X + 1, at.Y), new(at.X, at.Y - 1), new(at.X, at.Y + 1)];

                if (sides.Any(reached.Contains) && sides.Any(side => !reached.Contains(side) && Walks(growing, side)))
                {
                    plugs.Add(index);
                }
            }

            if (plugs.Count == 0)
            {
                return;
            }

            foreach (int index in plugs)
            {
                map.Remove(map.CellAt(index));
            }
        }
    }

    private bool Linked(HashSet<Cell> reached, Cell origin, int width, int height)
        => Enumerable.Range(origin.Y - 1, height + 2).All(y => Enumerable.Range(origin.X - 1, width + 2).All(x => reached.Contains(new Cell(x, y))));

    private bool Roomy(Growing growing, Cell origin, int width, int height, Ground on)
    {
        MapState map = growing.Map;

        for (int y = origin.Y - 1; y <= origin.Y + height; y++)
        {
            for (int x = origin.X - 1; x <= origin.X + width; x++)
            {
                Cell cell = new(x, y);

                if (!map.Contains(cell) || growing.InCore(cell) || !growing.Open[map.Index(cell)] || map.GroundAt(cell) != on || growing.Roads.Contains(cell) || growing.Kept.Contains(cell)
                    || map.ObjectAt(cell) is not null || map.BuildingAt(cell) is not null || map.Warps.Any(warp => Math.Abs(warp.From.X - x) + Math.Abs(warp.From.Y - y) < 5)
                    || map.Places.Values.Any(place => Math.Abs(place.X - x) + Math.Abs(place.Y - y) < 3))
                {
                    return false;
                }
            }
        }

        return true;
    }

    // The ground about each door and workplace, which is kept for a home to be pitched on.
    private HashSet<Cell> Homesteads(MapState map)
        => [.. map.Places.Where(place => place.Key.StartsWith("door_", StringComparison.Ordinal) || place.Key.StartsWith("work_", StringComparison.Ordinal))
            .SelectMany(place => Enumerable.Range(place.Value.X - 5, 11).SelectMany(x => Enumerable.Range(place.Value.Y - 5, 7).Select(y => new Cell(x, y))))];

    private void Sow(Growing growing)
    {
        MapState map = growing.Map;
        Random random = new(growing.Salt);
        HashSet<Cell> homesteads = Homesteads(map);

        foreach (GrowthScatter scatter in growing.Style.Scatter)
        {
            Ground on = scatter.On ?? growing.Style.Land;
            int[] order = [.. Enumerable.Range(0, map.Tiles.Length)];

            // Trees sown row by row would take the first tile each crown allows, and stand in a lattice.
            if (scatter.Kind == ObjectKind.Tree)
            {
                random.Shuffle(order);
            }

            foreach (int index in order)
            {
                Cell cell = map.CellAt(index);

                if (growing.InCore(cell) || !growing.Open[index] || (Ground)map.Tiles[index] != on || growing.Roads.Contains(cell) || growing.Kept.Contains(cell) || growing.Yards.Contains(cell) || homesteads.Contains(cell) || map.ObjectAt(cell) is not null || map.BuildingAt(cell) is not null)
                {
                    continue;
                }

                double density = scatter.Per / 1000.0;

                if (scatter.Clustered)
                {
                    density *= Wave(growing, cell.X, cell.Y, 8, 9) > 0.5 ? 2.2 : 0.3;
                }

                if (random.NextDouble() >= density || (scatter.Near is { } near && !Beside(map, cell, near)) || map.Warps.Any(warp => Math.Abs(warp.From.X - cell.X) + Math.Abs(warp.From.Y - cell.Y) < 4))
                {
                    continue;
                }

                MapObject made = new() { Kind = scatter.Kind, Item = scatter.Items[random.Next(scatter.Items.Count)], Health = scatter.Health };

                // Something wide needs the same open ground for all of its foot.
                if (made.IsWide && (!map.Fits(cell, made) || Enumerable.Range(1, made.Width - 1).Select(step => cell with { X = cell.X + step }).Any(east => map.GroundAt(east) != on || growing.InCore(east) || growing.Roads.Contains(east) || growing.Kept.Contains(east) || growing.Yards.Contains(east) || homesteads.Contains(east))))
                {
                    continue;
                }

                if (made.Kind == ObjectKind.Tree && (!map.Fits(cell, made) || Shaded(map, cell, Ground.Cliff) || Shaded(map, cell, Ground.Bluff) || Beside(map, cell, Ground.Water)))
                {
                    continue;
                }

                map.Objects[index] = made;
            }
        }
    }

    private bool Beside(MapState map, Cell cell, Ground ground)
        => Enumerable.Range(-1, 3).Any(y => Enumerable.Range(-1, 3).Any(x => map.GroundAt(new Cell(cell.X + x, cell.Y + y)) == ground));

    private bool Shaded(MapState map, Cell cell, Ground ground)
        => Enumerable.Range(-4, 5).Any(y => Enumerable.Range(-1, 3).Any(x => map.GroundAt(new Cell(cell.X + x, cell.Y + y)) == ground));

    private sealed class Growing
    {
        public Growing(MapState core, RegionInfo region, GrowthInfo style, int salt)
        {
            Core = core;
            Region = region;
            Style = style;
            Salt = salt;
            Map = new MapState { Id = core.Id, Theme = core.Theme, Width = region.AreaWidth, Height = region.AreaHeight, Tiles = [.. Enumerable.Repeat((byte)Ground.Void, region.AreaWidth * region.AreaHeight)] };
            Open = new bool[Map.Tiles.Length];
            Array.Fill(Open, false);

            foreach (int index in Enumerable.Range(0, Map.Tiles.Length).Where(index => InCore(Map.CellAt(index))))
            {
                Open[index] = true;
            }
        }

        public MapState Core { get; }

        public RegionInfo Region { get; }

        public GrowthInfo Style { get; }

        public int Salt { get; }

        public MapState Map { get; }

        public bool[] Open { get; }

        public HashSet<Cell> Roads { get; } = [];

        public HashSet<Cell> Kept { get; } = [];

        public HashSet<Cell> Yards { get; } = [];

        public bool InCore(Cell cell)
            => cell.X >= Region.Left && cell.Y >= Region.Top && cell.X < Region.Left + Region.Width && cell.Y < Region.Top + Region.Height;
    }
}
