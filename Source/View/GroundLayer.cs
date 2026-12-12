namespace Markwardt.TownSim;

/// <summary>Draws the ground, tilled soil, crops and flat things of the map in view.</summary>
internal sealed partial class GroundLayer(IArt art, ICatalog catalog) : Node2D
{
    private MapState? map;
    private Season season;
    private int water;
    private string floor = "";
    private string wall = "";
    private float waterSeconds;
    private float trapSeconds;
    private readonly SearchValues<byte> moving = SearchValues.Create([(byte)Ground.Water, (byte)Ground.Spring, (byte)Ground.Vent, (byte)Ground.Lava, (byte)Ground.Onsen]);
    private readonly (int X, int Y)[] sides = [(0, -1), (1, 0), (0, 1), (-1, 0)];
    private bool trapped;
    private bool animated;
    private int signature;

    /// <summary>Shows a map.</summary>
    /// <param name="shown">The map.</param>
    /// <param name="time">The season.</param>
    /// <param name="decor">The floor and walls chosen for the players' home.</param>
    /// <returns>True when what is shown has changed and is to be drawn again.</returns>
    public bool Show(MapState shown, Season time, (int Floor, int Wall) decor)
    {
        bool home = shown.Id == "home";
        floor = home && decor.Floor > 0 && decor.Floor < catalog.Floors.Count ? catalog.Floors[decor.Floor].Id : "";
        wall = home && decor.Wall > 0 && decor.Wall < catalog.Walls.Count ? catalog.Walls[decor.Wall].Id : "";
        int now = Sign(shown, time);
        bool same = ReferenceEquals(map, shown) && now == signature;
        map = shown;
        season = time;
        signature = now;

        // A tiny change elsewhere on the map, such as a machine finishing, leaves what is drawn here exactly as it was.
        if (!same)
        {
            QueueRedraw();
        }

        return !same;
    }

