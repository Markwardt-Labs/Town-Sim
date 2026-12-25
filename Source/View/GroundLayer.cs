namespace Markwardt.TownSim;

/// <summary>Draws the ground, tilled soil, one tile crops and flat things of the map in view.</summary>
internal sealed partial class GroundLayer(IArt art, ICatalog catalog) : Node2D
{
    private MapState? map;
    private Season season;
    private readonly int chunkSize = 8;
    private readonly Dictionary<(int X, int Y), Chunk> chunks = [];
    private readonly List<(float Away, Chunk Chunk, int Frame)> work = [];
    private readonly Rid[] tails = new Rid[2];
    private readonly int[] tailStamps = [-1, -1];
    private int[] chunkSigns = [];
    private int[] nextSigns = [];
    private int chunksAcross;
    private int globalSign;
    private int globalVersion;
    private int furnishedStamp = -1;
    private int showing;
    private Rect2I viewTiles;
    private Rect2I chunkRange;
    private Rid pen;
    private bool building;
    private IReadOnlyList<Furnishing> furnishings = [];
    private ILookup<Cell, Furnishing> furnished = Enumerable.Empty<Furnishing>().ToLookup(piece => piece.Cell);
    private int water;
    private string floor = "";
    private string wall = "";
    private string rug = "";
    private float waterSeconds;
    private float trapSeconds;
    private readonly SearchValues<byte> moving = SearchValues.Create([(byte)Ground.Water, (byte)Ground.Spring, (byte)Ground.Vent, (byte)Ground.Lava, (byte)Ground.Onsen]);
    private readonly (int X, int Y)[] sides = [(0, -1), (1, 0), (0, 1), (-1, 0)];
    private readonly (int X, int Y)[] around = [(0, -1), (1, -1), (1, 0), (1, 1), (0, 1), (-1, 1), (-1, 0), (-1, -1)];
    private readonly Vector2[] quarters = [new(0, 0), new(8, 0), new(8, 8), new(0, 8)];
    private readonly (int X, int Y)[] corners = [(-1, -1), (1, -1), (1, 1), (-1, 1)];

    // The kinds of ground that hang over one another, from the lowest to the highest.
    private readonly string[] layers = ["path", "stone", "basalt", "brine", "dirt", "snow_dirt", "mud", "scree", "sand", "dune", "ash", "shingle", "seabed", "tuff", "heath", "alpine", "grass", "heath_snow", "tuff_snow", "snow"];
    private readonly List<string> lips = [];

    // The tiles of the headland that lead into the sea cave, which are drawn as the cliff they are cut into, with the mouth over them.
    private readonly List<Cell> mouths = [];

    // The tiles before a doorway that the road is carried on over, though the map has bare ground there.
    private readonly List<Cell> steps = [];

    // The middles of the sea stacks off the headland, each a cross of cliff tiles which is drawn as sea with one tall rock in it.
    private readonly List<Cell> stacks = [];
    private readonly HashSet<Cell> stackSea = [];
    private readonly Dictionary<string, (int Ground, int[]? Heights, int[]? Sounded)> surveys = [];
    private string surveyed = "";

    // The layer of every tile's ground, read once for as long as the map stands unchanged since each is asked for by all the tiles round it, and only used while drawing.
    private int[] ranked = [];

    // The shadows that wall faces cast on a tile, painted once for each set of faces round it.
    private readonly Dictionary<int, ImageTexture> shadows = [];
    // How many tiles of open water lie between each tile and dry ground, out of doors.
    private int[] fathoms = [];

    // The open water's depths for the map as it is, kept as long as the banks are since a whole map's worth takes long to work out.
    private int[]? sounded;

    // The tiles drawn, from the first column and row up to but not including the last, which on a large map follow the view since drawing every tile of it would take far too long.
    private int windowLeft;
    private int windowTop;
    private int windowRight;
    private int windowBottom;
    private (int Width, int Height) extent;
    private bool followed;
    private int stacked;
    private readonly IShoreline shoreline = new Shoreline();
    private readonly IBackdrop backdrop = new Backdrop();
    private readonly ITerraces terraces = new Terraces();

    // How high each tile of rock of the map as it is stands, kept as long as the banks are.
    private int[]? heights;

    // The painted water and banks of the tiles at a shore, one for each frame, kept until the ground or the season changes.
    private readonly Dictionary<(int Index, int Frame), (Ground Liquid, ImageTexture Picture)?> shores = [];

    // How far the liquid reaches over each tile it has been asked about, kept as long as the banks are.
    private readonly Dictionary<int, (Ground Liquid, float[] Depths)?> soundings = [];
    private readonly float[] open = [.. Enumerable.Repeat(64f, 256)];
    private int shored;

    // The painted sheets of ice and thawed stone of the tiles they reach, kept as long as the banks are.
    private readonly Dictionary<int, ImageTexture?> sheets = [];
    private Image? pixels;
    private bool trapped;
    private bool animated;
    private int signature;
    private int nextGlobal;
    private int seed;

    private bool Large => map is not null && map.Width * map.Height > 4096;

    /// <summary>Gets what covers the dark beyond the land of the map shown, when it is out of doors.</summary>
    internal IBackdrop Backdrop => backdrop;

    /// <summary>Gets how many chunks have been drawn so far.</summary>
    internal int Builds { get; private set; }

    /// <summary>Gets which picture of the water is shown, 0 or 1.</summary>
    internal int Showing => showing;

    /// <summary>The tiles that are drawn.</summary>
    internal Rect2I Window => new(windowLeft, windowTop, windowRight - windowLeft, windowBottom - windowTop);

    /// <summary>Shows a map.</summary>
    /// <param name="shown">The map.</param>
    /// <param name="time">The season.</param>
    /// <param name="decor">The floor and walls chosen for the players' home.</param>
    /// <returns>True when what is shown has changed, so that the chunks it touches are drawn again.</returns>
    public bool Show(MapState shown, Season time, (int Floor, int Wall) decor)
    {
        bool home = shown.Id == "home";
        // A neighbor's home is done up as they like it.
        RoomStyle? theirs = shown.Id.StartsWith("house_", StringComparison.Ordinal) ? catalog.Villager(shown.Id["house_".Length..])?.Room : null;
        floor = shown.Tent ? "tent_floor" : home && decor.Floor > 0 && decor.Floor < catalog.Floors.Count ? catalog.Floors[decor.Floor].Id : theirs?.Floor ?? "";
        wall = shown.Tent ? "tent_wall" : home && decor.Wall > 0 && decor.Wall < catalog.Walls.Count ? catalog.Walls[decor.Wall].Id : theirs?.Wall ?? "";
        // A colour there is no rug of is the plain red one, never a picture that is missing.
        rug = !shown.Tent && theirs?.Rug is { } colour && art.Has("rug_" + colour) ? colour : "";
        int now = Sign(shown, time);
        bool same = ReferenceEquals(map, shown) && now == signature;
        bool another = !ReferenceEquals(map, shown) || (shown.Width, shown.Height) != extent;
        bool wholly = another || nextGlobal != globalSign || nextSigns.Length != chunkSigns.Length;
        globalSign = nextGlobal;
        (chunkSigns, nextSigns) = (nextSigns, chunkSigns);
        chunksAcross = (shown.Width + chunkSize - 1) / chunkSize;
        map = shown;

        if (another)
        {
            Forget();
            extent = (shown.Width, shown.Height);
            followed = false;
            (windowLeft, windowTop, windowRight, windowBottom) = (0, 0, shown.Width, shown.Height);
            viewTiles = new Rect2I(0, 0, shown.Width, shown.Height);
        }

        if (wholly)
        {
            globalVersion++;
        }

        if (!same)
        {
            Array.Fill(ranked, int.MinValue);
        }

        mouths.Clear();
        mouths.AddRange(shown.Id == "overworld" ? shown.Warps.Where(warp => warp.Map == "seacave" && shown.AreaAt(warp.From) == "headland").Select(warp => warp.From) : []);
        steps.Clear();
        steps.AddRange(shown.Id == "overworld" ? shown.Buildings.Where(building => building.Id == "barrow").Select(building => new Cell(building.X + (building.Width / 2), building.Y + building.Height)) : []);
        seed = shown.Id.Aggregate(17, (sum, letter) => unchecked((sum * 31) + letter));
        season = time;
        signature = now;

        HashCode ground = new();
        ground.Add(shown.Id);
        ground.Add(time);
        ground.AddBytes(shown.Tiles);

        if (ground.ToHashCode() is int fresh && (fresh != shored || another))
        {
            // Terraces and depths take long to work out over a large map, so they are kept for when it is walked into again.
            if (heights is not null || sounded is not null)
            {
                surveys[surveyed] = (shored, heights, sounded);
            }

            surveyed = shown.Id;

            shored = fresh;
            backdrop.Show(shown, fresh);
            shores.Clear();
            soundings.Clear();
            sheets.Clear();
            (heights, sounded) = surveys.TryGetValue(shown.Id, out (int Ground, int[]? Heights, int[]? Sounded) kept) && kept.Ground == fresh ? (kept.Heights, kept.Sounded) : (null, null);
            stackSea.Clear();
            stacks.Clear();
            int tiles = shown.Id == "overworld" ? shown.Width * shown.Height : 0;

            // Only a cliff tile can be a stack, which is cheap to ask and leaves very few to look round.
            for (int index = 0; index < tiles; index++)
            {
                Cell cell = shown.CellAt(index);

                if (shown.GroundAt(cell) == Ground.Cliff && Stacked(shown, cell) && shown.AreaAt(cell) == "headland")
                {
                    stacks.Add(cell);
                }
            }

            foreach (Cell stack in stacks)
            {
                stackSea.Add(stack);

                foreach ((int x, int y) in sides)
                {
                    stackSea.Add(new Cell(stack.X + x, stack.Y + y));
                }
            }
        }

        return !same;
    }

    /// <summary>Keeps the drawn tiles of a large map around what the camera sees, moving what is drawn once the view nears the edge of it.</summary>
    /// <param name="view">What is in view, in pixels of the map.</param>
    public void Follow(Rect2 view)
    {
        if (map is null || !Large)
        {
            return;
        }

        int left = (int)MathF.Floor(view.Position.X / 16) - 3;
        int top = (int)MathF.Floor(view.Position.Y / 16) - 3;
        int right = (int)MathF.Ceiling(view.End.X / 16) + 3;
        int bottom = (int)MathF.Ceiling(view.End.Y / 16) + 3;
        viewTiles = new Rect2I(left + 2, top + 2, right - left - 4, bottom - top - 4);

        if (followed && left >= windowLeft - (windowLeft == 0 ? 3 : 0) && top >= windowTop - (windowTop == 0 ? 3 : 0) && right <= windowRight + (windowRight == map.Width ? 3 : 0) && bottom <= windowBottom + (windowBottom == map.Height ? 3 : 0))
        {
            return;
        }

        followed = true;
        (windowLeft, windowTop, windowRight, windowBottom) = (Math.Max(0, left - 12), Math.Max(0, top - 12), Math.Min(map.Width, right + 12), Math.Min(map.Height, bottom + 12));
    }

