namespace Markwardt.TownSim;

/// <summary>Taking the rowboat out on the water and bringing it in again.</summary>
internal interface IBoating
{
    /// <summary>Puts the boat on the water ahead of a farmer and sits them in it.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer, on foot.</param>
    /// <param name="target">The tile pointed at.</param>
    void Launch(ISimContext context, PlayerState player, Cell target);

    /// <summary>Takes a farmer aboard the ship from the dock or bar they stand on, on the open sea.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer, on foot.</param>
    /// <returns>True when they are aboard.</returns>
    bool Board(ISimContext context, PlayerState player);

    /// <summary>Steps ashore from the boat, onto the nearest dry ground within reach.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer, afloat.</param>
    /// <param name="target">The tile pointed at.</param>
    void Land(ISimContext context, PlayerState player, Cell target);
}

/// <inheritdoc />
internal sealed class Boating(IMovement movement) : IBoating
{
    private readonly float reach = 2.6f;

    /// <inheritdoc />
    public void Launch(ISimContext context, PlayerState player, Cell target)
    {
        MapState map = context.State.Maps[player.Map];

        foreach (Cell cell in Around(map, player, target))
        {
            if (map.GroundAt(cell) != Ground.Water)
            {
                continue;
            }

            // The boat is longer than a tile is wide, so it is eased off from the bank until it floats clear.
            foreach ((float dx, float dy) in (ReadOnlySpan<(float, float)>)[(0, 0), (0.3f, 0), (-0.3f, 0), (0, 0.3f), (0, -0.3f), (0.5f, 0.3f), (-0.5f, 0.3f)])
            {
                (float x, float y) = (cell.X + 0.5f + dx, cell.Y + 0.6f + dy);

                if (movement.Fits(map, x, y, true))
                {
                    (player.X, player.Y) = (x, y);
                    player.Afloat = true;
                    player.Mounted = false;
                    player.Moving = false;
                    player.Dash = null;
                    context.Sound("splash", map.Id, x, y);
                    return;
                }
            }
        }

        context.Toast(player.Id, "There is no water here to launch a boat on.");
    }

    /// <inheritdoc />
    public bool Board(ISimContext context, PlayerState player)
    {
        MapState map = context.State.Maps[player.Map];

        foreach (Cell cell in Around(map, player, map.Underfoot(player.X, player.Y)).Where(cell => map.Contains(cell) && map.GroundAt(cell) == Ground.Water))
        {
            foreach ((float dx, float dy) in (ReadOnlySpan<(float, float)>)[(0, 0), (0.3f, 0), (-0.3f, 0), (0, 0.3f), (0, -0.3f)])
            {
                (float x, float y) = (cell.X + 0.5f + dx, cell.Y + 0.6f + dy);

                if (movement.Fits(map, x, y, true))
                {
                    (player.X, player.Y) = (x, y);
                    player.Afloat = true;
                    player.Mounted = false;
                    player.Moving = false;
                    player.Dash = null;
                    context.Sound("splash", map.Id, x, y);
                    return true;
                }
            }
        }

        return false;
    }

    /// <inheritdoc />
    public void Land(ISimContext context, PlayerState player, Cell target)
    {
        MapState map = context.State.Maps[player.Map];

        foreach (Cell cell in Around(map, player, target))
        {
            (float x, float y) = (cell.X + 0.5f, cell.Y + 0.6f);

            if (movement.Fits(map, x, y))
            {
                (player.X, player.Y) = (x, y);
                player.Afloat = false;
                player.Moving = false;
                context.Sound("splash", map.Id, x, y);
                return;
            }
        }

        context.Toast(player.Id, "Row closer to the bank to step ashore.");
    }

    // The tile pointed at if it is near, then straight ahead, then all round, nearest first.
    private IEnumerable<Cell> Around(MapState map, PlayerState player, Cell target)
    {
        Cell here = map.Underfoot(player.X, player.Y);
        (int faceX, int faceY) = player.Facing switch { Direction.Left => (-1, 0), Direction.Right => (1, 0), Direction.Up => (0, -1), _ => (0, 1) };

        if (MathF.Abs(target.X + 0.5f - player.X) <= reach && MathF.Abs(target.Y + 0.5f - player.Y) <= reach)
        {
            yield return target;
        }

        for (int step = 1; step <= 3; step++)
        {
            yield return new Cell(here.X + (faceX * step), here.Y + (faceY * step));
        }

        IEnumerable<Cell> round =
            from dy in Enumerable.Range(-2, 5)
            from dx in Enumerable.Range(-2, 5)
            where dx != 0 || dy != 0
            orderby (dx * dx) + (dy * dy)
            select new Cell(here.X + dx, here.Y + dy);

        foreach (Cell cell in round)
        {
            yield return cell;
        }
    }
}