    /// <summary>Follows the trap clock, which the floor traps spring by.</summary>
    /// <param name="now">The trap clock, in seconds.</param>
    public void Tick(float now)
    {
        bool moved = trapped && (int)(now * 5) != (int)(trapSeconds * 5);
        trapSeconds = now;

        if (moved)
        {
            QueueRedraw();
        }
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        waterSeconds += (float)delta;

        if (waterSeconds > 0.7f && map is not null)
        {
            waterSeconds = 0;

            if (animated)
            {
                water = 1 - water;
                QueueRedraw();
            }
        }
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        if (map is null)
        {
            return;
        }

        Color grass = season switch
        {
            Season.Summer => new Color(1.05f, 1.02f, 0.82f),
            Season.Fall => new Color(1.28f, 0.95f, 0.62f),
            _ => Colors.White,
        };

        // Past the tenth floor the rock itself changes.
        bool deep = map.Id.IsMine && map.Id.FloorNumber > 10;

        // The tracks and banks of the peak are snow and ice, not earth.
        bool frozen = map.Id == "frostpeak";

        for (int y = 0; y < map.Height; y++)
        {
            for (int x = 0; x < map.Width; x++)
            {
                Cell cell = new(x, y);
                Ground ground = map.GroundAt(cell);
                int hash = (((x * 73856093) ^ (y * 19349663)) & 0x7fffffff) % 100;
                string tile = ground switch
                {
                    // No snow falls on the oasis or the island.
                    Ground.Grass when season == Season.Winter && !map.IsIndoors && map.Id is not ("dunes" or "isle") => "snow" + (hash % 2),
                    Ground.Grass => hash < 3 && season != Season.Fall ? "grass_flowers" : "grass" + (hash % 4),
                    // A floor of one's choosing goes down over the bare earth of the tent too.
                    Ground.Dirt or Ground.Floor when floor.Length > 0 => floor,
                    Ground.Wall when wall.Length > 0 => wall,
                    Ground.Dirt => "dirt",
                    Ground.Path => frozen ? "snow_path" : "path",
                    Ground.Snow => "snow" + (hash % 2),
                    Ground.Ice => "ice" + (hash % 2),
                    Ground.Spring => "spring" + water,
                    Ground.Sand => map.Id == "reef" ? "seabed_sand" : map.Id == "arena" ? "arena_sand" + (hash < 18 ? 1 : 0) : "sand",
                    // The arena's wall shows its face to the sand below it.
                    Ground.Wall when map.Id == "arena" => map.GroundAt(new Cell(x, y + 1)) == Ground.Sand ? "arena_face" : "arena_wall",
                    Ground.Seabed => "seabed" + (hash < 30 ? 1 : 0),
                    Ground.Chasm => "chasm",
                    Ground.Vent => "vent" + water,
                    Ground.Ash => "ash" + (hash < 20 ? 1 : 0),
                    // A cliff seen from the ground below it shows its face.
                    Ground.Crag => map.GroundAt(new Cell(x, y + 1)) is Ground.Crag or Ground.Void ? "crag" : "crag_face",
                    Ground.Lava => "lava" + ((hash + water) % 2),
                    Ground.Basalt => "basalt" + (hash % 2),
                    Ground.Heath => "heath" + (hash % 2),
                    Ground.Shingle => "shingle" + (hash % 2),
                    // A sea cliff seen from the ground below it shows its face.
                    Ground.Cliff => map.GroundAt(new Cell(x, y + 1)) is Ground.Cliff or Ground.Void ? "cliff" : "cliff_face",
                    Ground.Brine => "brine" + (hash < 20 ? 1 : 0),
                    // Snow lies thick round the steaming hollow in winter, but the stone beside a pool stays bare and wet.
                    Ground.Tuff => season == Season.Winter ? (map.BesidePool(cell) ? "tuff_wet" + (hash % 2) : "tuff_snow" + (hash % 2)) : "tuff" + (hash % 2),
                    Ground.Onsen => "onsen" + water,
                    // The bluff seen from the floor below it shows its face.
                    Ground.Bluff => map.GroundAt(new Cell(x, y + 1)) is Ground.Bluff or Ground.Void ? "bluff" : "bluff_face",
                    Ground.Water => "water" + water,
                    Ground.Stone => "stone_floor",
                    Ground.Floor => "wood_floor",
                    Ground.Rug => "rug",
                    Ground.Wall => "wall",
                    Ground.Cave => (deep ? "deep_floor" : "cave_floor") + (hash < 15 ? 1 : 0),
                    Ground.CaveWall => deep ? "deep_wall" : "cave_wall",
                    Ground.Bridge => "bridge",
                    Ground.Alpine => season == Season.Winter ? "snow" + (hash % 2) : "alpine_grass" + (hash % 2),
                    Ground.Scree => "scree",
                    Ground.Mud => "mud" + (hash % 2),
                    Ground.Dune => "dune" + (hash % 2),
                    Ground.Sandstone => "barrow_floor" + (hash < 25 ? 1 : 0),
                    // A wall seen from the room below it shows its face.
                    Ground.SandWall => map.GroundAt(new Cell(x, y + 1)) == Ground.Sandstone ? "barrow_face" : "barrow_wall",
                    _ => "",
                };

                if (tile.Length > 0)
                {
                    Tile(tile, cell, ground == Ground.Grass && season != Season.Winter && map.Id is not ("dunes" or "isle") ? grass : Colors.White);
                }

                if (!frozen && (ground == Ground.Path || (ground == Ground.Dirt && !map.IsIndoors && floor.Length == 0)))
                {
                    Overhang(cell, hash, grass);
                }

                if (ground is Ground.Water or Ground.Spring or Ground.Onsen)
                {
                    foreach ((string side, int dx, int dy) in (ReadOnlySpan<(string, int, int)>)[("n", 0, -1), ("s", 0, 1), ("e", 1, 0), ("w", -1, 0)])
                    {
                        Cell beside = new(x + dx, y + dy);

                        if (map.Contains(beside) && map.GroundAt(beside) != ground && map.GroundAt(beside) != Ground.Bridge)
                        {
                            string edge = ground == Ground.Onsen ? (season == Season.Winter ? "onsenlipsnow_" : "onsenlip_") : ground == Ground.Spring ? "springlip_" : frozen ? "icelip_" : "shore_";
                            Tile(edge + side, cell, Colors.White);
                        }
                    }
                }

                // Lava lies a step down, inside a crust where it meets the ground.
                if (ground == Ground.Lava)
                {
                    foreach ((string side, int dx, int dy) in (ReadOnlySpan<(string, int, int)>)[("n", 0, -1), ("s", 0, 1), ("e", 1, 0), ("w", -1, 0)])
                    {
                        Cell beside = new(x + dx, y + dy);

                        if (map.Contains(beside) && map.GroundAt(beside) != Ground.Lava)
                        {
                            Tile("lavalip_" + side, cell, Colors.White);
                        }
                    }
                }

                // The drop into the deep shows the lip of the floor around it.
                if (ground == Ground.Chasm)
                {
                    foreach ((string side, int dx, int dy) in (ReadOnlySpan<(string, int, int)>)[("n", 0, -1), ("s", 0, 1), ("e", 1, 0), ("w", -1, 0)])
                    {
                        Cell beside = new(x + dx, y + dy);

                        if (map.Contains(beside) && map.GroundAt(beside) != Ground.Chasm)
                        {
                            Tile("chasmlip_" + side, cell, Colors.White);
                        }
                    }
                }

                if (map.SoilAt(cell) is { } soil)
                {
                    Tile(soil.Watered ? "tilled_wet" : "tilled", cell, Colors.White);

                    for (int side = 0; side < sides.Length; side++)
                    {
                        if (map.SoilAt(new Cell(x + sides[side].X, y + sides[side].Y)) is null)
                        {
                            Tile("tillededge_" + "nesw"[side], cell, Colors.White);
                        }
                    }

                    if (soil.Fertilized)
                    {
                        Tile("fertilizer", cell, Colors.White);
                    }

                    if (soil.Crop is { } crop)
                    {
                        CropInfo info = catalog.Crops[crop];
                        int needed = soil.Harvested ? info.Regrow : info.Days;
                        int stage = soil.Days >= needed ? 3 : soil.Harvested ? 2 : soil.Days == 0 ? 0 : soil.Days * 2 < needed ? 1 : 2;
                        Tile($"crop_{crop}_{stage}", cell, Colors.White);
                    }
                }

                if (map.ObjectAt(cell) is { } found && Flat(found))
                {
                    Tile(found.Item, cell, found.Dye is { } dyed && catalog.Dyes.FirstOrDefault(known => known.Id == dyed) is { } dye ? Color.FromHtml(dye.Color) : Colors.White);
                }

                if (map.ObjectAt(cell) is { Kind: ObjectKind.Trap } trap)
                {
                    string state = cell.TrapPhaseAt(trapSeconds) switch { TrapPhase.Sprung => "_up", TrapPhase.Warning => "_warn", _ => "" };
                    Tile(trap.Item + state, cell, Colors.White);
                }
            }
        }

        // Air streams up from a vent into the tile above it, over whatever that tile is.
        for (int y = 1; map.Id == "reef" && y < map.Height; y++)
        {
            for (int x = 0; x < map.Width; x++)
            {
                if (map.GroundAt(new Cell(x, y)) == Ground.Vent)
                {
                    Tile("bubbles" + water, new Cell(x, y - 1), Colors.White);
                }
            }
        }

        // The anchor lines are the way back up.
        foreach (Warp exit in map.Id == "reef" ? map.Warps : [])
        {
            Tile("anchor_line", exit.From, Colors.White);
        }

        if (map.Id.IsUnderground)
        {
            // The mine's ladder leans above its hole; the barrow's stair is the way itself.
            foreach (Warp exit in map.Warps)
            {
                Tile(map.Id.IsMine ? "ladder_up" : "barrow_stair_up", map.Id.IsMine ? new Cell(exit.From.X, exit.From.Y - 1) : exit.From, Colors.White);
            }
        }
    }