    /// <summary>Follows the trap clock, which the floor traps spring by.</summary>
    /// <param name="now">The trap clock, in seconds.</param>
    public void Tick(float now)
    {
        bool moved = trapped && (int)(now * 5) != (int)(trapSeconds * 5);
        trapSeconds = now;

        if (moved)
        {
            globalVersion++;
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

    /// <summary>Picks what lies on a floor tile of a mine: litter or moss, and nothing in a way out, where it would look to be growing in the gap of the wall.</summary>
    /// <param name="map">The mine.</param>
    /// <param name="cell">The tile.</param>
    /// <returns>The sprite name, or null for a bare tile.</returns>
    internal string? Litter(MapState map, Cell cell)
    {
        int roll = Scramble(cell.X, cell.Y);

        return map.Warps.Any(warp => warp.From == cell) ? null : CaveDecor(roll) ?? CaveMoss(roll, false);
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

    /// <summary>Gives how much lighter or darker the grass is at a point: up to ten percent either way, a hue-preserving multiplier that changes smoothly from one point to the next.</summary>
    /// <param name="x">The position, in cells.</param>
    /// <param name="y">The position, in cells.</param>
    /// <returns>The brightness multiplier, between 0.94 and 1.06.</returns>
    internal float Brightness(float x, float y)
        => 1 + (0.1f * Math.Clamp((Lushness(x, y) - 0.5f) * 2.4f, -1f, 1f));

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

    /// <summary>Picks what lies on a tile of bare earth out of doors: clods, pebbles, small stones, footprints, fallen twigs, scatters of grit and tufts of dry grass.</summary>
    /// <param name="roll">The tile's hash, not negative.</param>
    /// <returns>The sprite name, or null for bare earth.</returns>
    internal string? DirtDecor(int roll)
    {
        int chance = roll % 100;
        int pick = (roll / 100) % 64;

        return chance switch
        {
            < 9 => "decor_clod" + (pick % 2),
            < 12 => "decor_pebble" + (pick % 2),
            < 15 => "decor_dirtstone" + (pick % 3),
            < 18 => "decor_print" + (pick % 4),
            < 20 => "decor_twig" + (pick % 3),
            < 25 => "decor_gravel" + (pick % 3),
            < 30 => "decor_dirttuft" + (pick % 3),
            _ => null,
        };
    }

    /// <summary>Picks what lies on a path tile: footprints, small stones and clods.</summary>
    /// <param name="roll">The tile's hash, not negative.</param>
    /// <returns>The sprite name, or null for a plain path.</returns>
    internal string? PathDecor(int roll)
    {
        int chance = roll % 100;
        int pick = (roll / 100) % 64;

        return chance switch
        {
            < 3 => "decor_print" + (pick % 4),
            < 6 => "decor_dirtstone" + (pick % 3),
            < 8 => "decor_clod" + (pick % 2),
            _ => null,
        };
    }

    /// <summary>Finds which of the eight tiles round a tile belong to the same patch.</summary>
    /// <param name="cell">The tile.</param>
    /// <param name="joins">Whether a tile belongs to the patch.</param>
    /// <returns>A bit for each neighbour that belongs, clockwise from north: north 1, north east 2, east 4 and so on to north west 128.</returns>
    internal int Joined(Cell cell, Func<Cell, bool> joins)
    {
        int joined = 0;

        for (int step = 0; step < around.Length; step++)
        {
            if (joins(new Cell(cell.X + around[step].X, cell.Y + around[step].Y)))
            {
                joined |= 1 << step;
            }
        }

        return joined;
    }

    /// <summary>Picks the shape of one quarter of a tile of a patch from the three neighbours beside that quarter.</summary>
    /// <param name="joined">The neighbours that belong to the patch, as <see cref="Joined"/> gives them.</param>
    /// <param name="quarter">The quarter: 0 top left, 1 top right, 2 bottom right, 3 bottom left.</param>
    /// <returns>"outer" for a rounded corner, "first" or "second" for an open side (the one clockwise from the quarter's corner, or the one before it), "inner" for a nub at a corner whose diagonal neighbour alone is missing, or null when the quarter is all patch.</returns>
    internal string? Piece(int joined, int quarter)
    {
        bool first = (joined & (1 << (quarter * 2))) != 0;
        bool second = (joined & (1 << (((quarter * 2) + 6) % 8))) != 0;
        bool between = (joined & (1 << (((quarter * 2) + 7) % 8))) != 0;
        return (first, second) switch
        {
            (false, false) => "outer",
            (false, true) => "first",
            (true, false) => "second",
            _ => between ? null : "inner",
        };
    }

    /// <summary>Picks the neighbour whose ground shows past the rim of one quarter of a tile. At an outer corner that is the ground of both sides where they agree, then the diagonal one where it agrees with either.</summary>
    /// <param name="shown">The map.</param>
    /// <param name="cell">The tile.</param>
    /// <param name="quarter">The quarter.</param>
    /// <param name="piece">The shape of the quarter, as <see cref="Piece"/> gives it.</param>
    /// <returns>The neighbour.</returns>
    internal Cell Beneath(MapState shown, Cell cell, int quarter, string piece)
    {
        Cell At(int step) => new(cell.X + around[step % 8].X, cell.Y + around[step % 8].Y);
        Cell first = At(quarter * 2);
        Cell second = At((quarter * 2) + 6);
        Cell between = At((quarter * 2) + 7);
        Ground one = GroundIn(shown, first);
        Ground other = GroundIn(shown, second);
        return piece switch
        {
            "second" => second,
            "inner" => between,
            "outer" when one != other && (GroundIn(shown, between) == one || GroundIn(shown, between) == other) => between,
            _ => first,
        };
    }

    /// <summary>Names the lips of higher ground that carry on over the ground shown past the rim of one quarter of a tile of the map in view, so that no sliver of the lower ground is left bare between them and the bank.</summary>
    /// <param name="cell">The tile with the rim.</param>
    /// <param name="quarter">The quarter.</param>
    /// <param name="piece">The shape of the quarter, as <see cref="Piece"/> gives it.</param>
    /// <returns>The sprite names, in a list that the next call of this or of <see cref="Lips"/> fills again.</returns>
    internal IReadOnlyList<string> RimLips(Cell cell, int quarter, string piece)
    {
        lips.Clear();

        if (piece == "inner")
        {
            return lips;
        }

        Cell beneath = Beneath(map!, cell, quarter, piece);
        int lowest = Rank(beneath);

        if (lowest < 0)
        {
            return lips;
        }

        int variant = (Speck(beneath) / 2) % 2;

        foreach (int side in (ReadOnlySpan<int>)[quarter, (quarter + 3) % 4])
        {
            bool open = piece == "outer" || piece == (side == quarter ? "first" : "second");

            // An open side of an outer corner is met beside the tile. Where only one side is open, the ground past it is met by the closed side's ground across the diagonal.
            if (piece != "outer" && open)
            {
                continue;
            }

            (int dx, int dy) = around[open ? side * 2 : ((quarter * 2) + 7) % 8];
            int rank = Rank(new Cell(cell.X + dx, cell.Y + dy));

            if (rank > lowest)
            {
                lips.Add($"edge_{layers[rank]}{1 << side}_{variant}");
            }
        }

        return lips;
    }

    /// <summary>Names the kind of ground seen on a tile of the map in view, as it takes part in the overlapping of one ground over another.</summary>
    /// <param name="cell">The tile.</param>
    /// <returns>The kind, or null for a tile off the map and for water, rock, planks and anything else that nothing overlaps.</returns>
    internal string? Surface(Cell cell)
    {
        if (!map!.Contains(cell))
        {
            return null;
        }

        // Loose paving lies as low as a trodden path, so the ground beside it spills over its edges.
        if (map.ObjectAt(cell) is { } lying && Loose(lying.Item))
        {
            return "path";
        }

        return Seen(cell) switch
        {
            Ground.Path => "path",
            Ground.Stone => "stone",
            Ground.Basalt => "basalt",
            Ground.Brine => "brine",
            Ground.Dirt => floor.Length > 0 ? null : Snowy(cell) ? "snow_dirt" : "dirt",
            Ground.Mud => Snowy(cell) ? "mud_snow" : "mud",
            Ground.Scree => "scree",
            Ground.Sand => "sand",
            Ground.Dune => "dune",
            Ground.Ash => "ash",
            Ground.Shingle => "shingle",
            Ground.Seabed => "seabed",
            Ground.Tuff => season == Season.Winter ? "tuff_snow" : "tuff",
            Ground.Heath => Snowy(cell) ? "heath_snow" : "heath",
            Ground.Alpine => season == Season.Winter ? "snow" : "alpine",
            Ground.Grass => Snowy(cell) ? "snow" : "grass",
            Ground.Snow => "snow",
            _ => null,
        };
    }

    /// <summary>Finds the tile whose patch of higher ground turns an outer corner at one corner of a tile: it alone, of the four tiles that meet there, is higher than the other three, which are all of one kind.</summary>
    /// <param name="cell">The tile.</param>
    /// <param name="corner">The corner: 0 top left, 1 top right, 2 bottom right, 3 bottom left.</param>
    /// <returns>The higher tile, or null when no patch turns there.</returns>
    internal Cell? Turn(Cell cell, int corner)
    {
        (int dx, int dy) = corners[corner];
        Span<Cell> met = [cell, new Cell(cell.X + dx, cell.Y), new Cell(cell.X, cell.Y + dy), new Cell(cell.X + dx, cell.Y + dy)];
        int highest = -1;
        int lowest = layers.Length;
        int sum = 0;
        Cell higher = cell;

        foreach (Cell tile in met)
        {
            int rank = Rank(tile);

            if (rank < 0)
            {
                return null;
            }

            sum += rank;
            lowest = Math.Min(lowest, rank);

            if (rank > highest)
            {
                highest = rank;
                higher = tile;
            }
        }

        if (highest == lowest || sum != highest + (lowest * 3))
        {
            return null;
        }

        foreach (Cell tile in met)
        {
            // Loose paving is drawn with its tile, which a rounding would wipe away.
            if (map!.ObjectAt(tile) is { } lying && Loose(lying.Item))
            {
                return null;
            }
        }

        return higher;
    }

    /// <summary>Names the lips that higher ground beside a tile of the map in view hangs over it, lowest first: one for the sides each kind of ground is on, a notch for a corner it reaches only diagonally, and a fillet where two kinds of higher ground meet in a corner.</summary>
    /// <param name="cell">The tile.</param>
    /// <returns>The sprite names, in a list that the next call fills again.</returns>
    internal IReadOnlyList<string> Lips(Cell cell)
    {
        lips.Clear();

        int lowest = Rank(cell);

        if (lowest < 0)
        {
            return lips;
        }

        int highest = lowest;
        Span<int> ranks = stackalloc int[around.Length];

        for (int step = 0; step < around.Length; step++)
        {
            ranks[step] = Rank(new Cell(cell.X + around[step].X, cell.Y + around[step].Y));
            highest = Math.Max(highest, ranks[step]);
        }

        int variant = (Speck(cell) / 2) % 2;

        for (int rank = lowest + 1; rank <= highest; rank++)
        {
            int found = 0;

            for (int side = 0; side < 4; side++)
            {
                if (ranks[side * 2] == rank)
                {
                    found |= 1 << side;
                }
            }

            if (found != 0)
            {
                lips.Add($"edge_{layers[rank]}{found}_{variant}");
            }

            // Ground that is only diagonally beside a tile, between two sides of lower ground, leaves a notch in the corner.
            for (int corner = 0; corner < 4; corner++)
            {
                int first = ranks[corner * 2];
                int second = ranks[((corner + 3) % 4) * 2];

                if (ranks[((corner * 2) + 7) % 8] == rank && first >= 0 && first < rank && second >= 0 && second < rank)
                {
                    lips.Add($"edge_{layers[rank]}_notch{corner}");
                }

                // Two kinds of higher ground on two sides are two lips, so the corner between them is rounded on its own.
                if (Math.Max(first, second) == rank && Math.Min(first, second) > lowest && first != second)
                {
                    lips.Add($"edge_{layers[rank]}_fillet{corner}");
                }
            }
        }

        return lips;
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        waterSeconds += (float)delta;

        if (waterSeconds > 0.7f && map is not null)
        {
            if (!animated)
            {
                waterSeconds = 0;
            }
            else if (Drawn(1 - showing))
            {
                waterSeconds = 0;
                showing = 1 - showing;

                foreach (Chunk chunk in chunks.Values)
                {
                    for (int frame = 0; frame < 2; frame++)
                    {
                        if (chunk.Items[frame].IsValid)
                        {
                            RenderingServer.CanvasItemSetVisible(chunk.Items[frame], frame == showing);
                        }
                    }
                }

                for (int frame = 0; frame < 2; frame++)
                {
                    if (tails[frame].IsValid)
                    {
                        RenderingServer.CanvasItemSetVisible(tails[frame], frame == showing);
                    }
                }
            }
        }

        Pump();
    }

    /// <inheritdoc />
    public override void _ExitTree()
        => Forget();

    // Whether every chunk wanted shows a water frame as the map is now.
    private bool Drawn(int frame)
    {
        if (map is null || (Large && !followed))
        {
            return false;
        }

        for (int y = windowTop / chunkSize; y <= (windowBottom - 1) / chunkSize; y++)
        {
            for (int x = windowLeft / chunkSize; x <= (windowRight - 1) / chunkSize; x++)
            {
                if (!chunks.TryGetValue((x, y), out Chunk? chunk) || Stale(chunk, frame))
                {
                    return false;
                }
            }
        }

        return tailStamps[frame] == globalVersion;
    }

    private bool Stale(Chunk chunk, int frame)
        => !chunk.Items[frame].IsValid || chunk.Globals[frame] != globalVersion || chunk.Signs[frame] != chunkSigns[(chunk.Y * chunksAcross) + chunk.X];

    private void Forget()
    {
        foreach (Chunk chunk in chunks.Values)
        {
            Free(chunk);
        }

        chunks.Clear();

        for (int frame = 0; frame < 2; frame++)
        {
            if (tails[frame].IsValid)
            {
                RenderingServer.FreeRid(tails[frame]);
                tails[frame] = default;
            }

            tailStamps[frame] = -1;
        }
    }

    private void Free(Chunk chunk)
    {
        for (int frame = 0; frame < 2; frame++)
        {
            if (chunk.Items[frame].IsValid)
            {
                RenderingServer.FreeRid(chunk.Items[frame]);
                chunk.Items[frame] = default;
            }
        }
    }

    // Draws what is not drawn yet or not any more, the chunks in view at once and the rest as far as there is time for them this frame, and lets go of the chunks left behind.
    private void Pump()
    {
        if (map is null || (Large && !followed))
        {
            return;
        }

        int firstX = windowLeft / chunkSize;
        int lastX = (windowRight - 1) / chunkSize;
        int firstY = windowTop / chunkSize;
        int lastY = (windowBottom - 1) / chunkSize;

        Rect2I range = new(firstX, firstY, lastX - firstX, lastY - firstY);

        if (range != chunkRange)
        {
            chunkRange = range;

            foreach (Chunk chunk in chunks.Values.Where(chunk => chunk.X < firstX || chunk.X > lastX || chunk.Y < firstY || chunk.Y > lastY).ToList())
            {
                Free(chunk);
                chunks.Remove((chunk.X, chunk.Y));
            }
        }

        int frames = animated ? 2 : 1;
        Vector2 centre = new(viewTiles.Position.X + (viewTiles.Size.X / 2f), viewTiles.Position.Y + (viewTiles.Size.Y / 2f));
        work.Clear();

        for (int frame = 0; frame < frames; frame++)
        {
            int which = (showing + frame) % 2;

            if (tailStamps[which] != globalVersion)
            {
                BuildTail(which);
            }

            for (int y = firstY; y <= lastY; y++)
            {
                for (int x = firstX; x <= lastX; x++)
                {
                    if (!chunks.TryGetValue((x, y), out Chunk? chunk))
                    {
                        chunks[(x, y)] = chunk = new Chunk(x, y);
                    }

                    if (!Stale(chunk, which))
                    {
                        continue;
                    }

                    bool visible = !Large || (frame == 0 && new Rect2I(x * chunkSize, y * chunkSize, chunkSize, chunkSize).Intersects(viewTiles));

                    if (visible)
                    {
                        Build(chunk, which);
                    }
                    else
                    {
                        float away = new Vector2((x * chunkSize) + (chunkSize / 2f), (y * chunkSize) + (chunkSize / 2f)).DistanceSquaredTo(centre) + (frame * 100000);
                        work.Add((away, chunk, which));
                    }
                }
            }
        }

        if (work.Count == 0)
        {
            return;
        }

        work.Sort((first, second) => first.Away.CompareTo(second.Away));
        long begun = System.Diagnostics.Stopwatch.GetTimestamp();

        foreach ((float _, Chunk chunk, int which) in work)
        {
            Build(chunk, which);

            if (System.Diagnostics.Stopwatch.GetElapsedTime(begun).TotalMilliseconds > 3)
            {
                break;
            }
        }
    }

    // Gives the pen a canvas item of its own for one picture of a chunk, or a clean one when it has had one.
    private Rid Canvas(ref Rid item, int frame, int index)
    {
        if (item.IsValid)
        {
            RenderingServer.CanvasItemClear(item);
        }
        else
        {
            item = RenderingServer.CanvasItemCreate();
            RenderingServer.CanvasItemSetParent(item, GetCanvasItem());
            RenderingServer.CanvasItemSetDrawIndex(item, index);
            RenderingServer.CanvasItemSetUseParentMaterial(item, true);
        }

        RenderingServer.CanvasItemSetVisible(item, frame == showing || !animated);
        return item;
    }

    private void Build(Chunk chunk, int frame)
    {
        Builds++;
        // What stands up from a tile reaches over the chunk above, so each row of chunks is drawn over the one behind it.
        pen = Canvas(ref chunk.Items[frame], frame, -1000 + chunk.Y);
        chunk.Globals[frame] = globalVersion;
        chunk.Signs[frame] = chunkSigns[(chunk.Y * chunksAcross) + chunk.X];
        water = frame;
        int left = chunk.X * chunkSize;
        int top = chunk.Y * chunkSize;
        int right = Math.Min(map!.Width, left + chunkSize);
        int bottom = Math.Min(map.Height, top + chunkSize);
        Color grass = season switch
        {
            Season.Summer => new Color(1.05f, 1.02f, 0.82f),
            Season.Fall => new Color(1.68f, 0.86f, 0.8f),
            _ => Colors.White,
        };

        building = true;
        fathoms = map.IsIndoors ? [] : sounded ??= Sounded();

        if (furnishedStamp != globalVersion)
        {
            furnishedStamp = globalVersion;
            furnishings = map.Furnishings();
            furnished = furnishings.ToLookup(piece => piece.Cell);
        }

        for (int y = top; y < bottom; y++)
        {
            for (int x = left; x < right; x++)
            {
                Cell cell = new(x, y);
                Ground ground = Seen(cell);
                int hash = Speck(cell);
                string tile = TileAt(cell);

                // Ice is a sheet laid over the snow, so that it need not end on the edge of a tile.
                if (ground == Ground.Ice)
                {
                    tile = Snowfield(x, y, hash);
                }

                if (tile.Length > 0 && ground == Ground.Grass && Varies(cell))
                {
                    Shaded(tile, cell, (x, y) => Lit(grass, x, y), new Rect2(0, 0, 16, 16));
                }
                else if (tile.Length > 0 && Earthy(ground, cell))
                {
                    Shaded(tile, cell, Earth, new Rect2(0, 0, 16, 16));
                }
                else if (ground == Ground.Water && fathoms.Length > 0)
                {
                    Shaded(tile, cell, Deep, new Rect2(0, 0, 16, 16));
                }
                else if (tile.Length > 0 && Seen(cell).IsRockCliff)
                {
                    Shaded(tile, cell, (x, y) => Stony(cell, x, y), new Rect2(0, 0, 16, 16));
                }
                else if (tile.Length > 0)
                {
                    Tile(tile, cell, ground == Ground.Grass && season != Season.Winter && AreaAt(cell) is not ("dunes" or "isle") ? grass : Shine(cell));
                }

                // Water, lava and the deep have curving banks of their own; walls, the tops of cliffs and rugs have rounded ones.
                if (Liquid(ground))
                {
                    Underlie(cell, grass);

                    // Only a tile at the rim of a pool shows any ground beside it.
                    if (Joined(cell, beside => Squared(cell, beside, ground)) != 255)
                    {
                        Spread(cell, ground);
                    }

                    Lap(cell);
                }
                else if (ground == Ground.Rug || (Casts(ground) && (ground != Ground.Wall || map.Id == "arena")))
                {
                    Banks(tile, cell, ground, grass);
                }
                else if (ground == Ground.Void)
                {
                    Frame(cell);
                }

                // The rocky underside of an islet hangs into the sky below its southern rim.
                if (ground == Ground.Chasm && map.Id == "skyholm" && GroundAt(new Cell(x, y - 1)) is Ground.Grass or Ground.Path)
                {
                    Tile(Cut("sky_cliff", cell), cell, Colors.White);
                }

                Trim(cell, ground);
                Decorate(cell, ground, grass);

                if (ground.IsRockCliff)
                {
                    Crest(cell);
                    Rise(cell);
                }

                MapObject? flat = map.ObjectAt(cell) is { } found && Flat(found) ? found : null;

                // Loose paving is part of the ground, so what hangs over the ground hangs over it too.
                if (flat is not null && Loose(flat.Item))
                {
                    Lay(flat, cell);
                }

                Overhang(cell, grass);
                Round(cell, grass);
                Fringe(cell, grass);

                if (!Liquid(ground))
                {
                    Spread(cell, ground);
                }

                // A bank that curves reaches a little way onto the open ground beside it.
                if (!Liquid(ground) && Lapped(ground))
                {
                    Lap(cell);
                }

                Shade(cell);
                Deck(cell, ground);
                Causeway(cell);

                foreach (Furnishing piece in furnished[cell].Where(piece => Hung(piece.Sprite) == 0))
                {
                    Tile(Coloured(piece.Sprite), cell, Colors.White);
                }

                if (map.SoilAt(cell) is { } soil)
                {
                    Patch("tilled", cell, Joined(cell, beside => map.SoilAt(beside) is not null));

                    // The damp is a patch of its own on top of the earth, rounded where it meets dry soil.
                    if (soil.Watered)
                    {
                        Patch("tilled_wet", cell, Joined(cell, beside => map.SoilAt(beside) is { Watered: true }));
                    }

                    if (soil.Fertilized)
                    {
                        Tile("fertilizer", cell, Colors.White);
                    }
                }

                // The boards of the greenhouse's raised bed lie over the edge of its soil and under what grows in it.
                if (ground == Ground.Dirt && map.Id == "greenhouse")
                {
                    Bed(cell, grass);
                }

                if (map.SoilAt(cell) is { } sown)
                {
                    // A crop taller than its tile is a standing sprite of the world view, sorted with the actors.
                    if (sown.CropSprite(catalog) is { } sprite && art.Region(sprite).Size.Y <= 16)
                    {
                        Tile(sprite, cell, Colors.White);
                    }
                }

                if (flat is not null && !Loose(flat.Item))
                {
                    Lay(flat, cell);
                }

                if (map.ObjectAt(cell) is { Kind: ObjectKind.Trap } trap)
                {
                    string state = cell.TrapPhaseAt(trapSeconds) switch { TrapPhase.Sprung => "_up", TrapPhase.Warning => "_warn", _ => "" };
                    Tile(trap.Item + state, cell, Colors.White);
                }
            }
        }

        building = false;
    }

    private void BuildTail(int frame)
    {
        pen = Canvas(ref tails[frame], frame, -50);
        tailStamps[frame] = globalVersion;
        water = frame;

        MapState map = this.map!;

        if (furnishedStamp != globalVersion)
        {
            furnishedStamp = globalVersion;
            furnishings = map.Furnishings();
            furnished = furnishings.ToLookup(piece => piece.Cell);
        }

        // What hangs low on the wall reaches over its lower row, so it goes up once the whole wall is there.
        foreach (Furnishing piece in furnishings.Where(piece => Hung(piece.Sprite) > 0))
        {
            Paint(art.Sheet, new Rect2(piece.Cell.X * 16, (piece.Cell.Y * 16) + Hung(piece.Sprite), 16, 16), art.Region(Coloured(piece.Sprite)), Colors.White);
        }

        // Air streams up from a vent into the tile above it, over whatever that tile is.
        for (int y = 1; map.Id == "reef" && y < map.Height; y++)
        {
            for (int x = 0; x < map.Width; x++)
            {
                if (GroundAt(new Cell(x, y)) == Ground.Vent)
                {
                    Tile("bubbles" + water, new Cell(x, y - 1), Colors.White);
                }
            }
        }

        // The mouth of the sea cave stands over its own tiles and reaches up into the cliff above them.
        if (mouths.Count > 0)
        {
            Rect2 region = art.Region("sea_cave_mouth");
            Vector2 foot = new((mouths.Min(cell => cell.X) + mouths.Max(cell => cell.X) + 1) * 8, (mouths[0].Y + 1) * 16);
            Paint(art.Sheet, new Rect2(foot - new Vector2(region.Size.X / 2, region.Size.Y), region.Size), region);
        }

        foreach (Cell stack in stacks)
        {
            Rect2 region = art.Region((Scramble(stack.X, stack.Y) % 3) is int shape and > 0 ? "sea_stack_v" + shape : "sea_stack");
            Vector2 foot = new((stack.X * 16) + 8, (stack.Y + 2) * 16);
            Paint(art.Sheet, new Rect2(foot - new Vector2(region.Size.X / 2, region.Size.Y), region.Size), region);
        }

        if (map.Id == "arena")
        {
            DressPit();
        }

        // The anchor lines are the way back up.
        foreach (Warp exit in map.Id == "reef" ? map.Warps : [])
        {
            Tile("anchor_line", exit.From, Colors.White);
        }

        if (map.Id.IsUnderground)
        {
            // The mine's ladder leans above its hole; the stairs of the barrow and the Undervault are the way itself.
            foreach (Warp exit in map.Warps)
            {
                Tile(map.Id.IsMine ? "ladder_up" : map.Id.IsVault ? "vault_stair_up" : "barrow_stair_up", map.Id.IsMine ? new Cell(exit.From.X, exit.From.Y - 1) : exit.From, Colors.White);
            }
        }
    }

    // The ring in the middle of the arena, the marks of old bouts in its sand and the banners on its far wall.
    private void DressPit()
    {
        List<Cell> face = [.. Enumerable.Range(0, map!.Width).Select(x => new Cell(x, 2)).Where(cell => GroundAt(cell) == Ground.Wall)];

        foreach (Cell cell in face.Where(cell => cell.X % 4 == 1 && cell.X > 2 && cell.X < map.Width - 3))
        {
            Tile("arena_banner", cell, Colors.White);
        }

        Rect2 ring = art.Region("arena_ring");
        Vector2 middle = new(map.Width * 8, (map.Height - 1) * 8);
        Paint(art.Sheet, new Rect2(middle - (ring.Size / 2), ring.Size), ring);

        for (int index = 0; index < map.Width * map.Height; index++)
        {
            Cell cell = map.CellAt(index);
            int roll = Scramble(cell.X, cell.Y);

            // Mostly prints and grit, now and then a drag mark, and seldom a broken haft.
            if (GroundAt(cell) == Ground.Sand && roll % 100 < 13)
            {
                int mark = (roll / 100) % 20;
                Tile("arena_scuff" + (mark < 9 ? 0 : mark < 16 ? 2 : mark < 19 ? 1 : 3), cell, Colors.White);
            }
        }
    }

    // The ground of a tile, where the dark beyond the land of a map out of doors is the country that goes on from the land.
    private Ground GroundAt(Cell cell)
        => backdrop.GroundAt(cell);

    private Ground GroundIn(MapState shown, Cell cell)
        => ReferenceEquals(shown, map) ? GroundAt(cell) : shown.GroundAt(cell);

    private string AreaAt(Cell cell)
        => backdrop.AreaAt(cell);

    // The ground a tile is drawn as, which is cliff where the sea cave's mouth is cut into it, water under a sea stack and road before the barrow's door.
    private Ground Seen(Cell cell)
        => mouths.Contains(cell) ? Ground.Cliff : steps.Contains(cell) ? Ground.Path : stackSea.Contains(cell) ? Ground.Water : GroundAt(cell);

    // A stack is a cross of five cliff tiles with no cliff at its corners; the map's edge may cut one of its arms off.
    private bool Stacked(MapState shown, Cell cell)
    {
        bool Cliff(int x, int y) => shown.GroundAt(new Cell(cell.X + x, cell.Y + y)) == Ground.Cliff;

        return shown.Contains(cell) && Cliff(0, 0) && sides.All(side => Cliff(side.X, side.Y) || !shown.Contains(new Cell(cell.X + side.X, cell.Y + side.Y)))
            && !Cliff(-1, -1) && !Cliff(1, -1) && !Cliff(-1, 1) && !Cliff(1, 1);
    }

    /// <summary>Tells whether a side of a tile, on the map last shown, is kerbed: it is the edge of a causeway, a path no more than four tiles wide with water on both sides of it. A road that only runs along a shore is left to the bank.</summary>
    /// <param name="cell">The tile.</param>
    /// <param name="side">The side: 1 for the east, -1 for the west.</param>
    /// <returns>True when a kerb lies along that side.</returns>
    internal bool Kerbed(Cell cell, int side)
    {
        if (GroundAt(cell) != Ground.Path || GroundAt(new Cell(cell.X + side, cell.Y)) != Ground.Water)
        {
            return false;
        }

        for (int far = 1; far <= 4; far++)
        {
            Ground across = GroundAt(new Cell(cell.X - (side * far), cell.Y));

            if (across != Ground.Path)
            {
                return across == Ground.Water;
            }
        }

        return false;
    }

    private void Causeway(Cell cell)
    {
        if (Kerbed(cell, -1))
        {
            Tile("kerb_w", cell, Colors.White);
        }

        if (Kerbed(cell, 1))
        {
            Tile("kerb_e", cell, Colors.White);
        }
    }

    private int Rank(Cell cell)
    {
        if (!building || !map!.Contains(cell))
        {
            return Surface(cell) is { } kind ? Array.IndexOf(layers, kind) : -1;
        }

        int index = (cell.Y * map.Width) + cell.X;

        if (ranked.Length != map.Width * map.Height)
        {
            ranked = new int[map.Width * map.Height];
            Array.Fill(ranked, int.MinValue);
        }

        if (ranked[index] == int.MinValue)
        {
            ranked[index] = Surface(cell) is { } found ? Array.IndexOf(layers, found) : -1;
        }

        return ranked[index];
    }

    private int Speck(Cell cell)
        => (((cell.X * 73856093) ^ (cell.Y * 19349663)) & 0x7fffffff) % 100;

    // Snow lies out of doors in winter, except on the oasis and the island.
    private bool Snowy(Cell cell)
        => season == Season.Winter && map!.Snowbound(season, AreaAt(cell));

    // The ground tile of a cell, or nothing for the dark outside a room.
    private string TileAt(Cell cell)
    {
        int x = cell.X;
        int y = cell.Y;
        Ground ground = Seen(cell);
        int hash = Speck(cell);

        // Past the tenth floor the rock itself changes.
        bool deep = map!.Id.IsMine && map.Id.FloorNumber > 10;

        // The tracks and banks of the peak are snow and ice, not earth.
        bool frozen = AreaAt(cell) is "frostpeak" or "glacier";

        return ground switch
        {
            // No snow falls on the oasis or the island.
            Ground.Grass when Snowy(cell) => Snowfield(x, y, hash),
            Ground.Grass => hash < 3 && season != Season.Fall ? "grass_flowers" : "grass" + (hash % 4),
            // A floor of one's choosing goes down over the bare earth of the tent too.
            Ground.Dirt or Ground.Floor when floor.Length > 0 => Cut(floor, cell),
            Ground.Wall when wall.Length > 0 => wall,
            Ground.Dirt when map.Id == "greenhouse" => "bed_soil" + (hash % 2),
            // The tent stands on trodden earth, and bare ground out of doors freezes pale in winter.
            Ground.Dirt => map.Id == "home" ? "earth_floor" : Cut(Snowy(cell) ? "snow_dirt" : "dirt", cell),
            Ground.Path => Cut(frozen || Snowy(cell) ? "snow_path" : "path", cell),
            Ground.Snow => Snowfield(x, y, hash),
            Ground.Ice => "ice" + (hash % 2),
            Ground.Spring => Scramble(x, y) % 5 == 0 ? "spring" + water : "spring_calm",
            Ground.Sand => map.Id == "reef" ? "seabed_sand" : map.Id == "arena" ? "arena_sand" + (hash < 18 ? 1 : 0) : Cut("sand", cell),
            // The arena's wall shows its face to the sand below it.
            Ground.Wall when map.Id == "arena" => GroundAt(new Cell(x, y + 1)) == Ground.Sand ? "arena_face" : "arena_wall",
            Ground.Seabed => "seabed" + (hash < 30 ? 1 : 0),
            Ground.Chasm => Cut(map.Id == "skyholm" ? "sky" : "chasm", cell),
            Ground.Vent => "vent" + water,
            Ground.Ash => "ash" + (hash < 20 ? 1 : 0),
            // A cliff seen from the ground below it shows its face.
            Ground.Crag => Faces(cell, Ground.Crag) ? Face("crag_face", cell) : "crag",
            Ground.Lava => "lava" + ((Skin(x, y) * 2) + ((hash + water) % 2)),
            Ground.Basalt => "basalt" + (hash % 2),
            // The second cut, in flower or with dead heather standing out of the snow, is strewn thinly and unevenly.
            Ground.Heath => (Snowy(cell) ? "heath_snow" : "heath") + (Scramble(x, y) % 6 == 0 ? 1 : 0),
            Ground.Shingle => "shingle" + (hash % 2),
            // A sea cliff seen from the ground below it shows its face.
            Ground.Cliff when !Faces(cell, Ground.Cliff) => Crown(x, y),
            Ground.Cliff => Face("cliff_face", cell),
            Ground.Brine => "brine" + (hash < 20 ? 1 : 0),
            // Snow lies thick round the steaming hollow in winter.
            // Marked cuts are strewn thinly over the plain one, so that their flecks show no lattice, and glints likewise on the pools.
            Ground.Tuff => (season == Season.Winter ? "tuff_snow" : "tuff") + (Scramble(x, y) % 9 < 3 ? (Scramble(x, y) % 9) + 1 : 0),
            Ground.Onsen => Scramble(x, y) % 4 == 0 ? "onsen" + water : "onsen_calm",
            // The bluff seen from the floor below it shows its face.
            Ground.Bluff => Faces(cell, Ground.Bluff) ? Face("bluff_face", cell) : "bluff",
            Ground.Water => (Scramble(x, y) % 100 < 18 ? "water_crest" : "water") + water,
            Ground.Stone => Cut("stone_floor", cell),
            Ground.Floor => Cut("wood_floor", cell),
            Ground.Rug => rug.Length > 0 ? "rug_" + rug : "rug",
            Ground.Wall => "wall",
            Ground.Cave => (deep ? "deep_floor" : "cave_floor") + (Scramble(x, y) % 8),
            // A cave wall seen from the floor below it shows its face.
            Ground.CaveWall => GroundAt(new Cell(x, y + 1)) == Ground.Cave ? Face(deep ? "deep_face" : "cave_face", cell) : (deep ? "deep_wall" : "cave_wall"),
            Ground.Bridge => DeckTile(cell),
            // The second cut is in flower, which is kept rare and uneven so that the blooms show no lattice.
            Ground.Alpine => season == Season.Winter ? Snowfield(x, y, hash) : "alpine_grass" + (Scramble(x, y) % 9 == 0 ? 1 : 0),
            Ground.Scree => "scree",
            Ground.Mud => (Snowy(cell) ? "mud_snow" : "mud") + (hash % 2),
            Ground.Dune => "dune" + (Scramble(x, y) % 4),
            // Mostly sound flags, with a cracked, mossy, bone strewn or sunken one here and there.
            Ground.Sandstone => "barrow_floor" + (hash < 6 ? 2 : hash < 11 ? 3 : hash < 15 ? 4 : hash < 20 ? 5 : hash < 42 ? 1 : 0),
            // A wall seen from the room below it shows its face.
            Ground.SandWall => GroundAt(new Cell(x, y + 1)) == Ground.Sandstone ? "barrow_face" : "barrow_wall",
            // Riveted plates, mostly sound, with a grate, a glowing conduit or a sprung one here and there.
            Ground.Plating => Plates(map) + "floor" + (hash < 2 ? 2 : hash < 4 ? 3 : hash < 6 ? 4 : hash < 8 ? 5 : hash < 34 ? 1 : 0),
            Ground.Bulkhead => Plates(map) + (GroundAt(new Cell(x, y + 1)) == Ground.Plating ? "face" : "wall"),
            _ => "",
        };
    }

    /// <summary>Tells whether a tile of rock shows the face of its wall: it stands over open ground or over a lower terrace, however few of the tiles beside it do too.</summary>
    /// <param name="cell">The tile of rock.</param>
    /// <param name="rock">The rock it is.</param>
    /// <returns>True when its face is shown.</returns>
    internal bool Faces(Cell cell, Ground rock)
    {
        Cell below = new(cell.X, cell.Y + 1);
        return Seen(cell) == rock && Seen(below) != Ground.Void && (Seen(below) != rock || Height(below) < Height(cell));
    }

    /// <summary>Gets how high a tile stands on the map last shown: 1 for rock at the foot of a mountain, more on each terrace up it, and 0 where there is no rock. The rock walls of rooms have no terraces.</summary>
    /// <param name="cell">The tile; one past the edge of the map stands as high as the nearest on it.</param>
    /// <returns>The height.</returns>
    internal int Height(Cell cell)
    {
        heights ??= map!.IsIndoors
            ? [.. Enumerable.Range(0, map.Width * map.Height).Select(index => Seen(map.CellAt(index)).IsRockCliff ? 1 : 0)]
            : terraces.Raise(map.Width, map.Height, (x, y) => Seen(new Cell(x, y)).IsRockCliff, map.Id.Aggregate(17, (sum, letter) => unchecked((sum * 31) + letter)));
        return heights[(Math.Clamp(cell.Y, 0, map!.Height - 1) * map.Width) + Math.Clamp(cell.X, 0, map.Width - 1)];
    }

    // The upper floors of the Undervault are brass, the middle ones gone to copper and the deep ones cold steel.
    private string Plates(MapState shown)
        => shown.Id.FloorNumber switch { <= 3 => "vault_", <= 6 => "vault_mid_", _ => "vault_deep_" };

    // Most of a melt is plain; here and there a seam splits it, and more rarely a plate of crust floats on it.
    private int Skin(int x, int y)
        => (Scramble(x, y) % 32) switch { < 24 => 0, < 30 => 1, _ => 2 };

    // A rock face comes in a cut for every pair of the three joints it can have at its left and right edges, numbered left joint times three plus right joint; each edge between two tiles takes its own joint, so that a run of face meets without a seam and does not repeat.
    private string Face(string name, Cell cell)
        => (Joint(cell.X, cell.Y) * 3) + Joint(cell.X + 1, cell.Y) is int cut and > 0 ? name + cut : name;

    private int Joint(int x, int y)
        => Scramble(unchecked((x * 7) + 3), unchecked((y * 13) + 101)) % 3;

    // Wind ripples and drifts are strewn thinly and unevenly, since a mark seen often shows as a lattice.
    private string Snowfield(int x, int y, int hash)
        => "snow" + ((Scramble(x, y) % 9) is int rare and < 2 ? rare + 2 : hash % 2);

    // Floorboards, flagstones and bare earth come in several cuts, picked by the tile, so that their joints and patches fall unevenly.
    private string Cut(string name, Cell cell)
        => (Scramble(cell.X, cell.Y) % 4) is int cut and > 0 && art.Has(name + cut) ? name + cut : name;

    /// <summary>Lists the grass straying onto a tile of sand on the map last shown from the meadows beside it, which breaks the ruled line a straight run of tiles would draw.</summary>
    /// <param name="cell">The tile.</param>
    /// <returns>The sprite names, one for each side a meadow lies on; none indoors, under snow or on other ground.</returns>
    internal IReadOnlyList<string> Strays(Cell cell)
    {
        if (Seen(cell) is not (Ground.Sand or Ground.Dune) || map!.IsIndoors || Snowy(cell))
        {
            return [];
        }

        List<string> strays = [];

        foreach ((string side, int x, int y) in (ReadOnlySpan<(string, int, int)>)[("w", -1, 0), ("e", 1, 0), ("n", 0, -1), ("s", 0, 1)])
        {
            Cell beside = new(cell.X + x, cell.Y + y);

            if (map.Contains(beside) && Seen(beside) == Ground.Grass)
            {
                strays.Add($"decor_fringe_{side}{Scramble(cell.X, cell.Y) % 3}");
            }
        }

        return strays;
    }

    /// <summary>Picks the tile of a deck on the map last shown: whether it runs up and down ("v") or across ("h"), whichever way more of it carries on, and which of its two sides carry a beam, every side but one that more deck or a path leads onto.</summary>
    /// <param name="cell">A tile of the deck.</param>
    /// <returns>The sprite name, ending in the bits 1 for the left or top beam and 2 for the right or bottom one.</returns>
    internal string DeckTile(Cell cell)
        => Upright(cell) ? "bridge_v" + Open(cell, -1, 0, 1, 0) : "bridge_h" + Open(cell, 0, -1, 0, 1);

    // A deck runs whichever way more of it carries on.
    private bool Upright(Cell cell)
        => Run(cell, 0, 1) >= Run(cell, 1, 0);

    private int Run(Cell cell, int x, int y)
    {
        int length = 1;

        foreach (int step in (int[])[1, -1])
        {
            for (int far = 1; far <= 6 && GroundAt(new Cell(cell.X + (x * far * step), cell.Y + (y * far * step))) == Ground.Bridge; far++)
            {
                length++;
            }
        }

        return length;
    }

    // The sides of a deck that carry a beam, as the bits 1 and 2 of its two sides.
    private int Open(Cell cell, int firstX, int firstY, int secondX, int secondY)
    {
        bool first = GroundAt(new Cell(cell.X + firstX, cell.Y + firstY)) is not (Ground.Bridge or Ground.Path or Ground.Void);
        bool second = GroundAt(new Cell(cell.X + secondX, cell.Y + secondY)) is not (Ground.Bridge or Ground.Path or Ground.Void);

        return (first ? 1 : 0) | (second ? 2 : 0);
    }

    // The posts of a deck's open sides, every other tile, and the piers and shade it throws on the water below and beside it.
    private void Deck(Cell cell, Ground ground)
    {
        if (ground == Ground.Bridge)
        {
            bool upright = Upright(cell);
            int open = upright ? Open(cell, -1, 0, 1, 0) : Open(cell, 0, -1, 0, 1);

            if ((upright ? cell.Y : cell.X) % 2 == 0)
            {
                if ((open & 1) != 0)
                {
                    Tile(upright ? "bridge_post_l" : "bridge_post_t", cell, Colors.White);
                }

                if ((open & 2) != 0)
                {
                    Tile(upright ? "bridge_post_r" : "bridge_post_b", cell, Colors.White);
                }
            }

            return;
        }

        if (ground != Ground.Water)
        {
            return;
        }

        if (GroundAt(new Cell(cell.X, cell.Y - 1)) == Ground.Bridge)
        {
            Tile("bridge_pier", cell, Colors.White);
        }

        Cell beside = new(cell.X - 1, cell.Y);

        if (GroundAt(beside) == Ground.Bridge && Upright(beside))
        {
            Tile("bridge_shade", cell, Colors.White);
        }
    }

    private bool Liquid(Ground ground)
        => ground is Ground.Water or Ground.Spring or Ground.Onsen or Ground.Lava or Ground.Chasm;

    // A deck stands in the liquid, and the liquid carries on past the edge of the map.
    private bool Wet(Cell cell, Ground liquid)
        => !map!.Contains(cell) || Seen(cell) == liquid || Seen(cell) == Ground.Bridge;

    // A tile of liquid carries on under the rock cliff beside it, so that its bank runs square up to the rock instead of curving away from it.
    private bool Squared(Cell cell, Cell beside, Ground liquid)
        => Wet(beside, liquid) || (Liquid(Seen(cell)) && Seen(beside).IsRockCliff);

    // The ground past the bank of a tile of liquid, laid on each quarter of it that the curve of the bank may uncover.
    private void Underlie(Cell cell, Color grass)
    {
        Ground liquid = Seen(cell);
        int joined = Joined(cell, beside => Squared(cell, beside, liquid));

        for (int quarter = 0; quarter < quarters.Length; quarter++)
        {
            if (Piece(joined, quarter) is not { } piece || piece == "inner")
            {
                continue;
            }

            Past(Beneath(map!, cell, quarter, piece), cell, new Rect2(quarters[quarter], 8, 8), grass);

            foreach (string lip in RimLips(cell, quarter, piece))
            {
                Rect2 region = art.Region(lip);
                Paint(art.Sheet, new Rect2(new Vector2(cell.X * 16, cell.Y * 16) + quarters[quarter], 8, 8), new Rect2(region.Position + quarters[quarter], 8, 8), Tint(lip, cell, grass));
            }
        }
    }

    private void Lap(Cell cell)
    {
        (int, int) key = ((cell.Y * map!.Width) + cell.X, water);

        if (!shores.TryGetValue(key, out (Ground Liquid, ImageTexture Picture)? shore))
        {
            shores[key] = shore = Painted(cell);
        }

        if (shore is { } painted)
        {
            Paint(painted.Picture, new Vector2(cell.X * 16, cell.Y * 16));
        }
    }

    /// <summary>Gets how far a point of the map last shown lies out in the liquid, past its bank.</summary>
    /// <param name="at">The point, in pixels.</param>
    /// <returns>The pixels past the edge of the bank, negative on a bank, on land, under a deck and off the map.</returns>
    internal float Depth(Vector2 at)
    {
        Cell cell = new((int)MathF.Floor(at.X / 16), (int)MathF.Floor(at.Y / 16));

        if (map is null || !map.Contains(cell) || (!Liquid(GroundAt(cell)) && !Lapped(GroundAt(cell))) || Sounding(cell) is not { } found)
        {
            return -16;
        }

        int x = Math.Clamp((int)MathF.Floor(at.X) - (cell.X * 16), 0, 15);
        int y = Math.Clamp((int)MathF.Floor(at.Y) - (cell.Y * 16), 0, 15);
        return found.Depths[(y * 16) + x] - shoreline.Bank(Banked(found.Liquid, cell));
    }

    // Whether the bank of a pool beside a tile may curve onto it.
    private bool Lapped(Ground ground)
        => !Casts(ground) && ground is not (Ground.Void or Ground.Bridge or Ground.Ice or Ground.Rug);

    // The liquid a tile has or has beside it and how far each of its pixels lies inside it, or nothing for a tile well away from any.
    private (Ground Liquid, float[] Depths)? Sounding(Cell cell)
    {
        int index = (cell.Y * map!.Width) + cell.X;

        if (!soundings.TryGetValue(index, out (Ground Liquid, float[] Depths)? found))
        {
            soundings[index] = found = Sound(cell);
        }

        return found;
    }

    private (Ground Liquid, float[] Depths)? Sound(Cell cell)
    {
        Cell? source = null;

        foreach ((int x, int y) in (ReadOnlySpan<(int, int)>)[(0, 0), (0, -1), (1, 0), (0, 1), (-1, 0), (-1, -1), (1, -1), (1, 1), (-1, 1)])
        {
            Cell near = new(cell.X + x, cell.Y + y);

            if (map!.Contains(near) && Liquid(Seen(near)))
            {
                source = near;
                break;
            }
        }

        if (source is not { } from)
        {
            return null;
        }

        Ground liquid = Seen(from);
        int wet = 0;

        for (int bit = 0; bit < 9; bit++)
        {
            wet |= Squared(cell, new Cell(cell.X + (bit % 3) - 1, cell.Y + (bit / 3) - 1), liquid) ? 1 << bit : 0;
        }

        if (wet == 511)
        {
            return (liquid, open);
        }

        float[] depths = new float[256];
        shoreline.Shape(wet, Drift(cell, liquid), depths);
        return (liquid, depths);
    }

    // The liquid of a tile and its bank, clear where the tile is dry, or nothing when no bank comes near it.
    private (Ground Liquid, ImageTexture Picture)? Painted(Cell cell)
    {
        // Open liquid needs no more than its tile.
        if (Sounding(cell) is not { } found || found.Depths == open)
        {
            return null;
        }

        (Ground liquid, float[] depths) = found;
        Cell from = Source(cell, liquid);
        pixels ??= art.Sheet.GetImage();
        Vector2I region = (Vector2I)art.Region(TileAt(from)).Position;
        ShoreKind kind = Banked(liquid, cell);
        return Brushed(kind, cell, depths, region, water) is { } banked ? (liquid, banked) : null;
    }

    // Paints the pixels a bank reaches from the pixels of a tile's picture on the sheet, all at once rather than one call at a time.
    private ImageTexture? Brushed(ShoreKind kind, Cell cell, ReadOnlySpan<float> depths, Vector2I region, int frame)
    {
        if (pixels!.GetFormat() != Image.Format.Rgba8)
        {
            pixels.Convert(Image.Format.Rgba8);
        }

        using Image tile = pixels.GetRegion(new Rect2I(region.X, region.Y, 16, 16));
        byte[] source = tile.GetData();
        byte[] painted = new byte[16 * 16 * 4];
        bool any = false;

        for (int y = 0; y < 16; y++)
        {
            for (int x = 0; x < 16; x++)
            {
                int at = ((y * 16) + x) * 4;

                if (depths[(y * 16) + x] < 0)
                {
                    continue;
                }

                Color under = new((float)(source[at] / 255.0), (float)(source[at + 1] / 255.0), (float)(source[at + 2] / 255.0), (float)(source[at + 3] / 255.0));
                Color color = shoreline.Paint(kind, depths[(y * 16) + x], new Vector2I((cell.X * 16) + x, (cell.Y * 16) + y), frame, under);
                painted[at] = (byte)Math.Clamp(color.R * 255.0, 0, 255);
                painted[at + 1] = (byte)Math.Clamp(color.G * 255.0, 0, 255);
                painted[at + 2] = (byte)Math.Clamp(color.B * 255.0, 0, 255);
                painted[at + 3] = (byte)Math.Clamp(color.A * 255.0, 0, 255);
                any = true;
            }
        }

        return any ? ImageTexture.CreateFromImage(Image.CreateFromData(16, 16, false, Image.Format.Rgba8, painted)) : null;
    }

    // The nearest tile of a liquid, the tile itself first, whose picture the water laid on a tile is cut from.
    private Cell Source(Cell cell, Ground liquid)
    {
        foreach ((int x, int y) in (ReadOnlySpan<(int, int)>)[(0, 0), (0, -1), (1, 0), (0, 1), (-1, 0), (-1, -1), (1, -1), (1, 1), (-1, 1)])
        {
            Cell near = new(cell.X + x, cell.Y + y);

            if (map!.Contains(near) && Seen(near) == liquid)
            {
                return near;
            }
        }

        return cell;
    }

    private ShoreKind Banked(Ground liquid, Cell cell)
        => liquid switch
        {
            Ground.Lava => ShoreKind.Lava,
            Ground.Chasm => map!.Id == "skyholm" ? ShoreKind.Rock : ShoreKind.Deep,
            Ground.Spring => ShoreKind.Spring,
            Ground.Onsen => season == Season.Winter ? ShoreKind.SnowBath : ShoreKind.Bath,
            _ when map!.Id.IsMine => map.Id.FloorNumber > 10 ? ShoreKind.DeepRock : ShoreKind.Rock,
            _ when map!.Id is "seacave" || map.Id.IsUnderground => ShoreKind.Rock,
            _ when AreaAt(cell) is "frostpeak" or "glacier" || Snowy(cell) => ShoreKind.Frozen,
            _ => ShoreKind.Earth,
        };

    private Func<int, int, float> Drift(Cell cell, Ground liquid)
    {
        bool sea = AreaAt(cell) is "coast" or "headland" or "isle" or "corsair" or "cinder" or "glacier";
        return Wander(cell, liquid != Ground.Water || map!.IsIndoors || AreaAt(cell) is "frostpeak" or "glacier" ? 0 : sea ? 20 : 11);
    }

    // Ripples everywhere and slow bays as wide as asked, dying away beside paths and decks, whose edges stay true.
    private Func<int, int, float> Wander(Cell cell, float bays)
    {
        float topLeft = Freedom(cell.X, cell.Y);
        float topRight = Freedom(cell.X + 1, cell.Y);
        float bottomLeft = Freedom(cell.X, cell.Y + 1);
        float bottomRight = Freedom(cell.X + 1, cell.Y + 1);

        return (x, y) =>
        {
            float acrossTile = (x + 0.5f) / 16;
            float downTile = (y + 0.5f) / 16;
            float strength = float.Lerp(float.Lerp(topLeft, topRight, acrossTile), float.Lerp(bottomLeft, bottomRight, acrossTile), downTile);
            float ripple = (Noise(4, cell.X + acrossTile, cell.Y + downTile, 0.45f) - 0.5f) * 2.4f;
            float bay = (Noise(5, cell.X + acrossTile, cell.Y + downTile, 2.3f) - 0.5f) * bays;
            return strength * Math.Clamp(ripple + bay, -6, 6.5f);
        };
    }

    // Nothing wanders round a corner of a tile that a path or a deck touches.
    private float Freedom(int x, int y)
    {
        foreach ((int dx, int dy) in (ReadOnlySpan<(int, int)>)[(-1, -1), (0, -1), (-1, 0), (0, 0)])
        {
            if (GroundAt(new Cell(x + dx, y + dy)) is Ground.Path or Ground.Bridge)
            {
                return 0;
            }
        }

        return 1;
    }

    // Ice, and in winter the stone thawed bare round the hollow's pools, lie over the snow in ragged sheets that follow no tile edge.
    private void Spread(Cell cell, Ground ground)
    {
        bool ice = ground is Ground.Ice or Ground.Snow;

        if (!ice && (season != Season.Winter || ground is not (Ground.Tuff or Ground.Onsen)))
        {
            return;
        }

        int index = (cell.Y * map!.Width) + cell.X;

        if (!sheets.TryGetValue(index, out ImageTexture? sheet))
        {
            sheets[index] = sheet = Sheeted(cell, ice);
        }

        if (sheet is not null)
        {
            Paint(sheet, new Vector2(cell.X * 16, cell.Y * 16));
        }
    }

    // One tile of ice in four is cracked, two ways, so that the cracks fall unevenly across a sheet.
    private string Glaze(Cell cell)
        => "ice" + ((Scramble(cell.X, cell.Y) % 8) switch { 0 => 0, 1 => 1, 2 or 3 or 4 => 2, _ => 3 });

    // The part of a tile a sheet covers, clear elsewhere, or nothing when it does not reach the tile.
    private ImageTexture? Sheeted(Cell cell, bool ice)
    {
        int covered = 0;

        for (int bit = 0; bit < 9; bit++)
        {
            Cell near = new(cell.X + (bit % 3) - 1, cell.Y + (bit / 3) - 1);
            covered |= (ice ? Iced(near) : Thawed(near)) ? 1 << bit : 0;
        }

        if (covered == 0)
        {
            return null;
        }

        Span<float> depths = stackalloc float[256];
        shoreline.Shape(covered, Wander(cell, 10), depths);
        pixels ??= art.Sheet.GetImage();
        Vector2I region = (Vector2I)art.Region(ice ? Glaze(cell) : "tuff_wet" + (Speck(cell) % 2)).Position;
        ShoreKind kind = ice ? ShoreKind.Floe : ShoreKind.Thaw;
        return Brushed(kind, cell, depths, region, 0);
    }

    // The holes cut in the ice lie within its sheet.
    private bool Iced(Cell cell)
        => GroundAt(cell) == Ground.Ice || (GroundAt(cell) == Ground.Water && around.Any(side => GroundAt(new Cell(cell.X + side.X, cell.Y + side.Y)) == Ground.Ice));

    private bool Thawed(Cell cell)
        => GroundAt(cell) == Ground.Onsen || (GroundAt(cell) == Ground.Tuff && map!.BesidePool(cell));

    /// <summary>Finds which of the eight tiles round a tile of rug, wall or cliff on the map last shown carry its ground on, so that no rim is drawn towards them. The edge of the map and the void carry on a wall or cliff, and so does any other wall or cliff, except that rock has its rim against a lower terrace; rock cliff has its rim against liquid as against any other ground, while another wall stays square where it drops into liquid.</summary>
    /// <param name="cell">The tile.</param>
    /// <param name="ground">The ground it is.</param>
    /// <param name="footed">Whether the tile is a face standing on a path, which keeps a straight foot.</param>
    /// <returns>A bit for each neighbour that carries it on, as <see cref="Joined"/> gives them.</returns>
    internal int Continuing(Cell cell, Ground ground, bool footed = false)
        => Joined(cell, beside => !(ground.IsRockCliff && Seen(beside).IsRockCliff && Height(beside) < Height(cell))
            && (!map!.Contains(beside) || Seen(beside) == ground || (footed && beside.Y == cell.Y + 1 && Surface(beside) == "path")
                || (Casts(ground) ? Casts(Seen(beside)) || GroundAt(beside) == Ground.Void || (!ground.IsRockCliff && Liquid(GroundAt(beside))) : GroundAt(beside) == Ground.Bridge)));

    // Draws the quarters of a tile of rug, wall or cliff that lie at its rim: the neighbour's ground first, then the tile's own surface cut to shape with its bank. A wall stays square where it drops into water or the deep, while rock cliff keeps its rim against liquid as against any other ground.
    private void Banks(string tile, Cell cell, Ground ground, Color grass)
    {
        // A face that stands on a path keeps a straight foot, or a sliver of the path would show in under it.
        bool footed = tile.Contains("_face", StringComparison.Ordinal) && Surface(new Cell(cell.X, cell.Y + 1)) == "path";
        int joined = Continuing(cell, ground, footed);

        for (int quarter = 0; quarter < quarters.Length; quarter++)
        {
            if (Piece(joined, quarter) is { } piece)
            {
                // Where a face ends against rock that comes forward, the two meet in a corner of their own, not the nub.
                if (piece == "inner" && quarter >= 2 && Returns(cell, quarter == 2 ? 1 : -1))
                {
                    Return(tile, cell, quarter == 2 ? 1 : -1, grass);
                    continue;
                }

                Past(Beneath(map!, cell, quarter, piece), cell, new Rect2(quarters[quarter], 8, 8), grass);

                foreach (string lip in RimLips(cell, quarter, piece))
                {
                    Rect2 region = art.Region(lip);
                    Paint(art.Sheet, new Rect2(new Vector2(cell.X * 16, cell.Y * 16) + quarters[quarter], 8, 8), new Rect2(region.Position + quarters[quarter], 8, 8), Tint(lip, cell, grass));
                }

                Quarter($"{tile}_{piece}{quarter}", cell, quarter);
            }
        }
    }

    /// <summary>Tells whether the face of the rock beside a tile, on the map last shown, ends against it: the tile is rock that carries on to the south, past the foot of the face.</summary>
    /// <param name="cell">The tile.</param>
    /// <param name="side">The side the face is on: 1 to the east, -1 to the west.</param>
    /// <returns>True when the tile turns the corner for that face.</returns>
    internal bool Returns(Cell cell, int side)
    {
        Cell beside = new(cell.X + side, cell.Y);
        int high = Height(cell);
        return Seen(cell).IsRockCliff && Seen(beside).IsRockCliff && Height(beside) == high && Height(new Cell(cell.X, cell.Y + 1)) >= high && Height(new Cell(beside.X, cell.Y + 1)) < high && Faces(beside, Seen(beside));
    }

    // The face beside carries on into the strip of this tile that its side edge leaves bare, and that edge runs up to meet the lip of the face.
    private void Return(string tile, Cell cell, int side, Color grass)
    {
        Cell beside = new(cell.X + side, cell.Y);
        Cell below = new(beside.X, cell.Y + 1);
        string face = Face(Seen(beside) switch { Ground.Crag => "crag_face", Ground.Bluff => "bluff_face", _ => "cliff_face" }, cell);
        bool footed = Surface(below) == "path";
        int across = side > 0 ? 12 : 0;
        int lower = side > 0 ? 2 : 3;
        int upper = side > 0 ? 1 : 0;
        Vector2 origin = new(cell.X * 16, cell.Y * 16);

        // Part of a picture that covers the tile from one point of it on.
        void Lay(string sprite, Vector2 from, Rect2 part)
            => Shaded(sprite, cell, (x, y) => Stony(cell, x, y), part, from);

        if (!footed)
        {
            Past(below, cell, new Rect2(across, 14, 4, 2), grass);
        }

        // The face starts at its lip, three rows down, and ends as ragged as the face beside it does.
        Lay(face, Vector2.Zero, new Rect2(across, 3, 4, footed ? 13 : 11));

        if (!footed)
        {
            Lay($"{face}_{(side > 0 ? "first" : "second")}{lower}", quarters[lower], new Rect2(across, 14, 4, 2));
        }

        Lay($"{tile}_{(side > 0 ? "first" : "second")}{upper}", quarters[upper], new Rect2(quarters[upper].X, 5, 8, 3));
        Quarter($"{tile}_{(side > 0 ? "second" : "first")}{lower}", cell, lower);
    }

    // A rug laid as a furnishing takes the colour of the one whose home it is.
    private string Coloured(string sprite)
        => rug.Length > 0 && sprite.StartsWith("decor_rug_", StringComparison.Ordinal) ? $"decor_rug_{rug}_{sprite["decor_rug_".Length..]}" : sprite;

    // Part of a neighbour's ground, laid on the same part of this tile.
    private void Past(Cell beside, Cell cell, Rect2 part, Color grass)
    {
        string tile = TileAt(beside);
        Ground ground = GroundAt(beside);

        if (tile.Length == 0)
        {
            return;
        }

        if (Seen(beside).IsRockCliff)
        {
            Shaded(tile, cell, (x, y) => Stony(beside, x, y), part);
        }
        else if (ground == Ground.Grass && Varies(cell))
        {
            Shaded(tile, cell, (x, y) => Lit(grass, x, y), part);
        }
        else if (Earthy(ground, cell))
        {
            Shaded(tile, cell, Earth, part);
        }
        else
        {
            Rect2 region = art.Region(tile);
            Paint(art.Sheet, new Rect2(new Vector2(cell.X * 16, cell.Y * 16) + part.Position, part.Size), new Rect2(region.Position + part.Position, part.Size), ground == Ground.Grass && season != Season.Winter && AreaAt(cell) is not ("dunes" or "isle") ? grass : Shine(beside));
        }
    }

    // A tile of a patch of soil or paving: whole quarters inside the patch and shaped ones round its rim.
    private void Patch(string name, Cell cell, int joined)
    {
        for (int quarter = 0; quarter < quarters.Length; quarter++)
        {
            if (Piece(joined, quarter) is { } piece)
            {
                Quarter($"{name}_{piece}{quarter}", cell, quarter);
            }
            else
            {
                Rect2 region = art.Region(name);
                Paint(art.Sheet, new Rect2(new Vector2(cell.X * 16, cell.Y * 16) + quarters[quarter], 8, 8), new Rect2(region.Position + quarters[quarter], 8, 8));
            }
        }
    }

    private void Quarter(string name, Cell cell, int quarter)
    {
        if (Seen(cell).IsRockCliff)
        {
            Shaded(name, cell, (x, y) => Stony(cell, x, y), new Rect2(quarters[quarter], 8, 8), quarters[quarter]);
            return;
        }

        Paint(art.Sheet, new Rect2(new Vector2(cell.X * 16, cell.Y * 16) + quarters[quarter], 8, 8), art.Region(name), Shine(cell));
    }

    // Rock is a little lighter on each terrace up a mountain, so that the levels tell apart.
    private Color Shine(Cell cell)
    {
        float light = Seen(cell).IsRockCliff ? 1 + (0.09f * (Height(cell) - 1)) : 1;
        return new Color(light, light, light);
    }

    // Stone is weathered paler and darker, warmer and colder, in broad soft patches that run across the tiles of a mountain.
    private Color Stony(Cell cell, float x, float y)
    {
        // Under a roof the same stone stands in the dark.
        float light = Shine(cell).R * (1 + (0.22f * (Noise(9, x, y, 4) - 0.5f))) * (map!.IsIndoors ? 0.6f : 1);
        float warm = 1 + (0.1f * (Noise(10, x, y, 6) - 0.5f));
        return new Color(light * warm, light, light / warm);
    }

    // The crown of a sea cliff is mostly bare stone; cracks, bird streaks, moss and boulders are strewn thinly so that they show no lattice.
    private string Crown(int x, int y)
        => (Scramble(x, y) % 31) switch { < 4 => "cliff1", 4 => "cliff2", 5 or 6 => "cliff3", 7 => "cliff4", _ => "cliff" };

    // The grass of a meadow is lighter and darker in broad soft patches; the tint changes at every corner of a tile, so it blends smoothly across tile edges with no seam.
    private bool Varies(Cell cell)
        => season != Season.Winter && !map!.IsIndoors && AreaAt(cell) is not ("dunes" or "isle");

    // Broad patches are a little yellower or bluer than the grass round them, as well as lighter or darker.
    private Color Lit(Color grass, float x, float y)
    {
        float light = Brightness(x, y);
        float warm = 1 + (0.24f * (Noise(6, x, y, 5) - 0.5f));
        return new Color(grass.R * light * warm, grass.G * light, grass.B * light, grass.A);
    }

    // Bare earth out of doors, which is dry and pale in places and darker and browner in others.
    private bool Earthy(Ground ground, Cell cell)
        => ground == Ground.Dirt && !map!.IsIndoors && !Snowy(cell);

    private Color Earth(float x, float y)
    {
        float light = 1 + (0.34f * (Noise(7, x, y, 3.5f) - 0.5f));
        float red = Noise(8, x, y, 6) - 0.5f;
        return new Color(light, light * (1 - (0.08f * red)), light * (1 - (0.16f * red)));
    }

    /// <summary>Gets the part of the sheet that a quad of ground is sampled from: a hair inside the part wanted, since at some window scales and camera positions the interpolated texture coordinate of a pixel on the edge of a quad falls a little outside it, onto the clear padding of the sheet, and leaves a hairline of background showing between tiles.</summary>
    /// <param name="source">The part wanted, in pixels of the sheet.</param>
    /// <returns>The part to sample.</returns>
    internal Rect2 Sampled(Rect2 source)
        => source.Grow(-0.05f);

    // Part of a grass, earth or rock tile, its tint changing from one corner of the part to the next. The picture covers the tile from
    // one point of it on, its top left unless told otherwise.
    private void Shaded(string name, Cell cell, Func<float, float, Color> tint, Rect2 part, Vector2 from = default)
    {
        Rect2 region = art.Region(name);
        Vector2 size = art.Sheet.GetSize();
        Vector2 origin = new Vector2(cell.X * 16, cell.Y * 16) + part.Position;
        Rect2 sampled = Sampled(new Rect2(region.Position + part.Position - from, part.Size));
        Vector2 start = sampled.Position / size;
        Vector2 end = sampled.End / size;
        float left = cell.X + (part.Position.X / 16);
        float top = cell.Y + (part.Position.Y / 16);
        float right = cell.X + (part.End.X / 16);
        float bottom = cell.Y + (part.End.Y / 16);
        Vector2[] uvs = [start, new Vector2(end.X, start.Y), end, new Vector2(start.X, end.Y)];
        Color[] tints = [tint(left, top), tint(right, top), tint(right, bottom), tint(left, bottom)];
        Vector2[] points = [origin, origin + new Vector2(part.Size.X, 0), origin + part.Size, origin + new Vector2(0, part.Size.Y)];
        RenderingServer.CanvasItemAddPrimitive(pen, points, tints, uvs, art.Sheet.GetRid());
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
        => ground is Ground.Wall or Ground.CaveWall or Ground.Crag or Ground.Cliff or Ground.Bluff or Ground.SandWall or Ground.Bulkhead;

    /// <summary>Gets how much darker the ground is at one pixel of a tile for the shadow of the wall faces above it: black laid over the ground, so the ground darkens by that share of its own colour, never by more than 12 percent. The light comes from the top left, so a face shades the ground below it, eight pixels deep, and a little past its two ends, seven pixels to the right and five to the left, rounding off there; walls and cliffs that show no face cast none.</summary>
    /// <param name="cell">The tile.</param>
    /// <param name="x">The pixel column, from 0 to 15.</param>
    /// <param name="y">The pixel row, from 0 to 15.</param>
    /// <returns>The opacity of the shade, from 0 to 0.12.</returns>
    internal float Shadow(Cell cell, int x, int y)
        => Casters(cell) is int mask and > 0 ? Shadow(mask, x, y) : 0;

    // Which of the faces to the north, north east and north west of a tile shade it. On rock only the faces of a higher terrace do.
    private int Casters(Cell cell)
    {
        Ground ground = Seen(cell);
        bool open = Shadable(ground);

        if (!open && !ground.IsRockCliff)
        {
            return 0;
        }

        int casters = 0;

        foreach ((int bit, int x) in (ReadOnlySpan<(int, int)>)[(0, 0), (1, 1), (7, -1)])
        {
            Cell above = new(cell.X + x, cell.Y - 1);

            if ((open || Height(above) > Height(cell)) && Throws(above))
            {
                casters |= 1 << bit;
            }
        }

        return casters;
    }

    // Walls and cliffs, liquid, vents, the void and decks take no shade from the faces round them, save for rock below a terrace.
    private bool Shadable(Ground ground)
        => !Casts(ground) && ground is not (Ground.Water or Ground.Spring or Ground.Onsen or Ground.Lava or Ground.Chasm or Ground.Vent or Ground.Void or Ground.Bridge);

    // A wall shows a face when something is open to stand below it: rock only when it draws one, other walls when the tile below is not wall.
    private bool Throws(Cell cell)
        => Seen(cell) is Ground.Cliff or Ground.Crag or Ground.Bluff ? Faces(cell, Seen(cell)) : Casts(Seen(cell)) && !Casts(Seen(new Cell(cell.X, cell.Y + 1))) && Seen(new Cell(cell.X, cell.Y + 1)) != Ground.Void;

    private float Shadow(int casters, int x, int y)
    {
        float most = 0;

        foreach ((int bit, int left, int top) in (ReadOnlySpan<(int, int, int)>)[(0, 0, -16), (1, 16, -16), (7, -16, -16)])
        {
            if ((casters & (1 << bit)) == 0)
            {
                continue;
            }

            float at = x + 0.5f;
            float down = y + 0.5f - top - 16;
            float beyond = at < left ? (left - at) / 5 : at > left + 16 ? (at - left - 16) / 7 : 0;
            float reach = MathF.Sqrt((beyond * beyond) + ((down / 8) * (down / 8)));

            if (reach < 1)
            {
                float rest = 1 - reach;
                most = MathF.Max(most, 0.12f * rest * rest * (3 - (2 * rest)));
            }
        }

        return most;
    }

    // Walls and cliffs shade the floor below their faces, and a little past the ends of them.
    private void Shade(Cell cell)
    {
        int casters = Casters(cell);

        if (casters == 0)
        {
            return;
        }

        if (!shadows.TryGetValue(casters, out ImageTexture? shadow))
        {
            using Image picture = Image.CreateEmpty(16, 16, false, Image.Format.Rgba8);

            for (int y = 0; y < 16; y++)
            {
                for (int x = 0; x < 16; x++)
                {
                    picture.SetPixel(x, y, new Color(0, 0, 0, Shadow(casters, x, y)));
                }
            }

            shadows[casters] = shadow = ImageTexture.CreateFromImage(picture);
        }

        Paint(shadow, new Vector2(cell.X * 16, cell.Y * 16));
    }

    // The walls of a room end in skirting above the floor and are capped by a rail along the top.
    private void Trim(Cell cell, Ground ground)
    {
        if (ground != Ground.Wall || !map!.IsIndoors || map.Tent || map.Id.IsUnderground || map.Id is "arena" or "reef" or "seacave")
        {
            return;
        }

        Ground above = GroundAt(new Cell(cell.X, cell.Y - 1));
        Ground below = GroundAt(new Cell(cell.X, cell.Y + 1));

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
        if (ground == Ground.Sand && map!.Id is not ("dunes" or "arena") && map.SandLies(cell, season))
        {
            int shore = Scramble(cell.X, cell.Y);

            if (shore % 100 < 10)
            {
                Tile("decor_shell" + ((shore / 100) % 4), cell, Colors.White);
            }

            return;
        }

        if (ground is Ground.Seabed or Ground.Brine or Ground.Ash)
        {
            if (FloorLitter(ground, Scramble(cell.X, cell.Y)) is { } washed)
            {
                Tile(washed, cell, Colors.White);
            }

            return;
        }

        if (ground == Ground.Dirt && !map!.IsIndoors && !Snowy(cell))
        {
            if (DirtDecor(Scramble(cell.X, cell.Y)) is { } soil)
            {
                Tile(soil, cell, Colors.White);
            }

            return;
        }

        if (ground == Ground.Path && !map!.IsIndoors && AreaAt(cell) is not ("frostpeak" or "glacier"))
        {
            if (PathDecor(Scramble(cell.X, cell.Y)) is { } worn)
            {
                Tile(worn, cell, Colors.White);
            }

            return;
        }

        if (ground == Ground.Cave && map!.Id.IsMine)
        {
            if (Litter(map, cell) is { } strewn)
            {
                Tile(strewn, cell, Colors.White);
            }

            return;
        }

        if (ground == Ground.CaveWall && map!.Id.IsMine && GroundAt(new Cell(cell.X, cell.Y + 1)) == Ground.Cave)
        {
            if (CaveMoss(Scramble(cell.X, cell.Y), true) is { } clinging)
            {
                Tile(clinging, cell, Colors.White);
            }

            return;
        }

        if (ground == Ground.Alpine && season != Season.Winter)
        {
            int high = Scramble(cell.X, cell.Y);
            int kind = (high / 100) % 6;

            if (high % 100 < 6)
            {
                Tile("decor_pebble" + (kind % 2), cell, Colors.White);
            }
            else if (high % 100 < 15)
            {
                // The lowland's tufts, dulled to the colour of the thin turf.
                Tile("decor_grass" + kind, cell, new Color(0.82f, 0.86f, 0.9f));
            }

            return;
        }

        // The fallen court of the ruins is cracked, with weeds come up between its flags.
        if (ground == Ground.Stone && AreaAt(cell) == "ruins")
        {
            int worn = Scramble(cell.X, cell.Y);
            int kind = (worn / 100) % 6;

            if (worn % 100 < 10)
            {
                Tile("decor_cavecrack" + (kind % 3), cell, new Color(1, 1, 1, 0.45f));
            }
            else if (worn % 100 < 18 && season != Season.Winter)
            {
                Tile("decor_grass" + kind, cell, new Color(0.8f, 0.85f, 0.8f));
            }
            else if (worn % 100 < 24)
            {
                Tile("decor_pebble" + (kind % 2), cell, Colors.White);
            }

            return;
        }

        if (ground != Ground.Grass || map!.IsIndoors || AreaAt(cell) is "dunes")
        {
            return;
        }

        int roll = Scramble(cell.X, cell.Y);

        if (season == Season.Winter && AreaAt(cell) is not "isle")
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

    /// <summary>Picks what the floor of the reef, the wet rock of the sea cave or the ash of the volcano lies strewn with on a tile.</summary>
    /// <param name="ground">The tile's ground.</param>
    /// <param name="roll">The tile's hashed number.</param>
    /// <returns>The sprite name, or null for a bare tile.</returns>
    internal string? FloorLitter(Ground ground, int roll)
    {
        int pick = roll / 100;

        return ground switch
        {
            Ground.Seabed when roll % 100 < 14 => "decor_seabed" + (pick % 6),
            Ground.Brine when roll % 100 < 16 => "decor_brine" + (pick % 5),
            Ground.Ash when roll % 100 < 11 => "decor_ash" + (pick % 5),
            _ => null,
        };
    }

    // Open water darkens away from the shore. Tiles at a shore stay untinted, so that they meet the painted banks without a seam.
    private Color Deep(float x, float y)
    {
        int sum = 0;

        foreach ((int dx, int dy) in (ReadOnlySpan<(int, int)>)[(-1, -1), (0, -1), (-1, 0), (0, 0)])
        {
            sum += fathoms[(Math.Clamp((int)y + dy, 0, map!.Height - 1) * map.Width) + Math.Clamp((int)x + dx, 0, map.Width - 1)];
        }

        float depth = Math.Clamp(((sum / 4f) - 1.5f) / 4, 0, 1) * (0.6f + (0.8f * Noise(9, x, y, 4.5f)));
        return Colors.White.Lerp(new Color(0.66f, 0.74f, 0.86f), Math.Min(depth, 1));
    }

    // Spreads outward from dry ground through the water, a tile at a time, as far as the darkest water.
    private int[] Sounded()
    {
        (int width, int height) = (map!.Width, map.Height);
        int[] depths = new int[width * height];
        int[] wet = new int[depths.Length];
        int count = 0;

        for (int index = 0; index < depths.Length; index++)
        {
            if (Seen(map.CellAt(index)) is Ground.Water or Ground.Bridge)
            {
                depths[index] = 7;
            }
            else
            {
                wet[count++] = index;
            }
        }

        for (int at = 0; at < count; at++)
        {
            (int fromX, int fromY) = (wet[at] % width, wet[at] / width);
            int next = depths[wet[at]] + 1;

            for (int y = Math.Max(0, fromY - 1); y <= Math.Min(height - 1, fromY + 1); y++)
            {
                for (int x = Math.Max(0, fromX - 1); x <= Math.Min(width - 1, fromX + 1); x++)
                {
                    int index = (y * width) + x;

                    if (depths[index] > next)
                    {
                        depths[index] = next;
                        wet[count++] = index;
                    }
                }
            }
        }

        return depths;
    }

    private int Scramble(int x, int y)
    {
        int hash = (x * 374761393) ^ (y * 668265263);
        hash = (hash ^ (hash >>> 13)) * 1274126177;
        return (hash ^ (hash >>> 16)) & 0x7fffffff;
    }

    // Higher ground hangs over the rim of lower ground in rounded, uneven lips with a soft shadow below them, so the two do not meet along a straight tile edge.
    private void Overhang(Cell cell, Color grass)
    {
        foreach (string lip in Lips(cell))
        {
            Tile(lip, cell, Tint(lip, cell, grass));
        }
    }

    private void Fringe(Cell cell, Color grass)
    {
        foreach (string strayed in Strays(cell))
        {
            Tile(strayed, cell, AreaAt(cell) is "dunes" or "isle" ? Colors.White : Lit(grass, cell.X + 0.5f, cell.Y + 0.5f));
        }
    }

    private Color Tint(string lip, Cell cell, Color grass)
        => lip.StartsWith("edge_grass", StringComparison.Ordinal) && season != Season.Winter && AreaAt(cell) is not ("dunes" or "isle") ? (map!.IsIndoors ? grass : Lit(grass, cell.X + 0.5f, cell.Y + 0.5f))
            : lip.StartsWith("edge_dirt", StringComparison.Ordinal) && !map!.IsIndoors ? Earth(cell.X + 0.5f, cell.Y + 0.5f) : Colors.White;

    // The outer corner of a patch of higher ground is cut to a curve, on the patch itself and on the lips it hangs over the three tiles round the corner, with a dark rim inside the curve and the lip's shadow outside it. The curve is centred on the middle of the higher tile and runs into the lips, which are two pixels deep at the ends of a tile.
    private void Round(Cell cell, Color grass)
    {
        for (int corner = 0; corner < corners.Length; corner++)
        {
            if (Turn(cell, corner) is not { } higher)
            {
                continue;
            }

            (int dx, int dy) = corners[corner];
            int sx = higher.X == cell.X ? -dx : dx;
            int sy = higher.Y == cell.Y ? -dy : dy;
            Vector2 centre = new((dx > 0 ? 16 : 0) + (sx * 8), (dy > 0 ? 16 : 0) + (sy * 8));
            Cell source = higher == cell ? new Cell(cell.X + dx, cell.Y + dy) : cell;
            Color shade = Surface(higher) is "snow" or "tuff_snow" or "heath_snow" ? new Color(0.23f, 0.29f, 0.47f, 0.35f) : new Color(0.29f, 0.17f, 0.09f, 0.35f);
            Color rim = new(0.1f, 0.14f, 0.1f, 0.3f);
            Vector2 origin = new(cell.X * 16, cell.Y * 16);

            for (int y = 0; y < 16; y++)
            {
                float down = (centre.Y - (y + 0.5f)) * sy;

                if (down is <= 0 or > 12)
                {
                    continue;
                }

                // The pixels beyond the curve in a row lie side by side, so they are laid in one stroke.
                int from = 16;
                int to = -1;

                for (int x = 0; x < 16; x++)
                {
                    float across = (centre.X - (x + 0.5f)) * sx;

                    if (across is > 0 and <= 12 && (across * across) + (down * down) > 100)
                    {
                        from = Math.Min(from, x);
                        to = x;
                    }
                }

                if (to >= 0)
                {
                    Past(source, cell, new Rect2(from, y, to - from + 1, 1), grass);
                }

                for (int x = 0; x < 16; x++)
                {
                    float across = (centre.X - (x + 0.5f)) * sx;
                    float far = (across * across) + (down * down);

                    if (across is > 0 and <= 12 && far is > 81 and <= 121)
                    {
                        RenderingServer.CanvasItemAddRect(pen, new Rect2(origin + new Vector2(x, y), Vector2.One), far <= 100 ? rim : shade);
                    }
                }
            }
        }
    }

    // The boards round the raised bed of the greenhouse, rounded at its corners.
    private void Bed(Cell cell, Color grass)
    {
        int joined = Joined(cell, beside => GroundAt(beside) == Ground.Dirt);

        for (int quarter = 0; quarter < quarters.Length; quarter++)
        {
            if (Piece(joined, quarter) is { } piece)
            {
                Past(Beneath(map!, cell, quarter, piece), cell, new Rect2(quarters[quarter], 8, 8), grass);
                Quarter($"bedframe_{piece}{quarter}", cell, quarter);
            }
        }
    }

    // The wooden frame round a room, on the dark beside it.
    private void Frame(Cell cell)
    {
        int joined = Joined(cell, beside => !map!.Contains(beside) || GroundAt(beside) == Ground.Void);

        for (int quarter = 0; quarter < quarters.Length; quarter++)
        {
            if (Piece(joined, quarter) is { } piece)
            {
                Quarter($"{(map!.Tent ? "tentframe" : "roomframe")}_{piece}{quarter}", cell, quarter);
            }
        }
    }

    private bool Loose(string item)
        => item is "gravel_path" or "mossy_path";

    // A flat thing on the ground. Made paving is rounded at the outer corners of a stretch of it.
    private void Lay(MapObject found, Cell cell)
    {
        if (found.Item is "plank_path" or "brick_path" or "terracotta_tile")
        {
            Patch(found.Item, cell, Joined(cell, beside => map!.ObjectAt(beside) is { } other && other.Item == found.Item));
            return;
        }

        // A rug given another look is laid in it.
        string look = found.Look > 0 && art.Has($"{found.Item}_look{found.Look}") ? $"{found.Item}_look{found.Look}" : found.Item;
        Tile(look, cell, found.Dye is { } dyed && catalog.Dyes.FirstOrDefault(known => known.Id == dyed) is { } dye ? Color.FromHtml(dye.Color) : Colors.White);
    }

    // Everything the drawing reads of a map, boiled down, so that it is only drawn again when something it shows has changed. What changes with a single tile of soil or paving is also boiled down for each chunk it reaches, and the rest for the map as a whole.
    private int Sign(MapState shown, Season time)
    {
        HashCode shared = new();
        shared.Add(shown.Id);
        shared.Add(shown.Width);
        shared.Add(shown.Height);
        shared.Add(time);
        shared.Add(floor);
        shared.Add(wall);
        shared.Add(rug);
        shared.Add(shown.Warps.Count);

        foreach (Warp warp in shown.Warps)
        {
            shared.Add(warp.From);
        }

        foreach (BuildingState building in shown.Buildings)
        {
            shared.Add(building.Id);
            shared.Add(building.X);
            shared.Add(building.Y);
        }

        shared.AddBytes(shown.Tiles);
        animated = shown.Tiles.AsSpan().ContainsAny(moving);

        foreach (Furnishing piece in shown.Furnishings())
        {
            shared.Add(piece);
        }

        nextGlobal = shared.ToHashCode();
        int across = (shown.Width + chunkSize - 1) / chunkSize;
        int down = (shown.Height + chunkSize - 1) / chunkSize;

        if (nextSigns.Length != across * down)
        {
            nextSigns = new int[across * down];
        }
        else
        {
            Array.Clear(nextSigns);
        }

        HashCode hash = new();
        hash.Add(nextGlobal);
        trapped = false;
        int sum = 0;

        foreach ((int index, SoilState soil) in shown.Soil)
        {
            int mark = HashCode.Combine(index, soil.Watered, soil.Fertilized, soil.Crop, soil.Days, soil.Harvested);
            sum = unchecked(sum + mark);
            Reach(shown, index, mark, across);
        }

        foreach ((int index, MapObject found) in shown.Objects)
        {
            if (Flat(found) || found.Kind == ObjectKind.Trap)
            {
                int mark = HashCode.Combine(index, found.Item, found.Dye, found.Look);
                sum = unchecked(sum + mark);
                Reach(shown, index, mark, across);
                trapped |= found.Kind == ObjectKind.Trap;
            }
        }

        hash.Add(sum);
        return hash.ToHashCode();
    }

    // Lays what a tile shows into each chunk that draws its surroundings.
    private void Reach(MapState shown, int index, int mark, int across)
    {
        int x = index % shown.Width;
        int y = index / shown.Width;

        for (int down = Math.Max(0, y - 2) / chunkSize; down <= Math.Min(shown.Height - 1, y + 2) / chunkSize; down++)
        {
            for (int side = Math.Max(0, x - 2) / chunkSize; side <= Math.Min(shown.Width - 1, x + 2) / chunkSize; side++)
            {
                nextSigns[(down * across) + side] = unchecked(nextSigns[(down * across) + side] + mark);
            }
        }
    }

    private bool Flat(MapObject found)
        => found.Kind is ObjectKind.LadderDown or ObjectKind.DigSpot || found.Item.IsFlooring;

    /// <summary>Gets how far below the top of its tile a furnishing is drawn. What is framed or shelved on the back wall hangs level, midway between the rail and the skirting; a pot hangs from the rail and everything else lies where its tile is.</summary>
    /// <param name="sprite">The furnishing's picture.</param>
    /// <returns>The drop in pixels.</returns>
    internal int Hung(string sprite)
        => sprite == "decor_window" || sprite.StartsWith("decor_trade_", StringComparison.Ordinal) ? 7
            : sprite == "decor_wallshelf" || sprite.StartsWith("decor_frame", StringComparison.Ordinal) ? 5
            : 0;

    private void Tile(string name, Cell cell, Color tint)
        => Paint(art.Sheet, new Rect2(cell.X * 16, cell.Y * 16, 16, 16), art.Region(name), tint);

    /// <summary>Gets how far above its tile the face of the rock stands at one column of the map's pixels, so that the brink of a mountain is broken and no two stretches of it stand as tall.</summary>
    /// <param name="column">The column, in pixels from the left of the map.</param>
    /// <param name="row">The row of tiles the face is on.</param>
    /// <returns>The height in pixels, from none to nine.</returns>
    internal int Crag(int column, int row)
    {
        // The brink goes in steps three pixels wide, as broken stone does.
        int step = column / 3;
        return Math.Clamp((int)((Noise(13, step * 3, row * 37, 19) - 0.28f) * 17) + (Scramble(step, row) % 3) - 1, 0, 9);
    }

    // A face stands taller than its one tile, up over the tile of the same terrace behind it. The picture of the face is laid again higher up, its lit brink with it.
    private void Rise(Cell cell)
    {
        Ground rock = Seen(cell);

        bool Tall(Cell at)
            => Seen(at) == rock && Faces(at, rock) && Seen(new Cell(at.X, at.Y - 1)) == rock && Height(new Cell(at.X, at.Y - 1)) == Height(at);

        if (map!.IsIndoors || !Tall(cell))
        {
            return;
        }

        string face = Face(rock switch { Ground.Crag => "crag_face", Ground.Bluff => "bluff_face", _ => "cliff_face" }, cell);
        bool first = !Tall(new Cell(cell.X - 1, cell.Y));
        bool last = !Tall(new Cell(cell.X + 1, cell.Y));

        // Toward the end of a run it comes down again, clear of the rounded corner there.
        int High(int x)
            => Math.Max(0, Math.Min(Crag((cell.X * 16) + x, cell.Y), Math.Min(first ? x - 2 : 9, last ? 13 - x : 9)));

        for (int from = 0, to = 1; from < 16; from = to++)
        {
            int high = High(from);

            while (to < 16 && High(to) == high)
            {
                to++;
            }

            if (high > 0)
            {
                Shaded(face, cell, (x, y) => Stony(cell, x, y), new Rect2(from, 3 - high, to - from, high + 3), new Vector2(0, -high));
            }
        }
    }

    // A mountain's top is broken into slabs, split by cracks and strewn with pebbles and lichen, and carries drifts of scrub and fallen stone, or it lies as one flat sheet. Only tiles well in from every drop take any.
    private void Crest(Cell cell)
    {
        if (map!.IsIndoors)
        {
            return;
        }

        int high = Height(cell);
        bool Level(int x, int y) => Seen(new Cell(cell.X + x, cell.Y + y)).IsRockCliff && Height(new Cell(cell.X + x, cell.Y + y)) == high;

        if (!(Level(-1, 0) && Level(1, 0) && Level(0, -1) && Level(0, 1)))
        {
            return;
        }

        Weather(cell);

        if (Snowy(cell) || Noise(11, cell.X, cell.Y, 4) < 0.52f)
        {
            return;
        }

        int chance = Scramble(cell.X + 53, cell.Y + 29);

        if (chance % 8 >= 3 || !(Level(-1, -1) && Level(1, -1) && Level(-1, 1) && Level(1, 1)))
        {
            return;
        }

        // Nothing green grows on snow, ash or desert rock.
        string thing = chance % 8 == 0 || AreaAt(cell) is "frostpeak" or "volcano" or "dunes" ? "rock" : "weed";
        string look = $"{thing}_v{(chance >> 4) % 3}";
        Rect2 region = art.Region(art.Has(look) ? look : thing);
        Vector2 at = new((cell.X * 16) + ((chance >> 7) % 7) - 3, (cell.Y * 16) + 16 - region.Size.Y + ((chance >> 11) % 7) - 3);
        Paint(art.Sheet, new Rect2(at, region.Size), region, Shine(cell));
    }

    // The marks of the weather on a mountain's top, picked by the tile and set off from it, so that they fall in no lattice. Snow hides all but the lie of the slabs.
    private void Weather(Cell cell)
    {
        int chance = Scramble(cell.X + 211, cell.Y + 97);
        bool green = !Snowy(cell) && AreaAt(cell) is not ("frostpeak" or "volcano" or "dunes");
        string mark = (chance % 16) switch
        {
            < 5 => "crag_slab" + ((chance >> 4) % 6),
            5 or 6 => "crag_crack" + ((chance >> 4) % 3),
            7 when !Snowy(cell) => "crag_pebbles" + ((chance >> 4) % 2),
            8 when green => "crag_lichen" + ((chance >> 4) % 2),
            _ => "",
        };

        if (mark.Length == 0)
        {
            return;
        }

        Rect2 region = art.Region(mark);
        Vector2 at = new((cell.X * 16) + 8 - (int)(region.Size.X / 2) + ((chance >> 7) % 7) - 3, (cell.Y * 16) + 8 - (int)(region.Size.Y / 2) + ((chance >> 11) % 7) - 3);
        Paint(art.Sheet, new Rect2(at, region.Size), region);
    }

    private void Paint(Texture2D picture, Rect2 area, Rect2 source, Color? tint = null)
        => RenderingServer.CanvasItemAddTextureRectRegion(pen, area, picture.GetRid(), source, tint ?? Colors.White);

    private void Paint(Texture2D picture, Vector2 at)
        => RenderingServer.CanvasItemAddTextureRect(pen, new Rect2(at, picture.GetSize()), picture.GetRid());

    /// <summary>A square of tiles, drawn once for each picture of the water and kept until what it shows has changed.</summary>
    /// <param name="x">The column of chunks.</param>
    /// <param name="y">The row of chunks.</param>
    private sealed class Chunk(int x, int y)
    {
        /// <summary>Gets the column of chunks.</summary>
        public int X { get; } = x;

        /// <summary>Gets the row of chunks.</summary>
        public int Y { get; } = y;

        /// <summary>Gets the canvas item of each picture of the water, or none where it has not been drawn.</summary>
        public Rid[] Items { get; } = new Rid[2];

        /// <summary>Gets the state of the whole map that each picture was drawn at.</summary>
        public int[] Globals { get; } = [-1, -1];

        /// <summary>Gets the state of the tiles round the chunk that each picture was drawn at.</summary>
        public int[] Signs { get; } = new int[2];
    }
}
