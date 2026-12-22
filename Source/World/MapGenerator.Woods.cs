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
            if (map.Headroom(cell, tree))
            {
                map.Objects[map.Index(cell)] = tree;
            }
            else
            {
                bare.Add(map.Index(cell));
            }
        }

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
            bool wide = !wet && cell.X + 1 < map.Width && bare.Contains(index + 1) && map.GroundAt(cell with { X = cell.X + 1 }) != Ground.Water && random.Next(5) > 0;
            IReadOnlyList<string> low = wet ? shallows : catalog.Biomes.GetValueOrDefault(map.AreaAt(cell))?.Underwood ?? underwood;
            map.Objects[index] = new MapObject { Kind = ObjectKind.Scenery, Item = wide ? "bush" : low[random.Next(low.Count)], Health = 1 };
        }

        return map;
    }
}