    // The soft ground a path or bare earth meets along a tile edge: grass, alpine grass or snow, as drawn there, or nothing for anything else.
    private string? Soft(Cell beside)
        => map!.GroundAt(beside) switch
        {
            Ground.Grass => season == Season.Winter && !map.IsIndoors && map.Id is not ("dunes" or "isle") ? "snow" : "grass",
            Ground.Alpine => season == Season.Winter ? "snow" : "alpine",
            Ground.Snow => "snow",
            _ => null,
        };

    private bool Bare(Cell beside)
        => map!.GroundAt(beside) is Ground.Path or Ground.Dirt;

    // Grass or snow hangs over the rim of a path or bare earth in rounded, uneven lips with a soft shadow below them, so the two do not meet along a straight tile edge.
    private void Overhang(Cell cell, int hash, Color grass)
    {
        int variant = (hash / 2) % 2;
        int grassSides = 0;
        int alpineSides = 0;
        int snowSides = 0;

        for (int side = 0; side < sides.Length; side++)
        {
            switch (Soft(new Cell(cell.X + sides[side].X, cell.Y + sides[side].Y)))
            {
                case "grass":
                    grassSides |= 1 << side;
                    break;
                case "alpine":
                    alpineSides |= 1 << side;
                    break;
                case "snow":
                    snowSides |= 1 << side;
                    break;
            }
        }

        Color tint = season != Season.Winter && map!.Id is not ("dunes" or "isle") ? grass : Colors.White;

        foreach ((string kind, int found, Color color) in (ReadOnlySpan<(string, int, Color)>)[("grass", grassSides, tint), ("alpine", alpineSides, Colors.White), ("snow", snowSides, Colors.White)])
        {
            if (found != 0)
            {
                Tile($"pathedge_{kind}{found}_{variant}", cell, color);
            }
        }

        // A diagonal neighbour of soft ground between two bare ones leaves a notch in the corner.
        for (int corner = 0; corner < 4; corner++)
        {
            (int X, int Y) first = sides[corner];
            (int X, int Y) second = sides[(corner + 3) % 4];

            if (Bare(new Cell(cell.X + first.X, cell.Y + first.Y)) && Bare(new Cell(cell.X + second.X, cell.Y + second.Y)) && Soft(new Cell(cell.X + first.X + second.X, cell.Y + first.Y + second.Y)) is { } kind)
            {
                Tile($"pathedge_{kind}_notch{corner}", cell, kind == "grass" ? tint : Colors.White);
            }
        }
    }

