namespace Markwardt.TownSim;

internal sealed partial class MapGenerator
{
    // Mountains are grown from noise and then cut square by whatever is laid across them, so this breaks their outlines: tips and corners are worn round, thin arms fall, and bites of uneven depth are taken out of long edges. It only ever takes rock away, works from the seed and the tile alone, and leaves alone whatever is near anything the game has put there, so all else lies where it did.
    private MapState Weathered(MapState map, int seed)
    {
        int[] grounds = Grounds(map);
        bool[] held = Held(map, grounds);
        bool[] rock = [.. Enumerable.Range(0, map.Tiles.Length).Select(index => ((Ground)map.Tiles[index]).IsRockCliff)];
        bool[] worn = [.. rock];

        bool Stone(bool[] tiles, int x, int y)
            => x < 0 || y < 0 || x >= map.Width || y >= map.Height || tiles[(y * map.Width) + x] || map.GroundAt(new Cell(x, y)) == Ground.Void;

        for (int index = 0; index < rock.Length; index++)
        {
            Cell cell = map.CellAt(index);

            if (!rock[index] || held[index])
            {
                continue;
            }

            float nearest = 9;
            int stone = 0;
            int looked = 0;

            foreach ((int dx, int dy) in disc)
            {
                if (Stone(rock, cell.X + dx, cell.Y + dy))
                {
                    stone++;
                }
                else
                {
                    nearest = MathF.Min(nearest, MathF.Sqrt((dx * dx) + (dy * dy)));
                }

                looked++;
            }

            // A tile of a straight edge has rock over more than half the ground about it, and one at a corner or on a tip far less.
            bool tip = stone < looked * (0.38f + (0.16f * Grain(seed, cell, 3, 21)));
            float bite = Math.Clamp(((0.65f * Grain(seed, cell, 6, 22)) + (0.35f * Grain(seed, cell, 3, 23)) - 0.34f) * 11, 0, 3.2f);
            worn[index] = !tip && nearest > bite;
        }

        Square(map, rock, worn, Stone);
        Spare(map, rock, worn);
        Seal(map, grounds, rock, worn);
        Bare(map, rock, worn);
        map.TrimSmallRock();
        return map;
    }

    // Which body of open ground each tile belongs to, with all that stands in the way left standing; none for a tile that cannot be walked on.
    private int[] Grounds(MapState map)
    {
        int[] grounds = new int[map.Tiles.Length];
        int found = 0;

        for (int first = 0; first < grounds.Length; first++)
        {
            if (grounds[first] != 0 || map.IsBlocked(map.CellAt(first)))
            {
                continue;
            }

            grounds[first] = ++found;
            Queue<Cell> next = new([map.CellAt(first)]);

            while (next.TryDequeue(out Cell at))
            {
                foreach (Cell side in Sides(at))
                {
                    if (map.Contains(side) && grounds[map.Index(side)] == 0 && !map.IsBlocked(side))
                    {
                        grounds[map.Index(side)] = found;
                        next.Enqueue(side);
                    }
                }
            }
        }

        return grounds;
    }

    // Stone and weeds scattered along the foot of the home ridge are left in two straight rows where the ridge was too slight to stand. Each of those is set off a little way, by its tile alone, onto clear grass.
    private MapState Strewn(MapState map, int seed)
    {
        Cell corner = catalog.Spot("settlement", 0, 0);

        foreach (Cell cell in Enumerable.Range(2, 4).SelectMany(y => Enumerable.Range(1, 62).Select(x => new Cell(corner.X + x, corner.Y + y))).ToList())
        {
            if (map.ObjectAt(cell) is not { Kind: ObjectKind.Rock or ObjectKind.Weed, Item: "rock" or "weed" } found || Around(cell, 1).Any(side => map.Contains(side) && map.GroundAt(side).IsRockCliff))
            {
                continue;
            }

            int chance = Mix(seed, map.Index(cell), 24);
            Cell to = new(cell.X + (chance % 7) - 3, cell.Y + ((chance / 7) % 11) - 4);

            if (map.Contains(to) && map.ObjectAt(to) is null && map.BuildingAt(to) is null && Around(to, 1).All(side => map.Contains(side) && map.GroundAt(side) == Ground.Grass && !map.IsBlocked(side))
                && !map.Warps.Select(warp => warp.From).Concat(map.Places.Values).Any(place => Math.Max(Math.Abs(place.X - to.X), Math.Abs(place.Y - to.Y)) <= 2))
            {
                map.Remove(cell);
                map.Objects[map.Index(to)] = found;
            }
        }

        return map;
    }

