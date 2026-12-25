namespace Markwardt.TownSim;

internal sealed partial class MapGenerator
{
    private readonly IReadOnlyList<string> underwood = ["rock", "rock", "stump"];

    private readonly IReadOnlyList<string> shallows = ["rock", "reeds"];

    // The woods' edge is laid a tree to a tile, so that it walls the land in whatever shape it takes. Once all else is laid it is thinned to the room real trees need, and lower growth stands where the rest did, so that no way opens through it.
    private MapState Spaced(MapState map, int seed)
    {
        Random random = new(seed + 14);
        List<(Cell Cell, MapObject Tree)> edge = [.. map.Objects.Where(pair => pair.Value.Kind == ObjectKind.Scenery && pair.Value.IsTree).OrderBy(pair => pair.Key).Select(pair => (map.CellAt(pair.Key), pair.Value))];

        foreach ((Cell cell, MapObject _) in edge)
        {
            map.Objects.Remove(map.Index(cell));
        }

        // Taken in no order: a sweep from one side keeps more of them, but stands them in a lattice.
        SortedSet<int> bare = [];

        foreach ((Cell cell, MapObject tree) in edge.OrderBy(_ => random.Next()).ToList())
        {
            // No tree grows out of the water.
            if (map.GroundAt(cell) != Ground.Water && map.Headroom(cell, tree))
            {
                map.Objects[map.Index(cell)] = tree;
            }
            else
            {
                bare.Add(map.Index(cell));
            }
        }

        // On water a line of rocks and reeds stands along the side a boat could come from, and behind it the sea is mostly open.
        HashSet<int> wall = [.. bare.Where(index => map.GroundAt(map.CellAt(index)) == Ground.Water && map.ObjectAt(map.CellAt(index)) is null)];
        List<int> behind = [.. wall.Where(index => !Around(map.CellAt(index)).Any(side => map.Contains(side) && map.GroundAt(side) == Ground.Water && map.ObjectAt(side) is null && !wall.Contains(map.Index(side))))];
        // Some stand on behind it, so that it reads as a reef rather than as a fence.
        bare.ExceptWith(behind.Where(_ => random.Next(3) > 0));

        foreach (int index in bare)
        {
            Cell cell = map.CellAt(index);

            // A bush from the west may cover it already, and rock walls well enough by itself.
            if (map.ObjectAt(cell) is not null || map.GroundAt(cell).IsRockCliff)
            {
                continue;
            }

            // No bush grows out of the water, but what stands there still keeps boats out.
            bool wet = map.GroundAt(cell) == Ground.Water;

            // Reeds keep to the shallows by the land; out on the open water only rocks show.
            bool deep = wet && Around(cell).All(side => !map.Contains(side) || map.GroundAt(side) is Ground.Water or Ground.Void);
            bool wide = !wet && cell.X + 1 < map.Width && bare.Contains(index + 1) && map.GroundAt(cell with { X = cell.X + 1 }) != Ground.Water && random.Next(5) > 0;
            IReadOnlyList<string> low = wet ? (deep ? [shallows[0]] : shallows) : catalog.Biomes.GetValueOrDefault(map.AreaAt(cell))?.Underwood ?? underwood;
            map.Objects[index] = new MapObject { Kind = ObjectKind.Scenery, Item = wide ? "bush" : low[random.Next(low.Count)], Health = 1 };
        }

        return map;
    }

    // Trees sown by chance stand about evenly. In the wild woods those in the thin patches of a noise walk over to stand by one in a thick patch, which leaves glades behind them and thickets ahead. None comes to a path, a place or a way out, and each lands with open ground all round it, so that no way is shut.
    private MapState Clumped(MapState map, int seed)
    {
        HashSet<string> woods = ["forest", "highlands", "ruins", "frostpeak"];
        List<Cell> marks = [.. map.Warps.Select(warp => warp.From), .. map.Places.Values];
        bool Thin(Cell cell) => Grain(seed, cell, 7, 31) < 0.47f;

        bool Takes(Cell to, MapObject tree)
            => map.ObjectAt(to) is null && map.BuildingAt(to) is null && map.Headroom(to, tree)
                && Around(to, 1).All(side => map.Contains(side) && map.GroundAt(side) is Ground.Grass or Ground.Alpine or Ground.Snow or Ground.Heath)
                && !Around(to).Any(map.IsBlocked)
                && !marks.Any(mark => Math.Max(Math.Abs(mark.X - to.X), Math.Abs(mark.Y - to.Y)) <= 3);

        List<(Cell Cell, MapObject Tree)> strays = [.. map.Objects.Where(pair => pair.Value.Kind == ObjectKind.Tree).OrderBy(pair => pair.Key).Select(pair => (map.CellAt(pair.Key), pair.Value)).Where(found => Thin(found.Item1) && woods.Contains(map.AreaAt(found.Item1)))];

        foreach ((Cell cell, MapObject tree) in strays)
        {
            map.Remove(cell);
            List<Cell> beside = [.. Around(cell, 6).Where(to => map.Contains(to) && !Thin(to) && map.AreaAt(to) == map.AreaAt(cell) && map.GroundAt(to) == map.GroundAt(cell)
                && Around(to, 4).Any(side => map.Contains(side) && map.ObjectAt(side) is { Kind: ObjectKind.Tree }) && Takes(to, tree))];

            // With nowhere better to go it stays.
            map.Objects[map.Index(beside.Count > 0 ? beside[Mix(seed, map.Index(cell), 32) % beside.Count] : cell)] = tree;
        }

        return map;
    }

