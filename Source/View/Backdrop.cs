namespace Markwardt.TownSim;

/// <summary>The natural country that stands in for the dark beyond the land of a map out of doors, so that nobody sees an edge there. Each tile of the dark takes the ground of the nearest land and, where trees or cacti stand thick about that land, a deterministic stand of them, the trees spaced as real ones are with lower growth between, so that the country simply goes on. It is only ever drawn: the tiles stay as they are on the map, blocked and empty.</summary>
internal interface IBackdrop
{
    /// <summary>Gets whether the map shown is out of doors and has dark tiles to cover.</summary>
    bool Active { get; }

    /// <summary>Gets a number that changes whenever what covers the dark does.</summary>
    int Revision { get; }

    /// <summary>Shows a map, working out what covers its dark tiles again when its tiles have changed.</summary>
    /// <param name="shown">The map.</param>
    /// <param name="version">A number that changes whenever the tiles of the map do.</param>
    void Show(MapState shown, int version);

    /// <summary>Gets the ground a tile is drawn as.</summary>
    /// <param name="cell">The tile.</param>
    /// <returns>The map's own ground, except on a dark tile of a map out of doors, where it is the ground of the nearest land.</returns>
    Ground GroundAt(Cell cell);

    /// <summary>Gets the area a tile is drawn as belonging to.</summary>
    /// <param name="cell">The tile.</param>
    /// <returns>The map's own area, except on a covered dark tile, where it is the area of the nearest land.</returns>
    string AreaAt(Cell cell);

    /// <summary>Gets the tree, cactus or lower growth that stands on a covered dark tile.</summary>
    /// <param name="cell">The tile.</param>
    /// <returns>A stand-in for the thing, or null where none stands or the tile is not covered.</returns>
    MapObject? ThingAt(Cell cell);
}

/// <inheritdoc cref="IBackdrop" />
internal sealed class Backdrop : IBackdrop
{
    private readonly (int X, int Y)[] around = [(0, -1), (1, -1), (1, 0), (1, 1), (0, 1), (-1, 1), (-1, 0), (-1, -1)];
    private readonly Dictionary<int, Kind> kinds = [];
    private readonly Dictionary<string, MapObject> standins = [];
    private readonly int stretch = 5;
    private MapState? map;
    private int[] sources = [];
    // Spreading over a big map takes a while, so what came of it is kept for when the map is walked into again, unless its ground or the season has changed.
    private readonly Dictionary<string, (int Version, int[] Sources)> spreads = [];
    private int version;
    private int seed;
    private bool indoors;

    /// <inheritdoc />
    public int Revision { get; private set; }

    /// <inheritdoc />
    public bool Active => !indoors && sources.Length > 0;

    /// <inheritdoc />
    public void Show(MapState shown, int fresh)
    {
        if (ReferenceEquals(map, shown) && fresh == version && sources.Length == shown.Tiles.Length)
        {
            return;
        }

        map = shown;
        version = fresh;
        Revision++;
        indoors = shown.IsIndoors;
        seed = shown.Id.Aggregate(29, (sum, letter) => unchecked((sum * 31) + letter));
        sources = [];
        kinds.Clear();
        standins.Clear();

        if (!indoors && shown.Width * shown.Height == shown.Tiles.Length && shown.Tiles.AsSpan().Contains((byte)Ground.Void))
        {
            if (spreads.TryGetValue(shown.Id, out (int Version, int[] Sources) kept) && kept.Version == fresh)
            {
                sources = kept.Sources;
            }
            else
            {
                Spread();
                spreads[shown.Id] = (fresh, sources);
            }
        }
    }

    /// <inheritdoc />
    public Ground GroundAt(Cell cell)
        => Dark(cell, out int source) ? KindOf(source).Ground : map!.GroundAt(cell);

    /// <inheritdoc />
    public string AreaAt(Cell cell)
        => Dark(cell, out int source) ? KindOf(source).Area : map!.AreaAt(cell);

    /// <inheritdoc />
    public MapObject? ThingAt(Cell cell)
    {
        if (Stand(cell) is not { } kind)
        {
            return null;
        }

        int chance = Chance(cell) % 100;

        if (kind.Tree == "cactus")
        {
            return chance < Math.Min(kind.Density, 72) ? Standin(kind.Tree) : null;
        }

        if (Rooted(cell))
        {
            return chance < kind.Density && !BesideTree(cell) ? Standin(kind.Tree!) : null;
        }

        // Bushes are two tiles wide, so the tiles are paired off. Each short stretch of a row pairs them from a start of its own, which falls in step with the rows about it only by chance: paired the same way all along, or each row a tile out of step with the last, they stand in columns or in slanting rows.
        int along = cell.X + (Chance(new Cell(-3, cell.Y)) % stretch);
        int back = (along + (Chance(new Cell(along / stretch, -3 - cell.Y)) & 1)) & 1;
        Cell west = cell with { X = cell.X - back };

        if ((along - back) / stretch == (along - back + 1) / stretch && Plain(west) && Plain(west with { X = west.X + 1 }) && Chance(west) / 100 % 5 > 0 && Chance(west) % 100 < kind.Density)
        {
            return cell == west ? Standin("bush") : null;
        }

        return chance < kind.Density ? Standin(kind.Low) : null;
    }