    // Tiles within reach of anything that must stay as it is: the ways in and out, named places, gates, seams of ore, buildings, liquid, the edge of the map and any wall of rock that keeps two bodies of ground apart.
    private bool[] Held(MapState map, int[] grounds)
    {
        bool[] held = new bool[map.Tiles.Length];

        void Hold(Cell at, int reach)
        {
            foreach (Cell cell in Around(at, reach).Where(map.Contains))
            {
                held[map.Index(cell)] = true;
            }
        }

        foreach (Cell cell in map.Warps.Select(warp => warp.From).Concat(map.Places.Values))
        {
            Hold(cell, 3);
        }

        foreach (BuildingState building in map.Buildings)
        {
            for (int y = building.Y; y < building.Y + building.Height; y++)
            {
                for (int x = building.X; x < building.X + building.Width; x++)
                {
                    Hold(new Cell(x, y), 3);
                }
            }
        }

        for (int index = 0; index < map.Tiles.Length; index++)
        {
            Cell cell = map.CellAt(index);
            Ground ground = map.GroundAt(cell);

            if (map.ObjectAt(cell) is { Kind: not (ObjectKind.Scenery or ObjectKind.Tree or ObjectKind.Rock or ObjectKind.Weed or ObjectKind.Bush or ObjectKind.Forage) })
            {
                Hold(cell, 3);
            }

            if (ground is Ground.Water or Ground.Bridge or Ground.Lava or Ground.Chasm or Ground.Brine or Ground.Spring or Ground.Onsen or Ground.Void)
            {
                Hold(cell, 2);
            }

            if (ground.IsRockCliff && Around(cell, 4).Where(map.Contains).Select(side => grounds[map.Index(side)]).Where(body => body > 0).Distinct().Skip(1).Any())
            {
                held[index] = true;
            }

            if (cell.X < 4 || cell.Y < 4 || cell.X >= map.Width - 4 || cell.Y >= map.Height - 4)
            {
                held[index] = true;
            }
        }

        return held;
    }

    // A notch a single tile wide would be all rim and no face, so it is filled in again.
    private void Square(MapState map, bool[] rock, bool[] worn, Func<bool[], int, int, bool> stone)
    {
        for (bool filled = true; filled;)
        {
            filled = false;

            for (int index = 0; index < rock.Length; index++)
            {
                Cell cell = map.CellAt(index);

                if (rock[index] && !worn[index] && ((stone(worn, cell.X - 1, cell.Y) && stone(worn, cell.X + 1, cell.Y)) || (stone(worn, cell.X, cell.Y - 1) && stone(worn, cell.X, cell.Y + 1))))
                {
                    worn[index] = filled = true;
                }
            }
        }
    }

    // Ground bared where no broad body of open ground touches it would be a pocket no one could ever walk into, so it stays rock.
    private void Seal(MapState map, int[] grounds, bool[] rock, bool[] worn)
    {
        HashSet<int> broad = [.. grounds.Where(body => body > 0).CountBy(body => body).Where(found => found.Value >= 60).Select(found => found.Key)];
        HashSet<Cell> reached = [];
        Queue<Cell> next = new();

        bool Gone(Cell cell)
            => map.Contains(cell) && rock[map.Index(cell)] && !worn[map.Index(cell)];

        foreach (Cell cell in Enumerable.Range(0, rock.Length).Select(map.CellAt).Where(cell => Gone(cell) && Sides(cell).Any(side => map.Contains(side) && broad.Contains(grounds[map.Index(side)]))))
        {
            reached.Add(cell);
            next.Enqueue(cell);
        }

        while (next.TryDequeue(out Cell at))
        {
            foreach (Cell side in Sides(at).Where(Gone))
            {
                if (reached.Add(side))
                {
                    next.Enqueue(side);
                }
            }
        }

        for (int index = 0; index < rock.Length; index++)
        {
            if (rock[index] && !worn[index] && !reached.Contains(map.CellAt(index)))
            {
                worn[index] = true;
            }
        }
    }

