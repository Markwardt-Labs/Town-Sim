namespace Markwardt.TownSim;

internal sealed partial class MapGenerator
{
    // The footpaths of the town, each a way through these points in the settlement's coordinates: a road winding north to south between the plots, and narrower tracks of uneven length wandering off it to where people will live.
    private readonly (int Width, (int X, int Y)[] Way)[] lanes =
    [
        (2, [(64, 23), (67, 24), (68, 28), (69, 31), (68, 35), (68, 39), (68, 43), (67, 47), (68, 50), (68, 53), (67, 57), (68, 60)]),
        (1, [(68, 40), (66, 39), (64, 40)]),
        (1, [(69, 49), (71, 50), (72, 49), (74, 49)]),
        (1, [(69, 28), (70, 30), (72, 29), (73, 29)]),
        (1, [(68, 58), (70, 60), (73, 60)]),
        (1, [(68, 59), (65, 60), (61, 61), (56, 60), (53, 61), (49, 59), (50, 56)]),
        (1, [(68, 60), (69, 64), (65, 66), (61, 67), (56, 66), (51, 67), (47, 66)]),
        (1, [(69, 64), (71, 66), (73, 66)]),
        (2, [(46, 11), (46, 9)]),
        (1, [(46, 9), (44, 7), (43, 6), (41, 5)]),
        (1, [(47, 8), (48, 5)]),
    ];

    // The wild country beside the farm is cleared where the town will grow, with footpaths through it, so that no seed leaves a building or a door in rock, water or wood.
    private MapState Raised(MapState map, int seed)
    {
        foreach ((int x, int y, int width, int height) in catalog.TownGrounds)
        {
            Lay(map, x, y, width, height, Ground.Grass);
        }

        Random random = new(seed + 15);

        foreach ((int width, (int X, int Y)[] way) in lanes)
        {
            Wander(map, width, way, random);
        }

        map.TrimSmallRock();
        map.Thin();
        return map;
    }

    // Treads a path through its points, bowing each long leg a tile to one side or the other so that no two seeds, and no two stretches, run alike.
    private void Wander(MapState map, int width, (int X, int Y)[] way, Random random)
    {
        List<(int X, int Y)> points = [way[0]];

        for (int leg = 1; leg < way.Length; leg++)
        {
            (int fromX, int fromY) = way[leg - 1];
            (int toX, int toY) = way[leg];

            if (Math.Max(Math.Abs(toX - fromX), Math.Abs(toY - fromY)) >= 3)
            {
                bool level = Math.Abs(toX - fromX) > Math.Abs(toY - fromY);
                int bow = random.Next(-1, 2);
                points.Add(((fromX + toX) / 2 + (level ? 0 : bow), (fromY + toY) / 2 + (level ? bow : 0)));
            }

            points.Add((toX, toY));
        }

        (int x, int y) = points[0];

        foreach ((int toX, int toY) in points)
        {
            while (true)
            {
                Lay(map, x, y, width, width, Ground.Path);

                if (x == toX && y == toY)
                {
                    break;
                }

                // One tile at a time along whichever way has farther to go, so that a slant is a flight of small steps.
                if (Math.Abs(toX - x) >= Math.Abs(toY - y))
                {
                    x += Math.Sign(toX - x);
                }
                else
                {
                    y += Math.Sign(toY - y);
                }
            }
        }
    }

