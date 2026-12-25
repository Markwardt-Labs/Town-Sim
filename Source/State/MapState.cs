namespace Markwardt.TownSim;

/// <summary>One map, a part of the world that is not joined to the others except by warps: its ground and everything on it, cut into areas where it is big enough.</summary>
internal sealed class MapState
{
    private readonly int widest = 3;

    /// <summary>Gets or sets the identifier.</summary>
    public string Id { get; set; } = "";

    /// <summary>Gets or sets what sets a mine floor apart: "grotto", "crystal", "fossil", "infested", "flooded", "clockwork", or empty.</summary>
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

    /// <summary>Gets or sets the areas the map is cut into, none where the whole map is one area named like the map.</summary>
    public List<AreaState> Areas { get; set; } = [];

    /// <summary>Gets or sets which area each tile belongs to, as an index into the areas; empty where there are none.</summary>
    public byte[] AreaTiles { get; set; } = [];

    /// <summary>Gets or sets the areas a joined player holds; empty where the whole map is held, as the host does.</summary>
    public List<string> Held { get; set; } = [];

    /// <summary>Gets the identifiers of the areas.</summary>
    [JsonIgnore]
    public IEnumerable<string> AreaIds => Areas.Count == 0 ? [Id] : Areas.Select(area => area.Id);

    /// <summary>Gets the area a tile belongs to.</summary>
    /// <param name="cell">The tile.</param>
    /// <returns>The identifier of the area, or an empty one for a tile off the map.</returns>
    public string AreaAt(Cell cell)
        => Areas.Count == 0 ? Id : Contains(cell) && AreaTiles.Length == Tiles.Length && AreaTiles[Index(cell)] is byte at && at < Areas.Count ? Areas[at].Id : "";

    /// <summary>Gets the area a position belongs to.</summary>
    /// <param name="x">The column position.</param>
    /// <param name="y">The row position.</param>
    /// <returns>The identifier of the area.</returns>
    public string AreaAt(float x, float y)
        => AreaAt(new Cell((int)MathF.Floor(x), (int)MathF.Floor(y)));