    // What the country of a covered dark tile grows, where it grows anything.
    private Kind? Stand(Cell cell)
        => Dark(cell, out int source) && KindOf(source) is { Tree: not null } kind ? kind : null;

    private bool Plain(Cell cell)
        => Stand(cell) is { Tree: not "cactus" } && !Rooted(cell);

    // One tile in each block of four by four may take a tree, a step or none from its corner either way, and each row of blocks is shifted along: no two trees are then nearer than their crowns allow, and no columns show.
    private bool Rooted(Cell cell)
    {
        int row = cell.Y / 4;
        int along = cell.X + (Chance(new Cell(-1, row)) % 4);
        int roll = Chance(new Cell(along / 4, -2 - row));
        return along % 4 == (roll & 1) && cell.Y % 4 == ((roll >> 1) & 1);
    }

    // Whether a tree on the map itself stands too near for another.
    private bool BesideTree(Cell cell)
        => Enumerable.Range(cell.Y - 2, 5).Any(y => Enumerable.Range(cell.X - 2, 5).Any(x => map!.ObjectAt(new Cell(x, y)) is { IsTree: true }));

    private MapObject Standin(string item)
    {
        if (!standins.TryGetValue(item, out MapObject? standin))
        {
            standins[item] = standin = new MapObject { Kind = ObjectKind.Scenery, Item = item, Health = 1 };
        }

        return standin;
    }

    private bool Dark(Cell cell, out int source)
    {
        source = -1;

        if (sources.Length == 0 || !map!.Contains(cell))
        {
            return false;
        }

        int index = map.Index(cell);
        source = sources[index];
        return source >= 0;
    }

    // Every dark tile finds the nearest tile of land, spreading out from the edge of the land one ring at a time.
    private void Spread()
    {
        int width = map!.Width;
        int height = map.Height;
        int[] found = new int[width * height];
        Array.Fill(found, -1);
        Queue<int> queue = new();

        for (int index = 0; index < found.Length; index++)
        {
            if (map.Tiles[index] != (byte)Ground.Void && Beside(index, width, height))
            {
                found[index] = index;
                queue.Enqueue(index);
            }
        }

        if (queue.Count == 0)
        {
            return;
        }

        while (queue.TryDequeue(out int index))
        {
            int x = index % width;
            int y = index / width;

            foreach ((int dx, int dy) in around)
            {
                int nx = x + dx;
                int ny = y + dy;

                if (nx >= 0 && ny >= 0 && nx < width && ny < height && found[(ny * width) + nx] < 0)
                {
                    found[(ny * width) + nx] = found[index];
                    queue.Enqueue((ny * width) + nx);
                }
            }
        }

        for (int index = 0; index < found.Length; index++)
        {
            if (map.Tiles[index] != (byte)Ground.Void)
            {
                found[index] = -1;
            }
        }

        sources = Waver(found, width);
    }

    // The nearest land alone parts one kind of country from the next along ruler straight diagonals, so each tile looks a little aside, further the further out it lies, and the borders wander.
    private int[] Waver(int[] found, int width)
    {
        int[] wavered = [.. found];

        for (int index = 0; index < found.Length; index++)
        {
            if (found[index] < 0)
            {
                continue;
            }

            int x = index % width;
            int y = index / width;
            int reach = Math.Min(10, Math.Max(Math.Abs((found[index] % width) - x), Math.Abs((found[index] / width) - y)));
            int nx = x + (int)Math.Round(((Wave(x, y, 11) * 2) - 1) * reach);
            int ny = y + (int)Math.Round(((Wave(y + 91, x + 57, 11) * 2) - 1) * reach);

            if (nx >= 0 && ny >= 0 && nx < width && (ny * width) + nx < found.Length && found[(ny * width) + nx] >= 0)
            {
                wavered[index] = found[(ny * width) + nx];
            }
        }

        return wavered;
    }

    private float Wave(int x, int y, int scale)
    {
        float tx = (float)(x % scale) / scale;
        float ty = (float)(y % scale) / scale;
        float At(int column, int row) => (Chance(new Cell(column, row)) % 1000) / 999f;
        float top = float.Lerp(At(x / scale, y / scale), At((x / scale) + 1, y / scale), tx);
        float bottom = float.Lerp(At(x / scale, (y / scale) + 1), At((x / scale) + 1, (y / scale) + 1), tx);
        return float.Lerp(top, bottom, ty);
    }

