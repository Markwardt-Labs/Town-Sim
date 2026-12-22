namespace Markwardt.TownSim;

internal sealed partial class MapGenerator
{
    private readonly IReadOnlyList<string> underwood = ["rock", "rock", "stump"];

    private readonly IReadOnlyList<string> shallows = ["rock", "reeds"];

    // The woods' edge is laid a tree to a tile, so that it walls the land in whatever shape it takes. Once all else is laid it is thinned to the room real trees need, and lower growth stands where the rest did, so that no way opens through it.
    private MapState Spaced(MapState map, int seed)
    {
        Random random = new(seed + 14);
        List<(Cell Cell, MapObject Tree)> edge = [.. map.Objects.Where(pair => pair.Value.Kind == ObjectKind.Scenery && pair.Value.IsTree).OrderBy(pair => pair.Key).Select(pair => (map.CellAt(pair.Key), pair.Value))];

        foreach ((Cell cell, MapObject _) in edge)
        {
            map.Objects.Remove(map.Index(cell));
        }

        // Swept from one corner, which keeps nearly as many as there is room for, but raggedly, so that they do not stand in ruled rows.
        SortedSet<int> bare = [];

        foreach ((Cell cell, MapObject tree) in edge.OrderBy(found => found.Cell.X + found.Cell.Y + random.Next(5)).ToList())
        {
            // No tree grows out of the water.
            if (map.GroundAt(cell) != Ground.Water && map.Headroom(cell, tree))
            {
                map.Objects[map.Index(cell)] = tree;
            }
            else
            {
                bare.Add(map.Index(cell));
            }
        }

        // On water a line of rocks and reeds stands along the side a boat could come from, and behind it the sea is mostly open.
        HashSet<int> wall = [.. bare.Where(index => map.GroundAt(map.CellAt(index)) == Ground.Water && map.ObjectAt(map.CellAt(index)) is null)];
        List<int> behind = [.. wall.Where(index => !Around(map.CellAt(index)).Any(side => map.Contains(side) && map.GroundAt(side) == Ground.Water && map.ObjectAt(side) is null && !wall.Contains(map.Index(side))))];
        // Some stand on behind it, so that it reads as a reef rather than as a fence.
        bare.ExceptWith(behind.Where(_ => random.Next(3) > 0));

        foreach (int index in bare)
        {
            Cell cell = map.CellAt(index);

            // A bush from the west may cover it already, and rock walls well enough by itself.
            if (map.ObjectAt(cell) is not null || map.GroundAt(cell).IsRockCliff)
            {
                continue;
            }

            // No bush grows out of the water, but what stands there still keeps boats out.
            bool wet = map.GroundAt(cell) == Ground.Water;

            // Reeds keep to the shallows by the land; out on the open water only rocks show.
            bool deep = wet && Around(cell).All(side => !map.Contains(side) || map.GroundAt(side) is Ground.Water or Ground.Void);
            bool wide = !wet && cell.X + 1 < map.Width && bare.Contains(index + 1) && map.GroundAt(cell with { X = cell.X + 1 }) != Ground.Water && random.Next(5) > 0;
            IReadOnlyList<string> low = wet ? (deep ? [shallows[0]] : shallows) : catalog.Biomes.GetValueOrDefault(map.AreaAt(cell))?.Underwood ?? underwood;
            map.Objects[index] = new MapObject { Kind = ObjectKind.Scenery, Item = wide ? "bush" : low[random.Next(low.Count)], Health = 1 };
        }

        return map;
    }

    private IEnumerable<Cell> Around(Cell cell)
        => Enumerable.Range(-1, 3).SelectMany(y => Enumerable.Range(-1, 3).Select(x => new Cell(cell.X + x, cell.Y + y))).Where(side => side != cell);
}
