namespace Markwardt.TownSim;

/// <summary>The bubbling patches of water where a line is taken far sooner.</summary>
internal interface IShoals
{
    /// <summary>Stirs the waters anew when the part of the day has changed.</summary>
    /// <param name="context">The game.</param>
    void Update(ISimContext context);

    /// <summary>Tells whether a line cast at a tile is in the stirring water.</summary>
    /// <param name="context">The game.</param>
    /// <param name="map">The map.</param>
    /// <param name="water">The tile the line is in.</param>
    /// <returns>True when it is in or beside the patch.</returns>
    bool Stirring(ISimContext context, string map, Cell water);

    /// <summary>Takes a fish out of the patch a line is in, which settles once enough have gone.</summary>
    /// <param name="context">The game.</param>
    /// <param name="map">The map.</param>
    /// <param name="water">The tile the line is in.</param>
    void Take(ISimContext context, string map, Cell water);
}

/// <inheritdoc />
internal sealed class Shoals : IShoals
{
    private readonly int spans = 3;
    private readonly int fish = 3;
    private readonly int chance = 60;

    /// <inheritdoc />
    public void Update(ISimContext context)
    {
        GameState state = context.State;
        int span = (state.World.Day * spans) + (int)state.Phase;

        if (span == state.World.ShoalSpan)
        {
            return;
        }

        state.World.ShoalSpan = span;
        state.Shoals.Clear();

        // In a fixed order, so that the same dice stir the same waters.
        foreach (MapState map in state.Maps.Values.Where(map => !map.Id.IsUnderground).OrderBy(map => map.Id, StringComparer.Ordinal))
        {
            List<Cell> shore = Shore(map);

            if (shore.Count > 0 && context.Random.Next(100) < chance)
            {
                Cell at = shore[context.Random.Next(shore.Count)];
                state.Shoals[map.Id] = new ShoalState { X = at.X, Y = at.Y, Left = fish };
            }
        }
    }

    /// <inheritdoc />
    public bool Stirring(ISimContext context, string map, Cell water)
        => context.State.Shoals.TryGetValue(map, out ShoalState? shoal) && Math.Abs(shoal.X - water.X) <= 1 && Math.Abs(shoal.Y - water.Y) <= 1;

    /// <inheritdoc />
    public void Take(ISimContext context, string map, Cell water)
    {
        if (Stirring(context, map, water) && --context.State.Shoals[map].Left <= 0)
        {
            context.State.Shoals.Remove(map);
        }
    }

    // Water with ground to stand on beside it, so that a patch can always be reached with a cast.
    private List<Cell> Shore(MapState map)
        => [.. Enumerable.Range(0, map.Width * map.Height)
            .Select(map.CellAt)
            .Where(cell => map.GroundAt(cell) == Ground.Water && ((Cell[])[new(cell.X - 1, cell.Y), new(cell.X + 1, cell.Y), new(cell.X, cell.Y - 1), new(cell.X, cell.Y + 1)])
                .Any(beside => beside.X >= 0 && beside.Y >= 0 && beside.X < map.Width && beside.Y < map.Height && !map.IsBlocked(beside)))];
}