    private bool Beside(int index, int width, int height)
    {
        int x = index % width;
        int y = index / width;

        foreach ((int dx, int dy) in around)
        {
            int nx = x + dx;
            int ny = y + dy;

            if (nx >= 0 && ny >= 0 && nx < width && ny < height && map!.Tiles[(ny * width) + nx] == (byte)Ground.Void)
            {
                return true;
            }
        }

        return false;
    }

    private Kind KindOf(int source)
    {
        if (!kinds.TryGetValue(source, out Kind kind))
        {
            Ground ground = Natural(source);
            string area = map!.AreaAt(map.CellAt(source));
            kinds[source] = kind = ground.IsRockCliff || ground is Ground.Water or Ground.Chasm ? new Kind(ground, 0, null, "rock", area) : Wooded(source, ground, area);
        }

        return kind;
    }

    // What a tile of land is as country: water and rock continue as they are, and anything that is made rather than grown gives way to the ground round it.
    private Ground Natural(int source)
    {
        Ground ground = (Ground)map!.Tiles[source];

        return ground switch
        {
            Ground.Water or Ground.Spring or Ground.Onsen or Ground.Vent => Ground.Water,
            Ground.Lava => Ground.Crag,
            Ground.Wall or Ground.CaveWall or Ground.SandWall or Ground.Bulkhead => Ground.Cliff,
            Ground.Path or Ground.Bridge or Ground.Floor or Ground.Rug or Ground.Stone or Ground.Sandstone or Ground.Plating or Ground.Dirt or Ground.Ice or Ground.Cave or Ground.Brine => Round(source),
            _ => ground,
        };
    }

    // The commonest kind of country within a few tiles, for a tile that is not country itself.
    private Ground Round(int source)
    {
        Cell at = map!.CellAt(source);

        for (int reach = 1; reach <= 4; reach++)
        {
            Dictionary<Ground, int> counts = [];

            for (int y = at.Y - reach; y <= at.Y + reach; y++)
            {
                for (int x = at.X - reach; x <= at.X + reach; x++)
                {
                    Cell near = new(x, y);

                    if (map.Contains(near) && Country(map.GroundAt(near)) is { } ground)
                    {
                        counts[ground] = counts.GetValueOrDefault(ground) + 1;
                    }
                }
            }

            if (counts.Count > 0)
            {
                return counts.MaxBy(count => count.Value).Key;
            }
        }

        return Ground.Grass;
    }

    private Ground? Country(Ground ground)
        => ground switch
        {
            Ground.Grass or Ground.Sand or Ground.Dune or Ground.Alpine or Ground.Scree or Ground.Mud or Ground.Snow or Ground.Ash or Ground.Basalt or Ground.Heath or Ground.Shingle or Ground.Seabed or Ground.Tuff => ground,
            Ground.Water or Ground.Spring or Ground.Onsen => Ground.Water,
            Ground.Cliff or Ground.Crag or Ground.Bluff => ground,
            _ => null,
        };

    // How thickly the woods or cacti stand about a tile of land, in hundredths, with the commonest tree or cactus there and the commonest low thing between the trees, or nothing where the land is open.
    private Kind Wooded(int source, Ground ground, string area)
    {
        Cell at = map!.CellAt(source);
        Dictionary<string, int> trees = [];
        Dictionary<string, int> low = [];
        int bushes = 0;
        int tiles = 0;

        for (int y = at.Y - 3; y <= at.Y + 3; y++)
        {
            for (int x = at.X - 3; x <= at.X + 3; x++)
            {
                Cell near = new(x, y);

                if (!map.Contains(near) || map.GroundAt(near) == Ground.Void)
                {
                    continue;
                }

                tiles++;

                if (map.ObjectAt(near) is not { Kind: ObjectKind.Scenery or ObjectKind.Tree, Item: string item })
                {
                    continue;
                }

                if (item.StartsWith("tree_", StringComparison.Ordinal) || item == "cactus")
                {
                    trees[item] = trees.GetValueOrDefault(item) + 1;
                }
                else if (item == "bush")
                {
                    bushes++;
                }
                else if (item is "rock" or "stump" or "reeds")
                {
                    low[item] = low.GetValueOrDefault(item) + 1;
                }
            }
        }

        int density = tiles == 0 || trees.Count == 0 ? 0 : (trees.Values.Sum() + low.Values.Sum() + bushes) * 100 / tiles;

        return density < 12 ? new Kind(ground, 0, null, "rock", area)
            : new Kind(ground, density >= 75 ? 100 : density, trees.MaxBy(count => count.Value).Key, low.Count == 0 ? "rock" : low.MaxBy(count => count.Value).Key, area);
    }

    private int Chance(Cell cell)
    {
        int hash = (cell.X * 374761393) ^ (cell.Y * 668265263) ^ (seed * 1442695041);
        hash = (hash ^ (hash >>> 13)) * 1274126177;
        return (hash ^ (hash >>> 16)) & 0x7fffffff;
    }

    private readonly record struct Kind(Ground Ground, int Density, string? Tree, string Low, string Area);
}