    /// <summary>Tells whether an area is part of the map.</summary>
    /// <param name="area">The identifier.</param>
    /// <returns>True when it is.</returns>
    public bool Has(string area)
    {
        if (Areas.Count == 0)
        {
            return area == Id;
        }

        foreach (AreaState found in Areas)
        {
            if (found.Id == area)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Tells whether an area is held, which is always so on the host.</summary>
    /// <param name="area">The identifier.</param>
    /// <returns>True when its tiles are here.</returns>
    public bool HoldsArea(string area)
        => Held.Count == 0 || Held.Contains(area);

    /// <summary>Gets the areas that touch an area.</summary>
    /// <param name="area">The identifier.</param>
    /// <returns>The identifiers of its neighbors in the same map.</returns>
    public IReadOnlyList<string> BordersOf(string area)
        => Areas.FirstOrDefault(found => found.Id == area)?.Borders ?? [];

    /// <summary>Gets the tile that the coordinates of an area are counted from.</summary>
    /// <param name="area">The identifier.</param>
    /// <returns>The tile; the map's own corner when it has no areas.</returns>
    public Cell Origin(string area)
    {
        foreach (AreaState found in Areas)
        {
            if (found.Id == area)
            {
                return found.Origin;
            }
        }

        return new Cell(0, 0);
    }

    /// <summary>Gets the tile at coordinates counted from the corner of an area.</summary>
    /// <param name="area">The identifier.</param>
    /// <param name="x">The column within the area's layout.</param>
    /// <param name="y">The row within the area's layout.</param>
    /// <returns>The tile on the map.</returns>
    public Cell At(string area, int x, int y)
        => new(Origin(area).X + x, Origin(area).Y + y);

    /// <summary>Gets the tiles of an area.</summary>
    /// <param name="area">The identifier.</param>
    /// <returns>The tiles, row by row.</returns>
    public IEnumerable<Cell> CellsOf(string area)
    {
        if (Areas.Count == 0)
        {
            return area == Id ? Enumerable.Range(0, Width * Height).Select(CellAt) : [];
        }

        int at = Areas.FindIndex(found => found.Id == area);
        return at < 0 ? [] : Enumerable.Range(0, AreaTiles.Length).Where(index => AreaTiles[index] == at).Select(CellAt);
    }

    /// <summary>Gets the tiles of an area that are not void, which the gaps round big areas are full of.</summary>
    /// <param name="area">The identifier.</param>
    /// <returns>A new list of them, row by row.</returns>
    public List<Cell> LandOf(string area)
    {
        List<Cell> found = [];

        if (Areas.Count == 0)
        {
            for (int index = 0; area == Id && index < Width * Height; index++)
            {
                Gather(found, index);
            }

            return found;
        }

        int at = Areas.FindIndex(known => known.Id == area);

        if (at < 0)
        {
            return found;
        }

        // A big map is mostly other areas, which are skipped over a run at a time rather than asked about tile by tile.
        ReadOnlySpan<byte> owners = AreaTiles;

        for (int index = 0; index < owners.Length; index++)
        {
            int ahead = owners[index..].IndexOf((byte)at);

            if (ahead < 0)
            {
                break;
            }

            for (index += ahead; index < owners.Length && owners[index] == at; index++)
            {
                Gather(found, index);
            }
        }

        return found;
    }

    /// <summary>Gets where a named place is.</summary>
    /// <param name="area">The area it belongs to.</param>
    /// <param name="name">The name.</param>
    /// <returns>The key it is kept under.</returns>
    public string PlaceKey(string area, string name)
        => Areas.Count == 0 ? name : $"{area}:{name}";

    /// <summary>Gets the tile of a named place.</summary>
    /// <param name="area">The area it belongs to.</param>
    /// <param name="name">The name.</param>
    /// <returns>The tile; a missing place is an error.</returns>
    public Cell PlaceOf(string area, string name)
        => Places[PlaceKey(area, name)];

    /// <summary>Looks for the tile of a named place.</summary>
    /// <param name="area">The area it belongs to.</param>
    /// <param name="name">The name.</param>
    /// <param name="cell">The tile, when found.</param>
    /// <returns>True when there is such a place.</returns>
    public bool TryPlace(string area, string name, out Cell cell)
        => Places.TryGetValue(PlaceKey(area, name), out cell);

    /// <summary>Gets or sets a value indicating whether it is the inside of a tent: canvas walls, a groundcloth and a sleeping bag.</summary>
    public bool Tent { get; set; }

    /// <summary>Gets a value indicating whether it is under a roof, a hill or the sea.</summary>
    [JsonIgnore]
    public bool IsIndoors => Id is "home" or "greenhouse" or "coop" or "barn" or "reef" or "arena" or "tavern_room" or "seacave" || Id.StartsWith("house_", StringComparison.Ordinal) || Id.IsUnderground;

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

    /// <summary>Gets the object on a tile. One whose foot is wider than a tile, such as a bush or a bench, is kept at its left tile and stands on those to the right as well.</summary>
    /// <param name="cell">The tile.</param>
    /// <returns>The object, or null.</returns>
    public MapObject? ObjectAt(Cell cell)
        => !Contains(cell) ? null : Objects.TryGetValue(Index(cell), out MapObject? found) ? found : Covering(cell);

    /// <summary>Gets the tile that what stands on a tile is kept at.</summary>
    /// <param name="cell">The tile.</param>
    /// <returns>The westmost tile of a wide thing that reaches over the tile, and otherwise the tile itself.</returns>
    public Cell Anchor(Cell cell)
    {
        if (!Contains(cell) || Objects.ContainsKey(Index(cell)))
        {
            return cell;
        }

        for (int back = 1; back <= cell.X && back < widest; back++)
        {
            if (Objects.TryGetValue(Index(cell) - back, out MapObject? west))
            {
                return west.Width > back ? cell with { X = cell.X - back } : cell;
            }
        }

        return cell;
    }

    /// <summary>Sets a thing down, taking away whatever stood on any tile its foot takes.</summary>
    /// <param name="cell">The tile it is kept at, the westmost it takes.</param>
    /// <param name="thing">The thing.</param>
    public void SetDown(Cell cell, MapObject thing)
    {
        for (int step = 0; step < thing.Width; step++)
        {
            Remove(cell with { X = cell.X + step });
        }

        Objects[Index(cell)] = thing;
    }

    /// <summary>Takes away whatever stands on a tile, if anything does.</summary>
    /// <param name="cell">The tile.</param>
    /// <returns>The tile it was kept at, which is the one that changed.</returns>
    public Cell Remove(Cell cell)
    {
        Cell anchor = Anchor(cell);

        if (Contains(anchor))
        {
            Objects.Remove(Index(anchor));
        }

        return anchor;
    }

    /// <summary>Tells whether a thing could be set down on a tile: every tile its foot takes is open ground with nothing on it, and whatever rises above runs into no other thing and no building.</summary>
    /// <param name="cell">The tile it would be kept at.</param>
    /// <param name="thing">The thing.</param>
    /// <returns>True when all the space it fills is free.</returns>
    public bool Fits(Cell cell, MapObject thing)
        => thing.Solid.Where(part => part.Z == 0).Select(part => new Cell(cell.X + part.X, cell.Y + part.Y))
            .All(at => Contains(at) && !Impassable(at) && ObjectAt(at) is null && !Soil.ContainsKey(Index(at)) && !Warps.Any(warp => warp.From == at))
            && Headroom(cell, thing);

    /// <summary>Tells whether whatever of a thing rises above its foot would run into no other thing and no building, if it were kept at a tile.</summary>
    /// <param name="cell">The tile it would be kept at.</param>
    /// <param name="thing">The thing.</param>
    /// <returns>True when all the space it fills above the ground is free.</returns>
    public bool Headroom(Cell cell, MapObject thing)
        => thing.Solid.Where(part => part.Z > 0).All(part => BuildingAt(new Cell(cell.X + part.X, cell.Y + part.Y)) is null && !Filled(new Cell(cell.X + part.X, cell.Y + part.Y), part.Z));

    /// <summary>Takes away every wild tree and bush that has not the room it needs, as where later building laid something in its way, keeping them in the order of their tiles.</summary>
    public void Thin()
    {
        List<(int Index, MapObject Thing)> wild = [.. Objects.Where(pair => pair.Value.Kind is ObjectKind.Tree or ObjectKind.Bush).OrderBy(pair => pair.Key).Select(pair => (pair.Key, pair.Value))];

        foreach ((int index, MapObject _) in wild)
        {
            Objects.Remove(index);
        }

        foreach ((int index, MapObject thing) in wild.Where(found => Fits(CellAt(found.Index), found.Thing)))
        {
            Objects[index] = thing;
        }
    }

    /// <summary>Tells whether something on the map is, or will grow into, a tree.</summary>
    /// <param name="thing">The object.</param>
    /// <returns>True for a tree, a fruit tree, a sapling and a tree of the woods' edge.</returns>
    public bool Tall(MapObject thing)
        => thing.IsTree;

    /// <summary>Gets which neighbours of a fence, hedge or wall stand in the same run, so that a view can draw it running towards them.</summary>
    /// <param name="cell">The tile.</param>
    /// <returns>A bitmask of north 1, east 2, south 4 and west 8 for the neighbours of the same kind, or 0 when the tile holds nothing that joins.</returns>
    public int Joined(Cell cell)
    {
        if (ObjectAt(cell) is not { Kind: ObjectKind.Placed, Item: { } item } || !item.IsJoined)
        {
            return 0;
        }

        int mask = 0;

        for (int side = 0; side < 4; side++)
        {
            (int x, int y) = side switch { 0 => (0, -1), 1 => (1, 0), 2 => (0, 1), _ => (-1, 0) };

            if (ObjectAt(new Cell(cell.X + x, cell.Y + y)) is { Kind: ObjectKind.Placed } beside && beside.Item == item)
            {
                mask |= 1 << side;
            }
        }

        return mask;
    }

    /// <summary>Gets the tilled soil of a tile.</summary>
    /// <param name="cell">The tile.</param>
    /// <returns>The soil, or null.</returns>
    public SoilState? SoilAt(Cell cell)
        => Contains(cell) && Soil.TryGetValue(Index(cell), out SoilState? found) ? found : null;

    /// <summary>Gets the building on a tile.</summary>
    /// <param name="cell">The tile.</param>
    /// <returns>The building, or null.</returns>
    public BuildingState? BuildingAt(Cell cell)
    {
        foreach (BuildingState building in Buildings)
        {
            if (building.Covers(cell))
            {
                return building;
            }
        }

        return null;
    }

    /// <summary>Gets whether characters cannot walk on a tile.</summary>
    /// <param name="cell">The tile.</param>
    /// <returns>True when blocked.</returns>
    public bool IsBlocked(Cell cell)
    {
        // Asked for thousands of tiles by a search, so what stands there is looked up once and the buildings are gone through last.
        if (SolidGround(cell))
        {
            return true;
        }

        MapObject? found = ObjectAt(cell);
        return (found is not null && (found.Kind == ObjectKind.Bed || Blocks(found)))
            || ObjectAt(new Cell(cell.X, cell.Y - 1)) is { Kind: ObjectKind.Bed }
            || BuildingAt(cell) is not null;
    }

    /// <summary>Tells whether a walker's feet at a height are behind the thing standing on a tile. Only the foot of a tree, a rock, a fence or the like is solid to farmers, so that they can step up close behind it; ground, buildings and beds fill their tiles.</summary>
    /// <param name="cell">The tile.</param>
    /// <param name="y">The row position of the feet.</param>
    /// <returns>True when something stands there and the feet have not reached its foot.</returns>
    public bool Behind(Cell cell, float y)
        // The open strip and the box under a walker's feet must together stay shallower than that box, or it could slip between two things that stand one above the other.
        => y < cell.Y + 0.25f && !Impassable(cell) && ObjectAt(cell) is { } found && Blocks(found);

    /// <summary>Gets the tile a farmer stands on, which tools, prompts and throws are aimed from. One who has stepped up behind a thing is still on the tile above it.</summary>
    /// <param name="x">The column position.</param>
    /// <param name="y">The row position.</param>
    /// <returns>The tile.</returns>
    public Cell Underfoot(float x, float y)
    {
        Cell cell = new((int)MathF.Floor(x), (int)MathF.Floor(y - 0.1f));
        return Behind(cell, y) ? cell with { Y = cell.Y - 1 } : cell;
    }

    /// <summary>Finds the bed that covers a tile. A bed is two tiles deep, so as to lie on the floor clear of the wall it stands against: its head on the tile it is kept at and its foot on the one below.</summary>
    /// <param name="cell">The tile.</param>
    /// <returns>The tile the bed is kept at, or null where none lies.</returns>
    public Cell? BedAt(Cell cell)
        => ObjectAt(cell) is { Kind: ObjectKind.Bed } ? cell
            : ObjectAt(new Cell(cell.X, cell.Y - 1)) is { Kind: ObjectKind.Bed } ? new Cell(cell.X, cell.Y - 1)
            : null;

    /// <summary>Tells whether a boat can be on a tile: water with nothing standing in it but what drifts there.</summary>
    /// <param name="cell">The tile.</param>
    /// <returns>Whether it is open to a boat.</returns>
    public bool Floats(Cell cell)
        => GroundAt(cell) == Ground.Water && BuildingAt(cell) is null && ObjectAt(cell) is null or { Kind: ObjectKind.Forage };

    /// <summary>Tells whether a picture can hang on a tile: a wall under a roof with floor to stand on below it.</summary>
    /// <param name="cell">The tile.</param>
    /// <returns>Whether it is such a wall.</returns>
    public bool HangsAt(Cell cell)
        => IsIndoors && !Id.IsUnderground && Contains(cell) && GroundAt(cell) == Ground.Wall
            && Contains(cell with { Y = cell.Y + 1 }) && GroundAt(cell with { Y = cell.Y + 1 }) is not (Ground.Wall or Ground.Void);

    /// <summary>Tells what comes down on the map: nothing under a roof, only snow on the peak, and never snow in the warm south.</summary>
    /// <param name="weather">The day's weather.</param>
    /// <param name="area">The area.</param>
    /// <returns>The weather as it is felt there.</returns>
    public Weather Falling(Weather weather, string area)
        => IsIndoors || Id == "skyholm" || (area is "dunes" or "isle" or "volcano" or "corsair" or "mangrove" or "cinder" && weather == Weather.Snow) ? Weather.Sunny
            : area is "frostpeak" or "glacier" && weather is Weather.Rain or Weather.Storm ? Weather.Snow
            : weather;

    /// <summary>Tells whether snow lies on a tile, to be gathered and built with.</summary>
    /// <param name="cell">The tile.</param>
    /// <param name="season">The season.</param>
    /// <returns>Whether the ground there is under snow.</returns>
    public bool SnowLies(Cell cell, Season season)
        => !IsIndoors && AreaAt(cell) is not ("dunes" or "isle" or "skyholm" or "corsair" or "mangrove" or "cinder") && GroundAt(cell) switch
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
        => !IsIndoors && GroundAt(cell) == Ground.Sand && (season != Season.Winter || AreaAt(cell) is "isle" or "corsair");

    /// <summary>Gets whether snow lies on the map: always on the peak, and everywhere else out of doors in winter but the warm south.</summary>
    /// <param name="season">The season.</param>
    /// <param name="area">The area.</param>
    /// <returns>Whether the ground is under snow.</returns>
    public bool Snowbound(Season season, string area)
        => !IsIndoors && (area is "frostpeak" or "glacier" || (season == Season.Winter && area is not ("dunes" or "isle" or "skyholm" or "corsair" or "mangrove" or "cinder")));

    /// <summary>Gets whether one standing on a tile is in or beside a hot spring.</summary>
    /// <param name="cell">The tile stood on.</param>
    /// <returns>True when warmed.</returns>
    public bool Warms(Cell cell)
        => Enumerable.Range(-1, 3).Any(y => Enumerable.Range(-1, 3).Any(x => GroundAt(new Cell(cell.X + x, cell.Y + y)) == Ground.Spring));

    /// <summary>Gets whether a tile is in or beside a bathing pool, where nothing is left standing so that the water can always be reached.</summary>
    /// <param name="cell">The tile.</param>
    /// <returns>True when it touches a pool.</returns>
    public bool BesidePool(Cell cell)
        => Beside(cell, Ground.Onsen);

    /// <summary>Gets whether a tile is in or beside the bubbles of a vent.</summary>
    /// <param name="cell">The tile.</param>
    /// <returns>True when it is by a vent.</returns>
    public bool BesideVent(Cell cell)
        => Beside(cell, Ground.Vent);

    /// <summary>Gets the tile to stand on when one is wanted: that one, or the open tile nearest it.</summary>
    /// <param name="wanted">The tile wanted.</param>
    /// <returns>The tile.</returns>
    public Cell OpenNear(Cell wanted)
    {
        if (!IsBlocked(wanted))
        {
            return wanted;
        }

        // Ring by ring outward, top row first and left before right, which is the order a sorted scan of every tile would give.
        for (int reach = 1; reach <= Width + Height; reach++)
        {
            for (int dy = -reach; dy <= reach; dy++)
            {
                int dx = reach - Math.Abs(dy);

                foreach (int step in dx == 0 ? (int[])[0] : [-dx, dx])
                {
                    Cell cell = new(wanted.X + step, wanted.Y + dy);

                    if (Contains(cell) && !IsBlocked(cell))
                    {
                        return cell;
                    }
                }
            }
        }

        return wanted;
    }

    private bool Beside(Cell cell, Ground ground)
    {
        for (int y = -1; y <= 1; y++)
        {
            for (int x = -1; x <= 1; x++)
            {
                if (GroundAt(new Cell(cell.X + x, cell.Y + y)) == ground)
                {
                    return true;
                }
            }
        }

        return false;
    }

    private void Gather(List<Cell> found, int index)
    {
        Cell cell = CellAt(index);

        if (GroundAt(cell) != Ground.Void)
        {
            found.Add(cell);
        }
    }

    private bool SolidGround(Cell cell)
        => GroundAt(cell) is Ground.Water or Ground.Wall or Ground.Void or Ground.CaveWall or Ground.SandWall or Ground.Chasm or Ground.Crag or Ground.Lava or Ground.Cliff or Ground.Bluff or Ground.Bulkhead;

    private bool Impassable(Cell cell)
        => SolidGround(cell)
            || BuildingAt(cell) is not null
            || BedAt(cell) is not null;

    private bool Filled(Cell at, int storey)
    {
        for (int y = at.Y - 1; y <= at.Y + 1; y++)
        {
            for (int x = at.X - 1; x <= at.X + 1; x++)
            {
                if (Contains(new Cell(x, y)) && Objects.TryGetValue(Index(new Cell(x, y)), out MapObject? other) && other.Solid.Contains(new Voxel(at.X - x, at.Y - y, storey)))
                {
                    return true;
                }
            }
        }

        return false;
    }

    // A wide thing kept to the west that reaches over a tile with nothing of its own.
    private MapObject? Covering(Cell cell)
    {
        for (int back = 1; back <= cell.X && back < widest; back++)
        {
            if (Objects.TryGetValue(Index(cell) - back, out MapObject? west))
            {
                return west.Width > back ? west : null;
            }
        }

        return null;
    }

    private bool Blocks(MapObject found)
        => found.Kind switch
        {
            ObjectKind.Weed or ObjectKind.Forage or ObjectKind.Sapling or ObjectKind.LadderDown or ObjectKind.DigSpot or ObjectKind.Trap or ObjectKind.Keepsake or ObjectKind.Figure or ObjectKind.RainbowEnd or ObjectKind.FairyRing or ObjectKind.TidePool => false,
            ObjectKind.Placed => !found.Item.IsWalkThrough,
            ObjectKind.Scenery => found.Item != "desert_bones",
            _ => true,
        };

    /// <summary>Gets how many trees an area has room for before it stops seeding itself, or 0 where none come up.</summary>
    /// <param name="area">The area.</param>
    /// <returns>The number of trees.</returns>
    public int Woodland(string area)
        => area switch { "settlement" => 450, "forest" => 900, "river" => 250, "ruins" => 180, _ => 0 };

    /// <summary>Gets how many trees and saplings stand in an area.</summary>
    /// <param name="area">The area.</param>
    /// <returns>The number of them.</returns>
    public int Woods(string area)
        => Objects.Count(pair => pair.Value.Kind is ObjectKind.Tree or ObjectKind.Sapling && AreaAt(CellAt(pair.Key)) == area);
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

        /// <summary>Gets a value indicating whether it names a floor of the Undervault.</summary>
        public bool IsVault => map.StartsWith("vault", StringComparison.Ordinal);

        /// <summary>Gets a value indicating whether it names a dungeon floor, which is made afresh each day.</summary>
        public bool IsUnderground => map.IsMine || map.IsBarrow || map.IsVault;

        /// <summary>Gets how deep a dungeon floor lies, from 1.</summary>
        public int FloorNumber => int.Parse(map[(map.IsMine ? 4 : map.IsVault ? 5 : 6)..]);

        /// <summary>Gets a value indicating whether it names a room with a plain wall to hang things on: the tavern, the home or a villager's house.</summary>
        public bool IsRoom => map is "tavern_room" or "home" || map.StartsWith("house_", StringComparison.Ordinal);
    }

    extension(Ground ground)
    {
        /// <summary>Gets a value indicating whether it is rock cliff, the outdoor rock that blocks the way and is never thinner than two tiles.</summary>
        public bool IsRockCliff => ground is Ground.Cliff or Ground.Crag or Ground.Bluff;

        /// <summary>Gets a value indicating whether it is water, a drop, a wall or the void rather than ground a thin cliff would be given back to.</summary>
        public bool IsHard => ground is Ground.Water or Ground.Void or Ground.Chasm or Ground.Lava or Ground.Wall or Ground.CaveWall or Ground.SandWall or Ground.Bulkhead or Ground.Spring or Ground.Onsen;
    }

    extension(MapState map)
    {
        /// <summary>Gets a value indicating whether it has a size, a tile for every cell of it and nothing outside it.</summary>
        public bool IsWhole => map.Width > 0 && map.Height > 0 && map.Tiles.LongLength == (long)map.Width * map.Height
            && map.Objects.Keys.Concat(map.Soil.Keys).All(map.Holds);

        /// <summary>Bends the roads that run straight: a stretch of path up to three tiles wide that keeps to the same columns or rows for eight tiles or more drifts a tile or two to either side and back. Its ends stay put, as does any part by a door, a gate, a way out, a named place or water, so every road still leads where it did.</summary>
        /// <param name="seed">The seed of the bends.</param>
        /// <returns>How many tiles were changed.</returns>
        public int WindRoads(int seed)
        {
            HashSet<Cell> held = [.. map.Places.Values];
            List<(bool Down, int Start, int Across, int Width, int Length)> stretches = [.. map.StraightRoads(true), .. map.StraightRoads(false)];

            return stretches.Sum(stretch => map.Bend(stretch, held, new Random(unchecked((seed * 31) + (stretch.Start * 1009) + (stretch.Across * 7) + (stretch.Down ? 1 : 0)))));
        }

        // The stretches of path that run straight, down the map or across it.
        private List<(bool Down, int Start, int Across, int Width, int Length)> StraightRoads(bool down)
        {
            int lines = down ? map.Height : map.Width;
            int span = down ? map.Width : map.Height;
            Dictionary<(int Across, int Width), (int Start, int Length)> open = [];
            List<(bool Down, int Start, int Across, int Width, int Length)> found = [];

            bool Paved(int across, int along)
                => across >= 0 && across < span && map.GroundAt(down ? new Cell(across, along) : new Cell(along, across)) == Ground.Path;

            void Close((int Across, int Width) key)
            {
                (int start, int length) = open[key];

                if (length >= 8)
                {
                    found.Add((down, start, key.Across, key.Width, length));
                }

                open.Remove(key);
            }

            for (int along = 0; along <= lines; along++)
            {
                HashSet<(int Across, int Width)> here = [];

                for (int across = 0; along < lines && across < span; across++)
                {
                    if (!Paved(across, along) || Paved(across - 1, along))
                    {
                        continue;
                    }

                    int width = 1;

                    while (Paved(across + width, along))
                    {
                        width++;
                    }

                    if (width <= 3)
                    {
                        here.Add((across, width));
                    }
                }

                foreach ((int Across, int Width) key in open.Keys.Where(key => !here.Contains(key)).ToList())
                {
                    Close(key);
                }

                foreach ((int Across, int Width) key in here)
                {
                    open[key] = open.TryGetValue(key, out (int Start, int Length) run) ? (run.Start, run.Length + 1) : (along, 1);
                }
            }

            return found;
        }

        private int Bend((bool Down, int Start, int Across, int Width, int Length) road, HashSet<Cell> held, Random random)
        {
            Cell At(int row, int across)
                => road.Down ? new Cell(across, road.Start + row) : new Cell(road.Start + row, across);

            bool Soft(Cell cell)
                => map.Contains(cell) && map.GroundAt(cell) is Ground.Grass or Ground.Sand or Ground.Stone or Ground.Alpine or Ground.Scree or Ground.Mud or Ground.Dune or Ground.Snow or Ground.Heath or Ground.Tuff or Ground.Ash;

            bool Free(Cell cell)
                => !held.Contains(cell) && !map.Warps.Any(warp => Math.Abs(warp.From.X - cell.X) + Math.Abs(warp.From.Y - cell.Y) <= 3)
                    && !Enumerable.Range(0, 9).Any(at => map.BuildingAt(new Cell(cell.X + (at % 3) - 1, cell.Y + (at / 3) - 1)) is not null);

            // Whether the road can lie a number of tiles aside of where it does on a row: the new tiles open land, and the old ones free to grow over with what is beside them.
            bool Fits(int row, int aside)
            {
                if (aside == 0)
                {
                    return true;
                }

                Cell verge = At(row, aside > 0 ? road.Across - 1 : road.Across + road.Width);

                return Soft(verge) && Enumerable.Range(road.Across, road.Width).Concat(Enumerable.Range(road.Across + aside, road.Width)).All(across =>
                {
                    Cell cell = At(row, across);
                    bool old = across >= road.Across && across < road.Across + road.Width;
                    bool stays = across >= road.Across + aside && across < road.Across + aside + road.Width;

                    if (old && stays)
                    {
                        return true;
                    }

                    return Free(cell) && (old
                        ? map.ObjectAt(cell) is null && !new Cell[] { new(cell.X + 1, cell.Y), new(cell.X - 1, cell.Y), new(cell.X, cell.Y + 1), new(cell.X, cell.Y - 1) }.Any(near => map.Contains(near) && map.GroundAt(near) is Ground.Water or Ground.Bridge)
                        : Soft(cell) && map.ObjectAt(cell) is null or { Kind: ObjectKind.Weed });
                });
            }

            int reach = road.Length >= 16 ? 2 : 1;
            int[] bends = new int[road.Length];
            int drift = 0;

            for (int row = 2; row < road.Length - 2;)
            {
                drift += drift == 0 ? (random.Next(2) * 2) - 1 : Math.Abs(drift) == reach || random.Next(3) > 0 ? -Math.Sign(drift) : Math.Sign(drift);

                for (int left = random.Next(4, 8); left > 0 && row < road.Length - 2; left--, row++)
                {
                    int room = Math.Min(row - 1, road.Length - 2 - row);
                    bends[row] = Math.Clamp(drift, -room, room);
                }
            }

            // Draws back every bend that does not fit, keeping each row within a tile of the next, and each row able to take the last one's place where the two join.
            for (bool changed = true; changed;)
            {
                changed = false;

                for (int row = 0; row < road.Length; row++)
                {
                    int limit = Math.Min(row == 0 ? 0 : Math.Abs(bends[row - 1]), row == road.Length - 1 ? 0 : Math.Abs(bends[row + 1])) + 1;
                    bool fits = Fits(row, bends[row]) && (row == road.Length - 1 || Fits(row + 1, bends[row]));

                    if (bends[row] != 0 && (!fits || Math.Abs(bends[row]) > limit))
                    {
                        bends[row] -= Math.Sign(bends[row]);
                        changed = true;
                    }
                }
            }

            int moved = 0;

            for (int row = 1; row < road.Length; row++)
            {
                int[] now = [bends[row], bends[row - 1]];

                if (now.All(aside => aside == 0))
                {
                    continue;
                }

                HashSet<int> paved = [.. now.SelectMany(aside => Enumerable.Range(road.Across + aside, road.Width))];
                Ground verge = map.GroundAt(At(row, now.Max() > 0 ? road.Across - 1 : road.Across + road.Width));

                for (int across = road.Across - reach; across < road.Across + road.Width + reach; across++)
                {
                    Cell cell = At(row, across);
                    bool old = across >= road.Across && across < road.Across + road.Width;

                    if (paved.Contains(across) && !old)
                    {
                        map.Remove(cell);
                        map.SetGround(cell, Ground.Path);
                        moved++;
                    }
                    else if (old && !paved.Contains(across))
                    {
                        map.SetGround(cell, verge);
                        moved++;
                    }
                }
            }

            return moved;
        }

        /// <summary>Turns into path the planks that cross nothing: a deck with water on no two opposite sides of it, which a road leaves where it only clips the edge of a pool.</summary>
        /// <returns>How many tiles were changed.</returns>
        public int PaveStrayDecks()
        {
            (int X, int Y)[] sides = [(0, -1), (1, 0), (0, 1), (-1, 0)];
            HashSet<Cell> seen = [];
            int paved = 0;

            for (int index = 0; index < map.Tiles.Length; index++)
            {
                Cell first = map.CellAt(index);

                if (map.GroundAt(first) != Ground.Bridge || !seen.Add(first))
                {
                    continue;
                }

                List<Cell> deck = [first];
                int wet = 0;

                for (int at = 0; at < deck.Count; at++)
                {
                    for (int side = 0; side < sides.Length; side++)
                    {
                        Cell beside = new(deck[at].X + sides[side].X, deck[at].Y + sides[side].Y);

                        if (map.GroundAt(beside) is Ground.Water or Ground.Chasm)
                        {
                            wet |= 1 << side;
                        }
                        else if (map.GroundAt(beside) == Ground.Bridge && seen.Add(beside))
                        {
                            deck.Add(beside);
                        }
                    }
                }

                if ((wet & 0b0101) != 0b0101 && (wet & 0b1010) != 0b1010)
                {
                    deck.ForEach(cell => map.SetGround(cell, Ground.Path));
                    paved += deck.Count;
                }
            }

            return paved;
        }

        /// <summary>Fills in the water that makes no pool: a strip a tile wide against rock, a pocket of a few tiles, and a puddle a road is planked over. The holes cut in ice are left.</summary>
        /// <returns>How many tiles were changed.</returns>
        public int DrainPuddles()
        {
            int drained = 0;

            for (bool changed = true; changed;)
            {
                List<Cell> slivers = [.. Enumerable.Range(0, map.Tiles.Length).Select(map.CellAt).Where(map.IsSliver)];
                slivers.ForEach(cell => map.SetGround(cell, map.GroundBeside([cell])));
                drained += slivers.Count;
                changed = slivers.Count > 0;
            }

            drained += map.DrainPools(Ground.Onsen, cell => map.GroundAt(cell) == Ground.Onsen, 3);
            drained += map.DrainPools(Ground.Water, cell => map.GroundAt(cell) == Ground.Water, 3);
            drained += map.DrainPools(Ground.Water, cell => map.GroundAt(cell) is Ground.Water or Ground.Bridge, 6);

            return drained;
        }

        private IEnumerable<Cell> SidesOf(Cell cell)
            => [new Cell(cell.X, cell.Y - 1), new Cell(cell.X + 1, cell.Y), new Cell(cell.X, cell.Y + 1), new Cell(cell.X - 1, cell.Y)];

        private bool IsSliver(Cell cell)
            => map.GroundAt(cell) is (Ground.Water or Ground.Onsen) and Ground pool
                && map.SidesOf(cell).Any(side => map.GroundAt(side).IsRockCliff)
                && !Enumerable.Range(0, 4).Any(corner => Enumerable.Range(0, 4).All(at => map.GroundAt(new Cell(cell.X - (corner % 2) + (at % 2), cell.Y - (corner / 2) + (at / 2))) == pool));

        // What a drained tile becomes: the commonest open ground beside it, or the rock that shuts it in.
        private Ground GroundBeside(IReadOnlyList<Cell> pool)
        {
            List<Ground> beside = [.. pool.SelectMany(map.SidesOf).Select(map.GroundAt)];
            List<Ground> open = [.. beside.Where(ground => ground is Ground.Grass or Ground.Dirt or Ground.Sand or Ground.Stone or Ground.Alpine or Ground.Scree or Ground.Mud or Ground.Dune or Ground.Snow or Ground.Heath or Ground.Shingle or Ground.Ash or Ground.Tuff)];

            return (open.Count > 0 ? open : beside.Where(ground => ground.IsRockCliff)).GroupBy(ground => ground).OrderByDescending(group => group.Count()).Select(group => group.Key).DefaultIfEmpty(Ground.Grass).First();
        }

        // Fills every joined body of the tiles that holds no more water than a puddle does, decks and all.
        private int DrainPools(Ground kind, Func<Cell, bool> joined, int most)
        {
            HashSet<Cell> seen = [];
            int drained = 0;

            for (int index = 0; index < map.Tiles.Length; index++)
            {
                Cell first = map.CellAt(index);

                if (map.GroundAt(first) != kind || !seen.Add(first))
                {
                    continue;
                }

                List<Cell> pool = [first];
                int water = 0;
                bool open = false;

                for (int at = 0; at < pool.Count; at++)
                {
                    water += map.GroundAt(pool[at]) == kind ? 1 : 0;

                    foreach (Cell side in map.SidesOf(pool[at]))
                    {
                        open |= !map.Contains(side) || map.GroundAt(side) is Ground.Void or Ground.Ice or Ground.Chasm;

                        if (map.Contains(side) && joined(side) && seen.Add(side))
                        {
                            pool.Add(side);
                        }
                    }
                }

                if (open || water > most)
                {
                    continue;
                }

                Ground ground = map.GroundBeside(pool);
                pool.ForEach(cell => map.SetGround(cell, map.GroundAt(cell) == Ground.Bridge ? Ground.Path : ground));
                drained += pool.Count;
            }

            return drained;
        }

        /// <summary>Gives back to the ground round it the rock cliff that makes no mountain: every part of it narrower than three tiles, and every body of it left with fewer than 120 tiles or no block of five tiles by five. The map's edge and the dark count as rock. The sea stacks off the headland, and rock that a way is cut into, are left as they are.</summary>
        /// <returns>How many tiles were changed.</returns>
        public int TrimSmallRock()
        {
            HashSet<int> stacks = map.StackedRock();

            bool Rock(int x, int y)
                => x < 0 || y < 0 || x >= map.Width || y >= map.Height || map.GroundAt(new Cell(x, y)) is Ground.Void or Ground.Cliff or Ground.Crag or Ground.Bluff;

            bool Block(int x, int y, int size)
                => Enumerable.Range(0, size * size).All(at => Rock(x + (at % size), y + (at / size)));

            bool[] broad = new bool[map.Tiles.Length];

            for (int y = -2; y < map.Height; y++)
            {
                for (int x = -2; x < map.Width; x++)
                {
                    if (!Block(x, y, 3))
                    {
                        continue;
                    }

                    for (int at = 0; at < 9; at++)
                    {
                        Cell cell = new(x + (at % 3), y + (at / 3));

                        if (map.Contains(cell) && map.GroundAt(cell).IsRockCliff)
                        {
                            broad[map.Index(cell)] = true;
                        }
                    }
                }
            }

            bool[] kept = new bool[map.Tiles.Length];
            bool[] seen = new bool[map.Tiles.Length];

            for (int first = 0; first < broad.Length; first++)
            {
                if (!broad[first] || seen[first])
                {
                    continue;
                }

                List<Cell> body = [map.CellAt(first)];
                seen[first] = true;

                for (int at = 0; at < body.Count; at++)
                {
                    foreach (Cell next in (Cell[])[new(body[at].X + 1, body[at].Y), new(body[at].X - 1, body[at].Y), new(body[at].X, body[at].Y + 1), new(body[at].X, body[at].Y - 1)])
                    {
                        if (map.Contains(next) && broad[map.Index(next)] && !seen[map.Index(next)])
                        {
                            seen[map.Index(next)] = true;
                            body.Add(next);
                        }
                    }
                }

                bool mountain = body.Count >= 120 && body.Any(cell => Block(cell.X - 2, cell.Y - 2, 5));

                if (mountain || map.Warps.Any(warp => body.Any(cell => Math.Abs(cell.X - warp.From.X) <= 2 && Math.Abs(cell.Y - warp.From.Y) <= 2)))
                {
                    body.ForEach(cell => kept[map.Index(cell)] = true);
                }
            }

            List<int> loose = [.. Enumerable.Range(0, map.Tiles.Length).Where(index => ((Ground)map.Tiles[index]).IsRockCliff && !kept[index] && !stacks.Contains(index))];
            int changed = 0;

            while (loose.Count > 0)
            {
                List<(int Index, Ground Ground)> round = [];

                foreach (int index in loose)
                {
                    if (map.GivenBack(map.Tiles, index) is { } ground)
                    {
                        round.Add((index, ground));
                    }
                }

                if (round.Count == 0)
                {
                    break;
                }

                foreach ((int index, Ground ground) in round)
                {
                    map.Tiles[index] = (byte)ground;
                }

                changed += round.Count;
                loose.RemoveAll(index => !((Ground)map.Tiles[index]).IsRockCliff);
            }

            return changed;
        }

        // The crosses of cliff that stand off the headland as sea stacks, by index.
        private HashSet<int> StackedRock()
        {
            HashSet<int> stacks = [];

            bool Real(int x, int y)
                => x >= 0 && y >= 0 && x < map.Width && y < map.Height && map.GroundAt(new Cell(x, y)).IsRockCliff;

            bool Edge(int x, int y)
                => x < 0 || y < 0 || x >= map.Width || y >= map.Height;

            for (int index = 0; index < map.Tiles.Length; index++)
            {
                int x = index % map.Width;
                int y = index / map.Width;

                if (Real(x, y) && map.AreaAt(new Cell(x, y)) == "headland" && (Real(x, y - 1) || Edge(x, y - 1)) && (Real(x + 1, y) || Edge(x + 1, y)) && (Real(x, y + 1) || Edge(x, y + 1)) && (Real(x - 1, y) || Edge(x - 1, y))
                    && !Real(x - 1, y - 1) && !Real(x + 1, y - 1) && !Real(x - 1, y + 1) && !Real(x + 1, y + 1))
                {
                    stacks.Add(index);

                    foreach ((int dx, int dy) in (ReadOnlySpan<(int, int)>)[(0, -1), (1, 0), (0, 1), (-1, 0)])
                    {
                        if (!Edge(x + dx, y + dy))
                        {
                            stacks.Add(((y + dy) * map.Width) + x + dx);
                        }
                    }
                }
            }

            return stacks;
        }

        // The ground a tile of rock is given back to: the commonest round it that is neither hard going nor a path, or failing that whatever else there is; none while there is only rock round it.
        private Ground? GivenBack(byte[] tiles, int index)
        {
            int x = index % map.Width;
            int y = index / map.Width;
            List<Ground> around = [];

            for (int dy = -1; dy <= 1; dy++)
            {
                for (int dx = -1; dx <= 1; dx++)
                {
                    if ((dx != 0 || dy != 0) && x + dx >= 0 && y + dy >= 0 && x + dx < map.Width && y + dy < map.Height && !((Ground)tiles[((y + dy) * map.Width) + x + dx]).IsRockCliff)
                    {
                        around.Add((Ground)tiles[((y + dy) * map.Width) + x + dx]);
                    }
                }
            }

            if (around.Count == 0)
            {
                return null;
            }

            Ground[][] choices = [[.. around.Where(ground => !ground.IsHard && ground is not (Ground.Path or Ground.Bridge))], [.. around.Where(ground => !ground.IsHard)], [.. around]];
            return choices.First(choice => choice.Length > 0).GroupBy(ground => ground).OrderByDescending(group => group.Count()).ThenBy(group => group.Key).First().Key;
        }

        /// <summary>Copies the map with only some of its areas filled in, which is how a joined player is given the parts near them; the rest is void.</summary>
        /// <param name="areas">The identifiers of the areas to keep.</param>
        /// <returns>The copy, whose held areas are the ones kept.</returns>
        public MapState Slice(IEnumerable<string> areas)
        {
            HashSet<int> kept = [.. areas.Select(area => map.Areas.FindIndex(found => found.Id == area)).Where(at => at >= 0)];
            bool Keeps(int index) => index >= 0 && index < map.AreaTiles.Length && kept.Contains(map.AreaTiles[index]);
            bool KeepsCell(Cell cell) => map.Contains(cell) && Keeps(map.Index(cell));
            MapState slice = new()
            {
                Id = map.Id,
                Theme = map.Theme,
                Width = map.Width,
                Height = map.Height,
                Tiles = new byte[map.Tiles.Length],
                Areas = map.Areas,
                AreaTiles = map.AreaTiles,
                Places = map.Places,
                Held = [.. kept.Order().Select(at => map.Areas[at].Id)],
                Objects = map.Objects.Where(pair => Keeps(pair.Key)).ToDictionary(),
                Soil = map.Soil.Where(pair => Keeps(pair.Key)).ToDictionary(),
                Buildings = [.. map.Buildings.Where(building => KeepsCell(new Cell(building.X, building.Y)))],
                Warps = [.. map.Warps.Where(warp => KeepsCell(warp.From))],
            };

            Array.Fill(slice.Tiles, (byte)Ground.Void);

            for (int index = 0; index < map.Tiles.Length; index++)
            {
                if (Keeps(index))
                {
                    slice.Tiles[index] = map.Tiles[index];
                }
            }

            return slice;
        }

        /// <summary>Folds the areas of a slice into this map, replacing whatever was held of them.</summary>
        /// <param name="slice">What the host sent.</param>
        public void Merge(MapState slice)
        {
            HashSet<int> kept = [.. slice.Held.Select(area => slice.Areas.FindIndex(found => found.Id == area)).Where(at => at >= 0)];
            bool Keeps(int index) => index >= 0 && index < slice.AreaTiles.Length && kept.Contains(slice.AreaTiles[index]);
            bool KeepsCell(Cell cell) => map.Contains(cell) && Keeps(map.Index(cell));

            if (map.Tiles.Length != slice.Tiles.Length)
            {
                return;
            }

            map.Areas = slice.Areas;
            map.AreaTiles = slice.AreaTiles;
            map.Places = slice.Places;

            for (int index = 0; index < slice.Tiles.Length; index++)
            {
                if (Keeps(index))
                {
                    map.Tiles[index] = slice.Tiles[index];
                }
            }

            foreach (int index in map.Objects.Keys.Where(Keeps).ToList())
            {
                map.Objects.Remove(index);
            }

            foreach (int index in map.Soil.Keys.Where(Keeps).ToList())
            {
                map.Soil.Remove(index);
            }

            map.Buildings.RemoveAll(building => KeepsCell(new Cell(building.X, building.Y)));
            map.Warps.RemoveAll(warp => KeepsCell(warp.From));

            foreach (KeyValuePair<int, MapObject> pair in slice.Objects)
            {
                map.Objects[pair.Key] = pair.Value;
            }

            foreach (KeyValuePair<int, SoilState> pair in slice.Soil)
            {
                map.Soil[pair.Key] = pair.Value;
            }

            map.Buildings.AddRange(slice.Buildings);
            map.Warps.AddRange(slice.Warps);

            if (map.Held.Count > 0)
            {
                map.Held = [.. map.Held.Union(slice.Held)];
            }
        }

        /// <summary>Lets go of an area that has been left behind, leaving its tiles void.</summary>
        /// <param name="area">The identifier of the area.</param>
        /// <returns>True when some other area of the map is still held.</returns>
        public bool Drop(string area)
        {
            int at = map.Areas.FindIndex(found => found.Id == area);
            bool Keeps(int index) => index >= 0 && index < map.AreaTiles.Length && map.AreaTiles[index] == at;
            bool KeepsCell(Cell cell) => map.Contains(cell) && Keeps(map.Index(cell));

            for (int index = 0; index < map.Tiles.Length; index++)
            {
                if (Keeps(index))
                {
                    map.Tiles[index] = (byte)Ground.Void;
                }
            }

            foreach (int index in map.Objects.Keys.Where(Keeps).ToList())
            {
                map.Objects.Remove(index);
            }

            foreach (int index in map.Soil.Keys.Where(Keeps).ToList())
            {
                map.Soil.Remove(index);
            }

            map.Buildings.RemoveAll(building => KeepsCell(new Cell(building.X, building.Y)));
            map.Warps.RemoveAll(warp => KeepsCell(warp.From));
            map.Held.Remove(area);
            return map.Held.Count > 0;
        }

        /// <summary>Tells whether a cell is on the settlement's farm plot, the paths and yards or the house plots, which nothing may be dropped or sprout on.</summary>
        /// <param name="cell">The cell.</param>
        /// <returns>True when it is reserved; always false off the settlement.</returns>
        public bool IsReserved(Cell cell)
            => map.AreaAt(cell) == "settlement" && map.Local("settlement", cell) is var (x, y) && ((x is >= 7 and <= 38 && y is >= 13 and <= 43) || (x is >= 49 and <= 62 && y is >= 38 and <= 46)
                || (x is >= 1 and <= 8 && y is >= 28 and <= 33) || (x is >= 1 and <= 8 && y is >= 35 and <= 40) || (x is >= 33 and <= 40 && y is >= 31 and <= 39));

        /// <summary>Gets a tile in the coordinates its area was authored in.</summary>
        /// <param name="area">The identifier of the area.</param>
        /// <param name="cell">The tile on the map.</param>
        /// <returns>The column and row counted from the area's corner.</returns>
        public (int X, int Y) Local(string area, Cell cell)
            => (cell.X - map.Origin(area).X, cell.Y - map.Origin(area).Y);

        /// <summary>Gets the cell outside the warden's arena gate: where a player is set down when carried out, and where friends and pets wait.</summary>
        public Cell ArenaGate => map.Buildings.FirstOrDefault(building => building.Id == "arena_gate") is { } found
            ? new Cell(found.Door.X, found.Door.Y + 1)
            : map.PlaceOf("forest", "spawn");

        /// <summary>Tells whether an index is that of one of its tiles.</summary>
        /// <param name="index">The index.</param>
        /// <returns>True when it is.</returns>
        public bool Holds(int index)
            => index >= 0 && index < map.Tiles.Length;

        /// <summary>Gets the words for where an area is, as news of something lying there puts it.</summary>
        /// <param name="area">The identifier of the area.</param>
        /// <returns>The words.</returns>
        public string Whereabouts(string area)
            => area switch
            {
                "settlement" => "around the farm",
                "isle" => "on Gull Isle",
                "coast" => "on the coast",
                "river" => "by the river",
                "frostpeak" => "on Frostpeak",
                "volcano" => "on the volcano",
                "headland" => "on Gannet Head",
                "seacave" => "in the sea cave",
                "hollow" => "in the Steaming Hollow",
                "skyholm" => "on Skyholm",
                "corsair" => "at Corsair Cove",
                "mangrove" => "in Mangrove Reach",
                "cinder" => "on the Cinder Isles",
                "glacier" => "on the Glacier Floes",
                "sea" => "at sea",
                _ when area.IsMine => "in the mine",
                _ when area.IsBarrow => "in the Sunken Barrow",
                _ when area.IsVault => "in the Undervault",
                _ => $"in the {area}",
            };

        /// <summary>Gets whether something solid stands on a tile that stops an arrow or a blow: a wall of rock or wood, a building, a tree, a stone or the like. Water, lava and drops do not.</summary>
        /// <param name="cell">The tile.</param>
        /// <returns>True when nothing passes it.</returns>
        public bool Shields(Cell cell)
            => map.GroundAt(cell) is Ground.Wall or Ground.CaveWall or Ground.SandWall or Ground.Void or Ground.Crag or Ground.Cliff or Ground.Bluff or Ground.Bulkhead
                || map.BuildingAt(cell) is not null
                || map.ObjectAt(cell)?.Kind is ObjectKind.Tree or ObjectKind.Rock or ObjectKind.Ore or ObjectKind.Scenery or ObjectKind.Obstacle or ObjectKind.GiantCrop or ObjectKind.FruitTree;

        /// <summary>Gets the cosmetic furnishings of a room, which depend only on its layout so that every player sees the same ones: windows spaced along the back wall with pictures, shelves, hanging pots and lamps between them wherever no furniture stands before the wall, a rug under each tavern table, the glow before a hearth and a mat at the door. Nothing here is state and nothing blocks a step.</summary>
        /// <returns>The furnishings, none for a map that is not a room.</returns>
        public IReadOnlyList<Furnishing> Furnishings()
        {
            List<Furnishing> found = [];

            // A tent is only canvas, a groundsheet and a bedroll.
            if (map.Tent)
            {
                return found;
            }

            // A painting hung on the wall takes the place of whatever the room would otherwise have there.
            bool Covered(int x) => map.GroundAt(new Cell(x, 1)) == Ground.Wall && map.ObjectAt(new Cell(x, 1)) is not null;

            // The greenhouse is glazed all along its back wall, with plants hung between the panes.
            if (map.Id == "greenhouse")
            {
                for (int x = 1; x < map.Width - 1; x++)
                {
                    if (!Covered(x))
                    {
                        found.Add(new Furnishing { Cell = new Cell(x, 0), Sprite = x % 3 == 0 ? "decor_hangpot" : "decor_window" });
                    }
                }

                found.AddRange(map.Warps.Select(exit => new Furnishing { Cell = exit.From, Sprite = "decor_mat" }));
                return found;
            }

            // A shelter has a few small windows and straw trodden about its boards.
            if (map.Id is "coop" or "barn")
            {
                for (int x = 2; x < map.Width - 1; x += 4)
                {
                    if (!Covered(x))
                    {
                        found.Add(new Furnishing { Cell = new Cell(x, 0), Sprite = "decor_window" });
                    }
                }

                for (int y = 3; y < map.Height - 1; y++)
                {
                    for (int x = 1; x < map.Width - 1; x++)
                    {
                        int strewn = (x * 374761393) ^ (y * 668265263);
                        strewn = ((strewn ^ (strewn >>> 13)) * 1274126177) & 0x7fffffff;

                        if (strewn % 100 < 32 && map.ObjectAt(new Cell(x, y)) is null)
                        {
                            found.Add(new Furnishing { Cell = new Cell(x, y), Sprite = "decor_straw_" + (strewn / 100 % 6) });
                        }
                    }
                }

                found.AddRange(map.Warps.Select(exit => new Furnishing { Cell = exit.From, Sprite = "decor_mat" }));
                return found;
            }

            if (!map.Id.IsRoom)
            {
                return [];
            }

            bool Open(int x) => x > 0 && x < map.Width - 1 && map.GroundAt(new Cell(x, 0)) == Ground.Wall && map.GroundAt(new Cell(x, 1)) == Ground.Wall && !Covered(x) && map.ObjectAt(new Cell(x, 2)) is null;

            bool Hearth(int x) => map.ObjectAt(new Cell(x, 2)) is { Item: "fireplace" };

            // A neighbor hangs something of their trade on the first clear stretch of wall between the windows.
            int trade = 0;

            if (map.Id.StartsWith("house_", StringComparison.Ordinal))
            {
                trade = ((int[])[4, 8, 12, 3, 5, 7, 9, 11]).FirstOrDefault(Open);

                if (trade > 0)
                {
                    found.Add(new Furnishing { Cell = new Cell(trade, 0), Sprite = "decor_trade_" + map.Id["house_".Length..] });
                }
            }

            for (int x = 1; x < map.Width - 1; x++)
            {
                bool paned = x >= 2 && (x - 2) % 4 == 0;

                // A window the fireplace would stand in front of moves a tile along, to whichever side of it is nearer.
                int column = !paned || !Hearth(x) ? x : Hearth(x - 1) ? x + 1 : x - 1;

                if (column == trade || !Open(column))
                {
                    continue;
                }

                int hash = (x * 374761393) ^ (map.Id.Length * 668265263);
                hash = ((hash ^ (hash >>> 13)) * 1274126177) & 0x7fffffff;
                int chance = hash % 100;
                int pick = (hash / 100) % 3;

                if (paned)
                {
                    found.Add(new Furnishing { Cell = new Cell(column, 0), Sprite = "decor_window" });
                }
                else if (x % 4 == 0)
                {
                    if (chance < 35)
                    {
                        found.Add(new Furnishing { Cell = new Cell(x, 0), Sprite = "decor_frame" + pick });
                    }
                    else if (chance < 55)
                    {
                        found.Add(new Furnishing { Cell = new Cell(x, 1), Sprite = "decor_sconce" });
                    }
                    else if (chance < 70)
                    {
                        found.Add(new Furnishing { Cell = new Cell(x, 0), Sprite = "decor_hangpot" });
                    }
                    else if (chance < 85)
                    {
                        found.Add(new Furnishing { Cell = new Cell(x, 0), Sprite = "decor_wallshelf" });
                    }
                }
            }

            foreach ((int index, MapObject piece) in map.Objects)
            {
                Cell at = map.CellAt(index);

                if (piece is { Kind: ObjectKind.Scenery, Item: "fireplace" } && map.GroundAt(new Cell(at.X, at.Y + 1)) is Ground.Floor or Ground.Dirt)
                {
                    found.Add(new Furnishing { Cell = new Cell(at.X, at.Y + 1), Sprite = "decor_hearth" });
                    found.Add(new Furnishing { Cell = new Cell(at.X + 1, at.Y + 1), Sprite = "decor_hearth_east" });
                }
                else if (piece is { Kind: ObjectKind.Scenery, Item: "tavern_table" or "game_table" })
                {
                    for (int dy = 0; dy < 2; dy++)
                    {
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            Cell rug = new(at.X + dx, at.Y + dy);

                            if (map.GroundAt(rug) == Ground.Floor)
                            {
                                int edges = (dy == 0 ? 1 : 0) | (dx == 1 ? 2 : 0) | (dy == 1 ? 4 : 0) | (dx == -1 ? 8 : 0);
                                found.Add(new Furnishing { Cell = rug, Sprite = "decor_rug_" + edges });
                            }
                        }
                    }
                }
            }

            // A mat in the middle of a neighbor's tent, which has no rug laid as a house does.
            if (map.Id.StartsWith("house_", StringComparison.Ordinal) && map.Places.TryGetValue("middle", out Cell middle))
            {
                for (int dy = 0; dy < 2; dy++)
                {
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        Cell rug = new(middle.X + dx, middle.Y + dy - 1);

                        if (map.GroundAt(rug) == Ground.Dirt)
                        {
                            int edges = (dy == 0 ? 1 : 0) | (dx == 1 ? 2 : 0) | (dy == 1 ? 4 : 0) | (dx == -1 ? 8 : 0);
                            found.Add(new Furnishing { Cell = rug, Sprite = "decor_rug_" + edges });
                        }
                    }
                }
            }

            foreach (Warp exit in map.Warps)
            {
                found.Add(new Furnishing { Cell = exit.From, Sprite = "decor_mat" });
            }

            return found;
        }
    }
}
