namespace Markwardt.TownSim;

internal sealed partial class MapGenerator
{
    // Between its two lakes the river would run as straight as a canal. Away from the dock and the bridge it swings from side to side and swells and narrows, by the seed alone, and an islet too thick with growth to land on lies in one of its broad reaches. Only the banks move, so paths, places and all that stands clear of the water stay where they were.
    private MapState Winding(MapState map, int seed)
    {
        float phase = (seed % 100) * 0.37f;
        Cell At(int x, int y) => catalog.Spot("river", x, y);
        bool Water(Cell cell) => map.Contains(cell) && map.GroundAt(cell) == Ground.Water;
        bool Open(Cell cell)
            => map.Contains(cell) && map.GroundAt(cell) is Ground.Grass or Ground.Sand or Ground.Dirt && map.BuildingAt(cell) is null
                && map.ObjectAt(cell) is null or { Kind: ObjectKind.Tree or ObjectKind.Weed or ObjectKind.Rock or ObjectKind.Bush or ObjectKind.Forage }
                && !map.Warps.Select(warp => warp.From).Concat(map.Places.Values).Any(place => Math.Max(Math.Abs(place.X - cell.X), Math.Abs(place.Y - cell.Y)) <= 1);

        void Flood(Cell cell)
        {
            if (Open(cell))
            {
                map.Remove(cell);
                map.SetGround(cell, Ground.Water);
            }
        }

        // How freely the course may stray at a column: not at all by the crossings or where it opens into a lake, and wholly in between.
        float Freedom(int x)
            => Math.Clamp(Math.Min(x < 22 ? (15 - x) / 6f : (x - 29) / 6f, Math.Min((x + 13) / 5f, (50 - x) / 6f)), 0, 1);

        for (int x = -13; x <= 50; x++)
        {
            float free = Freedom(x);
            int swing = (int)MathF.Round(free * 3.4f * MathF.Sin((x * 0.24f) + phase));
            int swell = (int)MathF.Round(free * 1.6f * MathF.Sin((x * 0.47f) + (phase * 2.1f)));
            int middle = 16;

            if (free <= 0 || !Water(At(x, middle)))
            {
                continue;
            }

            int top = middle;
            int bottom = middle;

            while (Water(At(x, top - 1)))
            {
                top--;
            }

            while (Water(At(x, bottom + 1)))
            {
                bottom++;
            }

            // Where a pool already opens off the river it is left as it is.
            if (bottom - top > 11)
            {
                continue;
            }

            int north = top + swing - swell;
            int south = bottom + swing + swell;

            for (int y = Math.Min(top, north); y <= Math.Max(bottom, south); y++)
            {
                if (y >= north && y <= south)
                {
                    Flood(At(x, y));
                }
                else if (Water(At(x, y)))
                {
                    map.SetGround(At(x, y), Ground.Sand);
                }
            }

            // A strip of sand follows the new banks, and what lay far from them grows over.
            for (int y = Math.Min(top, north) - 3; y <= Math.Max(bottom, south) + 3; y++)
            {
                Cell cell = At(x, y);
                int off = y < north ? north - y : y - south;

                if (off <= 0 || !map.Contains(cell) || map.GroundAt(cell) is not (Ground.Grass or Ground.Sand))
                {
                    continue;
                }

                map.SetGround(cell, off <= 2 ? Ground.Sand : Ground.Grass);
            }
        }

        // A tile of bank with no way on to it goes under.
        foreach (Cell cell in Enumerable.Range(-13, 64).SelectMany(x => Enumerable.Range(4, 26).Select(y => At(x, y))).Where(cell => Open(cell) && !map.IsBlocked(cell) && Sides(cell).All(map.IsBlocked)).ToList())
        {
            Flood(cell);
        }

        Islet(map, At(3, 14));
        return map;
    }

    // A clump of rock, bush and reeds in the middle of the stream, where there is water all round it to spare.
    private void Islet(MapState map, Cell near)
    {
        Cell[] shape = [new(0, 0), new(1, 0), new(2, 0), new(1, 1), new(2, 1)];
        // The bush is two tiles wide, so nothing else goes on the tile to its east.
        string?[] growth = ["bush", null, "rock", "reeds", "reeds"];

        for (int across = 0; across <= 16; across++)
        {
            for (int down = -5; down <= 5; down++)
            {
                Cell from = new(near.X + (across % 2 == 0 ? across / 2 : -(across + 1) / 2), near.Y + down);
                List<Cell> tiles = [.. shape.Select(offset => new Cell(from.X + offset.X, from.Y + offset.Y))];

                if (tiles.SelectMany(tile => Around(tile, 1)).All(cell => map.Contains(cell) && map.GroundAt(cell) == Ground.Water))
                {
                    for (int at = 0; at < tiles.Count; at++)
                    {
                        map.SetGround(tiles[at], Ground.Grass);
                        if (growth[at] is { } item)
                        {
                            map.Objects[map.Index(tiles[at])] = new MapObject { Kind = ObjectKind.Scenery, Item = item, Health = 1 };
                        }
                    }

                    return;
                }
            }
        }
    }
}