    // Wearing may cut a neck and leave one end of a mountain too little to stand, which would be swept away with the rest of the slivers. So wherever that would take much more than was worn, the rock about it keeps the outline it had.
    private void Spare(MapState map, bool[] rock, bool[] worn)
    {
        int slight = 14;

        while (true)
        {
            MapState trial = new() { Id = map.Id, Width = map.Width, Height = map.Height, Tiles = [.. map.Tiles] };
            trial.Warps.AddRange(map.Warps);

            for (int index = 0; index < worn.Length; index++)
            {
                if (rock[index] && !worn[index])
                {
                    trial.Tiles[index] = (byte)Ground.Grass;
                }
            }

            trial.TrimSmallRock();
            bool[] swept = [.. Enumerable.Range(0, worn.Length).Select(index => worn[index] && rock[index] && !((Ground)trial.Tiles[index]).IsRockCliff)];
            bool[] seen = new bool[swept.Length];
            List<int> lost = [];

            for (int first = 0; first < swept.Length; first++)
            {
                if (!swept[first] || seen[first])
                {
                    continue;
                }

                List<int> body = [first];
                seen[first] = true;

                for (int at = 0; at < body.Count; at++)
                {
                    foreach (Cell next in Sides(map.CellAt(body[at])).Where(map.Contains))
                    {
                        if (swept[map.Index(next)] && !seen[map.Index(next)])
                        {
                            seen[map.Index(next)] = true;
                            body.Add(map.Index(next));
                        }
                    }
                }

                if (body.Count > slight)
                {
                    lost.AddRange(body);
                }
            }

            int kept = 0;

            foreach (Cell cell in lost.SelectMany(index => Around(map.CellAt(index), 4)).Where(map.Contains))
            {
                if (rock[map.Index(cell)] && !worn[map.Index(cell)])
                {
                    worn[map.Index(cell)] = true;
                    kept++;
                }
            }

            if (kept == 0)
            {
                return;
            }
        }
    }

    // What is taken away turns to the ground beside it, working in from the edge.
    private void Bare(MapState map, bool[] rock, bool[] worn)
    {
        List<int> gone = [.. Enumerable.Range(0, rock.Length).Where(index => rock[index] && !worn[index])];

        while (gone.Count > 0)
        {
            List<(int Index, Ground Ground)> round = [];

            foreach (int index in gone)
            {
                Cell cell = map.CellAt(index);
                List<Ground> beside = [.. Around(cell, 1).Where(side => map.Contains(side) && map.GroundAt(side) is Ground.Grass or Ground.Sand or Ground.Dirt or Ground.Snow or Ground.Alpine or Ground.Scree or Ground.Mud or Ground.Heath or Ground.Shingle or Ground.Ash or Ground.Basalt or Ground.Tuff or Ground.Dune or Ground.Stone).Select(map.GroundAt)];

                if (beside.Count > 0)
                {
                    round.Add((index, beside.GroupBy(ground => ground).OrderByDescending(group => group.Count()).ThenBy(group => group.Key).First().Key));
                }
            }

            if (round.Count == 0)
            {
                break;
            }

            foreach ((int index, Ground ground) in round)
            {
                map.Tiles[index] = (byte)ground;
            }

            gone.RemoveAll(index => !((Ground)map.Tiles[index]).IsRockCliff);
        }
    }

    private IEnumerable<Cell> Sides(Cell cell)
        => [new(cell.X - 1, cell.Y), new(cell.X + 1, cell.Y), new(cell.X, cell.Y - 1), new(cell.X, cell.Y + 1)];

    // A value from none to one that swells and falls away smoothly over a span of tiles.
    private float Grain(int seed, Cell cell, int span, int salt)
    {
        float Knot(int column, int row)
            => Mix(seed, (row * 7919) + column, salt) % 1000 / 999f;

        float across = (float)(cell.X % span) / span;
        float down = (float)(cell.Y % span) / span;
        float top = float.Lerp(Knot(cell.X / span, cell.Y / span), Knot((cell.X / span) + 1, cell.Y / span), across);
        float bottom = float.Lerp(Knot(cell.X / span, (cell.Y / span) + 1), Knot((cell.X / span) + 1, (cell.Y / span) + 1), across);
        return float.Lerp(top, bottom, down);
    }
}
