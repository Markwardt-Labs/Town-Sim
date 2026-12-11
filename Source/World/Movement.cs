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
        // Something placed or grown on top of a character must not trap them.
        bool stuck = !Fits(map, x, y);

        if (dx != 0 && (stuck ? map.Contains(new Cell((int)MathF.Floor(x + dx), (int)MathF.Floor(y))) : Fits(map, x + dx, y)))
        {
            x += dx;
        }

        if (dy != 0 && (stuck ? map.Contains(new Cell((int)MathF.Floor(x), (int)MathF.Floor(y + dy))) : Fits(map, x, y + dy)))
        {
            y += dy;
        }

        return (x, y);
    }
}
