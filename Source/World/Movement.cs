namespace Markwardt.TownSim;

/// <summary>Walking with tile collision, shared by the host and by a client predicting its own steps.</summary>
internal interface IMovement
{
    /// <summary>Gets whether a character's feet fit at a position.</summary>
    /// <param name="map">The map.</param>
    /// <param name="x">The column position.</param>
    /// <param name="y">The row position.</param>
    /// <returns>True when nothing blocks.</returns>
    bool Fits(MapState map, float x, float y);

    /// <summary>Moves as far as the way allows, sliding along what blocks one axis.</summary>
    /// <param name="map">The map.</param>
    /// <param name="x">The column position.</param>
    /// <param name="y">The row position.</param>
    /// <param name="dx">The wanted step.</param>
    /// <param name="dy">The wanted step.</param>
    /// <returns>The new position.</returns>
    (float X, float Y) Move(MapState map, float x, float y, float dx, float dy);
}

/// <inheritdoc />
internal sealed class Movement : IMovement
{
    /// <inheritdoc />
    public bool Fits(MapState map, float x, float y)
    {
        for (int row = (int)MathF.Floor(y - 0.3f); row <= (int)MathF.Floor(y + 0.15f); row++)
        {
            for (int column = (int)MathF.Floor(x - 0.3f); column <= (int)MathF.Floor(x + 0.3f); column++)
            {
                if (map.IsBlocked(new Cell(column, row)))
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <inheritdoc />
    public (float X, float Y) Move(MapState map, float x, float y, float dx, float dy)
    {
        // Something placed or grown on top of a character must not trap them: they are set down on the nearest
        // open tile. Letting them walk out instead would let them walk through whatever stands around.
        if (!Fits(map, x, y))
        {
            return Nearest(map, x, y);
        }

        if (dx != 0 && Fits(map, x + dx, y))
        {
            x += dx;
        }

        if (dy != 0 && Fits(map, x, y + dy))
        {
            y += dy;
        }

        return (x, y);
    }

    private (float X, float Y) Nearest(MapState map, float x, float y)
        => Enumerable.Range(0, map.Width * map.Height)
            .Select(map.CellAt)
            .Select(cell => (X: cell.X + 0.5f, Y: cell.Y + 0.6f))
            .Where(spot => Fits(map, spot.X, spot.Y))
            .OrderBy(spot => ((spot.X - x) * (spot.X - x)) + ((spot.Y - y) * (spot.Y - y)))
            .DefaultIfEmpty((X: x, Y: y))
            .First();
}