    // A track two tiles wide laid out by hand, drifting a tile to either side along the stretch between two of its rows or columns. It is found where it lies, so that a bend already in it stays whole.
    private void Waver(MapState map, bool down, int across, int from, int to, Ground verge, int seed)
    {
        float phase = (seed % 100) * 0.53f;
        Cell At(int along, int aside) => down ? new Cell(aside, along) : new Cell(along, aside);
        bool Paved(int along, int aside) => map.Contains(At(along, aside)) && map.GroundAt(At(along, aside)) == Ground.Path;

        for (int along = from; along <= to; along++)
        {
            int shift = along == from || along == to ? 0 : (int)MathF.Round(0.9f * MathF.Sin((along * 0.4f) + phase));
            List<int> lies = [.. Enumerable.Range(across - 2, 6).Where(aside => Paved(along, aside))];
            int target = across + shift;

            // Only a plain stretch of it is moved, and never by more than the tile that keeps it joined to what is before and after.
            if (lies.Count != 2 || lies[1] != lies[0] + 1 || Math.Abs(target - lies[0]) != 1)
            {
                continue;
            }

            Cell gained = At(along, target < lies[0] ? target : target + 1);
            Cell lost = At(along, target < lies[0] ? lies[1] : lies[0]);

            if (map.GroundAt(gained) == verge && map.ObjectAt(gained) is null && map.BuildingAt(gained) is null)
            {
                map.SetGround(gained, Ground.Path);
                map.SetGround(lost, verge);
            }
        }
    }

    // Places are authored in rectangles, so along any long straight edge water eats unevenly into the land and sand into the grass. Nothing that stands, is built or is walked on is moved.
    private MapState Ragged(MapState map, int seed)
    {
        List<(Cell Cell, Ground Ground)> eaten = [];

        foreach ((int dx, int dy) in (ReadOnlySpan<(int, int)>)[(0, 1), (0, -1), (1, 0), (-1, 0)])
        {
            (int alongX, int alongY) = (Math.Abs(dy), Math.Abs(dx));
            int lines = dy != 0 ? map.Height : map.Width;
            int length = dy != 0 ? map.Width : map.Height;

            for (int line = 0; line < lines; line++)
            {
                List<Cell> run = [];
                (Ground Land, Ground Other) kind = default;

                for (int step = 0; step <= length; step++)
                {
                    Cell cell = new((alongX * step) + (alongY * line), (alongY * step) + (alongX * line));
                    Cell beyond = new(cell.X + dx, cell.Y + dy);
                    (Ground Land, Ground Other) found = step < length && map.Contains(beyond) ? (map.GroundAt(cell), map.GroundAt(beyond)) : default;
                    bool edge = found is (Ground.Grass or Ground.Sand, Ground.Water) or (Ground.Grass, Ground.Sand);

                    if (run.Count > 0 && (!edge || found != kind))
                    {
                        Fray(map, run, kind.Land, kind.Other, -dx, -dy, seed, eaten);
                        run = [];
                    }

                    if (edge)
                    {
                        kind = found;
                        run.Add(cell);
                    }
                }
            }
        }

        foreach ((Cell cell, Ground ground) in eaten)
        {
            if (ground != Ground.Water || Spares(map, cell))
            {
                map.SetGround(cell, ground);
            }
        }

        // Two edges eaten at once may leave a lone tile of land jutting into the water.
        foreach (Cell cell in eaten.Where(found => found.Ground == Ground.Water).SelectMany(found => Around(found.Cell)).Distinct().ToList())
        {
            if (map.Contains(cell) && map.GroundAt(cell) is Ground.Grass or Ground.Sand && Loose(map, cell) && Spares(map, cell)
                && Around(cell).Count(side => Math.Abs(side.X - cell.X) + Math.Abs(side.Y - cell.Y) == 1 && map.Contains(side) && map.GroundAt(side) == Ground.Water) >= 3)
            {
                map.SetGround(cell, Ground.Water);
            }
        }

        Notch(map);
        return map;
    }

