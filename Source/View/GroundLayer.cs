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
    private int seed;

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
        seed = shown.Id.Aggregate(17, (sum, letter) => unchecked((sum * 31) + letter));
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

    /// <summary>Picks whether moss grows on a cave tile, from a part of the tile's hash that the litter does not use: a patch on about one floor tile in twenty-five that has nothing else on it, and a hanging clump on about one wall face in five.</summary>
    /// <param name="roll">The tile's hash, not negative.</param>
    /// <param name="wall">Whether the tile is the face of a wall rather than a floor.</param>
    /// <returns>The sprite name, or null for bare rock or floor.</returns>
    internal string? CaveMoss(int roll, bool wall)
    {
        int chance = (roll / 6400) % 100;
        int pick = (roll / 640000) % 2;
        return wall ? chance < 20 ? "decor_cavemoss" + (2 + pick) : null : chance < 4 ? "decor_cavemoss" + pick : null;
    }

    /// <summary>Samples the soft, slow noise that makes some stretches of a meadow lusher than others: smooth value noise of two wavelengths (about nine and six cells) seeded by the map, so that every machine sees the same patches.</summary>
    /// <param name="x">The position, in cells.</param>
    /// <param name="y">The position, in cells.</param>
    /// <returns>A value from 0 to 1, mostly near the middle.</returns>
    internal float Lushness(float x, float y)
        => (Noise(1, x, y, 9) * 0.65f) + (Noise(2, x, y, 6) * 0.35f);

    /// <summary>Samples the noise that gathers wild flowers into drifts.</summary>
    /// <param name="x">The position, in cells.</param>
    /// <param name="y">The position, in cells.</param>
    /// <returns>A value from 0 to 1.</returns>
    internal float Bloom(float x, float y)
        => Noise(3, x, y, 6);

    /// <summary>Gives how much lighter or darker the grass is at a point: up to six percent either way, a hue-preserving multiplier that changes smoothly from one point to the next.</summary>
    /// <param name="x">The position, in cells.</param>
    /// <param name="y">The position, in cells.</param>
    /// <returns>The brightness multiplier, between 0.94 and 1.06.</returns>
    internal float Brightness(float x, float y)
        => 1 + (0.06f * Math.Clamp((Lushness(x, y) - 0.5f) * 2.4f, -1f, 1f));

    /// <summary>Picks what lies on a grass tile outside the winter from the tile's hash and how lush the meadow is there: tall clumps where it is lush, drifts of one colour of flower where the bloom noise is high, and sparse tufts, stones and fallen twigs where it is dry.</summary>
    /// <param name="roll">The tile's hash, not negative.</param>
    /// <param name="lush">The lushness at the tile.</param>
    /// <param name="bloom">The bloom noise at the tile.</param>
    /// <param name="cluster">Which colour of flower the drift round the tile has.</param>
    /// <param name="fall">Whether it is fall, when no flowers bloom.</param>
    /// <returns>The sprite name, or null for plain grass.</returns>
    internal string? GrassDecor(int roll, float lush, float bloom, int cluster, bool fall)
    {
        int chance = roll % 100;
        int pick = (roll / 100) % 64;

        if (bloom > 0.64f && !fall && chance < 36)
        {
            return $"decor_posy{cluster % 4}{pick % 2}";
        }

        if (lush > 0.58f)
        {
            return chance switch
            {
                < 10 => "decor_clump" + (pick % 3),
                < 22 => "decor_grass" + (pick % 6),
                < 25 => "decor_weed" + (pick % 2),
                < 27 => "decor_pebble" + (pick % 2),
                _ => null,
            };
        }

        if (lush < 0.4f)
        {
            return chance switch
            {
                < 8 => "decor_grass" + (pick % 6),
                < 11 => "decor_pebble" + (pick % 2),
                < 15 => "decor_twig" + (pick % 3),
                < 16 => "decor_weed" + (pick % 2),
                _ => null,
            };
        }

        return chance switch
        {
            < 14 => "decor_grass" + (pick % 6),
            < 17 => "decor_weed" + (pick % 2),
            < 19 => "decor_pebble" + (pick % 2),
            < 21 => "decor_twig" + (pick % 3),
            < 22 when !fall => "decor_flower" + (pick % 4),
            _ => null,
        };
    }

    /// <summary>Picks what lies on a tile of bare earth out of doors: damp patches where the ground is wet, clods, pebbles, small stones, footprints and fallen twigs.</summary>
    /// <param name="roll">The tile's hash, not negative.</param>
    /// <param name="damp">The lushness noise at the tile, whose high stretches are damp.</param>
    /// <returns>The sprite name, or null for bare earth.</returns>
    internal string? DirtDecor(int roll, float damp)
    {
        int chance = roll % 100;
        int pick = (roll / 100) % 64;

        if (damp > 0.58f && chance < 26)
        {
            return "decor_damp" + (pick % 3);
        }

        return chance switch
        {
            < 9 => "decor_clod" + (pick % 2),
            < 12 => "decor_pebble" + (pick % 2),
            < 15 => "decor_dirtstone" + (pick % 3),
            < 18 => "decor_print" + (pick % 4),
            < 20 => "decor_twig" + (pick % 3),
            _ => null,
        };
    }

    /// <summary>Picks what lies on a path tile: wheel ruts along a run of path, or footprints, small stones and clods.</summary>
    /// <param name="roll">The tile's hash, not negative.</param>
    /// <param name="rut">The direction of the ruts the tile carries: 0 for none, 1 across, 2 up and down.</param>
    /// <returns>The sprite name, or null for a plain path.</returns>
    internal string? PathDecor(int roll, int rut)
    {
        int chance = roll % 100;
        int pick = (roll / 100) % 64;

        if (rut != 0 && chance < 80)
        {
            return (rut == 1 ? "decor_ruth" : "decor_rutv") + (pick % 2);
        }

        return chance switch
        {
            < 3 => "decor_print" + (pick % 4),
            < 6 => "decor_dirtstone" + (pick % 3),
            < 8 => "decor_clod" + (pick % 2),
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

                if (tile.Length > 0 && ground == Ground.Grass && Varies())
                {
                    Shaded(tile, cell, grass);
                }
                else if (tile.Length > 0)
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

    // The grass of a meadow is lighter and darker in broad soft patches; the tint changes at every corner of a tile, so it blends smoothly across tile edges with no seam.
    private bool Varies()
        => season != Season.Winter && !map!.IsIndoors && map.Id is not ("dunes" or "isle");

    private Color Lit(Color grass, float x, float y)
    {
        float light = Brightness(x, y);
        return new Color(grass.R * light, grass.G * light, grass.B * light, grass.A);
    }

    private void Shaded(string name, Cell cell, Color grass)
    {
        Rect2 region = art.Region(name);
        Vector2 size = art.Sheet.GetSize();
        Vector2 origin = new(cell.X * 16, cell.Y * 16);
        Vector2 end = region.End;
        DrawPrimitive(
            [origin, origin + new Vector2(16, 0), origin + new Vector2(16, 16), origin + new Vector2(0, 16)],
            [Lit(grass, cell.X, cell.Y), Lit(grass, cell.X + 1, cell.Y), Lit(grass, cell.X + 1, cell.Y + 1), Lit(grass, cell.X, cell.Y + 1)],
            [region.Position / size, new Vector2(end.X, region.Position.Y) / size, end / size, new Vector2(region.Position.X, end.Y) / size],
            art.Sheet);
    }

    private float Noise(int salt, float x, float y, float wave)
    {
        float gx = x / wave;
        float gy = y / wave;
        int ix = (int)MathF.Floor(gx);
        int iy = (int)MathF.Floor(gy);
        float fx = gx - ix;
        float fy = gy - iy;
        fx *= fx * (3 - (2 * fx));
        fy *= fy * (3 - (2 * fy));
        float top = float.Lerp(Lattice(salt, ix, iy), Lattice(salt, ix + 1, iy), fx);
        float bottom = float.Lerp(Lattice(salt, ix, iy + 1), Lattice(salt, ix + 1, iy + 1), fx);
        return float.Lerp(top, bottom, fy);
    }

    private float Lattice(int salt, int x, int y)
        => (Scramble(unchecked((x * 31) + seed + (salt * 977)), unchecked((y * 17) - (salt * 131) + (seed >> 3))) % 1024) / 1023f;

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
            if (DirtDecor(Scramble(cell.X, cell.Y), Lushness(cell.X + 0.5f, cell.Y + 0.5f)) is { } soil)
            {
                Tile(soil, cell, Colors.White);
            }

            return;
        }

        if (ground == Ground.Path && !map!.IsIndoors && map.Id != "frostpeak")
        {
            bool across = map.GroundAt(new Cell(cell.X - 1, cell.Y)) == Ground.Path && map.GroundAt(new Cell(cell.X + 1, cell.Y)) == Ground.Path;
            bool along = map.GroundAt(new Cell(cell.X, cell.Y - 1)) == Ground.Path && map.GroundAt(new Cell(cell.X, cell.Y + 1)) == Ground.Path;

            // Only one row or column in three is rutted, and where the line does not cross another path.
            int rut = across == along ? 0 : across ? (Scramble(7, cell.Y) % 3 == 0 ? 1 : 0) : (Scramble(cell.X, 7) % 3 == 0 ? 2 : 0);

            if (PathDecor(Scramble(cell.X, cell.Y), rut) is { } worn)
            {
                Tile(worn, cell, Colors.White);
            }

            return;
        }

        if (ground == Ground.Cave && map!.Id.IsMine)
        {
            int litter = Scramble(cell.X, cell.Y);

            if ((CaveDecor(litter) ?? CaveMoss(litter, false)) is { } strewn)
            {
                Tile(strewn, cell, Colors.White);
            }

            return;
        }

        if (ground == Ground.CaveWall && map!.Id.IsMine && map.GroundAt(new Cell(cell.X, cell.Y + 1)) == Ground.Cave)
        {
            if (CaveMoss(Scramble(cell.X, cell.Y), true) is { } clinging)
            {
                Tile(clinging, cell, Colors.White);
            }

            return;
        }

        if (ground != Ground.Grass || map!.IsIndoors || map.Id is "dunes")
        {
            return;
        }

        int roll = Scramble(cell.X, cell.Y);

        if (season == Season.Winter && map.Id is not "isle")
        {
            if (roll % 100 < 9)
            {
                Tile("decor_dry" + ((roll / 100) % 3), cell, Colors.White);
            }

            return;
        }

        float x = cell.X + 0.5f;
        float y = cell.Y + 0.5f;

        if (GrassDecor(roll, Lushness(x, y), Bloom(x, y), Scramble(cell.X / 6, cell.Y / 6), season == Season.Fall) is { } lying)
        {
            Tile(lying, cell, lying.StartsWith("decor_grass", StringComparison.Ordinal) || lying.StartsWith("decor_clump", StringComparison.Ordinal) || lying.StartsWith("decor_weed", StringComparison.Ordinal) ? Lit(grass, x, y) : Colors.White);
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

        Color tint = season != Season.Winter && map!.Id is not ("dunes" or "isle") ? (map.IsIndoors ? grass : Lit(grass, cell.X + 0.5f, cell.Y + 0.5f)) : Colors.White;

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
