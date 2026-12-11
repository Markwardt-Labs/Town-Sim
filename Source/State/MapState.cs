namespace Markwardt.TownSim;

/// <summary>One area: its ground and everything on it.</summary>
internal sealed class MapState
{
    /// <summary>Gets or sets the identifier.</summary>
    public string Id { get; set; } = "";

    /// <summary>Gets or sets what sets a mine floor apart: "grotto", "crystal", "fossil", "infested", or empty.</summary>
    public string Theme { get; set; } = "";

    /// <summary>Gets or sets the width in tiles.</summary>
    public int Width { get; set; }

    /// <summary>Gets or sets the height in tiles.</summary>
    public int Height { get; set; }

    /// <summary>Gets or sets the ground, row by row.</summary>
    public byte[] Tiles { get; set; } = [];

    /// <summary>Gets or sets the objects by tile index.</summary>
    public Dictionary<int, MapObject> Objects { get; set; } = [];

    /// <summary>Gets or sets the tilled soil by tile index.</summary>
    public Dictionary<int, SoilState> Soil { get; set; } = [];

    /// <summary>Gets or sets the buildings.</summary>
    public List<BuildingState> Buildings { get; set; } = [];

    /// <summary>Gets or sets the ways out.</summary>
    public List<Warp> Warps { get; set; } = [];

    /// <summary>Gets or sets the named places villagers and events use.</summary>
    public Dictionary<string, Cell> Places { get; set; } = [];

    /// <summary>Gets a value indicating whether it is under a roof, a hill or the sea.</summary>
    [JsonIgnore]
    public bool IsIndoors => Id is "home" or "greenhouse" or "reef" or "arena" or "tavern_room" or "seacave" || Id.StartsWith("house_", StringComparison.Ordinal) || Id.IsUnderground;

    /// <summary>Gets whether a tile is on the map.</summary>
    /// <param name="cell">The tile.</param>
    /// <returns>True when inside.</returns>
    public bool Contains(Cell cell)
        => cell.X >= 0 && cell.Y >= 0 && cell.X < Width && cell.Y < Height;

    /// <summary>Gets the index of a tile.</summary>
    /// <param name="cell">The tile.</param>
    /// <returns>The index.</returns>
    public int Index(Cell cell)
        => (cell.Y * Width) + cell.X;

    /// <summary>Gets the tile of an index.</summary>
    /// <param name="index">The index.</param>
    /// <returns>The tile.</returns>
    public Cell CellAt(int index)
        => new(index % Width, index / Width);

    /// <summary>Gets the ground of a tile; outside the map it is the void.</summary>
    /// <param name="cell">The tile.</param>
    /// <returns>The ground.</returns>
    public Ground GroundAt(Cell cell)
        => Contains(cell) ? (Ground)Tiles[Index(cell)] : Ground.Void;

    /// <summary>Changes the ground of a tile.</summary>
    /// <param name="cell">The tile.</param>
    /// <param name="ground">The ground.</param>
    public void SetGround(Cell cell, Ground ground)
    {
        if (Contains(cell))
        {
            Tiles[Index(cell)] = (byte)ground;
        }
    }

    /// <summary>Gets the object on a tile.</summary>
    /// <param name="cell">The tile.</param>
    /// <returns>The object, or null.</returns>
    public MapObject? ObjectAt(Cell cell)
        => Contains(cell) && Objects.TryGetValue(Index(cell), out MapObject? found) ? found : null;

    /// <summary>Gets the tilled soil of a tile.</summary>
    /// <param name="cell">The tile.</param>
    /// <returns>The soil, or null.</returns>
    public SoilState? SoilAt(Cell cell)
        => Contains(cell) && Soil.TryGetValue(Index(cell), out SoilState? found) ? found : null;

    /// <summary>Gets the building on a tile.</summary>
    /// <param name="cell">The tile.</param>
    /// <returns>The building, or null.</returns>
    public BuildingState? BuildingAt(Cell cell)
        => Buildings.FirstOrDefault(building => building.Covers(cell));

    /// <summary>Gets whether characters cannot walk on a tile.</summary>
    /// <param name="cell">The tile.</param>
    /// <returns>True when blocked.</returns>
    public bool IsBlocked(Cell cell)
        => GroundAt(cell) is Ground.Water or Ground.Wall or Ground.Void or Ground.CaveWall or Ground.SandWall or Ground.Chasm or Ground.Crag or Ground.Lava or Ground.Cliff or Ground.Bluff
            || BuildingAt(cell) is not null
            || (ObjectAt(cell) is { } found && Blocks(found));