    // The town's ground is laid in rectangles over the wood that walled the country in, and out past it into the dark. Left so, the wood is ruled off along them and, where one reaches past the land, open ground ends at nothing. So the ground runs on unevenly past each of them wherever only the wood's edge or the dark lies there, and the wood is raised again behind it, as deep as it stands elsewhere. It works from the tiles alone and changes only the dark and the wood's edge, so everything else lies as it did.
    private MapState Hemmed(MapState map, int seed)
    {
        HashSet<Cell> town = [.. catalog.TownGrounds.SelectMany(ground => Enumerable.Range(0, ground.Width * ground.Height).Select(index => catalog.Spot("settlement", ground.X + (index % ground.Width), ground.Y + (index / ground.Width)))).Where(map.Contains)];
        HashSet<Cell> walked = Trodden(map, catalog.Spot("settlement", 32, 25));
        HashSet<Cell> open = [.. town];
        List<Cell> rim = [.. town];
        int margin = 8;
        int reach = 3;
        HashSet<Cell> near = [.. town.SelectMany(cell => Around(cell, reach))];

        // Never near ground that is walked to another way, so no gate is passed by.
        bool Apart(Cell cell)
            => !Around(cell, 2).Any(beside => map.Contains(beside) && !map.IsBlocked(beside) && !walked.Contains(beside) && !open.Contains(beside));

        // The wood's own growth, and not the stones and stumps of a landmark, which is kept as a numbered place.
        bool Edge(Cell cell)
            => map.GroundAt(cell) == Ground.Grass && map.ObjectAt(cell) is { Kind: ObjectKind.Scenery } wood && (wood.IsTree || wood.Item is "bush" or "rock" or "stump" or "reeds")
                && !map.Places.Any(place => char.IsDigit(place.Key[^1]) && Math.Abs(place.Value.X - cell.X) <= 4 && Math.Abs(place.Value.Y - cell.Y) <= 4);

        for (int step = 1; step <= reach; step++)
        {
            List<Cell> next = [];

            foreach (Cell cell in rim.SelectMany(from => (Cell[])[new(from.X - 1, from.Y), new(from.X + 1, from.Y), new(from.X, from.Y - 1), new(from.X, from.Y + 1)]).Distinct().ToList())
            {
                if (open.Contains(cell) || cell.X < margin || cell.Y < margin || cell.X >= map.Width - margin || cell.Y >= map.Height - margin || Swell(seed, cell) < step)
                {
                    continue;
                }

                if (map.GroundAt(cell) == Ground.Void && Apart(cell))
                {
                    map.SetGround(cell, Ground.Grass);
                    open.Add(cell);
                    next.Add(cell);
                }
                else if (Edge(cell) && Enumerable.Range(0, map.ObjectAt(cell)!.Width).Select(across => map.Anchor(cell) with { X = map.Anchor(cell).X + across }).ToList() is { } covered && covered.All(tile => near.Contains(tile) && Apart(tile)))
                {
                    map.Remove(cell);
                    open.UnionWith(covered);
                    next.AddRange(covered);
                }
            }

            rim = next;
        }

        // The wood stands four tiles deep on whatever of the dark lies about the open ground.
        SortedSet<int> bare = [.. open.SelectMany(cell => Around(cell, 4)).Where(cell => map.Contains(cell) && map.GroundAt(cell) == Ground.Void).Select(map.Index)];

        foreach (int index in bare)
        {
            map.SetGround(map.CellAt(index), Ground.Grass);
        }

        // Trees first, taken in no order so that they stand in no lattice, each with the room a real one needs, and lower growth on every tile they leave.
        foreach (int index in bare.OrderBy(index => Mix(seed, index, 1)).ToList())
        {
            Cell cell = map.CellAt(index);

            if (catalog.Biomes.GetValueOrDefault(map.AreaAt(cell)) is { } biome && new MapObject { Kind = ObjectKind.Scenery, Item = biome.Wall ?? biome.Tree, Health = 1 } is { } tree && map.Headroom(cell, tree))
            {
                map.Objects[index] = tree;
            }
        }

        foreach (int index in bare)
        {
            Cell cell = map.CellAt(index);

            if (map.ObjectAt(cell) is not null)
            {
                continue;
            }

            bool wide = bare.Contains(index + 1) && cell.X + 1 < map.Width && map.ObjectAt(cell with { X = cell.X + 1 }) is null && Mix(seed, index, 2) % 5 > 0;
            IReadOnlyList<string> low = catalog.Biomes.GetValueOrDefault(map.AreaAt(cell))?.Underwood ?? underwood;
            map.Objects[index] = new MapObject { Kind = ObjectKind.Scenery, Item = wide ? "bush" : low[Mix(seed, index, 3) % low.Count], Health = 1 };
        }

        return map;
    }

    // Every tile that can be walked to from a tile, with all that stands in the way left standing.
    private HashSet<Cell> Trodden(MapState map, Cell from)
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

    // How far the open ground runs on past the town's edge at a tile, from none to three tiles: a value that swells and falls away over a few tiles, so the edge comes and goes in lobes.
    private int Swell(int seed, Cell cell)
    {
        int span = 5;

        float Knot(int column, int row)
            => Mix(seed, (row * 7919) + column, 4) % 1000 / 999f;

        float across = (float)(cell.X % span) / span;
        float down = (float)(cell.Y % span) / span;
        float top = float.Lerp(Knot(cell.X / span, cell.Y / span), Knot((cell.X / span) + 1, cell.Y / span), across);
        float bottom = float.Lerp(Knot(cell.X / span, (cell.Y / span) + 1), Knot((cell.X / span) + 1, (cell.Y / span) + 1), across);
        float swell = float.Lerp(top, bottom, down);
        return swell < 0.38f ? 0 : swell < 0.52f ? 1 : swell < 0.66f ? 2 : 3;
    }

    private int Mix(int seed, int value, int salt)
    {
        int hash = unchecked((value * 374761393) ^ (seed * 668265263) ^ (salt * 1442695041));
        hash = unchecked((hash ^ (hash >>> 13)) * 1274126177);
        return (hash ^ (hash >>> 16)) & 0x7fffffff;
    }

    private IEnumerable<Cell> Around(Cell cell, int reach)
        => Enumerable.Range(-reach, (reach * 2) + 1).SelectMany(y => Enumerable.Range(-reach, (reach * 2) + 1).Select(x => new Cell(cell.X + x, cell.Y + y)));

    private void Lay(MapState map, int x, int y, int width, int height, Ground ground)
    {
        for (int row = y; row < y + height; row++)
        {
            for (int column = x; column < x + width; column++)
            {
                Cell cell = catalog.Spot("settlement", column, row);

                if (!map.Contains(cell) || map.BuildingAt(cell) is not null)
                {
                    continue;
                }

                map.SetGround(cell, ground);
                map.Remove(cell);
                map.Soil.Remove(map.Index(cell));
            }
        }
    }
}
