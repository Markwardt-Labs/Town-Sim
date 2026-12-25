namespace Markwardt.TownSim;

/// <summary>Raises the inside of each mountain of rock in terraces, one above another, with uneven edges.</summary>
internal interface ITerraces
{
    /// <summary>Works out how high every tile of a grid of rock stands. Rock stands 1 high at the foot of a mountain, and a terrace a step higher lies two to five tiles in from the edge of the one below, wherever there is room for one of some breadth. The same rock and seed always give the same heights.</summary>
    /// <param name="width">The width of the grid.</param>
    /// <param name="height">The height of the grid.</param>
    /// <param name="rock">Whether the tile at a column and row is rock. The grid's edge does not end a mountain.</param>
    /// <param name="seed">What shapes the edges of the terraces.</param>
    /// <returns>The height of each tile, row by row, and 0 where there is no rock.</returns>
    int[] Raise(int width, int height, Func<int, int, bool> rock, int seed);
}

/// <inheritdoc />
internal sealed class Terraces : ITerraces
{
    private readonly int highest = 4;

    // A terrace smaller than this is a knob rather than a level of the mountain.
    private readonly int smallest = 12;

    /// <inheritdoc />
    public int[] Raise(int width, int height, Func<int, int, bool> rock, int seed)
    {
        int[] heights = new int[width * height];

        for (int index = 0; index < heights.Length; index++)
        {
            heights[index] = rock(index % width, index / width) ? 1 : 0;
        }

        for (int level = 2; level <= highest; level++)
        {
            int[] inland = Inland(width, height, heights, level - 1);
            bool[] within = new bool[inland.Length];

            for (int index = 0; index < within.Length; index++)
            {
                // A margin is two to five tiles, so only a tile between those needs it worked out.
                within[index] = inland[index] > 5 || (inland[index] > 2 && inland[index] > Margin(index % width, index / width, seed + level));
            }

            if (Keep(width, height, Broad(width, height, within), heights, level) == 0)
            {
                break;
            }
        }

        return heights;
    }

    // How many tiles lie between each tile and the nearest one lower than a height, diagonals counting as one.
    private int[] Inland(int width, int height, int[] heights, int level)
    {
        int[] far = [.. heights.Select(found => found < level ? 0 : width + height)];

        foreach (int step in (int[])[1, -1])
        {
            for (int at = 0; at < far.Length; at++)
            {
                int index = step > 0 ? at : far.Length - 1 - at;
                (int x, int y) = (index % width, index / width);

                foreach ((int dx, int dy) in (ReadOnlySpan<(int, int)>)[(-1, -1), (0, -1), (1, -1), (-1, 0)])
                {
                    (int nx, int ny) = (x + (dx * step), y + (dy * step));

                    if (nx >= 0 && ny >= 0 && nx < width && ny < height)
                    {
                        far[index] = Math.Min(far[index], far[(ny * width) + nx] + 1);
                    }
                }
            }
        }

        return far;
    }

    // The tiles that belong to a block three tiles square, so that no terrace has a part too thin to read as one.
    private bool[] Broad(int width, int height, bool[] within)
    {
        bool[] broad = new bool[within.Length];

        for (int y = 1; y < height - 1; y++)
        {
            for (int x = 1; x < width - 1; x++)
            {
                int index = (y * width) + x;

                if (!within[index] || !Square(within, width, index))
                {
                    continue;
                }

                for (int row = index - width; row <= index + width; row += width)
                {
                    broad[row - 1] = broad[row] = broad[row + 1] = true;
                }
            }
        }

        return broad;
    }

    private bool Square(bool[] within, int width, int middle)
    {
        for (int row = middle - width; row <= middle + width; row += width)
        {
            if (!within[row - 1] || !within[row] || !within[row + 1])
            {
                return false;
            }
        }

        return true;
    }

    // Raises each body of tiles that is large enough, and tells how many were.
    private int Keep(int width, int height, bool[] found, int[] heights, int level)
    {
        bool[] seen = new bool[found.Length];
        int raised = 0;

        for (int first = 0; first < found.Length; first++)
        {
            if (!found[first] || seen[first])
            {
                continue;
            }

            List<int> body = [first];
            seen[first] = true;

            for (int at = 0; at < body.Count; at++)
            {
                (int x, int y) = (body[at] % width, body[at] / width);

                foreach ((int nx, int ny) in (ReadOnlySpan<(int, int)>)[(x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)])
                {
                    if (nx >= 0 && ny >= 0 && nx < width && ny < height && found[(ny * width) + nx] && !seen[(ny * width) + nx])
                    {
                        seen[(ny * width) + nx] = true;
                        body.Add((ny * width) + nx);
                    }
                }
            }

            if (body.Count >= smallest)
            {
                body.ForEach(index => heights[index] = level);
                raised += body.Count;
            }
        }

        return raised;
    }

    // How broad the ledge below a terrace is here: two to five tiles, changing smoothly over several, so that a terrace wanders across its mountain rather than following its edge.
    private int Margin(int x, int y, int seed)
    {
        float across = x / 5f;
        float down = y / 5f;
        (int left, int top) = ((int)across, (int)down);
        float tx = across - left;
        float ty = down - top;
        float upper = float.Lerp(Lattice(left, top, seed), Lattice(left + 1, top, seed), tx);
        float lower = float.Lerp(Lattice(left, top + 1, seed), Lattice(left + 1, top + 1, seed), tx);
        return float.Lerp(upper, lower, ty) switch { > 0.72f => 5, > 0.56f => 4, > 0.42f => 3, _ => 2 };
    }

    private float Lattice(int x, int y, int seed)
    {
        unchecked
        {
            int hash = (x * 374761393) ^ (y * 668265263) ^ (seed * 83492791);
            hash = (hash ^ (hash >>> 13)) * 1274126177;
            return ((hash ^ (hash >>> 16)) & 1023) / 1023f;
        }
    }
}