    /// <summary>Tells whether snow lies on a tile, to be gathered and built with.</summary>
    /// <param name="cell">The tile.</param>
    /// <param name="season">The season.</param>
    /// <returns>Whether the ground there is under snow.</returns>
    public bool SnowLies(Cell cell, Season season)
        => !IsIndoors && Id is not ("dunes" or "isle") && GroundAt(cell) switch
        {
            Ground.Snow => true,
            Ground.Grass or Ground.Alpine => season == Season.Winter,
            _ => false,
        };

    /// <summary>Tells whether a tile is sand that can be built with: out of doors, and not frozen.</summary>
    /// <param name="cell">The tile.</param>
    /// <param name="season">The season.</param>
    /// <returns>Whether a castle can be heaped there.</returns>
    public bool SandLies(Cell cell, Season season)
        => !IsIndoors && GroundAt(cell) == Ground.Sand && (season != Season.Winter || Id == "isle");

    /// <summary>Gets whether one standing on a tile is in or beside a hot spring.</summary>
    /// <param name="cell">The tile stood on.</param>
    /// <returns>True when warmed.</returns>
    public bool Warms(Cell cell)
        => Enumerable.Range(-1, 3).Any(y => Enumerable.Range(-1, 3).Any(x => GroundAt(new Cell(cell.X + x, cell.Y + y)) == Ground.Spring));

    /// <summary>Gets whether a tile is in or beside a bathing pool, where nothing is left standing so that the water can always be reached.</summary>
    /// <param name="cell">The tile.</param>
    /// <returns>True when it touches a pool.</returns>
    public bool BesidePool(Cell cell)
        => Enumerable.Range(-1, 3).Any(y => Enumerable.Range(-1, 3).Any(x => GroundAt(new Cell(cell.X + x, cell.Y + y)) == Ground.Onsen));

    /// <summary>Gets whether one standing on a tile is in or beside the bubbles of a vent.</summary>
    /// <param name="cell">The tile stood on.</param>
    /// <returns>True when there is air to be had.</returns>
    public bool Breathes(Cell cell)
        => Enumerable.Range(-1, 3).Any(y => Enumerable.Range(-1, 3).Any(x => GroundAt(new Cell(cell.X + x, cell.Y + y)) == Ground.Vent));

    /// <summary>Gets the tile to stand on when one is wanted: that one, or the open tile nearest it.</summary>
    /// <param name="wanted">The tile wanted.</param>
    /// <returns>The tile.</returns>
    public Cell OpenNear(Cell wanted)
        => !IsBlocked(wanted)
            ? wanted
            : Enumerable.Range(0, Width * Height)
                .Select(CellAt)
                .Where(cell => !IsBlocked(cell))
                .OrderBy(cell => Math.Abs(cell.X - wanted.X) + Math.Abs(cell.Y - wanted.Y))
                .DefaultIfEmpty(wanted)
                .First();

    private bool Blocks(MapObject found)
        => found.Kind switch
        {
            ObjectKind.Weed or ObjectKind.Forage or ObjectKind.Sapling or ObjectKind.LadderDown or ObjectKind.DigSpot or ObjectKind.Trap or ObjectKind.Keepsake or ObjectKind.Figure => false,
            ObjectKind.Placed => !found.Item.IsWalkThrough,
            ObjectKind.Scenery => found.Item != "desert_bones",
            _ => true,
        };

    /// <summary>Gets how many trees a map has room for before it stops seeding itself, or 0 where none come up.</summary>
    [JsonIgnore]
    public int Woodland => Id switch { "settlement" => 200, "forest" => 340, "river" => 100, "ruins" => 90, _ => 0 };

    /// <summary>Gets how many trees and saplings stand on the map.</summary>
    [JsonIgnore]
    public int Woods => Objects.Values.Count(found => found.Kind is ObjectKind.Tree or ObjectKind.Sapling);
}

/// <summary>Questions asked of a map by its identifier.</summary>
internal static class MapStateExtensions
{
    extension(string map)
    {
        /// <summary>Gets a value indicating whether it names a floor of the mine.</summary>
        public bool IsMine => map.StartsWith("mine", StringComparison.Ordinal);

        /// <summary>Gets a value indicating whether it names a floor of the Sunken Barrow.</summary>
        public bool IsBarrow => map.StartsWith("barrow", StringComparison.Ordinal);

        /// <summary>Gets a value indicating whether it names a dungeon floor, which is made afresh each day.</summary>
        public bool IsUnderground => map.IsMine || map.IsBarrow;

        /// <summary>Gets how deep a dungeon floor lies, from 1.</summary>
        public int FloorNumber => int.Parse(map[(map.IsMine ? 4 : 6)..]);
    }
}
