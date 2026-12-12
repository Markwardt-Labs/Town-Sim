namespace Markwardt.TownSim;

/// <summary>Draws the ground, tilled soil, one tile crops and flat things of the map in view.</summary>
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
    private readonly List<Cell> glints = [];
    private readonly Node2D shimmer = new();
    private float clock;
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

    /// <summary>Picks what lies on the floor of a cave tile from the tile's hash: cracks, stones, puddles, bones, mushrooms and shards of crystal, on about one tile in seven.</summary>
    /// <param name="roll">The tile's hash, not negative.</param>
    /// <returns>The sprite name, or null for a bare floor.</returns>
    internal string? CaveDecor(int roll)
    {
        int chance = roll % 100;
        int pick = (roll / 100) % 64;
        return chance switch
        {
            < 4 => "decor_cavecrack" + (pick % 3),
            < 9 => "decor_cavestone" + (pick % 3),
            < 11 => "decor_cavepuddle" + (pick % 2),
            < 12 => "decor_cavebones" + (pick % 2),
            < 14 => "decor_caveshroom" + (pick % 2),
            < 15 => "decor_cavecrystal" + (pick % 2),
            _ => null,
        };
    }

    /// <inheritdoc />
    public override void _Ready()
    {
        shimmer.Draw += Glint;
        AddChild(shimmer);
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        waterSeconds += (float)delta;
        clock += (float)delta;

        if (glints.Count > 0 && (int)(clock * 8) != (int)((clock - (float)delta) * 8))
        {
            shimmer.QueueRedraw();
        }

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

        glints.Clear();
        shimmer.QueueRedraw();
        ILookup<Cell, Furnishing> furnished = map.Furnishings().ToLookup(piece => piece.Cell);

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
                    Ground.Cave => (deep ? "deep_floor" : "cave_floor") + (hash < 20 ? 1 : hash < 50 ? 2 : hash < 75 ? 3 : 0),
                    // A cave wall seen from the floor below it shows its face.
                    Ground.CaveWall => map.GroundAt(new Cell(x, y + 1)) == Ground.Cave ? (deep ? "deep_face" : "cave_face") : (deep ? "deep_wall" : "cave_wall"),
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

                Shade(cell, ground);
                Trim(cell, ground);
                Decorate(cell, ground, grass);

                foreach (Furnishing piece in furnished[cell])
                {
                    Tile(piece.Sprite, cell, Colors.White);
                }

                if (ground == Ground.Water && sides.All(side => map.GroundAt(new Cell(x + side.X, y + side.Y)) == Ground.Water))
                {
                    glints.Add(cell);
                }

                if (!frozen && (ground == Ground.Path || (ground is Ground.Dirt or Ground.Mud && !map.IsIndoors && floor.Length == 0) || (ground == Ground.Sand && map.SandLies(cell, season))))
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

                    // A crop taller than its tile is a standing sprite of the world view, sorted with the actors.
                    if (soil.CropSprite(catalog) is { } sprite && art.Region(sprite).Size.Y <= 16)
                    {
                        Tile(sprite, cell, Colors.White);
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

    // A tall thing seen from the front, whose top is lit and whose foot throws a shadow on the floor.
    private bool Casts(Ground ground)
        => ground is Ground.Wall or Ground.CaveWall or Ground.Crag or Ground.Cliff or Ground.Bluff or Ground.SandWall;

    // Walls and cliffs shade the floor below them and, a little, the floor to their right, since the light comes from the top left.
    private void Shade(Cell cell, Ground ground)
    {
        if (Casts(ground) || ground is Ground.Water or Ground.Spring or Ground.Onsen or Ground.Lava or Ground.Chasm or Ground.Vent or Ground.Void or Ground.Bridge)
        {
            return;
        }

        if (Casts(map!.GroundAt(new Cell(cell.X, cell.Y - 1))))
        {
            Tile("wallshade_n", cell, Colors.White);
        }

        if (Casts(map.GroundAt(new Cell(cell.X - 1, cell.Y))))
        {
            Tile("wallshade_w", cell, Colors.White);
        }
    }

    // The walls of a room end in skirting above the floor and are capped by a rail along the top.
    private void Trim(Cell cell, Ground ground)
    {
        if (ground != Ground.Wall || !map!.IsIndoors || map.Id.IsUnderground || map.Id is "arena" or "reef" or "seacave")
        {
            return;
        }

        Ground above = map.GroundAt(new Cell(cell.X, cell.Y - 1));
        Ground below = map.GroundAt(new Cell(cell.X, cell.Y + 1));

        if (below is not (Ground.Wall or Ground.Void))
        {
            Tile("wallbase", cell, Colors.White);
        }

        if (above != Ground.Wall)
        {
            Tile("wallcap", cell, Colors.White);
        }
    }

    // Blades, weeds, wild flowers and pebbles hashed onto grass cells, and clods and pebbles onto bare earth, for the look of it, with dry stalks poking through the snow in winter. Nothing here depends on objects, so the ground need not be drawn again when one moves.
    private void Decorate(Cell cell, Ground ground, Color grass)
    {
        if (ground == Ground.Sand && map!.Id is not "dunes" && map.SandLies(cell, season))
        {
            int shore = Scramble(cell.X, cell.Y);

            if (shore % 100 < 10)
            {
                Tile("decor_shell" + ((shore / 100) % 4), cell, Colors.White);
            }

            return;
        }

        if (ground == Ground.Dirt && !map!.IsIndoors)
        {
            int soil = Scramble(cell.X, cell.Y);

            if (soil % 100 < 9)
            {
                Tile("decor_clod" + ((soil / 100) % 2), cell, Colors.White);
            }
            else if (soil % 100 < 12)
            {
                Tile("decor_pebble" + ((soil / 100) % 2), cell, Colors.White);
            }

            return;
        }

        if (ground == Ground.Cave && map!.Id.IsMine)
        {
            if (CaveDecor(Scramble(cell.X, cell.Y)) is { } lying)
            {
                Tile(lying, cell, Colors.White);
            }

            return;
        }

        if (ground != Ground.Grass || map!.IsIndoors || map.Id is "dunes")
        {
            return;
        }

        int roll = Scramble(cell.X, cell.Y);
        int chance = roll % 100;
        int pick = (roll / 100) % 64;

        if (season == Season.Winter && map.Id is not "isle")
        {
            if (chance < 9)
            {
                Tile("decor_dry" + (pick % 3), cell, Colors.White);
            }

            return;
        }

        if (chance < 15)
        {
            Tile("decor_grass" + (pick % 6), cell, grass);
        }
        else if (chance < 18)
        {
            Tile("decor_weed" + (pick % 2), cell, grass);
        }
        else if (chance < 20)
        {
            Tile("decor_pebble" + (pick % 2), cell, Colors.White);
        }
        else if (chance < 24 && season != Season.Fall)
        {
            Tile("decor_flower" + (pick % 4), cell, Colors.White);
        }
    }

    // A glint comes and goes on open water: a speck, a small cross, a speck again.
    private void Glint()
    {
        if (glints.Count == 0)
        {
            return;
        }

        Rect2 view = (shimmer.GetGlobalTransformWithCanvas().AffineInverse() * shimmer.GetViewportRect()).Grow(16);

        foreach (Cell cell in glints)
        {
            Vector2 middle = new((cell.X * 16) + 8, (cell.Y * 16) + 8);

            if (!view.HasPoint(middle))
            {
                continue;
            }

            int roll = Scramble(cell.X, cell.Y);

            for (int glint = 0; glint < 2; glint++)
            {
                float phase = ((clock * 0.6f) + (((roll >> (glint * 8)) & 255) / 255f)) % 1f;

                if (phase > 0.24f)
                {
                    continue;
                }

                Vector2 at = new((cell.X * 16) + 3 + ((roll >> (9 + (glint * 5))) % 10), (cell.Y * 16) + 4 + ((roll >> (11 + (glint * 4))) % 8));
                Color pale = new(0.9f, 0.97f, 1, phase < 0.16f && phase > 0.08f ? 0.95f : 0.6f);
                shimmer.DrawRect(new Rect2(at, Vector2.One), pale);

                if (phase is > 0.08f and < 0.16f)
                {
                    Color arm = new(0.75f, 0.92f, 1, 0.55f);
                    shimmer.DrawRect(new Rect2(at + new Vector2(-1, 0), Vector2.One), arm);
                    shimmer.DrawRect(new Rect2(at + new Vector2(1, 0), Vector2.One), arm);
                    shimmer.DrawRect(new Rect2(at + new Vector2(0, -1), Vector2.One), arm);
                    shimmer.DrawRect(new Rect2(at + new Vector2(0, 1), Vector2.One), arm);
                }
            }
        }
    }

    private int Scramble(int x, int y)
    {
        int hash = (x * 374761393) ^ (y * 668265263);
        hash = (hash ^ (hash >>> 13)) * 1274126177;
        return (hash ^ (hash >>> 16)) & 0x7fffffff;
    }

    // The soft ground a path or bare earth meets along a tile edge: grass, alpine grass or snow, as drawn there, sand that lies over a path, or nothing for anything else.
    private string? Soft(Cell beside, bool path)
        => map!.GroundAt(beside) switch
        {
            Ground.Sand when path && map.SandLies(beside, season) => "sand",
            Ground.Grass => season == Season.Winter && !map.IsIndoors && map.Id is not ("dunes" or "isle") ? "snow" : "grass",
            Ground.Alpine => season == Season.Winter ? "snow" : "alpine",
            Ground.Snow => "snow",
            _ => null,
        };

    private bool Bare(Cell beside)
        => map!.GroundAt(beside) is Ground.Path or Ground.Dirt or Ground.Sand or Ground.Mud;

    // Grass or snow hangs over the rim of a path or bare earth in rounded, uneven lips with a soft shadow below them, so the two do not meet along a straight tile edge.
    private void Overhang(Cell cell, int hash, Color grass)
    {
        int variant = (hash / 2) % 2;
        int grassSides = 0;
        int alpineSides = 0;
        int snowSides = 0;
        int sandSides = 0;
        bool path = map!.GroundAt(cell) == Ground.Path;

        for (int side = 0; side < sides.Length; side++)
        {
            switch (Soft(new Cell(cell.X + sides[side].X, cell.Y + sides[side].Y), path))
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
                case "sand":
                    sandSides |= 1 << side;
                    break;
            }
        }

        Color tint = season != Season.Winter && map!.Id is not ("dunes" or "isle") ? grass : Colors.White;

        foreach ((string kind, int found, Color color) in (ReadOnlySpan<(string, int, Color)>)[("grass", grassSides, tint), ("alpine", alpineSides, Colors.White), ("snow", snowSides, Colors.White), ("sand", sandSides, Colors.White)])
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

            if (Bare(new Cell(cell.X + first.X, cell.Y + first.Y)) && Bare(new Cell(cell.X + second.X, cell.Y + second.Y)) && Soft(new Cell(cell.X + first.X + second.X, cell.Y + first.Y + second.Y), path) is { } kind
                && (kind != "sand" || (Soft(new Cell(cell.X + first.X, cell.Y + first.Y), path) is null && Soft(new Cell(cell.X + second.X, cell.Y + second.Y), path) is null)))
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

        foreach (Furnishing piece in shown.Furnishings())
        {
            hash.Add(piece);
        }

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
