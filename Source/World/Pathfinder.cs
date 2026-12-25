namespace Markwardt.TownSim;

/// <summary>Finds a walkable way between tiles.</summary>
internal interface IPathfinder
{
    /// <summary>Finds the shortest way.</summary>
    /// <param name="map">The map.</param>
    /// <param name="from">The start.</param>
    /// <param name="to">The goal.</param>
    /// <returns>The tiles to step on after the start, empty when there is no way.</returns>
    List<Cell> Find(MapState map, Cell from, Cell to);
}

/// <inheritdoc />
internal sealed class Pathfinder : IPathfinder
{
    private readonly Cell[] steps = [new(1, 0), new(-1, 0), new(0, 1), new(0, -1)];

    /// <inheritdoc />
    public List<Cell> Find(MapState map, Cell from, Cell to)
    {
        PriorityQueue<Cell, int> open = new();
        // The cost of reaching a tile and the tile it was reached from.
        Dictionary<Cell, (int Cost, Cell From)> reached = new() { [from] = (0, from) };
        open.Enqueue(from, 0);

        while (open.Count > 0 && reached.Count < 6000)
        {
            Cell current = open.Dequeue();

            if (current == to)
            {
                List<Cell> path = [];

                for (Cell at = to; at != from; at = reached[at].From)
                {
                    path.Add(at);
                }

                path.Reverse();
                return path;
            }

            int total = reached[current].Cost + 1;

            foreach (Cell step in steps)
            {
                Cell next = new(current.X + step.X, current.Y + step.Y);

                // What is already known is asked first, as it costs far less than whether a tile can be walked.
                if (!map.Contains(next) || (reached.TryGetValue(next, out (int Cost, Cell From) known) && known.Cost <= total) || (next != to && map.IsBlocked(next)))
                {
                    continue;
                }

                reached[next] = (total, current);
                open.Enqueue(next, total + Math.Abs(next.X - to.X) + Math.Abs(next.Y - to.Y));
            }
        }

        return [];
    }
}
