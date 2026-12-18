namespace Markwardt.TownSim;

/// <summary>One area of a map, which is what growth, spawning and the like work on.</summary>
/// <param name="map">The map.</param>
/// <param name="id">The identifier of the area.</param>
internal sealed class Zone(MapState map, string id)
{
    private readonly int at = map.Areas.FindIndex(found => found.Id == id);

    private List<Cell>? cells;

    /// <summary>Gets the map the area is part of.</summary>
    public MapState Map => map;

    /// <summary>Gets the identifier of the area.</summary>
    public string Id => id;

    /// <summary>Gets the tile that the coordinates of the area are counted from.</summary>
    public Cell Origin => map.Origin(id);

    /// <summary>Gets the tiles of the area that are not void, which the gaps round big areas are full of.</summary>
    public IReadOnlyList<Cell> Cells => cells ??= [.. map.CellsOf(id).Where(cell => map.GroundAt(cell) != Ground.Void)];

    /// <summary>Gets the objects that stand in the area, by tile index.</summary>
    public IEnumerable<KeyValuePair<int, MapObject>> Objects
        => map.Areas.Count == 0 ? map.Objects : map.Objects.Where(pair => Holds(pair.Key));

    /// <summary>Tells whether a tile belongs to the area.</summary>
    /// <param name="index">The index of the tile.</param>
    /// <returns>True when it does.</returns>
    public bool Holds(int index)
        => map.Areas.Count == 0 || (index >= 0 && index < map.AreaTiles.Length && map.AreaTiles[index] == at);

    /// <summary>Tells whether a tile belongs to the area.</summary>
    /// <param name="cell">The tile.</param>
    /// <returns>True when it does.</returns>
    public bool Holds(Cell cell)
        => map.Contains(cell) && Holds(map.Index(cell));

    /// <summary>Gets a tile in the coordinates the area was authored in.</summary>
    /// <param name="cell">The tile on the map.</param>
    /// <returns>The column and row counted from the area's corner.</returns>
    public (int X, int Y) Local(Cell cell)
        => (cell.X - Origin.X, cell.Y - Origin.Y);

    /// <summary>Picks a tile of the area at random, keeping off the edge of the map.</summary>
    /// <param name="random">The dice.</param>
    /// <param name="margin">How many tiles from the edge of the map it must lie.</param>
    /// <returns>The tile, or null when the area has none to spare.</returns>
    public Cell? Pick(Random random, int margin)
    {
        for (int attempt = 0; attempt < 8 && Cells.Count > 0; attempt++)
        {
            Cell cell = Cells[random.Next(Cells.Count)];

            if (cell.X >= margin && cell.Y >= margin && cell.X < map.Width - margin && cell.Y < map.Height - margin)
            {
                return cell;
            }
        }

        return null;
    }
}

/// <summary>Questions asked of the areas of a game.</summary>
internal static class ZoneExtensions
{
    extension(GameState state)
    {
        /// <summary>Gets every area of every map.</summary>
        /// <returns>The areas, map by map in a steady order.</returns>
        public IEnumerable<Zone> Zones()
            => state.Maps.Values.SelectMany(map => map.AreaIds.Select(area => new Zone(map, area)));

        /// <summary>Finds an area by its identifier.</summary>
        /// <param name="area">The identifier.</param>
        /// <returns>The area, or null when none is held by that name.</returns>
        public Zone? ZoneOf(string area)
            => state.MapOf(area) is { } map ? new Zone(map, area) : null;
    }
}
