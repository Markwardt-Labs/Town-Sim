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
        Dictionary<Cell, Cell> came = [];
        Dictionary<Cell, int> cost = new() { [from] = 0 };
        open.Enqueue(from, 0);

        while (open.Count > 0 && cost.Count < 6000)
        {
            Cell current = open.Dequeue();

            if (current == to)
            {
                List<Cell> path = [];

                for (Cell at = to; at != from; at = came[at])
                {
                    path.Add(at);
                }

                path.Reverse();
                return path;
            }

            foreach (Cell step in steps)
            {
                Cell next = new(current.X + step.X, current.Y + step.Y);
                int total = cost[current] + 1;

                if (!map.Contains(next) || (next != to && map.IsBlocked(next)) || (cost.TryGetValue(next, out int known) && known <= total))
                {
                    continue;
                }

                cost[next] = total;
                came[next] = current;
                open.Enqueue(next, total + Math.Abs(next.X - to.X) + Math.Abs(next.Y - to.Y));
            }
        }

        return [];
    }
}