    // Everything the drawing reads of a map, boiled down, so that it is only drawn again when something it shows has changed.
    private int Sign(MapState shown, Season time)
    {
        HashCode hash = new();
        hash.Add(shown.Id);
        hash.Add(shown.Width);
        hash.Add(shown.Height);
        hash.Add(time);
        hash.Add(floor);
        hash.Add(wall);
        hash.Add(shown.Warps.Count);
        hash.AddBytes(shown.Tiles);
        animated = shown.Tiles.AsSpan().ContainsAny(moving);
        trapped = false;

        foreach ((int index, SoilState soil) in shown.Soil)
        {
            hash.Add(index);
            hash.Add(soil.Watered);
            hash.Add(soil.Fertilized);
            hash.Add(soil.Crop);
            hash.Add(soil.Days);
            hash.Add(soil.Harvested);
        }

        foreach ((int index, MapObject found) in shown.Objects)
        {
            if (Flat(found) || found.Kind == ObjectKind.Trap)
            {
                hash.Add(index);
                hash.Add(found.Item);
                hash.Add(found.Dye);
                trapped |= found.Kind == ObjectKind.Trap;
            }
        }

        return hash.ToHashCode();
    }

    private bool Flat(MapObject found)
        => found.Kind is ObjectKind.LadderDown or ObjectKind.DigSpot || found.Item.IsFlooring;

    private void Tile(string name, Cell cell, Color tint)
        => DrawTextureRectRegion(art.Sheet, new Rect2(cell.X * 16, cell.Y * 16, 16, 16), art.Region(name), tint);
}