    // A shore that steps evenly is drawn as one straight slanting line, so a tile is bitten out of it now and then.
    private void Notch(MapState map)
    {
        foreach ((int dx, int dy) in (ReadOnlySpan<(int, int)>)[(1, 1), (-1, 1), (1, -1), (-1, -1)])
        {
            bool Wet(int x, int y) => map.Contains(new Cell(x, y)) && map.GroundAt(new Cell(x, y)) == Ground.Water;
            // The inner corner of a step of the shore: land with water to one side and above or below.
            bool Step(Cell cell) => map.Contains(cell) && map.GroundAt(cell) is Ground.Grass or Ground.Sand && Wet(cell.X + dx, cell.Y) && Wet(cell.X, cell.Y + dy);
            Cell[] onward = [new(dx, -dy), new(dx, -2 * dy), new(2 * dx, -dy), new(2 * dx, -2 * dy)];
            Cell? Next(Cell from) => onward.Select(by => new Cell(from.X + by.X, from.Y + by.Y)).Where(Step).Select(cell => (Cell?)cell).FirstOrDefault();
            List<Cell> steps = [.. Enumerable.Range(0, map.Tiles.Length).Select(map.CellAt).Where(Step)];
            HashSet<Cell> followers = [.. steps.Select(Next).OfType<Cell>()];

            foreach (Cell first in steps.Where(cell => !followers.Contains(cell)).ToList())
            {
                List<Cell> run = [first];

                while (Next(run[^1]) is { } further)
                {
                    run.Add(further);
                }

                for (int index = 1; index < run.Count - 1; index += 2)
                {
                    if (Loose(map, run[index]) && Spares(map, run[index]))
                    {
                        map.SetGround(run[index], Ground.Water);
                    }
                }
            }
        }
    }

    // Whether flooding a tile cuts no land off: the dry tiles beside it stay joined round its corners.
    private bool Spares(MapState map, Cell cell)
    {
        bool[] dry = [.. ((ReadOnlySpan<(int X, int Y)>)[(0, -1), (1, -1), (1, 0), (1, 1), (0, 1), (-1, 1), (-1, 0), (-1, -1)]).ToArray()
            .Select(side => new Cell(cell.X + side.X, cell.Y + side.Y))
            .Select(near => map.Contains(near) && map.GroundAt(near) is not (Ground.Water or Ground.Void) && map.BuildingAt(near) is null && map.ObjectAt(near) is not { Kind: ObjectKind.Scenery })];
        int[] sides = [0, 2, 4, 6];
        // A side starts a stretch of its own where the way round to it from the side before is broken.
        int stretches = sides.Count(side => dry[side] && !(dry[(side + 6) % 8] && dry[(side + 7) % 8]));
        return stretches <= 1;
    }

    private void Fray(MapState map, List<Cell> run, Ground land, Ground other, int inX, int inY, int seed, List<(Cell, Ground)> eaten)
    {
        if (run.Count < 6)
        {
            return;
        }

        Random random = new(unchecked((seed * 397) + (run[0].X * 7919) + (run[0].Y * 104729) + (inX * 3) + inY));
        int depth = 0;
        int left = 0;

        foreach (Cell cell in run.Skip(1).SkipLast(1))
        {
            if (left-- <= 0)
            {
                depth = depth > 0 ? random.Next(2) * random.Next(3) : 1 + random.Next(2);
                left = 1 + random.Next(3);
            }

            for (int step = 0; step < depth; step++)
            {
                Cell at = new(cell.X + (inX * step), cell.Y + (inY * step));
                Cell behind = new(at.X + inX, at.Y + inY);

                // A strip of the land is always left behind.
                if (!map.Contains(behind) || map.GroundAt(behind) != land || !Loose(map, at))
                {
                    break;
                }

                eaten.Add((at, other));
            }
        }
    }

    private bool Loose(MapState map, Cell cell)
        => map.ObjectAt(cell) is null && !map.Soil.ContainsKey(map.Index(cell))
            && Around(cell).Append(cell).All(side => !map.Contains(side) || (map.GroundAt(side) is not (Ground.Path or Ground.Bridge) && map.BuildingAt(side) is null && map.ObjectAt(side) is null or { Kind: ObjectKind.Weed or ObjectKind.Forage or ObjectKind.Tree or ObjectKind.Rock }))
            && !map.Places.Any(place => Math.Abs(place.Value.X - cell.X) + Math.Abs(place.Value.Y - cell.Y) < 3 || Pitched(place.Key, place.Value, cell))
            && !map.Warps.Any(warp => Math.Abs(warp.From.X - cell.X) + Math.Abs(warp.From.Y - cell.Y) < 5);

    // A neighbor's tent may be pitched over the ground behind and beside its door.
    private bool Pitched(string place, Cell door, Cell cell)
        => place.Contains(":door_", StringComparison.Ordinal) && Math.Abs(door.X - cell.X) <= 5 && cell.Y >= door.Y - 5 && cell.Y <= door.Y + 1;

    private IEnumerable<Cell> Around(Cell cell)
        => Enumerable.Range(-1, 3).SelectMany(y => Enumerable.Range(-1, 3).Select(x => new Cell(cell.X + x, cell.Y + y))).Where(side => side != cell);
}
