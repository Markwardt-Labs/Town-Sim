namespace Markwardt.TownSim;

/// <summary>Walking with tile collision, shared by the host and by a client predicting its own steps.</summary>
internal interface IMovement
{
    /// <summary>Gets whether a character's feet fit at a position.</summary>
    /// <param name="map">The map.</param>
    /// <param name="x">The column position.</param>
    /// <param name="y">The row position.</param>
    /// <param name="afloat">Whether they are in a boat, which keeps to open water.</param>
    /// <param name="close">Whether they may step up close behind a thing that stands, as farmers do.</param>
    /// <param name="aloft">Whether they are flying, when only the edge of the map stops them.</param>
    /// <returns>True when nothing blocks.</returns>
    bool Fits(MapState map, float x, float y, bool afloat = false, bool close = false, bool aloft = false);

    /// <summary>Moves as far as the way allows, sliding along what blocks one axis.</summary>
    /// <param name="map">The map.</param>
    /// <param name="x">The column position.</param>
    /// <param name="y">The row position.</param>
    /// <param name="dx">The wanted step.</param>
    /// <param name="dy">The wanted step.</param>
    /// <param name="afloat">Whether they are in a boat, which keeps to open water.</param>
    /// <param name="close">Whether they may step up close behind a thing that stands, as farmers do.</param>
    /// <param name="aloft">Whether they are flying, when only the edge of the map stops them.</param>
    /// <returns>The new position.</returns>
    (float X, float Y) Move(MapState map, float x, float y, float dx, float dy, bool afloat = false, bool close = false, bool aloft = false);
}

/// <inheritdoc />
internal sealed class Movement : IMovement
{
    /// <inheritdoc />
    public bool Fits(MapState map, float x, float y, bool afloat = false, bool close = false, bool aloft = false)
    {
        if (aloft)
        {
            return x >= 0.3f && y >= 0.3f && x < map.Width - 0.3f && y < map.Height - 0.15f;
        }

        // A boat is broader than whoever rows it.
        float half = afloat ? 0.7f : 0.3f;

        for (int row = (int)MathF.Floor(y - 0.3f); row <= (int)MathF.Floor(y + 0.15f); row++)
        {
            for (int column = (int)MathF.Floor(x - half); column <= (int)MathF.Floor(x + half); column++)
            {
                Cell cell = new(column, row);

                if (afloat ? !map.Floats(cell) : map.IsBlocked(cell) && !(close && map.Behind(cell, y)))
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <inheritdoc />
    public (float X, float Y) Move(MapState map, float x, float y, float dx, float dy, bool afloat = false, bool close = false, bool aloft = false)
    {
        // Something placed or grown on top of a character must not trap them: they are set down on the nearest
        // open tile. Letting them walk out instead would let them walk through whatever stands around.
        if (!aloft && !Fits(map, x, y, afloat, close))
        {
            return Nearest(map, x, y, afloat, close);
        }

        if (dx != 0 && Fits(map, x + dx, y, afloat, close, aloft))
        {
            x += dx;
        }

        if (dy != 0 && Fits(map, x, y + dy, afloat, close, aloft))
        {
            y += dy;
        }

        return (x, y);
    }

    // Searches outward in rings from where they stand, which ends as soon as no farther ring can hold anything nearer, rather than weighing every tile of the map.
    private (float X, float Y) Nearest(MapState map, float x, float y, bool afloat, bool close)
    {
        int originX = (int)MathF.Floor(x);
        int originY = (int)MathF.Floor(y);
        int limit = map.Width + map.Height + Math.Abs(originX) + Math.Abs(originY) + 2;
        (float X, float Y) best = (x, y);
        float bestDistance = float.MaxValue;
        int bestIndex = int.MaxValue;

        for (int radius = 0; radius <= limit; radius++)
        {
            // Nothing in this ring or any beyond it lies closer than the ring's inner edge.
            float inner = radius - 0.6f;

            if (bestIndex != int.MaxValue && inner > 0 && inner * inner > bestDistance)
            {
                break;
            }

            for (int row = originY - radius; row <= originY + radius; row++)
            {
                bool edge = row == originY - radius || row == originY + radius;

                for (int column = originX - radius; column <= originX + radius; column += edge || radius == 0 ? 1 : radius * 2)
                {
                    if (column < 0 || row < 0 || column >= map.Width || row >= map.Height)
                    {
                        continue;
                    }

                    (float X, float Y) spot = (column + 0.5f, row + 0.6f);
                    float distance = ((spot.X - x) * (spot.X - x)) + ((spot.Y - y) * (spot.Y - y));
                    int index = (row * map.Width) + column;

                    if ((distance < bestDistance || (distance == bestDistance && index < bestIndex)) && Fits(map, spot.X, spot.Y, afloat, close))
                    {
                        (best, bestDistance, bestIndex) = (spot, distance, index);
                    }
                }
            }
        }

        return best;
    }
}
