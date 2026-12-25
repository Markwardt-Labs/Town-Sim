namespace Markwardt.TownSim;

/// <summary>The world as this player sees it: their map, everyone on it, the light and the camera.</summary>
internal sealed partial class WorldView(IArt art, ICatalog catalog, ICharacterArt characters) : Node2D
{
    private readonly CanvasModulate light = new();
    private readonly Camera2D camera = new();
    private float raised;
    private readonly Node2D sorted = new() { YSortEnabled = true };
    private readonly Node2D marks = new() { Name = "Marks" };

    // Kept, since naming a child by text makes a new path every time.
    private readonly NodePath footing = new("Shadow");
    private readonly ShadowLayer shadows = new(art) { Name = "Shadows" };
    private readonly ShadowLayer hinterShadows = new(art) { Name = "HinterShadows" };
    private readonly FarLayer far = new(art, catalog) { Name = "Far", YSortEnabled = true };
    private readonly FightLayer fight = new(art, catalog) { Name = "Fight", ZIndex = 6 };
    private readonly Dictionary<string, Sprite2D> crosses = [];
    private readonly Sprite2D cursor = new() { Centered = false, ZIndex = 1 };
    private readonly Sprite2D flag = new() { Centered = false, Offset = new Vector2(-7, -22), ZIndex = 1, Visible = false };
    private readonly Sprite2D following = new() { Centered = false, Offset = new Vector2(-7, -22), ZIndex = 1, Visible = false, Modulate = new Color(1, 1, 1, 0.45f) };
    private readonly Sprite2D pointer = new() { ZIndex = 2, Visible = false };
    private readonly SeekerNeedle needle = new(art) { ZIndex = 2, Visible = false };
    private readonly Dictionary<int, (string Text, Node2D Node)> shows = [];
    private readonly Dictionary<int, (string Sprite, Sprite2D Node)> objects = [];
    // The trees and cacti that stand in the country beyond the land of a map out of doors, kept only round the view.
    private readonly Dictionary<int, (string Sprite, Sprite2D Node)> hinterland = [];
    private Rect2I hinterlandWindow;
    private int hinterlandRevision = -1;
    private bool hinterlandStale = true;
    // The machines with pictures of themselves at work.
    private readonly HashSet<string> workshops = ["keg", "preserves_jar", "cheese_press", "mayo_maker", "loom", "seed_maker", "kiln", "sawmill", "fish_smoker", "oil_press", "mill", "cask", "recycling_machine", "potters_wheel", "dye_vat", "steam_cooker", "worm_bin", "compost_bin", "bee_house", "flower_press", "aether_condenser", "salvage_sorter", "drying_rack", "fish_pond", "gem_nursery", "tapper", "mushroom_log", "crab_pot", "bird_house", "smokehouse", "spice_rack", "eel_trap", "creel_pot", "trawl_net", "water_mill", "smoke_shed", "apiary", "orchard_shed"];
    private readonly Dictionary<string, int> looks = [];
    private readonly Dictionary<int, Sprite2D> floating = [];
    private readonly HashSet<int> tufts = [];
    private readonly Dictionary<string, int> wading = [];
    private readonly Dictionary<string, Sprite2D> buildings = [];

    // The placed things and supply crates of the map, listed once for each time it is drawn anew, since several things look through them every frame and the rest of what is on a map is far more.
    private readonly List<(int Index, MapObject Found)> kept = [];
    private Rect2I objectWindow;
    private Wind shownWind;

    // The things tall enough to hide a farmer.
    private readonly List<(Sprite2D Node, Vector2 Size, Vector2 At, bool Dimmed)> crowns = [];

    // These are filled again every frame, and kept so that a frame makes no garbage of them.
    private readonly HashSet<string> present = [];
    private readonly HashSet<Cell> beds = [];
    private readonly Dictionary<string, int> fishNow = [];
    private readonly Dictionary<string, (Appearance Look, string Key)> playerKeys = [];
    private readonly Dictionary<string, VillagerInfo> residents = [];
    // Farmers who have not dyed their clothes are told apart by these, in the order they joined.
    private readonly string[] umbrellas = ["d8484c", "4878c8", "e8b838", "4c9c5c"];
    private readonly Dictionary<string, ActorSprite> actors = [];
    private readonly Dictionary<string, (string Kind, float Seconds)> gestures = [];
    private readonly Dictionary<string, float> hums = [];
    private readonly Dictionary<Cell, (float Left, float Note)> tunes = [];
    private readonly List<(Vector2 Tile, float Left)> revels = [];
    private readonly Dictionary<int, (Sprite2D Ball, float Thrown)> balls = [];
    private readonly Dictionary<string, Dictionary<string, int>> fishPacks = [];
    private readonly Dictionary<string, string> prizes = [];
    private readonly Dictionary<string, (float Wave, float Pause)> greetings = [];
    private readonly Dictionary<string, ActorSprite> speakers = [];
    private readonly IVillagerChores chores = new VillagerChores();
    private readonly Dictionary<int, Sprite2D> cradles = [];
    private readonly Dictionary<int, (Node2D Node, Sprite2D Card, Sprite2D Dish)> orders = [];
    private readonly Dictionary<int, Sprite2D> enemies = [];
    private readonly Dictionary<string, string> enemyArt = [];
    private readonly HashSet<int> seenEnemies = [];
    private readonly List<int> leaving = [];
    private readonly List<string> leavingExtras = [];
    private readonly HashSet<string> seenExtras = [];
    private readonly Dictionary<(string, int), string> numbered = [];
    private readonly Dictionary<(string, string), string> joined = [];
    // Whether each monster was last seen heading left, and the kinds drawn in profile, which are turned about to face their way.
    private readonly Dictionary<int, bool> leftward = [];
    private readonly HashSet<string> drawnLeftward = ["moray", "shark", "salamander", "lantern_eel"];
    private readonly HashSet<string> drawnRightward = ["boar", "wyrm", "ram", "toad", "mosquito", "scorpion", "serpent", "frost_wolf", "pit_hound", "tuskhog", "brass_sentry", "weathercock", "hoarfang", "caldera_drake", "stag_beetle", "cliff_lynx", "dune_jackal", "steam_newt", "icicle_stag", "bog_croc", "croc_king", "sea_serpent", "raider", "kraken", "sand_skipper", "slag_ram", "basalt_ram", "rime_stalker", "cog_hound", "gloom_hound", "rock_borer", "hardened_sentry", "furnace_sentinel", "vault_warden", "boiler_baron"];
    private readonly HashSet<string> airborne = ["bat", "wisp", "ghost", "shade", "spirit", "urn_spirit", "thunder_roc", "hawk", "mosquito", "cinder_bat", "vapor_wisp", "petrel", "gustling", "jellyfish", "boiler_sprite"];
    private readonly List<(Vector2 At, float When)> defeats = [];
    private readonly List<(Vector2 At, float When, Rect2 Region, Vector2 Offset, bool Flip)> departed = [];
    private readonly Dictionary<int, Sprite2D> drops = [];
    private readonly Dictionary<int, Sprite2D> fronts = [];
    private readonly Dictionary<int, (string Item, float Rock)> sat = [];
    // How high the beam of a swing is over its feet, how long its ropes are and how far they swing, in radians.
    private readonly float swingBeam = 34;
    private readonly float swingRopes = 27;
    private readonly float swingArc = 0.11f;
    // How many pixels a hammock sways to either side.
    private readonly float hammockSway = 1.4f;
    private readonly Dictionary<string, Sprite2D> extras = [];
    private readonly Dictionary<int, (Sprite2D Body, Label Name, Sprite2D Snooze)> animals = [];
    private readonly Dictionary<int, (Vector2 At, int Way)> headings = [];
    private readonly Dictionary<int, float> walked = [];
    private readonly List<Sprite2D> decorations = [];
    private readonly Dictionary<string, (Sprite2D Node, string Sprite)> signs = [];
    private readonly Dictionary<string, Sprite2D> moods = [];
    private float plotted = -1;
    private readonly List<Sprite2D> penPosts = [];
    private readonly List<Sprite2D> fences = [];
    private readonly PlacementOverlay placement = new(art) { ZIndex = 3, Visible = false };
    private Cell? penAt;
    private readonly Dictionary<int, Sprite2D> bombs = [];
    private readonly Dictionary<int, Sprite2D> balloons = [];
    private readonly Dictionary<int, Sprite2D> critters = [];
    private readonly HashSet<int> arriving = [];
    private readonly List<(Sprite2D Node, Vector2 Away)> departing = [];
    private readonly float wingSpeed = 70;
    private readonly Dictionary<int, Sprite2D> birds = [];
    private readonly Dictionary<int, Sprite2D> arrows = [];
    private readonly Dictionary<int, Sprite2D> shots = [];
    private readonly Dictionary<int, Sprite2D> slams = [];
    private readonly Wildlife wildlife = new(art);
    private readonly Breeze breeze = new();
    private readonly HidingPeeks peeks = new(art, characters);
    private readonly Ambience ambience = new(art);
    private readonly Sparkles sparkles = new(art);
    private readonly Scraps scraps = new(art);

    // How far from where they are a rower or a bather is drawn, to keep them off the bank.
    private readonly Dictionary<string, Vector2> adrift = [];
    private readonly Scatterings scatterings = new(art);
    private readonly Puddles puddles = new(art);
    private readonly ObjectWatch watch = new();
    private readonly Dictionary<int, (string Kept, ulong Tank, List<Sprite2D> Living)> tanks = [];
    private readonly Dictionary<int, (string Kept, ulong Vase, List<Sprite2D> Stems)> vases = [];
    private readonly Dictionary<int, Sprite2D> canvases = [];
    private readonly Dictionary<int, (string Laid, Sprite2D Cloth, Node2D Dishes)> spreads = [];
    private readonly Node2D water = new() { Name = "Water" };
    private readonly LavaGlow lava = new() { Name = "Lava" };
    private readonly CanvasItemMaterial radiant = new() { BlendMode = CanvasItemMaterial.BlendModeEnum.Add, LightMode = CanvasItemMaterial.LightModeEnum.Unshaded };
    private readonly Random sparks = new();
    private readonly Dictionary<string, Color> fireworks = new()
    {
        ["gold"] = new Color(1, 0.82f, 0.3f),
        ["red"] = new Color(1, 0.28f, 0.28f),
        ["blue"] = new Color(0.4f, 0.62f, 1),
        ["green"] = new Color(0.4f, 1, 0.52f),
        ["pink"] = new Color(1, 0.55f, 0.86f),
    };
    private readonly Node2D wild = new() { YSortEnabled = true, Name = "Wildlife" };
    private Sprite2D? idleHorse;
    private readonly List<PointLight2D> lamps = [];
    private readonly List<(Sprite2D Node, Texture2D[] Frames, float Pace)> stirring = [];
    // Chests standing open for a moment, by the tile, with the seconds left.
    private readonly Dictionary<Cell, float> lids = [];
    private readonly float lidHeld = 1.4f;
    private readonly List<Sprite2D> windows = [];
    // Whose home each lit window belongs to, for it to go dark when they turn in.
    private readonly Dictionary<Sprite2D, string> households = [];
    private readonly List<Node> roomNodes = [];
    private readonly List<Sprite2D> beams = [];
    // What shows through each window of a room, over the glass as painted.
    private readonly List<(Sprite2D Node, int Column)> views = [];
    private readonly Dictionary<string, Texture2D?> paneTextures = [];
    private readonly HashSet<uint> glass = [.. new[] { "3c648c", "4c80b0", "5c94c4", "86bce0", "b4dcf4", "d4eefc" }.Select(hex => Color.FromHtml(hex).ToRgba32())];
    private readonly CanvasItemMaterial unshaded = new() { LightMode = CanvasItemMaterial.LightModeEnum.Unshaded };
    private Image? sheetImage;
    private PointLight2D? beacon;
    private readonly List<Sprite2D> aetherLamps = [];
    private Sprite2D? airship;
    private Sprite2D? airshipShadow;
    // How much of her way in the airship has still to fly, and the morning she was last seen to come.
    private float inbound;
    private int arrivedDay;
    private Color outdoors = Colors.White;
    private bool shaded;
    private bool crittersShown;
    private GroundLayer ground = null!;
    private Waters waters = null!;
    private Texture2D glow = null!;
    private string shownMap = "";
    private MapState? standing;
    private float shakePower;
    private float shakeLeft;
    private float shakeTotal;
    private Vector2 earAt;
    private string selfId = "";
    private string ownPrefix = "player:\u0000";
    private string watching = "";
    private int shownRevision = -1;
    private int shownWidth;
    private Season shownSeason;
    private MoonPhase moon;
    private bool capped;
    private Season foliage;
    private (int Floor, int Wall, int Paint) shownDecor;
    private (int Day, DayPhase Phase) shownTurn;
    private bool shownUnkept;
    private int today;
    private float clock;
    private float mistSeconds;
    private int spawned;

    /// <summary>Gets the sums of speech bubbles, which keep those in the world off one another.</summary>
    public IBubbleLayout Bubbles { get; init; } = new BubbleLayout();

    /// <summary>Gets the map being shown.</summary>
    public string Map => shownMap;

    /// <summary>Gets how dark the night out of doors has grown, from 0 by day to 1.</summary>
    public float Night { get; private set; }

    /// <summary>Gets or sets what lists the plots that can be built on now, for the signs that stand on them, or null for no signs.</summary>
    public Func<GameState, IReadOnlyList<PlotInfo>>? Plotter { get; set; }

    /// <summary>Gets or sets what plays a sound the picture itself makes (a firework bursting, a tree coming down, a splash), given its name and how many tiles away it is heard from.</summary>
    public Action<string, float>? Sounded { get; set; }

    /// <summary>Gets or sets what is told when a foot comes down: the ground, the tiles from this machine's player and whether it was theirs.</summary>
    public Action<Ground, float, bool>? Stepped { get; set; }

    /// <inheritdoc />
    public override void _Ready()
    {
        ground = new GroundLayer(art, catalog);
        waters = new Waters(ground.Depth);
        glow = new GradientTexture2D
        {
            Width = 128,
            Height = 128,
            Fill = GradientTexture2D.FillEnum.Radial,
            FillFrom = new Vector2(0.5f, 0.5f),
            FillTo = new Vector2(1, 0.5f),
            Gradient = new Gradient { Colors = [new Color(1, 0.85f, 0.6f, 0.85f), new Color(1, 0.7f, 0.4f, 0)], Offsets = [0, 1] },
        };
        cursor.Texture = art.Get("cursor");
        cursor.Material = unshaded;
        needle.Material = unshaded;
        AddChild(ground);
        AddChild(water);
        AddChild(lava);
        AddChild(fight);
        AddChild(shadows);
        AddChild(hinterShadows);
        AddChild(marks);
        AddChild(cursor);
        AddChild(placement);
        AddChild(sorted);
        sorted.AddChild(wild);
        sorted.AddChild(far);
        flag.Texture = following.Texture = art.Get("race_flag");
        pointer.Texture = art.Get("dash_arrow");
        sorted.AddChild(flag);
        sorted.AddChild(following);
        AddChild(pointer);
        AddChild(needle);
        AddChild(light);
        AddChild(camera);
        camera.MakeCurrent();
    }

    /// <summary>Marks the tiles an action would affect.</summary>
    /// <param name="cell">The first tile, or null for none.</param>
    /// <param name="width">How many tiles from west to east.</param>
    public void Highlight(Cell? cell, int width = 1)
    {
        cursor.Visible = cell is not null;

        if (cell is { } at)
        {
            cursor.Position = new Vector2(at.X * 16, at.Y * 16);
        }

        for (int step = cursor.GetChildCount(); step < width - 1; step++)
        {
            cursor.AddChild(new Sprite2D { Texture = cursor.Texture, Material = cursor.Material, Centered = cursor.Centered, Position = new Vector2((step + 1) * 16, 0) });
        }

        for (int step = 0; step < cursor.GetChildCount(); step++)
        {
            cursor.GetChild<Sprite2D>(step).Visible = step < width - 1;
        }
    }

    /// <summary>Holds a construction area over the ground while its place is chosen.</summary>
    /// <param name="info">Where the area lies and what is in its way, or null for none.</param>
    public void Hold(PlacementInfo? info)
        => placement.Hold(info);

    /// <summary>Shows a short effect.</summary>
    /// <param name="name">The effect.</param>
    /// <param name="x">The column.</param>
    /// <param name="y">The row.</param>
    /// <param name="delay">The tenths of a second to wait before it begins, or the amount a floating number shows.</param>
    public void Spark(string name, float x, float y, int delay = 0)
    {
        if (name.StartsWith("firework_", StringComparison.Ordinal))
        {
            Rocket(name["firework_".Length..], x, y, delay / 10f);
            return;
        }

        if (Fought(name, x, y, delay))
        {
            return;
        }

        if (name.StartsWith("daydream_", StringComparison.Ordinal))
        {
            // The thought stays long enough to be looked at, and keeps its own colors after dark.
            sorted.AddChild(new Effect { Texture = art.Get(name), Position = new Vector2(x * 16, y * 16), Drift = new Vector2(0, -1), Sway = 1, Life = 5, Linger = 4, Material = unshaded, ZIndex = 12 });
            return;
        }

        if (name.StartsWith("tune_", StringComparison.Ordinal))
        {
            tunes[new Cell((int)x, (int)y)] = (delay, 0);
            return;
        }

        if (name == "lid")
        {
            lids[new Cell((int)x, (int)y)] = lidHeld;
            return;
        }

        if (name == "looted")
        {
            Looted(new Cell((int)x, (int)y));
            return;
        }

        if (name == "revel")
        {
            revels.Add((new Vector2(x, y), delay));
            return;
        }

        if (name is "angel_snow" or "angel_sand")
        {
            // Sorted a tile above where it lies, so that whoever made it is drawn over it.
            Vector2 sunk = new(0, 16);
            sorted.AddChild(new Effect { Texture = art.Get(name), Position = new Vector2(x * 16, (y * 16) - 12) - sunk, Offset = sunk, Life = 60, Linger = 45 });
            return;
        }

        if (name == "pan")
        {
            sorted.AddChild(new SwilledPan(art.Get("pan_shaken_0"), art.Get("pan_shaken_1")) { Position = new Vector2(x * 16, (y * 16) + 2), ZIndex = 1 });
            return;
        }

        if (name is "water_lantern" or "sky_lantern" or "kite")
        {
            Hang(name, x, y);
            return;
        }

        if (name is "damage" or "harm" or "mend")
        {
            Figure(name, x, y, delay);
            return;
        }

        if (name == "skip")
        {
            Skim(x, y, delay);
            return;
        }

        if (name == "bubbles")
        {
            Blow(x, y, delay);
            return;
        }

        if (name == "bark_boat")
        {
            Launch(x, y, delay);
            return;
        }

        if (name == "toss")
        {
            Toss(x, y, delay);
            return;
        }

        if (name == "defeat")
        {
            // The effect is told a little above where the monster stood.
            Beaten(new Vector2(x * 16, (y + 0.4f) * 16));
        }

        if (name is "hide_rustle" or "hide_giggle")
        {
            peeks.Tell(new Cell((int)x, (int)y), name == "hide_giggle");

            if (name == "hide_rustle")
            {
                Spark("leaf", x + 0.5f, y + 0.2f, delay);
            }

            return;
        }

        if (name == "leaf")
        {
            breeze.Shake(new Vector2(x * 16, (y * 16) + 21));
        }

        if (scraps.Throw(sorted, name, new Vector2(x * 16, y * 16), foliage))
        {
            return;
        }

        (string sprite, Vector2 drift, float life, int count) = name switch
        {
            // A favorite food goes down from over a beast's head to its mouth.
            _ when name.StartsWith("treat_", StringComparison.Ordinal) => ("item_" + name["treat_".Length..], new Vector2(0, 12), 0.8f, 1),
            "slash" => ("fx_slash", Vector2.Zero, 0.18f, 1),
            "hit" => ("fx_hit", Vector2.Zero, 0.2f, 1),
            "heart" => ("heart", new Vector2(0, -14), 1.2f, 1),
            "blast" => ("fx_blast", Vector2.Zero, 0.35f, 1),
            "starfall" => ("fx_star", new Vector2(-70, 150), 0.6f, 1),
            "note" => ("fx_note", new Vector2(0, -12), 1f, 1),
            "parcel" => ("fx_parcel", new Vector2(14, -30), 1.1f, 1),
            "tumble" => ("item_stone", new Vector2(0, 26), 0.6f, 5),
            "splash" => ("fx_drop", new Vector2(0, 14), 0.35f, 4),
            "steam" => ("fx_steam", new Vector2(0, -16), 0.9f, 3),
            "flurry" => ("fx_snow", new Vector2(0, 10), 0.45f, 4),
            "grit" => ("fx_sand", new Vector2(0, 10), 0.4f, 4),
            // What a monster spits comes apart where it lands, the wet and the heavy falling and the rest rising.
            _ when name.StartsWith("splat_", StringComparison.Ordinal) => ("shot_" + name["splat_".Length..], new Vector2(0, name is "splat_bog" or "splat_snow" or "splat_sand" ? 14 : -10), 0.35f, 4),
            "high_five" => ("fx_spark", new Vector2(0, -8), 0.55f, 4),
            "rainbow" => ("fx_spark", new Vector2(0, -22), 1.1f, 4),
            "fairy" => ("fx_spark", new Vector2(0, -16), 0.9f, 4),
            "defeat" => ("fx_poof", new Vector2(0, -6), 0.45f, 1),
            "found" => ("fx_found", new Vector2(0, -8), 0.9f, 1),
            "levelup" => ("fx_levelup", new Vector2(0, -10), 1.2f, 1),
            _ => ("fx_leaf", new Vector2(0, 8), 0.3f, 2),
        };

        Vector2 origin = new(x * 16, name == "heart" ? Over(new Vector2(x * 16, (y + 1) * 16)) ?? (y * 16) : y * 16);

        for (int index = 0; index < count; index++)
        {
            Vector2 spread = count > 1 ? new Vector2((index - 1.5f) * 6, index % 2 * 4) : Vector2.Zero;
            sorted.AddChild(new Effect
            {
                Texture = art.Get(sprite),
                Frames = Burst(sprite),
                // A falling star begins up in the sky and ends where its shard lies.
                Position = origin + spread + (name == "starfall" ? new Vector2(42, -90) : Vector2.Zero),
                Drift = drift + (spread * 2),
                Life = life,
                Linger = name == "note" || art.Has(sprite + "_1") ? life * 0.6f : 0,
                ZIndex = 5,
                Scale = name switch { "blast" => new Vector2(2.2f, 2.2f), "tumble" => new Vector2(0.6f, 0.6f), _ when name.StartsWith("splat_", StringComparison.Ordinal) => new Vector2(0.5f, 0.5f), _ when name.StartsWith("treat_", StringComparison.Ordinal) => new Vector2(0.6f, 0.6f), _ => Vector2.One },
                Modulate = name switch
                {
                    "high_five" => new Color(1.2f, 1, 0.4f),
                    "rainbow" => Color.FromHsv(index / 4f, 0.55f, 1),
                    "fairy" => new Color(0.8f, 1.3f, 1),
                    _ => Colors.White,
                },
            });
        }
    }

    // A beast is petted a tile above its feet, which is inside the head of a tall one, so its heart starts clear over its picture.
    private float? Over(Vector2 feet)
        => animals.Values.Where(animal => animal.Body.Position.DistanceTo(feet) < 8).Select(animal => (float?)(animal.Body.Position.Y - animal.Body.RegionRect.Size.Y - 1)).FirstOrDefault();

    // The marks of a fight: a swing along the way it goes, a status taking hold, ground breaking and a blow turned aside.
    private bool Fought(string name, float x, float y, int told)
    {
        Vector2 at = new(x * 16, y * 16);

        if (name.StartsWith("swing_", StringComparison.Ordinal) || name.StartsWith("special_", StringComparison.Ordinal))
        {
            bool special = name.StartsWith("special_", StringComparison.Ordinal);
            string sprite = "fx_swing_" + name[(name.IndexOf('_') + 1)..];

            if (!art.Has(sprite))
            {
                sprite = "fx_slash";
            }

            Direction way = (Direction)(told % 4);
            Vector2 ahead = way switch { Direction.Left => new Vector2(-1, 0), Direction.Right => new Vector2(1, 0), Direction.Up => new Vector2(0, -1), _ => new Vector2(0, 1) };
            sorted.AddChild(new Effect
            {
                Texture = art.Get(sprite),
                Frames = Burst(sprite),
                Position = at + (ahead * (special ? 14 : 12)) + new Vector2(0, 2),
                Rotation = way switch { Direction.Left => MathF.PI, Direction.Up => -MathF.PI / 2, Direction.Down => MathF.PI / 2, _ => 0 },
                Life = special ? 0.45f : 0.22f,
                ZIndex = 5,
                Scale = special ? new Vector2(1.8f, 1.8f) : Vector2.One,
                Modulate = special ? new Color(1.3f, 1.15f, 0.7f) : Colors.White,
            });
            return true;
        }

        if (name == "reach")
        {
            sorted.AddChild(new SwingArc(SweepArea.Unpack(told)) { Position = at, ZIndex = 5 });
            return true;
        }

        if (name.StartsWith("status_", StringComparison.Ordinal))
        {
            string icon = "ui_status_" + name["status_".Length..];

            if (art.Has(icon))
            {
                sorted.AddChild(new Effect { Texture = art.Get(icon), Position = at, Drift = new Vector2(0, -12), Life = 0.9f, Linger = 0.5f, ZIndex = 12 });
            }

            return true;
        }

        if (name.StartsWith("zone_", StringComparison.Ordinal))
        {
            string decal = "fx_" + name;

            for (int each = 0; each < 5; each++)
            {
                sorted.AddChild(new Effect { Texture = art.Get(art.Has(decal) ? decal : "fx_sand"), Position = at + new Vector2((each - 2) * 7, each % 2 * 5), Drift = new Vector2((each - 2) * 6, -22), Life = 0.5f, ZIndex = 5 });
            }

            return true;
        }

        (string sprite, float scale, Color tint)? burst = name switch
        {
            "roll" => ("fx_sand", 1, Colors.White),
            "dodge" => ("fx_spark", 1, new Color(0.8f, 1.2f, 1.3f)),
            "parry" => ("fx_hit", 2, new Color(1.4f, 1.2f, 0.6f)),
            "alarm" => ("fx_alert", 1, Colors.White),
            "shatter" => ("fx_hit", 2.2f, new Color(0.6f, 0.7f, 1.1f)),
            "block" => ("fx_hit", 1.4f, new Color(0.7f, 0.9f, 1.4f)),
            "combo" => ("fx_star", 1, new Color(1.3f, 1.2f, 0.7f)),
            "phase" => ("fx_blast", 3, new Color(1.2f, 0.9f, 1.4f)),
            "enrage" => ("fx_blast", 3.4f, new Color(1.5f, 0.6f, 0.5f)),
            _ => null,
        };

        if (burst is { } shown)
        {
            sorted.AddChild(new Effect { Texture = art.Get(shown.sprite), Frames = Burst(shown.sprite), Position = at, Life = 0.35f, ZIndex = 6, Scale = new Vector2(shown.scale, shown.scale), Modulate = shown.tint });
            return true;
        }

        return false;
    }

    // The host says where a skipped stone first touches, how often it does and which way it goes.
    private void Skim(float x, float y, int told)
    {
        Vector2 way = (Direction)(told % 4) switch { Direction.Left => new Vector2(-1, 0), Direction.Right => new Vector2(1, 0), Direction.Up => new Vector2(0, -1), _ => new Vector2(0, 1) };
        Vector2 first = new(x * 16, y * 16);
        List<Vector2> touches = [.. Enumerable.Range(0, told / 4).Select(index => waters.Clear(first + (way * index * 16), new Vector2(9, 5), 10))];
        sorted.AddChild(new SkippingStone(touches, first - (way * 16) - new Vector2(0, 8), () => Sound("skip", first)) { ZIndex = 5 });
    }

    // The host says where a bark boat is set down, how far it gets and which way, packed as for a skipped stone.
    private void Launch(float x, float y, int told)
    {
        Vector2 way = (Direction)(told % 4) switch { Direction.Left => Vector2.Left, Direction.Right => Vector2.Right, Direction.Up => Vector2.Up, _ => Vector2.Down };
        Vector2 first = new(x * 16, y * 16);

        // The color of the sail goes by the tile, so that everyone sees the same boat.
        int sail = (((int)x * 7) + ((int)y * 13)) % 3;
        Texture2D picture = art.Get(sail == 0 ? "boat_toy" : "boat_toy_" + sail);
        sorted.AddChild(new ToyBoat(picture, first, first + (way * ((told / 4) - 1) * 16), first - (way * 12) - new Vector2(0, 7)) { ZIndex = 5 });
    }

    // The host says where a ball leaves the hand, how many tiles it carries and which way.
    private void Toss(float x, float y, int told)
    {
        Vector2 way = (Direction)(told % 4) switch { Direction.Left => new Vector2(-1, 0), Direction.Right => new Vector2(1, 0), Direction.Up => new Vector2(0, -1), _ => new Vector2(0, 1) };
        Vector2 from = new(x * 16, y * 16);
        sorted.AddChild(new TossedBall(art.Get("fx_ball"), from, from + (way * (told / 4) * 16) - new Vector2(0, 3)) { ZIndex = 5 });
    }

    // A thrown ball lies where it fell until its dog has it, and then rides in the dog's mouth.
    private void DrawBalls(GameState state)
    {
        HashSet<int> seen = [];

        foreach (PetState pet in state.Pets)
        {
            if (pet.Fetching is null || pet.Map != shownMap || !animals.TryGetValue(pet.Id, out (Sprite2D Body, Label Name, Sprite2D Snooze) node))
            {
                continue;
            }

            seen.Add(pet.Id);

            if (!balls.TryGetValue(pet.Id, out (Sprite2D Ball, float Thrown) shown))
            {
                Sprite2D made = new() { Texture = art.Get("fx_ball") };
                sorted.AddChild(made);
                balls[pet.Id] = shown = (made, clock);
            }

            int heading = Heading(pet.Id, new Vector2(pet.X * 16, pet.Y * 16));
            // Carried, it is sorted just in front of its dog and raised to the mouth, so that whatever hides the dog hides it too.
            Vector2 mouth = heading > 0 ? new Vector2(0, -4) : new Vector2(node.Body.FlipH ? -7 : 7, -5);
            shown.Ball.Position = pet.Carrying ? node.Body.Position + new Vector2(mouth.X, 0.5f) : new Vector2(pet.BallX * 16, (pet.BallY * 16) - 3);
            shown.Ball.Offset = pet.Carrying ? new Vector2(0, mouth.Y - 0.5f) : Vector2.Zero;
            // Still in the air, or carried away from the screen and so hidden by the dog's own head.
            shown.Ball.Visible = pet.Carrying ? heading >= 0 : clock - shown.Thrown > 0.7f;
        }

        foreach (int gone in balls.Keys.Where(id => !seen.Contains(id)).ToList())
        {
            balls[gone].Ball.QueueFree();
            balls.Remove(gone);
        }
    }

    // A blow says how hard it landed, on a beast in white and on a farmer in red, and a meal says in green what it gave back.
    private void Figure(string kind, float x, float y, int amount)
    {
        Effect rising = new()
        {
            Position = new Vector2(x * 16, y * 16),
            // Blows that land together are spread a little, so that one does not hide another.
            Drift = new Vector2(kind == "mend" ? 0 : sparks.Next(-9, 10), -30),
            Gravity = 34,
            Life = 0.9f,
            Linger = 0.55f,
            ZIndex = 21,
        };
        Color colour = kind switch { "harm" => new Color(1, 0.38f, 0.32f), "mend" => new Color(0.55f, 0.95f, 0.45f), _ => new Color(1, 0.96f, 0.86f) };
        rising.AddChild(new Label
        {
            Material = unshaded,
            Text = kind == "mend" ? $"+{amount}" : amount.ToString(),
            Position = new Vector2(-24, -5),
            Size = new Vector2(48, 10),
            HorizontalAlignment = HorizontalAlignment.Center,
            LabelSettings = new LabelSettings { Font = art.Lettering(8), FontSize = art.LetteringSize, FontColor = colour, OutlineSize = 3, OutlineColor = new Color(0.12f, 0.06f, 0.08f) },
        });
        sorted.AddChild(rising);
    }

    /// <summary>Shows a player making a gesture for a moment, by their pose alone: nothing is drawn over their head.</summary>
    /// <param name="player">The player.</param>
    /// <param name="index">Which gesture, from 0: a wave, a heart (a cheer), a laugh, a warning, a dance and an angel in the snow or sand.</param>
    public void Gesture(string player, int index)
        => gestures[player] = (new[] { "wave", "cheer", "laugh", "alarm", "dance", "angel" }[Math.Clamp(index, 0, 5)], index switch { 4 => 4, 5 => 3, _ => 2.5f });

    // A rocket climbs a few tiles and bursts into sparks that spread, glow and fall.
    private void Rocket(string colour, float x, float y, float delay)
    {
        Color tint = fireworks.GetValueOrDefault(colour, fireworks["gold"]);
        sorted.AddChild(new Effect
        {
            Texture = art.Get("fx_rocket"),
            Position = new Vector2(x * 16, y * 16),
            Drift = new Vector2(0, -110),
            Life = 0.8f,
            Delay = delay,
            Visible = delay <= 0,
            ZIndex = 6,
            Material = radiant,
            Ended = at => Burst(tint, at),
        });
    }

    // A treasure chest is gone once it is looted, so its open likeness is left to fade where it stood.
    private void Looted(Cell cell)
    {
        Vector2 size = art.Region("chest_open").Size;
        sorted.AddChild(new Effect { Texture = art.Get("chest_open"), Centered = false, Position = new Vector2((cell.X * 16) + 8, ((cell.Y + 1) * 16) - 3), Offset = new Vector2(-size.X / 2, -size.Y + 3), Life = 1.8f, Linger = 1.1f });
    }

    private void Burst(Color tint, Vector2 at)
    {
        int count = art.Access.ReducedMotion ? 10 : 26;
        float turn = sparks.NextSingle() * MathF.Tau;

        for (int index = 0; index < count; index++)
        {
            float angle = turn + (MathF.Tau * index / count);
            float speed = index % 2 == 0 ? 62 : 38;
            sorted.AddChild(new Effect
            {
                Texture = art.Get("fx_spark"),
                Position = at,
                Drift = Vector2.FromAngle(angle) * (speed + (sparks.NextSingle() * 10)),
                Gravity = 34,
                Life = 1.3f + (sparks.NextSingle() * 0.4f),
                Linger = 0.5f,
                ZIndex = 6,
                Material = radiant,
                Modulate = tint with { A = 1 },
            });
        }

        if (!art.Access.ReducedMotion)
        {
            sorted.AddChild(new Effect { Texture = art.Get("fx_flash"), Position = at, Life = 0.3f, ZIndex = 6, Material = radiant, Modulate = tint, Scale = new Vector2(1.6f, 1.6f) });
        }

        Sound("burst", at);
    }

    // Lanterns and kites stay a good while: a lantern rides the water or climbs the dark, and a kite hangs on its string.
    private void Hang(string name, float x, float y)
    {
        Effect hung = new()
        {
            Texture = art.Get(name == "kite" ? "fx_kite" : "fx_lantern"),
            Position = new Vector2(x * 16, y * 16),
            ZIndex = 6,
            Drift = name switch { "water_lantern" => new Vector2(5, 2), "sky_lantern" => new Vector2(3, -13), _ => Vector2.Zero },
            Life = name switch { "water_lantern" => 20, "sky_lantern" => 12, _ => 10 },
            Linger = name switch { "water_lantern" => 14, "sky_lantern" => 7, _ => 8 },
            Sway = name switch { "water_lantern" => 1.2f, "sky_lantern" => 1.8f, _ => 5 },
        };

        if (name == "kite")
        {
            hung.AddChild(new Line2D { Points = [new Vector2(0, 9), new Vector2(0, 54)], Width = 1, DefaultColor = new Color(0.95f, 0.92f, 0.8f, 0.9f), ShowBehindParent = true });
        }
        else
        {
            hung.AddChild(new Sprite2D { Texture = glow, Scale = new Vector2(0.22f, 0.22f), Modulate = new Color(1, 0.72f, 0.35f, 0.75f), Material = radiant, ShowBehindParent = true });
        }

        // A lantern is set down clear of the bank and goes no further than the water does.
        if (name == "water_lantern")
        {
            Vector2 sits = new(0, 4);
            Vector2 reach = new(4, 2);
            hung.Position = Waterborne(hung.Position, sits, reach);
            hung.Room = next => waters.Holds(next + sits, reach);
        }

        sorted.AddChild(hung);
    }

    // A wand's worth of bubbles drifts off the way the farmer faces, rising and wobbling until each one pops.
    private void Blow(float x, float y, int facing)
    {
        Vector2 way = (Direction)facing switch { Direction.Left => Vector2.Left, Direction.Right => Vector2.Right, Direction.Up => Vector2.Up, _ => Vector2.Down };
        Vector2 mouth = (new Vector2(x, y) * 16) + (way * 7);

        for (int bubble = 0; bubble < 11; bubble++)
        {
            float size = 0.7f + (sparks.Next(8) / 10f);
            Effect blown = new()
            {
                Texture = art.Get("fx_bubble"),
                Position = mouth + new Vector2(sparks.Next(-2, 3), sparks.Next(-2, 3)),
                Drift = (way * sparks.Next(10, 30)) + new Vector2(sparks.Next(-9, 10), -sparks.Next(4, 14)),
                Gravity = -4,
                Wobble = 10,
                Phase = sparks.NextSingle() * MathF.Tau,
                Delay = bubble * 0.07f,
                Visible = bubble == 0,
                Life = 1.4f + (sparks.Next(12) / 10f),
                Linger = 1.3f,
                Scale = new Vector2(size, size),
                ZIndex = 6,
                Ended = gone => sorted.AddChild(new Effect { Texture = art.Get("fx_pop"), Position = gone, Life = 0.18f, Linger = 0.05f, Grow = 3, ZIndex = 6 }),
            };
            sorted.AddChild(blown);
        }
    }

    /// <summary>Gets or sets how much of the foot of the screen lies under a talk, which the camera keeps those talking above.</summary>
    public float Covered { get; set; }

    /// <summary>Gets or sets the part of the screen, in pixels of the screen, that a panel stands in and no speech balloon covers; empty for none.</summary>
    public Rect2 Kept { get; set; }

    /// <summary>Finds where somebody stands on the screen, for a speech bubble to point at.</summary>
    /// <param name="who">A villager's identifier, or "you" for the farmer this screen follows.</param>
    /// <param name="head">The point just over their head, in screen pixels.</param>
    /// <param name="feet">The point under their feet, in screen pixels.</param>
    /// <returns>Whether they are in the picture.</returns>
    public bool Locate(string who, out Vector2 head, out Vector2 feet)
    {
        if (speakers.TryGetValue(who, out ActorSprite? actor) && actor.Visible)
        {
            (head, feet) = (actor.Crown - Corner, actor.Position - Corner);
            return true;
        }

        (head, feet) = (default, default);
        return false;
    }

    /// <summary>Gets the point of the map, in pixels, that the camera puts at the top left of the screen.</summary>
    public Vector2 Corner => camera.Position - (GetViewportRect().Size / 2);

    /// <summary>Tells whether a farmer is well down the screen, as one is near the bottom edge of a map where the camera stops.</summary>
    /// <param name="self">The farmer this screen follows.</param>
    /// <returns>Whether the foot of the screen should be left clear for them.</returns>
    public bool NearsBottom(PlayerState self)
        => (self.Y * 16) - camera.Position.Y > GetViewportRect().Size.Y / 4;

    /// <summary>Tells whether a farmer is well right of the middle of the screen, as one is near the right edge of a map where the camera stops.</summary>
    /// <param name="self">The farmer this screen follows.</param>
    /// <returns>Whether what stands just right of the middle would cover them.</returns>
    public bool NearsRight(PlayerState self)
        => (self.X * 16) - camera.Position.X > 20;

    /// <summary>Brings the picture up to date.</summary>
    /// <param name="state">The game.</param>
    /// <param name="playerId">This machine's player.</param>
    /// <param name="revision">The number that grows when maps change.</param>
    /// <param name="delta">The time passed.</param>
    public void Refresh(GameState state, string playerId, int revision, float delta)
    {
        if (!state.Players.TryGetValue(playerId, out PlayerState? self) || !state.Maps.TryGetValue(self.Map, out MapState? map))
        {
            return;
        }

        clock += delta;
        standing = map;
        earAt = new Vector2(self.X * 16, self.Y * 16);

        if (selfId != playerId)
        {
            (selfId, ownPrefix) = (playerId, $"player:{playerId}:");
        }

        watching = state.AreaOf(self);

        // A home that has been enlarged numbers its tiles anew, so nothing drawn by number can be kept.
        if (self.Map != shownMap || map.Width != shownWidth)
        {
            Clear();
            shownWidth = map.Width;
            shownMap = self.Map;
            shownRevision = -1;
        }

        // The home's decor comes with the shared facts, which leave the map revision as it was.
        (int Floor, int Wall, int Paint) decor = (state.World.FloorStyle, state.World.WallStyle, state.World.PaintStyle);

        (int Day, DayPhase Phase) turn = (state.World.Day, state.Phase);

        bool rebuilt = false;

        // The bathhouse stands boarded up until its keeper has moved in, which no map revision tells of.
        bool unkept = state.Villagers.GetValueOrDefault("yarrow") is { Arrived: false };

        if (revision != shownRevision || state.World.Season != shownSeason || decor != shownDecor || turn != shownTurn || unkept != shownUnkept)
        {
            rebuilt = true;
            shownUnkept = unkept;
            shownRevision = revision;
            shownSeason = state.World.Season;
            shownDecor = decor;
            shownTurn = turn;
            // What broke is shown from its old picture, so this comes before the map is drawn anew.
            Break(state, map);
            moon = state.World.Moon;
            today = state.World.Day;
            Rebuild(map, state.World.Season, state.World.Wind);
            kept.Clear();
            kept.AddRange(map.Objects.Where(pair => pair.Value.Kind is ObjectKind.Placed or ObjectKind.Supplies || pair.Value.Making is not null).Select(pair => (pair.Key, pair.Value)));
        }

        ground.Tick(state.TrapSeconds);
        Bob();
        DrawActors(state, playerId, delta);
        needle.Step(state, self, map, delta);
        Lids(map, delta);
        DrawSeats();
        FadeCrowns(self, delta);
        FadeBuildings(map, self, delta);
        Hover(state, self, delta);
        DrawHiders(state, map, delta);
        DrawAnimals(state, self);
        PartNames();
        PartSpeech();
        DrawBalls(state);
        DrawEnemies(state, Around(self).Grow(192));
        DrawDrops(state);
        DrawDecorations(state);
        DrawPlots(state);
        DrawMoods(state);
        DrawIdleHorse(state, self);
        DrawBalloons(state);
        DrawPen(state);
        DrawBombs(state);
        Vector2 seen = GetViewportRect().Size;
        Rect2 view = new(camera.Position - (seen / 2), seen);
        DrawCritters(state, view, delta);
        DrawBirds(state);
        DrawArrows(state);
        DrawShots(state);
        fight.Show(state, shownMap, playerId, clock);
        DrawExtras(state, map);
        DrawMarks(state);
        DrawCourse(self);
        DrawShows(map, self);
        DrawTanks(map);
        DrawVases(map);
        DrawSupplyMarks(state, map);
        DrawCanvases(state, map);
        DrawSpreads(state, map);
        PlayOn(map, delta);
        DrawOrders(state, map, self);
        wildlife.Step(wild, state, map, waters, view, delta, watching);
        breeze.Reduced = art.Access.ReducedMotion;
        breeze.Step(delta, state.World.Wind, state.World.Weather, view);
        ambience.Step(sorted, state, map, waters, playerId, view, delta);
        sparkles.Step(water, state, map, watching, waters, view, delta);

        if (puddles.Step(water, sorted, state, map, watching, view, delta) is { } splashed && view.HasPoint(splashed))
        {
            Sound("splash", splashed);
        }


        shadows.Step(view, shadows.Light(state.Phase, map.Falling(state.World.Weather, watching), map), shadows.Slanting(state.Phase, map), delta);
        hinterShadows.Step(view, shadows.Light(state.Phase, map.Falling(state.World.Weather, watching), map), shadows.Slanting(state.Phase, map), delta);

        foreach (ActorSprite actor in actors.Values)
        {
            actor.Cast(shadows.Aim.Length);
        }

        foreach (Sprite2D body in animals.Values.Select(animal => animal.Body).Concat(enemies.Values))
        {
            if (body.GetNodeOrNull<Sprite2D>(footing) is { } shadow)
            {
                float wide = Math.Clamp(body.RegionRect.Size.X * 0.75f / 16, 0.5f, 1.6f);
                shadow.Scale = new Vector2(wide * (0.65f + (0.35f * shadows.Aim.Length)), 1);
            }
        }

        Rustle(state, map, playerId, Around(self).Grow(64));
        Mist(map, delta);
        Frame(state, map, self, delta);
        Fit(map, shownSeason);
        Rect2 framed = ViewArea();

        if (scatterings.Step(sorted, state, map, watching, framed, rebuilt) is { } kicked && framed.HasPoint(kicked))
        {
            Sound("rustle", kicked);
        }

        Shade(state, map, delta);
        ground.Follow(new Rect2(camera.Position - (seen / 2), seen));
        Hinter(map, new Rect2(camera.Position - (seen / 2), seen));
        far.Show(map);
        far.Step(new Rect2(camera.Position - (seen / 2), seen), state.Phase, delta);
    }

    // The country beyond the land goes on with the trees of the woods that wall it in, drawn only for the tiles about the view and again once the view leaves them or the map or the year changes.
    private void Hinter(MapState map, Rect2 view)
    {
        IBackdrop backdrop = ground.Backdrop;
        Rect2I needed = new((int)MathF.Floor(view.Position.X / 16) - 4, (int)MathF.Floor(view.Position.Y / 16) - 4, (int)MathF.Ceiling(view.Size.X / 16) + 9, (int)MathF.Ceiling(view.Size.Y / 16) + 14);

        if (!backdrop.Active)
        {
            if (hinterland.Count > 0)
            {
                foreach ((string _, Sprite2D node) in hinterland.Values)
                {
                    node.QueueFree();
                }

                hinterland.Clear();
            }

            hinterlandWindow = default;
            hinterShadows.Uproot();
            return;
        }

        if (!hinterlandStale && hinterlandRevision == backdrop.Revision && hinterlandWindow.Encloses(needed))
        {
            return;
        }

        hinterlandStale = false;
        hinterlandRevision = backdrop.Revision;
        hinterlandWindow = needed.Grow(6);
        Dictionary<int, (string Sprite, Vector2 Feet)> wanted = [];

        for (int y = hinterlandWindow.Position.Y; y < hinterlandWindow.End.Y; y++)
        {
            for (int x = hinterlandWindow.Position.X; x < hinterlandWindow.End.X; x++)
            {
                Cell cell = new(x, y);

                if (!map.Contains(cell) || backdrop.ThingAt(cell) is not { } thing)
                {
                    continue;
                }

                string name = SpriteOf(thing, Leafed(map, backdrop.AreaAt(cell), thing, shownSeason)) ?? thing.Item;
                name = name == "cactus" ? Cactus(map, cell) : name;
                name = map.Snowbound(shownSeason, backdrop.AreaAt(cell)) ? Snowed(name) : name;

                if (Overhangs(map, cell, thing, name))
                {
                    wanted[map.Index(cell)] = (name + (Roll(cell, 1) % 3 == 0 ? "|canopy|turned" : "|canopy"), new Vector2((cell.X * 16) + 8 + (Roll(cell, 5) % 7) - 3, ((cell.Y + 1) * 16) + 4 + (Roll(cell, 2) % 8)));
                    continue;
                }

                wanted[map.Index(cell)] = (name, new Vector2((cell.X * 16) + (thing.Width * 8) + (Roll(cell, 5) % 9) - 4, ((cell.Y + 1) * 16) + (Roll(cell, 2) % 6) + Sunk(map, cell, thing, name)));
            }
        }

        hinterShadows.Uproot();

        foreach ((string name, Vector2 feet) in wanted.Values)
        {
            hinterShadows.Plant(name.Split('|')[0], feet);
        }

        foreach (int index in hinterland.Keys.Where(index => !wanted.TryGetValue(index, out (string Sprite, Vector2 Feet) now) || now.Sprite != hinterland[index].Sprite).ToList())
        {
            hinterland[index].Node.QueueFree();
            hinterland.Remove(index);
        }

        foreach ((int index, (string name, Vector2 feet)) in wanted)
        {
            if (hinterland.ContainsKey(index))
            {
                continue;
            }

            string[] parts = name.Split('|');
            string picture = Drawn(name, map.CellAt(index));
            Sprite2D node = Standing(Capped(picture), feet);
            hinterland[index] = (name, node);
            node.SelfModulate = Thicket(map.CellAt(index));

            if (parts.Length > 1)
            {
                Crown(node, parts[0], picture);
                node.FlipH = parts.Length > 2;
            }

            Lean(node, parts[0], false);
        }
    }

    // A tall thing whose crown hides this farmer turns partly transparent, so that both are seen. Nobody else behind it changes what is on this screen.
    private void FadeCrowns(PlayerState self, float delta)
    {
        Vector2 feet = new(self.X * 16, self.Y * 16);

        // Crowns stacked over the farmer each take some of the view, so where there are several each turns a little fainter.
        int covering = 0;

        foreach ((Sprite2D _, Vector2 size, Vector2 at, bool _) in crowns)
        {
            covering += Hides(at, size, feet) ? 1 : 0;
        }

        float faded = covering > 1 ? 0.45f : 0.65f;

        for (int index = 0; index < crowns.Count; index++)
        {
            (Sprite2D node, Vector2 size, Vector2 at, bool dimmed) = crowns[index];
            bool hides = Hides(at, size, feet);

            if (!hides && !dimmed)
            {
                continue;
            }

            bool now = Fade(node, hides ? faded : 1, delta) < 1;

            if (now != dimmed)
            {
                crowns[index] = (node, size, at, now);
            }
        }
    }

    // Whether feet stand above the foot of a thing and near enough to its middle for its picture to cover the body over them.
    private bool Hides(Vector2 at, Vector2 size, Vector2 feet)
    {
        float bottom = at.Y + 3;

        return feet.Y < bottom - 2 && feet.Y > bottom - size.Y + 8 && MathF.Abs(feet.X - at.X) < size.X / 2;
    }

    // Which pictures are tall enough to hide a farmer.
    private void Survey()
    {
        crowns.Clear();

        foreach ((string _, Sprite2D node) in objects.Values)
        {
            Vector2 size = node.Texture.GetSize();

            if (size.Y >= 48)
            {
                crowns.Add((node, size, node.Position, node.Modulate.A < 1));
            }
        }
    }

    // Where a building's picture lies, hung upward from the bottom edge of its footprint.
    private Rect2 Picture(BuildingState building)
    {
        Vector2 size = art.Region(building.Sprite).Size;
        return new Rect2(((building.X + (building.Width / 2f)) * 16) - (size.X / 2), ((building.Y + building.Height) * 16) - size.Y, size);
    }

    // A building whose roof or upper walls hide this farmer, who stands north of its footprint, turns partly transparent. Feet just over the ridge are no cause.
    private void FadeBuildings(MapState map, PlayerState self, float delta)
    {
        Vector2 feet = new(self.X * 16, self.Y * 16);

        foreach (BuildingState building in map.Buildings)
        {
            if (!buildings.TryGetValue(building.Id, out Sprite2D? node) || !IsInstanceValid(node))
            {
                continue;
            }

            Rect2 picture = Picture(building);
            bool hidden = feet.Y > picture.Position.Y + 10 && feet.Y < (building.Y * 16) + 4 && MathF.Abs(feet.X - picture.GetCenter().X) < (picture.Size.X / 2) + 4;
            Fade(node, hidden ? 0.65f : 1, delta);
        }
    }

    private float Fade(Sprite2D node, float wanted, float delta)
    {
        Color color = node.Modulate;
        float now = Mathf.MoveToward(color.A, wanted, delta * 5);

        if (now != color.A)
        {
            node.Modulate = color with { A = now };
        }

        return now;
    }

    // The hot pools of the hollow breathe steam all day.
    private void Mist(MapState map, float delta)
    {
        mistSeconds -= delta;

        if (watching != "hollow" || mistSeconds > 0)
        {
            return;
        }

        mistSeconds = 0.4f;

        for (int attempt = 0; attempt < 12; attempt++)
        {
            Cell cell = new(Random.Shared.Next(map.Width), Random.Shared.Next(map.Height));

            if (map.GroundAt(cell) == Ground.Onsen && map.AreaAt(cell) == "hollow")
            {
                Spark("steam", cell.X + 0.5f, cell.Y + 0.5f);
                return;
            }
        }
    }

    private void Clear()
    {
        adrift.Clear();
        shots.Clear();
        foreach (Node child in sorted.GetChildren().Where(child => child != wild && child != far && child != flag && child != following))
        {
            child.QueueFree();
        }

        // A glint or a raindrop's ring on the water would otherwise be seen on the next map.
        foreach (Effect effect in water.GetChildren().OfType<Effect>())
        {
            effect.QueueFree();
        }

        objects.Clear();
        objectWindow = default;
        kept.Clear();
        hinterland.Clear();
        hinterlandWindow = default;
        hinterlandStale = true;
        floating.Clear();
        tufts.Clear();
        wading.Clear();
        tunes.Clear();
        revels.Clear();

        fronts.Clear();
        crowns.Clear();
        buildings.Clear();
        fences.Clear();
        actors.Clear();
        airship = null;
        airshipShadow?.QueueFree();
        airshipShadow = null;
        cradles.Clear();
        orders.Clear();
        enemies.Clear();
        leftward.Clear();
        defeats.Clear();
        departed.Clear();
        drops.Clear();
        extras.Clear();
        animals.Clear();
        headings.Clear();
        balls.Clear();
        bombs.Clear();
        critters.Clear();
        arriving.Clear();
        departing.Clear();
        crittersShown = false;
        birds.Clear();
        arrows.Clear();
        shows.Clear();
        wildlife.Clear();
        breeze.Clear();
        peeks.Clear();
        ambience.Clear();
        scatterings.Clear();
        puddles.Clear();
        tanks.Clear();
        vases.Clear();
        canvases.Clear();

        // The cloths lie below everything that stands, so they are not among what was just freed.
        foreach (int index in spreads.Keys.ToList())
        {
            Fold(index);
        }

        watch.Forget();
        shadows.Clear();
        hinterShadows.Clear();
        idleHorse = null;
        balloons.Clear();
        decorations.Clear();
        signs.Clear();
        moods.Clear();
        plotted = -1;
        penPosts.Clear();
        penAt = null;
        lamps.Clear();
        aetherLamps.Clear();
        stirring.Clear();
        lids.Clear();
        windows.Clear();
        Unfurnish();
    }

    private void Unfurnish()
    {
        foreach (Node node in roomNodes)
        {
            node.QueueFree();
        }

        roomNodes.Clear();
        beams.Clear();
        views.Clear();
    }

    // A felled tree goes over, a broken thing flies to pieces and a struck one rattles.
    private void Break(GameState state, MapState map)
    {
        foreach (Broken broken in watch.Look(map, state.World.Day, state.Phase))
        {
            if (!objects.TryGetValue(broken.Index, out (string Sprite, Sprite2D Node) before))
            {
                continue;
            }

            // The look that stood there, so that what falls or breaks is what was seen.
            Rect2 region = art.Region(Drawn(before.Sprite, map.CellAt(broken.Index)));

            switch (broken.Kind)
            {
                case BreakKind.Jolt:
                    float rest = -region.Size.X / 2;
                    Tween shake = before.Node.CreateTween();
                    shake.TweenProperty(before.Node, "offset:x", rest + 1, 0.04);
                    shake.TweenProperty(before.Node, "offset:x", rest - 1, 0.06);
                    shake.TweenProperty(before.Node, "offset:x", rest, 0.04);
                    break;
                case BreakKind.Topple:
                    Fell(state, before.Node, region);
                    break;
                default:
                    Shatter(before.Node.Position, region);
                    break;
            }
        }
    }

    private void Fell(GameState state, Sprite2D tree, Rect2 region)
    {
        Vector2 foot = tree.Position + new Vector2(0, 3);
        // It goes over away from whoever stands nearest, who is most likely holding the axe.
        PlayerState? feller = state.Players.Values
            .Where(player => player.Connected && player.Map == shownMap)
            .OrderBy(player => new Vector2(player.X * 16, player.Y * 16).DistanceSquaredTo(foot))
            .FirstOrDefault();
        TopplingTree falling = new(art.Sheet, region, 9, feller is null || feller.X * 16 <= foot.X ? 1 : -1, tree.FlipH) { Position = foot };
        falling.Landed = crown =>
        {
            Spark("leaf", crown.X / 16, (crown.Y / 16) - 0.5f);
            Spark("leaf", crown.X / 16, crown.Y / 16);
            Sound("timber", crown);
        };
        sorted.AddChild(falling);
    }

    private void Shatter(Vector2 feet, Rect2 region)
    {
        sheetImage ??= art.Sheet.GetImage();
        List<Vector2> cuts = [];
        int across = (int)region.Size.X;
        int tall = (int)region.Size.Y;

        // Pieces are cut from the body of the picture, near its foot, skipping what is clear.
        for (int tries = 0; tries < 60 && cuts.Count < 9; tries++)
        {
            Vector2 cut = region.Position + new Vector2(sparks.Next(Math.Max(0, (across / 2) - 8), Math.Min(across - 3, (across / 2) + 6)), sparks.Next(Math.Max(0, tall - 14), Math.Max(1, tall - 4)));

            if (sheetImage.GetPixelv((Vector2I)cut + Vector2I.One).A > 0.9f)
            {
                cuts.Add(cut);
            }
        }

        sorted.AddChild(new Rubble(art.Sheet, cuts, sparks) { Position = feet + new Vector2(0, 2) });
    }

    // The tiles whose standing things are wanted drawn: those in view and as far round it as a crown or a tall picture reaches, or the whole of a small map.
    private Rect2I Wanted(MapState map)
    {
        if (map.Width * map.Height <= 4096)
        {
            return new Rect2I(0, 0, map.Width, map.Height);
        }

        Rect2 view = ViewArea();
        return new Rect2I((int)MathF.Floor(view.Position.X / 16) - 6, (int)MathF.Floor(view.Position.Y / 16) - 4, (int)MathF.Ceiling(view.Size.X / 16) + 13, (int)MathF.Ceiling(view.Size.Y / 16) + 19).Intersection(new Rect2I(0, 0, map.Width, map.Height));
    }

    // What stands on the tiles of an area of the map.
    private IEnumerable<(int Index, MapObject Found)> Candidates(MapState map, Rect2I window)
    {
        if (window.Size.X >= map.Width && window.Size.Y >= map.Height)
        {
            foreach ((int index, MapObject found) in map.Objects)
            {
                yield return (index, found);
            }

            yield break;
        }

        for (int y = window.Position.Y; y < window.End.Y; y++)
        {
            for (int x = window.Position.X; x < window.End.X; x++)
            {
                if (map.Objects.TryGetValue((y * map.Width) + x, out MapObject? found))
                {
                    yield return ((y * map.Width) + x, found);
                }
            }
        }
    }

    // The shadow along the front of a building.
    private void Overshadow(BuildingState building)
    {
        Vector2 foot = new((building.X + (building.Width / 2f)) * 16, (building.Y + building.Height) * 16);
        // The lighthouse is a tower far narrower and taller than the ground it takes up, so its shadow keeps to its foot.
        bool tower = building.Id == "lighthouse";
        shadows.Building(foot, new Vector2(tower ? 48 : building.Width * 16, tower ? 32 : building.Height * 16), tower ? 48 : art.Region(building.Sprite).Size.X);
    }

    // Lays what stands about a view again once it has come near the edge of what is laid.
    private void Fit(MapState map, Season season)
    {
        if (objectWindow.Encloses(Wanted(map)))
        {
            return;
        }

        Lay(map, season);

        foreach (BuildingState building in map.Buildings.Where(building => building.Sprite != "site"))
        {
            Overshadow(building);
        }
    }

    // Puts the standing things of the map on it, and for a large map only those that are, or soon may be, in view, the rest being laid when the view comes near them.
    private void Lay(MapState map, Season season)
    {
        Rect2I window = Wanted(map);
        objectWindow = map.Width * map.Height > 4096 ? window.Grow(8).Intersection(new Rect2I(0, 0, map.Width, map.Height)) : window;
        window = objectWindow;
        Dictionary<int, (string Sprite, Vector2 Feet)> wanted = [];
        Dictionary<string, (int Left, int Right, int Bottom)>? spans = null;

        foreach ((int index, MapObject found) in Candidates(map, window))
        {
            Cell cell = map.CellAt(index);

            if (found.Kind == ObjectKind.Obstacle)
            {
                if (found.Health == 1)
                {
                    if (spans is null)
                    {
                        spans = [];

                        foreach ((int at, MapObject other) in map.Objects)
                        {
                            if (other.Kind == ObjectKind.Obstacle)
                            {
                                Cell where = map.CellAt(at);
                                (int Left, int Right, int Bottom) known = spans.GetValueOrDefault(other.Item, (int.MaxValue, int.MinValue, int.MinValue));
                                spans[other.Item] = (Math.Min(known.Left, where.X), Math.Max(known.Right, where.X), Math.Max(known.Bottom, where.Y));
                            }
                        }
                    }

                    string sprite = found.Item == "bridge" ? "bridge_broken" : "obstacle_" + found.Item;
                    (int left, int right, int bottom) = spans[found.Item];
                    wanted[index] = (sprite, new Vector2((left + right + 1) * 8, (bottom + 1) * 16));
                }

                continue;
            }

            string? name = SpriteOf(found, Leafed(map, map.AreaAt(cell), found, season));

            // Tall grass turns with the year where the year turns, and lies as straw under snow.
            if (name == "tall_grass")
            {
                name = map.Snowbound(season, map.AreaAt(cell)) ? "tall_grass_winter" : season switch { Season.Summer => "tall_grass_summer", Season.Fall => "tall_grass_fall", _ => name };
            }

            // Snow lies on the low green things as it does on the trees.
            if (map.Snowbound(season, map.AreaAt(cell)))
            {
                name = name is null ? null : Snowed(name);
            }

            if (name is not null && found.Kind == ObjectKind.Placed && found.Item.IsJoined && art.Has($"{found.Item}_{map.Joined(cell)}"))
            {
                name = $"{found.Item}_{map.Joined(cell)}";
            }

            if (name is not null)
            {
                // A long counter is not one plank over and over: a tap stands at one place along it, and mugs at others.
                name = name == "tavern_counter" ? (cell.X % 4) switch { 0 => "tavern_counter_tap", 1 or 3 => "tavern_counter", _ => "tavern_counter_mugs" } : name;
                name = name == "cactus" ? Cactus(map, cell) : name;
                name = name == "kelp" ? Kelp(cell) : name;
                // The lunar dial shows tonight's moon.
                name = name == "moon_dial" ? "moon_dial_" + (int)moon : name;
                // A boat on water rides it, and one drawn up on the sand lies still but for its pennant.
                name = name == "boat" && map.GroundAt(cell) == Ground.Water ? "boat_afloat" : name;
                // A hat on a snowman or a scarecrow is part of how it looks, so that a change of hats draws it anew.
                if (found is { Kind: ObjectKind.Figure, Text: { } worn })
                {
                    name += "|hat_" + worn;
                }
                else if (found is { Kind: ObjectKind.Placed, Item: "scarecrow", Text: { } lent })
                {
                    name = (found.Look > 0 ? $"scarecrow_bare_look{found.Look}" : "scarecrow_bare") + "|hat_" + lent;
                }

                name += found is { Kind: ObjectKind.Placed, Dye: { } dyed } ? "|dye:" + dyed : "";
                name += found.Kind == ObjectKind.Forage && map.GroundAt(cell) == Ground.Water ? "|afloat" : "";
                // The vane and the pinwheel turn with the day's wind, and hold still in a calm.
                name += found is { Kind: ObjectKind.Placed, Item: "weathervane" or "whale_vane" or "pinwheel" or "windcatcher" } && shownWind != Wind.Calm ? shownWind == Wind.Gale ? "|gale" : "|breezy" : "";
                // A machine part way through its work is drawn at it, and stands still again once what it made is ready.
                name += found is { Kind: ObjectKind.Placed, Making: not null, Age: > 0 } && workshops.Contains(found.Item) ? "|working" : "";
                if (Overhangs(map, cell, found, name))
                {
                    // Each hangs to its own depth and a little to one side, and some are turned about, unevenly, so that the edge is ragged rather than ruled. Beside a way out over the edge a crown hangs back from the road, which would otherwise run on under leaves behind whatever blocks it.
                    float aside = map.Warps.Any(warp => warp.From.Y == 0 && warp.From.X == cell.X + 1) ? -16 : map.Warps.Any(warp => warp.From.Y == 0 && warp.From.X == cell.X - 1) ? 16 : 0;
                    wanted[index] = (name + (Roll(cell, 1) % 3 == 0 ? "|canopy|turned" : "|canopy"), new Vector2((cell.X * 16) + 8 + (aside == 0 ? (Roll(cell, 5) % 7) - 3 : aside), ((cell.Y + 1) * 16) + 4 + (Roll(cell, 2) % 8)));
                    continue;
                }

                // A picture is drawn about the middle of the tiles its foot takes. A ship at its slip is moored about the line between the first tile and the next.
                float middle = (cell.X * 16) + (found.Width * 8) + (found.Kind == ObjectKind.Scenery && found.Item.StartsWith("ship_", StringComparison.Ordinal) && catalog.Islands.Any(island => found.Item == "ship_" + island.Hull) ? 8 : 0);

                // Kelp roots off the middle of its tile as far as its picture leaves room, so that its stands do not line up in rows.
                if (name.StartsWith("kelp", StringComparison.Ordinal))
                {
                    int slack = (16 - (int)art.Region(name).Size.X) / 2;
                    middle += Math.Clamp((((cell.X * 11) + (cell.Y * 5)) % 7) - 3, -slack, slack);
                }

                // A piece whose picture spreads past its tile is pushed in so that none of it pokes through a side wall.
                if (map.Id.IsRoom && art.Has(found.Item) && art.Region(found.Item).Size.X is > 16 and var wide)
                {
                    middle = Math.Clamp(middle, 16 + (wide / 2), ((map.Width - 1) * 16) - (wide / 2));
                }

                Vector2 footing = new(middle, ((cell.Y + 1) * 16) + Sunk(map, cell, found, name));

                if (found.Kind == ObjectKind.Scenery && !map.IsIndoors)
                {
                    bool wet = map.GroundAt(cell) == Ground.Water;

                    // Stone in the sea is wet and awash, not the dry boulder of a field.
                    name = wet && found.Item == "rock" ? "sea_rock" : name;

                    // What walls a place in stands off the middle of its tile, so that a thicket or a reef shows no ruled rows.
                    if (found.Item is "rock" or "bush" or "stump" or "reeds")
                    {
                        footing += new Vector2((Roll(cell, 8) % (wet ? 15 : 7)) - (wet ? 7 : 3), (Roll(cell, 9) % (wet ? 13 : 5)) - (wet ? 9 : 3));
                    }
                }
                else if ((map.Id.IsMine || map.Id == "seacave") && found.Kind is ObjectKind.Rock or ObjectKind.Ore)
                {
                    // Stone underground lies as it fell, not in the rows of the tiles.
                    footing += new Vector2((Roll(cell, 8) % 7) - 3, (Roll(cell, 9) % 7) - 4);
                }

                // A picture on a wall is its frame alone, hung up where it can be seen.
                if (found.Kind == ObjectKind.Placed && map.HangsAt(cell) && art.Has(name + "_wall"))
                {
                    name += "_wall";
                    footing.Y -= 4;
                }

                if (map.GroundAt(cell) == Ground.Water && (found.Kind == ObjectKind.Forage || catalog.Pots.Contains(found.Item)))
                {
                    footing = Waterborne(footing, new Vector2(0, -3), new Vector2(8, 4)).Round();
                }

                wanted[index] = (name, footing);
            }
        }

        // A crop taller than its tile stands on it as an object, under a negative key of its own; it sorts from the middle of its tile so that a farmer in the tile is drawn in front of it.
        foreach ((int index, SoilState soil) in map.Soil)
        {
            if (soil.CropSprite(catalog) is { } crop && art.Region(crop).Size.Y > 16 && window.HasPoint(new Vector2I(index % map.Width, index / map.Width)))
            {
                Cell cell = map.CellAt(index);
                wanted[~index] = (crop, new Vector2((cell.X * 16) + 8, (cell.Y + 1) * 16));
            }
        }

        // Snow coming or going changes how everything out of doors looks, though nothing on the map has changed.
        bool recapped = capped != map.Snowbound(season, watching);
        capped = map.Snowbound(season, watching);

        foreach (int index in objects.Keys.Where(index => recapped || !wanted.TryGetValue(index, out (string Sprite, Vector2 Feet) now) || now.Sprite != objects[index].Sprite).ToList())
        {
            objects[index].Node.QueueFree();
            objects.Remove(index);
            floating.Remove(index);
            tufts.Remove(index);

            // What was drawn over a sitter was made for the seat that has gone, and is made anew for what stands there now.
            if (fronts.Remove(index, out Sprite2D? front))
            {
                front.QueueFree();
            }
        }

        foreach ((int index, (string name, Vector2 feet)) in wanted)
        {
            if (!objects.ContainsKey(index))
            {
                string[] parts = name.Split('|');
                string picture = index >= 0 ? Drawn(name, map.CellAt(index)) : parts[0];
                Sprite2D node = Standing(Capped(picture), feet);
                objects[index] = (name, node);

                if (parts.Length > 1 && parts[1] == "canopy")
                {
                    Crown(node, parts[0], picture);
                    node.FlipH = parts.Length > 2;
                }

                if (index >= 0 && !map.IsIndoors && map.Objects[index] is { Kind: ObjectKind.Scenery } wall && (wall.IsTree || wall.Item is "bush" or "stump"))
                {
                    node.SelfModulate = Thicket(map.CellAt(index));
                }

                if (index < 0)
                {
                    node.Position -= new Vector2(0, 5);
                    node.Offset += new Vector2(0, 5);
                }

                if (parts.Length > 1 && parts[1] == "afloat")
                {
                    Sprite2D ring = new() { Texture = art.Get("float_ring") };
                    node.AddChild(ring);
                    floating[index] = node;
                }

                // A ring lies flat over its tile and all about it, so it sorts from its far edge and whoever dances in it is drawn over it.
                if (parts[0] == "fairy_ring")
                {
                    node.Position -= new Vector2(0, 29);
                    node.Offset = new Vector2(node.Offset.X, 0);
                }

                // A pool is sunk in the sand, so it sorts from its far edge and whoever stands over it is drawn over it.
                if (parts[0].StartsWith("tidepool_", StringComparison.Ordinal))
                {
                    node.Position -= new Vector2(0, 13);
                    node.Offset = new Vector2(node.Offset.X, 0);
                }

                if (parts[0].StartsWith("tall_grass", StringComparison.Ordinal))
                {
                    // Every other tuft is turned about, so that a meadow is not one tuft over and over.
                    Cell at = map.CellAt(index);
                    node.FlipH = ((at.X * 5) + (at.Y * 3)) % 2 == 1;
                    // Nor do they stand in ruled rows, though none reaches past its tile.
                    node.Position -= new Vector2(0, ((at.X * 11) + (at.Y * 5)) % 2);
                    tufts.Add(index);
                }

                // Half of what lies to be picked up is turned about, so that a patch of it is not one picture over and over.
                if (index >= 0 && map.Objects[index].Kind == ObjectKind.Forage)
                {
                    node.FlipH = Roll(map.CellAt(index), 7) % 2 == 1;
                }

                Lean(node, parts[0], index < 0);
                ambience.Canopy(node, parts[0], season);

                if (parts.Length > 1 && parts[1].StartsWith("dye:", StringComparison.Ordinal))
                {
                    // A vase takes the dye itself and not the flowers standing in it.
                    if (catalog.Vases.ContainsKey(parts[0]))
                    {
                        node.SelfModulate = Dyed(parts[1]["dye:".Length..]) ?? Colors.White;
                    }
                    else
                    {
                        node.Modulate = Dyed(parts[1]["dye:".Length..]) ?? Colors.White;
                    }

                    // What is painted has a pale copy to take the dye.
                    if (art.Has(parts[0] + "_plain"))
                    {
                        node.Texture = art.Get(Capped(parts[0] + "_plain"));
                    }
                }
                else if (parts.Length > 1 && parts[1] is not ("canopy" or "afloat" or "working" or "breezy" or "gale"))
                {
                    // A scarecrow's head sits lower in its picture than a snowman's.
                    node.AddChild(new Sprite2D { Texture = art.Sheet, RegionEnabled = true, RegionRect = new Rect2(art.Region(parts[1]).Position, new Vector2(16, 20)), Centered = false, Offset = node.Offset + new Vector2(0, parts[0].StartsWith("scarecrow_bare", StringComparison.Ordinal) ? -3 : -8) });
                }

                // Another look of a lamp shines as the lamp does.
                string lit = name.Split("_look")[0];

                if (lit.IsHomeLight || lit is "torch" or "tiki_torch" or "coral_lamp" or "wisp_lantern" or "firefly_jar" or "campfire" or "fireplace" or "supper_candelabra" or "lantern_post" or "lamp_post" or "floor_lamp" or "brass_lamp" or "waystone" or "jack_o_lantern" or "brazier" or "star_lamp" or "ice_lantern" or "stone_lantern" or "harbor_lamp" or "string_lights" or "lantern_line" or "star_lantern" or "jelly_lamp" or "sea_glass_lamp" or "jelly_lantern" or "prism_lamp" or "lava_lamp" or "tavern_table" or "fumarole" or "item_star_shard" or "aether_brazier" or "gear_lamp" or "aether_lamp")
                {
                    // A fallen shard only glimmers.
                    bool fire = lit is "campfire" or "fireplace" or "torch" or "tiki_torch" or "brazier" or "forge_brazier";
                    bool warm = fire || lit.IsHomeLight || lit is "coral_lamp" or "firefly_jar" or "lantern_post" or "lamp_post" or "floor_lamp" or "brass_lamp" or "stone_lantern" or "harbor_lamp" or "supper_candelabra" or "string_lights" or "lantern_line" or "jack_o_lantern" or "tavern_table" or "gear_lamp";
                    // What burns aether shines blue.
                    bool aether = lit is "aether_brazier" or "aether_lamp" or "wisp_lantern";
                    PointLight2D lamp = new() { Texture = glow, TextureScale = lit == "item_star_shard" ? 0.35f : lit == "tavern_table" ? 0.6f : lit == "campfire" ? 1.3f : 1, Color = aether ? new Color(0.62f, 0.86f, 1) : fire ? new Color(1, 0.72f, 0.4f) : Shaded(name) ?? (warm ? new Color(1, 0.88f, 0.6f) : lit == "lava_lamp" ? Waxen(name) : Colors.White), Position = new Vector2(0, -10), Energy = 0 };
                    node.AddChild(lamp);
                    lamps.Add(lamp);

                    if (lit == "aether_lamp")
                    {
                        aetherLamps.Add(node);
                    }
                }

                // A passing sight moves in every one of its shapes; other things only in their first.
                if (Stirring(parts[0] is "fairy_ring" or "giant_clam" ? picture : parts[0], parts.Length > 1 ? parts[1] : "") is { } motion)
                {
                    stirring.Add((node, [.. motion.Frames.Select(frame => art.Get(Capped(frame)))], motion.Pace));
                }
            }
        }

        shadows.Uproot();

        foreach ((int index, (string name, Vector2 feet)) in wanted)
        {
            if (map.IsIndoors || name.EndsWith("|afloat", StringComparison.Ordinal))
            {
                continue;
            }

            if (index >= 0 && map.Objects[index].Kind == ObjectKind.Forage)
            {
                shadows.Rest(feet);
            }
            else
            {
                int bar = name.IndexOf('|', StringComparison.Ordinal);
                shadows.Plant(bar < 0 ? name : name[..bar], feet);
            }
        }

        Survey();
    }


    private void Rebuild(MapState map, Season season, Wind wind)
    {
        shownWind = wind;
        // Where no snow lies in winter, and under a roof, what is in leaf stays green.
        foliage = map.Snowbound(season, watching) ? Season.Winter : season == Season.Winter || map.IsIndoors || map.Id == "skyholm" ? Season.Summer : season;
        // It is always spring above the clouds.
        if (ground.Show(map, map.Id == "skyholm" ? Season.Spring : season, (shownDecor.Floor, shownDecor.Wall)))
        {
            lava.Show(map);
        }

        Unfurnish();

        foreach (Furnishing piece in map.Furnishings())
        {
            if (piece.Sprite == "decor_window")
            {
                Sprite2D view = new() { Centered = false, Position = new Vector2(piece.Cell.X * 16, (piece.Cell.Y * 16) + ground.Hung(piece.Sprite)), Visible = false };
                ground.AddChild(view);
                roomNodes.Add(view);
                views.Add((view, piece.Cell.X));

                Rect2 region = art.Region("decor_beam");
                float fits = Math.Min(region.Size.X, ((map.Width - 1) * 16) - ((piece.Cell.X * 16) - 2));

                if (fits <= 0)
                {
                    continue;
                }

                Sprite2D beam = new() { Texture = new AtlasTexture { Atlas = art.Sheet, Region = new Rect2(region.Position, fits, region.Size.Y), FilterClip = true }, Centered = false, Position = new Vector2((piece.Cell.X * 16) - 2, 32), Material = radiant, Visible = false };
                ground.AddChild(beam);
                roomNodes.Add(beam);
                beams.Add(beam);
            }
            else if (piece.Sprite == "decor_sconce")
            {
                PointLight2D lamp = new() { Texture = glow, TextureScale = 0.8f, Position = new Vector2((piece.Cell.X * 16) + 8, (piece.Cell.Y * 16) + 5), Energy = 0 };
                ground.AddChild(lamp);
                roomNodes.Add(lamp);
                lamps.Add(lamp);
                // The flame burns over the one painted on the wall.
                Sprite2D flame = new() { Texture = art.Get(piece.Sprite), Centered = false, Position = new Vector2(piece.Cell.X * 16, piece.Cell.Y * 16) };
                ground.AddChild(flame);
                roomNodes.Add(flame);
                stirring.Add((flame, [art.Get(piece.Sprite), art.Get(piece.Sprite + "_1"), art.Get(piece.Sprite), art.Get(piece.Sprite + "_2")], 7));
            }
        }

        Lay(map, season);

        // A building someone stands behind stays seen through while it is drawn anew.
        Dictionary<string, float> faded = buildings.ToDictionary(shown => shown.Key, shown => shown.Value.Modulate.A);

        foreach (Sprite2D node in buildings.Values.Concat(fences))
        {
            node.QueueFree();
        }

        buildings.Clear();
        fences.Clear();
        windows.Clear();
        households.Clear();

        foreach (BuildingState building in map.Buildings)
        {
            if (building.Sprite == "site")
            {
                Fence(building);
                continue;
            }

            Vector2 foot = new((building.X + (building.Width / 2f)) * 16, (building.Y + building.Height) * 16);
            // The farmers' own home stands in the paint they chose for it.
            string painted = $"{building.Sprite}_paint{shownDecor.Paint}";
            string shown = building.Id == "bathhouse" && shownUnkept ? "bathhouse_shut" : building.Sprite;
            buildings[building.Id] = Standing(Capped(building.Id == "home" && art.Has(painted) ? painted : shown), foot);
            buildings[building.Id].Modulate = buildings[building.Id].Modulate with { A = faded.GetValueOrDefault(building.Id, 1) };

            if (Stirring(building.Sprite, "") is { } turning)
            {
                stirring.Add((buildings[building.Id], [.. turning.Frames.Select(frame => art.Get(Capped(frame)))], turning.Pace));
            }

            Overshadow(building);

            if (Panes(building.Sprite) is { } panes)
            {
                Sprite2D pane = new() { Texture = panes, Centered = false, Offset = buildings[building.Id].Offset, Material = unshaded, Visible = false };
                buildings[building.Id].AddChild(pane);
                windows.Add(pane);

                if (building.Id.StartsWith("house_", StringComparison.Ordinal))
                {
                    households[pane] = building.Id["house_".Length..];
                }
            }

            Dress(buildings[building.Id], building);

            if (building.Id == "lighthouse")
            {
                // The lamp room is near the top, and its light carries a long way.
                beacon = new PointLight2D { Texture = glow, TextureScale = 3.4f, Color = new Color(1, 0.9f, 0.55f), Position = new Vector2(0, 14 - (building.Height * 16)), Energy = 0 };
                buildings[building.Id].AddChild(beacon);
            }
        }

        hinterlandStale = true;
        Moor(map);
    }

    // A started construction is fenced round its whole area, with its sign standing in the middle of the front.
    private void Fence(BuildingState site)
    {
        if (site.Width * site.Height <= 1)
        {
            return;
        }

        Footprint area = new(site.X, site.Y, site.Width, site.Height);

        bool Edge(int x, int y)
            => area.Contains(new Cell(x, y)) && (x == area.X || y == area.Y || x == area.X + area.Width - 1 || y == area.Y + area.Height - 1);

        foreach (Cell cell in area.Cells.Where(cell => Edge(cell.X, cell.Y) && cell != area.Sign))
        {
            int mask = (Edge(cell.X, cell.Y - 1) ? 1 : 0) | (Edge(cell.X + 1, cell.Y) ? 2 : 0) | (Edge(cell.X, cell.Y + 1) ? 4 : 0) | (Edge(cell.X - 1, cell.Y) ? 8 : 0);
            fences.Add(Standing(Capped("fence_" + mask), new Vector2((cell.X + 0.5f) * 16, (cell.Y + 1) * 16)));
        }
    }

    // A house with walls and a door has the season set out beside it, and a wreath on it in winter. Each household keeps to its own way of doing it.
    private void Dress(Sprite2D house, BuildingState building)
    {
        if (!(building.Id == "home" || building.Id.StartsWith("house_", StringComparison.Ordinal)) || building.Sprite.EndsWith("_0", StringComparison.Ordinal))
        {
            return;
        }

        bool winter = shownSeason == Season.Winter;
        int way = building.Id.Sum(letter => letter) % 2;
        string picture = winter ? $"door_wreath_{way}" : $"step_{shownSeason.ToString().ToLowerInvariant()}_{way}";
        // The great houses have wider doors, so what stands beside them stands further out.
        float across = winter ? 0 : building.Width > 5 ? 22 : 17;
        float lift = winter ? 12 : 0;
        Vector2 size = art.Region(picture).Size;
        float door = (((building.Door.X + 0.5f) - (building.X + (building.Width / 2f))) * 16) + across;
        house.AddChild(new Sprite2D { Texture = art.Get(picture), Centered = false, Position = new Vector2(door - (size.X / 2), 3 - size.Y - lift) });
    }

    // The airship lies at her mast, above everything that walks beneath her.
    private void Moor(MapState map)
    {
        float seen = airship is { } old && IsInstanceValid(old) ? old.Modulate.A : 1;
        airship?.QueueFree();
        airshipShadow?.QueueFree();
        airship = null;
        airshipShadow = null;

        if (map.Buildings.FirstOrDefault(building => building.Id == "work_airship") is not { } mast)
        {
            return;
        }

        float middle = (mast.X + (mast.Width / 2f)) * 16;
        airshipShadow = new Sprite2D { Texture = art.Get("airship_shadow"), Position = new Vector2(middle, (mast.Y + mast.Height + 1) * 16), Modulate = Colors.White with { A = 0.6f } };
        water.AddChild(airshipShadow);
        airship = new Sprite2D { Texture = art.Get("airship"), Position = new Vector2(middle, ((mast.Y + mast.Height) * 16) - art.Region(mast.Sprite).Size.Y - 14), ZIndex = 5, Modulate = Colors.White with { A = seen } };
        sorted.AddChild(airship);
    }

    // She rides the air a little, her screws turning, and thins so that whoever walks behind her can be seen.
    private void Hover(GameState state, PlayerState self, float delta)
    {
        if (airship is null || airshipShadow is null)
        {
            return;
        }

        airship.Texture = art.Get(((int)(clock * 8) % 4) is int frame and > 0 ? "airship_" + frame : "airship");
        // On the morning she comes home she is seen sliding in from the west, bow first, to her mast.
        if (state.World.Total("airship_day") == state.World.Day && state.Phase == DayPhase.Morning && arrivedDay != state.World.Day)
        {
            arrivedDay = state.World.Day;
            inbound = 1;
        }

        inbound = Mathf.MoveToward(inbound, 0, delta / 8);
        float away = inbound * inbound;
        airship.Offset = new Vector2(MathF.Round(away * -320), MathF.Round((MathF.Sin((float)clock * 1.1f) * 3) - (away * 48)));
        airshipShadow.Offset = new Vector2(airship.Offset.X, 0);
        Vector2 size = art.Region("airship").Size;
        bool hidden = MathF.Abs((self.X * 16) - airship.Position.X - airship.Offset.X) < size.X / 2 && MathF.Abs((self.Y * 16) - 8 - airship.Position.Y - airship.Offset.Y) < size.Y / 2;
        Fade(airship, hidden ? 0.5f : 1, delta);
    }

    // The panes of a house are found on its finished picture by the colors the painter gave the glass, so that every house can light up at dusk without a second sprite for each.
    private Texture2D? Panes(string sprite)
    {
        if (paneTextures.TryGetValue(sprite, out Texture2D? known))
        {
            return known;
        }

        Texture2D? made = null;

        if ((sprite.StartsWith("house_", StringComparison.Ordinal) || sprite is "tavern" or "workshop" or "town_hall" or "town_library" or "market_hall" or "school" or "clinic" or "bakery" or "baths" or "harbour" or "watchtower" or "bathhouse") && (sheetImage ??= art.Sheet.GetImage()) is { } sheet)
        {
            // The picture's bytes are read in one go, since asking the engine for one pixel at a time is slow across a whole village.
            using Image cut = sheet.GetRegion(new Rect2I((Vector2I)art.Region(sprite).Position, (Vector2I)art.Region(sprite).Size));
            cut.Convert(Image.Format.Rgba8);
            byte[] pixels = cut.GetData();
            byte[] mask = new byte[pixels.Length];
            int wide = cut.GetWidth();
            int high = cut.GetHeight();
            bool any = false;
            bool Glazed(int at) => glass.Contains((uint)((pixels[at] << 24) | (pixels[at + 1] << 16) | (pixels[at + 2] << 8) | pixels[at + 3]));
            void Glow(int at, byte red, byte green, byte blue, byte alpha) => (mask[at], mask[at + 1], mask[at + 2], mask[at + 3]) = (red, green, blue, alpha);

            for (int at = 0; at < pixels.Length; at += 4)
            {
                if (!Glazed(at))
                {
                    continue;
                }

                any = true;

                if (pixels[at + 1] > 204)
                {
                    Glow(at, 255, 242, 178, 255);
                }
                else if (pixels[at + 1] < 115)
                {
                    Glow(at, 244, 168, 76, 255);
                }
                else
                {
                    Glow(at, 255, 214, 112, 255);
                }
            }

            // The frame next to the glass catches a faint halo.
            for (int y = 0; y < high; y++)
            {
                for (int x = 0; x < wide; x++)
                {
                    int at = ((y * wide) + x) * 4;

                    if (mask[at + 3] > 0 || pixels[at + 3] < 230)
                    {
                        continue;
                    }

                    if ((x > 0 && Glazed(at - 4)) || (x < wide - 1 && Glazed(at + 4)) || (y > 0 && Glazed(at - (wide * 4))) || (y < high - 1 && Glazed(at + (wide * 4))))
                    {
                        Glow(at, 255, 204, 102, 76);
                    }
                }
            }

            if (any)
            {
                using Image drawn = Image.CreateFromData(wide, high, false, Image.Format.Rgba8, mask);
                made = ImageTexture.CreateFromImage(drawn);
            }
        }

        paneTextures[sprite] = made;
        return made;
    }

    // Trees, bushes, reeds, kelp and tall crops sway in the breeze, the willow and the corn most and the conifers least.
    private void Lean(Sprite2D node, string sprite, bool crop)
    {
        float height = art.Region(sprite).Size.Y;

        if (crop)
        {
            breeze.Add(node, height, 0.9f);
        }
        else if (sprite.StartsWith("tree_", StringComparison.Ordinal))
        {
            breeze.Add(node, height, sprite switch { "tree_willow" or "tree_willow_fall" or "tree_willow_snow" => 1.8f, "tree_pine" or "tree_fir" or "tree_fir_snow" or "tree_snow" => 0.8f, _ => 1.2f });
        }
        else if (sprite.StartsWith("bush", StringComparison.Ordinal))
        {
            breeze.Add(node, height, 0.7f);
        }
        else if (sprite.StartsWith("tall_grass", StringComparison.Ordinal))
        {
            breeze.Add(node, height, 1.4f);
        }
        else if (sprite.StartsWith("reeds", StringComparison.Ordinal) || sprite.StartsWith("kelp", StringComparison.Ordinal) || sprite == "banana_plant")
        {
            breeze.Add(node, height, 1.1f);
        }
    }

    private Color? Dyed(string? dye)
        => dye is not null && catalog.Dyes.FirstOrDefault(known => known.Id == dye) is { } found ? Color.FromHtml(found.Color) : null;

    // A lava lamp throws the color of its wax.
    private Color? Shaded(string name)
        => name.StartsWith("floor_lamp_look1", StringComparison.Ordinal) ? new Color(1, 0.72f, 0.8f)
            : name.StartsWith("floor_lamp_look2", StringComparison.Ordinal) ? new Color(0.7f, 1, 0.88f)
            : null;

    private Color Waxen(string name)
        => name.StartsWith("lava_lamp_look1", StringComparison.Ordinal) ? new Color(0.66f, 1, 0.6f)
            : name.StartsWith("lava_lamp_look2", StringComparison.Ordinal) ? new Color(0.6f, 0.8f, 1)
            : new Color(1, 0.74f, 0.48f);

    // The pictures a thing runs through, and how many of them a second.
    private (string[] Frames, float Pace)? Stirring(string name, string state)
        => name switch
        {
            _ when state == "working" || name is "cauldron_brewing" => (Turns(name), 4),
            _ when name.StartsWith("tidepool_", StringComparison.Ordinal) => ([name, name + "_1"], 1.6f),
            // A breeze swings the vane round now and then; a gale spins it.
            "weathervane" or "whale_vane" when state == "breezy" => ([name, name, name, name, name, name + "_1", name, name, name + "_1", name + "_2", name + "_2", name + "_1"], 2),
            "weathervane" or "whale_vane" when state == "gale" => ([name, name + "_1", name + "_2", name + "_1"], 8),
            _ when state is "breezy" or "gale" && name.StartsWith("pinwheel", StringComparison.Ordinal) => ([name, name + "_1", name + "_2"], state == "gale" ? 18 : 6),
            "windcatcher" when state is "breezy" or "gale" => ([name, name + "_1", name + "_2"], state == "gale" ? 14 : 5),
            _ when name.StartsWith("lava_lamp", StringComparison.Ordinal) => ([name, name + "_1", name + "_2", name + "_1"], 1.2f),
            "lantern_line" or "lantern_post" => (Swings(name), 2),
            _ when name.StartsWith("lamp_post", StringComparison.Ordinal) => (Swings(name), 3),
            _ when name.StartsWith("gear_lamp", StringComparison.Ordinal) => (Swings(name), 3),
            _ when name.StartsWith("steam_fountain", StringComparison.Ordinal) => ([name, name + "_1", name + "_2"], 5),
            _ when name.StartsWith("brass_orrery", StringComparison.Ordinal) => ([name, name + "_1", name + "_2", name + "_3"], 2),
            _ when name.StartsWith("cloud_globe", StringComparison.Ordinal) => ([name, name + "_1", name + "_2", name + "_3"], 3),
            "storm_bell" => ([name, name, name, name, name, name + "_1", name, name + "_2"], 3),
            "lift_balloon" => (Swings(name), 2),
            _ when name.StartsWith("windsock", StringComparison.Ordinal) => ([name, name + "_1", name + "_2", name + "_3"], state == "gale" ? 12 : state == "breezy" ? 8 : 4),
            _ when name.StartsWith("balloon_bunch", StringComparison.Ordinal) => ([name, name + "_1", name + "_2", name + "_3"], 3),
            // It sits still, then turns its head and lifts its wings.
            _ when name.StartsWith("clockwork_bird", StringComparison.Ordinal) => ([name, name, name, name, name, name, name + "_1", name, name + "_2", name + "_1"], 3),
            "broken_automaton" => ([name, name, name, name, name, name, name, name, name, name + "_1", name, name + "_1"], 3),
            "aether_brazier" => ([name, name + "_1", name + "_2"], 6),
            "work_drill" or "work_foundry" or "work_pump" or "work_boiler" or "work_tower" or "work_lift" or "work_harbor" => ([name, name + "_1", name + "_2", name + "_3"], 6),
            "boat" => ([name, name + "_1", name + "_2", name + "_1"], 5),
            "boat_afloat" => ([name, name + "_1", name + "_2", name + "_3"], 2),
            "obstacle_skiff" => ([name, name + "_1", name, name + "_2"], 4),
            // Mostly bare: a sparrow drops in, looks about and is off again.
            "signpost" => ([name, name, name, name, name, name, name, name, name, name, name + "_3", name + "_1", name + "_1", name + "_2", name + "_1", name + "_1", name + "_2", name + "_3"], 3),
            // The bucket swings, and now and then a drop falls from it.
            "well" => ([name, name + "_1", name, name + "_2", name, name + "_1", name, name + "_2", name + "_3"], 2),
            // The papers lie still for the most part, and one lifts in the air now and then.
            "quest_board" => ([name, name, name, name, name, name, name, name + "_1", name, name, name, name, name, name + "_2"], 3),
            "bunting" => (Swings(name), 3),
            "string_lights" => ([name + "_1", name + "_2"], 2),
            "torch" or "tiki_torch" or "campfire" or "fireplace" or "brazier" => ([name, name + "_1", name + "_2"], 7),
            "wisp_lantern" => ([name, name + "_1", name, name + "_2"], 4),
            "firefly_jar" => ([name, name + "_1", name + "_2"], 2),
            "starfish_mobile" => (Swings(name), 1.5f),
            "furnace" => (Turns(name), 7),
            "fountain" => (Turns(name), 6),
            _ when name.StartsWith("banner", StringComparison.Ordinal) => (Turns(name), 2),
            _ when name.StartsWith("grandfather_clock", StringComparison.Ordinal) => (Turns(name), 2),
            "wind_chime" => (Turns(name), 1.5f),
            "dig_spot" => ([name, name + "_1"], 2),
            _ when name.StartsWith("rainbow_end", StringComparison.Ordinal) => ([name, name + "_1", name + "_2", name + "_3"], 6),
            _ when name.StartsWith("fairy_ring", StringComparison.Ordinal) => ([name, name + "_1", name + "_2", name + "_1"], 3),
            _ when name.StartsWith("giant_clam", StringComparison.Ordinal) => ([name, name, name, name, name, name + "_1", name + "_1"], 2),
            "tiki" => ([name, name, name, name, name + "_1"], 2),
            _ => null,
        };

    private string[] Swings(string name)
        => [name, name + "_1", name, name + "_2"];

    private string[] Turns(string name)
        => [name + "_work0", name + "_work1", name + "_work2"];

    // A tall tree on the southern edge stands below the map, so that only its crown shows: whole, it would hide the four rows above it, the animal yard among them. Each stands to its own depth, so that the crowns do not make a ruled hedge.
    private int Sunk(MapState map, Cell cell, MapObject found, string sprite)
        // A bed's picture reaches down over the tile below the one it is kept at.
        => found.Kind == ObjectKind.Bed ? 16
            : found.Kind == ObjectKind.Scenery && !map.IsIndoors && cell.Y == map.Height - 1 && art.Has(sprite) && art.Region(sprite).Size.Y >= 48 ? 38 + (Roll(cell, 4) % 11) : 0;

    // The picture of what stands on a tile, in its own look. Only the first four looks of a tree stand tall enough to hang as a crown over the northern edge.
    private string Drawn(string placed, Cell cell)
    {
        string[] parts = placed.Split('|');
        return Look(parts[0], cell, parts is [_, "canopy", ..] ? 3 : int.MaxValue);
    }

    // A wild tree, bush, stone, weed or stand of reeds is drawn in one of the looks of its picture (its name and _v1, _v2 and so on), picked by its tile, so that a wood or a meadow is never one picture over and over. All the looks of a thing are the same size, so everything else goes by the plain picture.
    private string Look(string sprite, Cell cell, int most = int.MaxValue)
    {
        if (!looks.TryGetValue(sprite, out int count))
        {
            count = 0;
            while (art.Has($"{sprite}_v{count + 1}"))
            {
                count++;
            }

            looks[sprite] = count;
        }

        return Roll(cell, 6) % (Math.Min(count, most) + 1) is int look and > 0 ? $"{sprite}_v{look}" : sprite;
    }

    // The woods that wall the land in lie in broad patches of light and shade, or a deep stand of them is one mosaic over and over.
    private Color Thicket(Cell cell)
    {
        float Patch(int salt, float wave)
        {
            float x = cell.X / wave;
            float y = cell.Y / wave;
            (int column, int row) = ((int)MathF.Floor(x), (int)MathF.Floor(y));
            float At(int across, int down) => (Roll(new Cell(across, down), salt) % 1000) / 999f;
            return float.Lerp(float.Lerp(At(column, row), At(column + 1, row), x - column), float.Lerp(At(column, row + 1), At(column + 1, row + 1), x - column), y - row);
        }

        float light = 0.74f + (0.34f * Patch(31, 6));
        float warm = 1 + (0.22f * (Patch(37, 9) - 0.5f));
        return new Color(light * warm, light, light / warm);
    }

    // A number fixed by the tile and the purpose it is drawn for, unrelated to its neighbours', so that what it varies shows no lattice.
    private int Roll(Cell cell, int salt)
    {
        int hash = (cell.X * 374761393) ^ (cell.Y * 668265263) ^ (salt * 1442695041);
        hash = (hash ^ (hash >>> 13)) * 1274126177;
        return (hash ^ (hash >>> 16)) & 0x7fffffff;
    }

    // A tree on the northern edge would show nothing but its trunk, a fence of bare posts, so only its crown is drawn, hanging over the edge as the forest beyond it would.
    private bool Overhangs(MapState map, Cell cell, MapObject found, string sprite)
        => found.Kind is ObjectKind.Scenery or ObjectKind.Tree && !map.IsIndoors && cell.Y <= (sprite == "tree_palm" || sprite.StartsWith("tree_willow", StringComparison.Ordinal) ? 2 : 1) && art.Has(sprite) && art.Region(sprite).Size.Y >= 48;

    private void Crown(Sprite2D node, string sprite, string picture)
    {
        Rect2 region = art.Region(picture);
        // The rows of each picture above its bare stem: a palm and a willow show theirs high up, a conifer almost to the ground.
        float keep = sprite switch { "tree_palm" or "tree_willow" or "tree_willow_fall" or "tree_willow_snow" => 36, "tree_pine" or "tree_fir" or "tree_fir_snow" or "tree_snow" => 68, _ => 54 };
        node.Texture = new AtlasTexture { Atlas = art.Sheet, Region = new Rect2(region.Position, region.Size.X, keep), FilterClip = true };
        node.Offset = new Vector2(-region.Size.X / 2, -keep + 3);
    }

    private string Seasonal(string tree, Season season)
        => (tree, season) switch
        {
            ("tree_oak", Season.Winter) => "tree_oak_winter",
            ("tree_pine", Season.Winter) => "tree_snow",
            ("tree_fir", Season.Winter) => "tree_fir_snow",
            ("tree_willow", Season.Winter) => "tree_willow_snow",
            ("tree_oak", Season.Fall) => "tree_oak_fall",
            ("tree_willow", Season.Fall) => "tree_willow_fall",
            _ => tree,
        };

    // Trees stay in leaf through the winter where no snow lies, and it is always spring above the clouds.
    private Season Leafed(MapState map, string area, MapObject found, Season season)
        => found.Kind is not (ObjectKind.Tree or ObjectKind.Scenery or ObjectKind.FruitTree) ? season
            : map.Id == "skyholm" ? Season.Spring
            : season == Season.Winter && !map.Snowbound(season, area) ? Season.Summer
            : season;

    private string? SpriteOf(MapObject found, Season season)
        => found.Kind switch
        {
            // The forest that walls a map in turns with the year as the trees within it do.
            ObjectKind.Tree or ObjectKind.Scenery when found.Item.StartsWith("tree_", StringComparison.Ordinal) => Seasonal(found.Item, season),
            ObjectKind.Bush => season is not Season.Winter && found.Yield != today ? "bush_berry" : "bush",
            ObjectKind.Forage => "item_" + found.Item,
            ObjectKind.Keepsake => "item_keepsake_" + found.Item,
            ObjectKind.RainbowEnd => found.Item.Length > 0 ? "rainbow_end_" + found.Item : "rainbow_end",
            ObjectKind.FairyRing => "fairy_ring",
            ObjectKind.TidePool => "tidepool_" + found.Item,
            ObjectKind.Figure => $"{found.Item}_{Math.Clamp(found.Health, 1, 3)}",
            ObjectKind.Fixture => "fixture_" + found.Item,
            ObjectKind.LadderDown or ObjectKind.DigSpot or ObjectKind.Trap => null,
            ObjectKind.Scenery when found.Item == "ship_berth" => null,
            ObjectKind.GiantCrop => found.Health > 0 ? "giant_" + found.Item : null,
            ObjectKind.FruitTree => found.Age < catalog.Fruits[found.Item].Days ? "fruit_sapling" : found.Fruit > 0 ? "tree_" + found.Item : found.Item == "tea" ? "bush_tea" : season switch { Season.Spring => "tree_fruit_spring", Season.Winter => "tree_fruit_winter", _ => "tree_fruit" },
            ObjectKind.Placed when found.Item.IsFlooring => null,
            ObjectKind.Placed when found.Look > 0 && art.Has($"{found.Item}_look{found.Look}") => $"{found.Item}_look{found.Look}",
            ObjectKind.Placed when found.Item == "cauldron" && found.Making is not null => "cauldron_brewing",
            ObjectKind.Placed when found.Item == "drying_rack" && found.Making is not null => "drying_rack_full",
            ObjectKind.Placed when found.Item == "aquarium" => "aquarium_tank",
            ObjectKind.Placed when found is { Item: "gem_nursery", Making: { } gem } => found.Age <= 0 ? $"gem_nursery_ready_{gem}" : $"gem_nursery_{gem}",
            _ => found.Item,
        };

    private string Kelp(Cell cell)
        => ((((cell.X * 73856093) ^ (cell.Y * 19349663)) & 0x7fffffff) / 7 % 6) is int shape and > 0 ? "kelp" + shape : "kelp";

    // Cacti come in three shapes, picked by the tile. Where they crowd together, as in the wall of a desert, only the one that outranks every cactus round it stands tall, so that they do not run together into a solid mat or into poles, and all along the top a tall one would be cut off.
    private string Cactus(MapState map, Cell cell)
    {
        bool tall = cell.Y > 0 && cell.X > 0 && cell.X < map.Width - 1;
        int rank = Roll(cell, 7);

        for (int y = -1; tall && y <= 1; y++)
        {
            for (int x = -1; tall && x <= 1; x++)
            {
                Cell near = new(cell.X + x, cell.Y + y);
                tall = near == cell || Roll(near, 7) < rank || (map.ObjectAt(near) ?? (map.Contains(near) ? ground.Backdrop.ThingAt(near) : null)) is not { Item: "cactus" };
            }
        }

        return tall ? "cactus" : Roll(cell, 10) % 2 == 0 ? "cactus_barrel" : "cactus_pear";
    }

    private string Snowed(string name)
        => name switch { "weed" => "weed_snow", "reeds" => "reeds_snow", "bush" or "bush_berry" => "bush_snow", "sapling" or "fruit_sapling" => name + "_snow", _ => name };

    // Snow lies on roofs and on whatever stands out of doors, where there is a picture of it lying.
    private string Capped(string picture)
        => capped && art.Has(picture + "_snowcap") ? picture + "_snowcap" : picture;

    private Sprite2D Standing(string name, Vector2 feet)
    {
        Rect2 region = art.Region(name);

        // Sorting is by the node's position, so the picture hangs upward from the feet.
        Sprite2D node = new() { Texture = art.Get(name), Centered = false, Position = feet - new Vector2(0, 3), Offset = new Vector2(-region.Size.X / 2, -region.Size.Y + 3) };
        sorted.AddChild(node);
        return node;
    }

    // A tuft of tall grass shakes as anyone, two legged or four, steps into it, and is heard by whoever it is that steps.
    private void Rustle(GameState state, MapState map, string playerId, Rect2 near)
    {
        if (tufts.Count == 0)
        {
            return;
        }

        foreach (PlayerState player in state.Players.Values)
        {
            if (player.Connected && player.Map == shownMap && !player.Flying && Wade(map, "p:" + player.Id, player.X, player.Y) && player.Id == playerId)
            {
                Sounded?.Invoke("rustle", 0);
            }
        }

        foreach (VillagerState villager in state.Villagers.Values)
        {
            if (villager.Arrived && villager.Map == shownMap && near.HasPoint(new Vector2(villager.X * 16, villager.Y * 16)))
            {
                Wade(map, "v:" + villager.Id, villager.X, villager.Y);
            }
        }

        foreach (AnimalState animal in state.Animals)
        {
            if (animal.Map == shownMap && near.HasPoint(new Vector2(animal.X * 16, animal.Y * 16)))
            {
                Wade(map, "a:" + animal.Id, animal.X, animal.Y);
            }
        }

        foreach (PetState pet in state.Pets)
        {
            if (pet.Map == shownMap && near.HasPoint(new Vector2(pet.X * 16, pet.Y * 16)))
            {
                Wade(map, "c:" + pet.Id, pet.X, pet.Y);
            }
        }

        foreach (EnemyState enemy in state.Enemies)
        {
            if (enemy.Map == shownMap && near.HasPoint(new Vector2(enemy.X * 16, enemy.Y * 16)))
            {
                Wade(map, "e:" + enemy.Id, enemy.X, enemy.Y);
            }
        }
    }

    private bool Wade(MapState map, string walker, float x, float y)
    {
        int index = map.Index(new Cell((int)MathF.Floor(x), (int)MathF.Floor(y)));
        bool entered = !wading.TryGetValue(walker, out int before) || before != index;
        wading[walker] = index;

        if (!entered || !tufts.Contains(index))
        {
            return false;
        }

        Cell cell = map.CellAt(index);
        return breeze.Shake(new Vector2((cell.X * 16) + 8, (cell.Y * 16) + 13));
    }

    // What floats rises and falls a pixel, no two of them quite together, inside its ring of water. A lid stands open a moment and drops again. The picture is put back whether or not the map was redrawn meanwhile.
    private void Lids(MapState map, float delta)
    {
        foreach (Cell cell in lids.Keys.ToList())
        {
            float left = lids[cell] - delta;
            lids[cell] = left;

            if (!objects.TryGetValue(map.Index(cell), out (string Sprite, Sprite2D Node) shown))
            {
                lids.Remove(cell);
                continue;
            }

            string[] parts = shown.Sprite.Split('|');
            // A dyed chest is drawn from its pale picture, open as well as shut.
            bool dyed = parts.Skip(1).Any(part => part.StartsWith("dye:", StringComparison.Ordinal)) && art.Has(parts[0] + "_plain");
            string open = parts[0] switch { "chest" => dyed ? "chest_open_plain" : "chest_open", _ => "" };

            if (open.Length == 0 || left <= 0)
            {
                lids.Remove(cell);
                shown.Node.Texture = art.Get(Capped(dyed ? parts[0] + "_plain" : parts[0]));
            }
            else
            {
                shown.Node.Texture = art.Get(open);
            }
        }
    }

    private void Bob()
    {
        foreach ((int index, Sprite2D node) in floating)
        {
            node.Offset = new Vector2(-8, -13 + ((int)((clock * 1.6f) + (index % 7 * 0.3f)) % 2));
        }
    }

    // The arms of a chair are drawn over whoever sits in it, and a rocking chair rocks under them.
    private void DrawSeats()
    {
        foreach (int index in fronts.Keys.Where(index => !sat.ContainsKey(index)).ToList())
        {
            fronts[index].QueueFree();
            fronts.Remove(index);

            if (objects.TryGetValue(index, out (string Sprite, Sprite2D Node) vacated))
            {
                vacated.Node.Rotation = 0;

                if (vacated.Sprite is "garden_swing" or "hammock")
                {
                    vacated.Node.Texture = art.Get(Capped(vacated.Sprite));

                    foreach (Node hanging in vacated.Node.GetChildren())
                    {
                        hanging.QueueFree();
                    }
                }
            }
        }

        foreach ((int index, (string item, float rock)) in sat)
        {
            if (!objects.TryGetValue(index, out (string Sprite, Sprite2D Node) chair))
            {
                continue;
            }

            if (item == "garden_swing")
            {
                DrawSwing(index, chair.Node, rock);
                continue;
            }

            if (item == "hammock")
            {
                DrawHammock(index, chair.Node, rock);
                continue;
            }

            float tilt = rock * 0.07f;
            chair.Node.Rotation = tilt;

            if (!art.Has(item + "_front"))
            {
                continue;
            }

            if (!fronts.TryGetValue(index, out Sprite2D? front))
            {
                front = Standing(Capped(item + "_front"), chair.Node.Position + new Vector2(0, 3));
                // It sorts just ahead of the sitter while hanging exactly where the chair does.
                front.Position += new Vector2(0, 2);
                front.Offset -= new Vector2(0, 2);
                fronts[index] = front;
            }

            bool dyed = chair.Sprite.Contains("|dye:", StringComparison.Ordinal);
            front.Texture = art.Get(dyed && art.Has(item + "_front_plain") ? item + "_front_plain" : item + "_front");
            front.Modulate = dyed ? chair.Node.Modulate : Colors.White;
            front.Rotation = tilt;
        }

        sat.Clear();
    }

    // The frame of a swing stands still while its seat and ropes swing under the beam, the ropes passing in front of whoever sits there.
    private void DrawSwing(int index, Sprite2D frame, float swing)
    {
        if (!fronts.TryGetValue(index, out Sprite2D? front))
        {
            frame.Texture = art.Get(Capped("garden_swing_frame"));
            frame.AddChild(Hung("garden_swing_seat", new Vector2(0, -swingBeam)));
            front = new Sprite2D { Position = frame.Position + new Vector2(0, 2) };
            front.AddChild(Hung("garden_swing_ropes", new Vector2(0, -swingBeam - 2)));
            sorted.AddChild(front);
            fronts[index] = front;
        }

        float angle = swing * swingArc;
        frame.GetChild<Sprite2D>(0).Rotation = angle;
        front.GetChild<Sprite2D>(0).Rotation = angle;
    }

    // The posts of a hammock stand still while its cloth sways between them, the near edge passing in front of whoever lies there.
    private void DrawHammock(int index, Sprite2D posts, float sway)
    {
        if (!fronts.TryGetValue(index, out Sprite2D? front))
        {
            posts.Texture = art.Get(Capped("hammock_posts"));
            posts.AddChild(new Sprite2D { Texture = art.Get("hammock_bed"), Centered = false, Offset = posts.Offset });
            front = new Sprite2D { Position = posts.Position + new Vector2(0, 2) };
            front.AddChild(new Sprite2D { Texture = art.Get("hammock_edge"), Centered = false, Offset = posts.Offset - new Vector2(0, 2) });
            sorted.AddChild(front);
            fronts[index] = front;
        }

        Vector2 aside = new(MathF.Round(sway * hammockSway), 0);
        posts.GetChild<Sprite2D>(0).Position = aside;
        front.GetChild<Sprite2D>(0).Position = aside;
    }

    // A picture that hangs from a point three pixels below its top edge, about which it turns.
    private Sprite2D Hung(string name, Vector2 pivot)
        => new() { Texture = art.Get(name), Centered = false, Position = pivot, Offset = new Vector2(-art.Region(name).Size.X / 2, -3) };

    private void DrawActors(GameState state, string playerId, float delta)
    {
        HashSet<string> seen = present;
        seen.Clear();
        PlayerState self = state.Players[playerId];
        spawned = 0;
        int connected = 0;

        foreach (PlayerState player in state.Players.Values)
        {
            connected += player.Connected ? 1 : 0;
        }

        beds.Clear();
        speakers.Clear();
        MapState ground = state.Maps[shownMap];

        // A neighbor's bed is theirs, so a farmer who turned in beside it is drawn in the other.
        foreach (VillagerState villager in state.Villagers.Values)
        {
            Cell at = new((int)villager.X, (int)villager.Y);

            if (villager.Map == shownMap && !villager.Moving && ground.ObjectAt(at)?.Kind == ObjectKind.Bed)
            {
                beds.Add(at);
            }
        }

        Weather falling = ground.Falling(state.World.Weather, watching);
        bool snowbound = ground.Snowbound(state.World.Season, watching);
        bool sunbaked = !ground.IsIndoors && !snowbound && state.World.Season == Season.Summer && falling == Weather.Sunny;
        int order = -1;

        foreach (PlayerState player in state.Players.Values)
        {
            order++;

            if (!player.Connected || player.Map != shownMap)
            {
                continue;
            }

            // The appearance is part of the name, so that a change of clothes makes the character anew.
            if (!playerKeys.TryGetValue(player.Id, out (Appearance Look, string Key) known) || known.Look != player.Appearance)
            {
                playerKeys[player.Id] = known = (player.Appearance, $"player:{player.Id}:{player.Appearance.Code}");
            }

            if (Actor(known.Key, player.Appearance, seen) is not { } actor)
            {
                continue;
            }

            string name = connected > 1 ? player.Name : "";
            string status = player.Activity == PlayerActivity.Sleeping ? "Zzz" : player.Activity == PlayerActivity.Sitting && player.Seat is { } bed && state.Maps[shownMap].ObjectAt(bed)?.Item == "hammock" ? "z z" : player.Activity == PlayerActivity.Soaking ? "Ahh..." : player.Activity == PlayerActivity.Downed ? "Help!" : "";
            Vector2 stands = new(player.X * 16, (player.Y * 16) + 2);
            float lift = 0;
            bool reclining = false;

            // A sitter is drawn on their seat, just in front of its back.
            if (player is { Activity: PlayerActivity.Sitting, Seat: { } on } && state.Maps[shownMap].ObjectAt(on) is { } seat)
            {
                stands = new Vector2((on.X * 16) + (seat.Width * 8), ((on.Y + 1) * 16) - 2);
                lift = seat.Item switch { "bench" => 3, "armchair" or "rocking_chair" => 4, "deck_chair" => 3, "log_stool" => 4, "garden_swing" => 6, "hammock" => 1, _ => 0 };
                float rock = seat.Item switch { "rocking_chair" => MathF.Sin(clock * 2.2f), "garden_swing" => MathF.Sin(clock * 2.4f), "hammock" => MathF.Sin(clock * 1.5f), _ => 0 };
                // A rocking chair barely shifts whoever is in it, where a swing carries them out on its ropes.
                stands.X += MathF.Round(seat.Item switch { "garden_swing" => -MathF.Sin(rock * swingArc) * swingRopes, "hammock" => rock * hammockSway, _ => rock });
                reclining = seat.Item == "hammock";
                sat[state.Maps[shownMap].Index(on)] = (seat.Item, rock);
            }

            // A sleeper is drawn in the bed they turned in at, each in one of their own while there are enough.
            bool tucked = false;

            if (player.Activity == PlayerActivity.Sleeping && BedBy(state.Maps[shownMap], player) is { } pillow)
            {
                stands = new Vector2((pillow.X * 16) + 8, ((pillow.Y + 2) * 16) - 2);
                tucked = true;
            }

            bool gesturing = gestures.TryGetValue(player.Id, out (string Kind, float Seconds) shown);

            // Moving or turning to a task ends a gesture, which would otherwise start up again once they stopped; walking off leaves an angel where it was made.
            if (gesturing && (player.Moving || player.Act != PlayerAct.None || player.Activity != PlayerActivity.Idle))
            {
                gestures.Remove(player.Id);
                gesturing = false;
            }

            bool dancing = gesturing && shown.Kind == "dance" && Free(player);
            Direction facing = player.Facing;

            if (dancing)
            {
                (facing, lift) = Step(player.Id.Length);
                Hum(player.Id, player.X, player.Y, delta);
            }

            stands = Ashore(player, stands, delta);

            if (player.Id == playerId)
            {
                speakers["you"] = actor;
            }

            actor.Pose(stands, facing, name, status, player.Id == playerId ? 1 : delta);
            actor.Badge(player.Role);
            // Under the sea every farmer wears the helmet, whatever hat they chose above.
            actor.Wear(shownMap == "reef" ? "diving_helmet" : player.Hat);
            actor.Dress(Dyed(player.Outfit));
            actor.Shelter(player.Held == "umbrella" && falling is Weather.Rain or Weather.Storm ? Dyed(player.Outfit) ?? new Color(umbrellas[order % umbrellas.Length]) : null);
            actor.Tint(actor.Smarting && (int)(clock * 12) % 2 == 0 ? new Color(1.6f, 0.7f, 0.7f) : Colors.White);
            ActorStatus posed = StatusOf(player, gesturing ? shown : null) with { Lift = lift, Reclining = reclining, Tucked = tucked };
            actor.Animate(dancing ? posed with { Gesture = "cheer", Held = null } : posed, player.Invulnerable, delta);
        }

        foreach (VillagerState villager in state.Villagers.Values)
        {
            if (!villager.Arrived || villager.Map != shownMap)
            {
                continue;
            }

            if (!residents.TryGetValue(villager.Id, out VillagerInfo? resident))
            {
                residents[villager.Id] = resident = catalog.Villager(villager.Id)!;
            }

            // Each attire is a picture of its own, worn by the weather where they are or the fight they are in.
            AttireKind attire = state.Attire(villager);

            if (Actor($"villager:{villager.Id}:{attire}", resident.Attires.Worn(attire, attire == AttireKind.Combat), seen) is not { } actor)
            {
                continue;
            }

            bool caught = falling is Weather.Rain or Weather.Storm;
            // A wreath somebody set on them today stays on, whatever the weather would have them wear.
            actor.Wear(villager.Crowned == state.World.Day ? villager.Wreath : snowbound ? resident.WinterHat : sunbaked ? resident.SummerHat : null);
            actor.Shelter(caught && resident.Umbrella is { } cloth ? new Color(cloth) : null);

            // Whoever speaks in the farmer's own talk is drawn with the screen's speech bubble, which carries their name, in place of their own.
            bool speaking = self.Conversation is { } talk && (talk.Villager == villager.Id || talk.Speaker == villager.Id);
            // Nobody's chatter competes with the lines of a scene being watched.
            string saying = speaking || self.Conversation is { Staged: true } ? "" : villager.Bubble;
            bool near = !speaking && MathF.Abs(villager.X - self.X) < 3 && MathF.Abs(villager.Y - self.Y) < 3;
            speakers[villager.Id] = actor;
            // A diner's order hangs where the name would, so the name waits for the meal to be over.
            DinerState? meal = Meal(state, villager.Id);
            bool seated = meal is not null;
            bool dining = meal is { Waiting: false };
            // Whoever stands close to somebody dancing joins in.
            bool joining = !seated && !villager.Moving && !Talking(state, villager.Id) && Dancing(state, villager.X, villager.Y);
            (Direction turned, float hop) = joining ? Step(villager.Id.Length) : (villager.Facing, 0);
            Vector2 stands = new(villager.X * 16, (villager.Y * 16) + 2);
            bool tucked = false;
            bool resting = false;

            // Someone whose tile is their own furniture is in it: asleep under the blanket, or on the chair and turned to the table.
            if (!villager.Moving && state.Maps.TryGetValue(shownMap, out MapState? room) && room.IsIndoors)
            {
                Cell at = new((int)villager.X, (int)villager.Y);

                if (room.ObjectAt(at) is { Kind: ObjectKind.Bed })
                {
                    tucked = true;
                    stands = new Vector2((at.X * 16) + 8, ((at.Y + 2) * 16) - 2);
                }
                else if (room.ObjectAt(at) is { Kind: ObjectKind.Scenery, Item: "chair" })
                {
                    resting = true;
                    turned = Direction.Right;
                    stands = new Vector2((at.X * 16) + 8, ((at.Y + 1) * 16) - 2);
                }
            }

            Chore? work = !villager.Moving && villager.Doing(state.Minutes) is { } doing ? chores.Find(doing.Activity) : null;

            // A line is cast over the water beside them, and where there is none the rod stays put away.
            if (work is { Activity: PlayerActivity.Casting })
            {
                if (Water(state, villager) is { } over)
                {
                    turned = over;
                }
                else
                {
                    work = null;
                }
            }

            actor.Pose(stands, turned, near && !seated && saying.Length == 0 ? resident.Name : "", saying, delta);

            if (tucked)
            {
                actor.Animate(new ActorStatus { Map = villager.Map, Activity = PlayerActivity.Sleeping, Tucked = true }, 0, delta);
                continue;
            }

            if (villager.Moving)
            {
                gestures.Remove(Cached("v:", villager.Id));
            }

            // A scene has them gesture, which is drawn the way a farmer's is; a dance has them step to the beat.
            if (gestures.TryGetValue(Cached("v:", villager.Id), out (string Kind, float Seconds) acted))
            {
                (Direction posed, float lifted) = acted.Kind == "dance" ? Step(villager.Id.Length) : (villager.Facing, 0);
                actor.Pose(new Vector2(villager.X * 16, (villager.Y * 16) + 2), posed, near && saying.Length == 0 ? resident.Name : "", saying, 0);
                actor.Animate(new ActorStatus { Map = villager.Map, Moving = villager.Moving, Gesture = acted.Kind == "dance" ? "cheer" : acted.Kind, Lift = lifted, Fidgets = false }, 0, delta);
                continue;
            }

            // Somebody who gestures beside them is answered in kind, a moment later.
            if (!seated && !villager.Moving && !Talking(state, villager.Id) && Answered(state, villager) is { } answer)
            {
                turned = answer.Toward;
                actor.Pose(new Vector2(villager.X * 16, (villager.Y * 16) + 2), turned, near && saying.Length == 0 ? resident.Name : "", saying, 0);
                actor.Animate(new ActorStatus { Map = villager.Map, Gesture = answer.Gesture }, 0, delta);
                continue;
            }

            // What is eaten or drunk in one's own chair is eaten sitting.
            bool feeding = resting && work is { Act: PlayerAct.Eating };
            ActorStatus status = new() { Moving = villager.Moving, Map = villager.Map, Seated = seated || resting, Dining = dining || feeding, Held = dining ? meal!.Dish : feeding ? work!.Held : null, Fidgets = !seated && !resting };
            bool free = !villager.Moving && !seated && villager.Following is null && saying.Length == 0 && !Talking(state, villager.Id);

            // The plan's words only decide how a villager passes the time on the spot; the host knows nothing of it. Nobody sweeps or waters with an umbrella in one hand.
            if (free && !resting && !(caught && resident.Umbrella is not null) && work is not null)
            {
                status = chores.Pose(status, work, villager.Id, clock);
            }

            actor.Animate(joining ? status with { Gesture = "cheer", Lift = hop, Fidgets = false, Held = null } : status, 0, delta);
        }

        if (state.Maps.TryGetValue(shownMap, out MapState? outpost))
        {
            foreach (VillagerInfo islander in catalog.Villagers)
            {
                if (islander.Island != shownMap || state.Villagers[islander.Id].Arrived || state.World.Total(Cached("outpost_", shownMap)) < islander.IslandLevel - 1)
                {
                    continue;
                }

                if (outpost.Places.TryGetValue("res" + (islander.IslandLevel - 1), out Cell spot) && Actor("islander:" + islander.Id + ":" + (state.IsCold(shownMap, shownMap) ? AttireKind.Cold : AttireKind.Warm), islander.Attires.Worn(state.IsCold(shownMap, shownMap) ? AttireKind.Cold : AttireKind.Warm, false), seen) is { } figure)
                {
                    bool close = MathF.Abs(spot.X + 0.5f - self.X) < 3 && MathF.Abs(spot.Y + 0.5f - self.Y) < 3;
                    figure.Pose(new Vector2((spot.X + 0.5f) * 16, ((spot.Y + 0.5f) * 16) + 2), Direction.Down, close ? islander.Name : "", "", delta);
                    figure.Animate(new ActorStatus { Map = shownMap, Fidgets = true }, 0, delta);
                }
            }
        }

        DrawChildren(state, self, seen, delta);
        DrawGuests(state, seen, delta);
        DrawTraders(state, self, seen, delta);

        foreach ((string id, (string kind, float seconds)) in gestures.Count > 0 ? gestures.ToList() : [])
        {
            if (seconds <= delta)
            {
                gestures.Remove(id);
            }
            else
            {
                gestures[id] = (kind, seconds - delta);
            }
        }

        if (actors.Count > seen.Count)
        {
            foreach (string gone in actors.Keys.Where(id => !present.Contains(id)).ToList())
            {
                actors[gone].QueueFree();
                actors.Remove(gone);
            }
        }
    }

    // Who hides at hide and seek is drawn from what they are behind rather than as a figure standing about.
    private void DrawHiders(GameState state, MapState map, float delta)
    {
        if (state.Seek.Hiders.Count == 0 && peeks.Areas.Count == 0)
        {
            return;
        }

        bool snowbound = map.Snowbound(state.World.Season, watching);
        bool sunbaked = !map.IsIndoors && !snowbound && state.World.Season == Season.Summer && map.Falling(state.World.Weather, watching) == Weather.Sunny;

        peeks.Step(sorted, state, shownMap,
            hider => hider.Building is { } building ? buildings.GetValueOrDefault(building)
                : objects.TryGetValue(map.Index(hider.Cover), out (string Sprite, Sprite2D Node) found) ? found.Node
                : null,
            villager =>
            {
                VillagerInfo info = catalog.Villager(villager)!;
                AttireKind attire = state.Attire(state.Villagers[villager]);
                Appearance look = info.Attires.Worn(attire, attire == AttireKind.Combat);
                // A wreath set on them stays on while they hide.
                VillagerState hiding = state.Villagers[villager];
                return (look, hiding.Crowned == state.World.Day ? hiding.Wreath : snowbound ? info.WinterHat : sunbaked ? info.SummerHat : null);
            },
            delta);
    }

    /// <summary>Gets where each neighbor hiding on the map shown can be seen, in pixels of the world, by villager.</summary>
    public IReadOnlyDictionary<string, Rect2> Peeking => peeks.Areas;

    // The side of them the water is on, when they stand at its edge.
    private Direction? Water(GameState state, VillagerState villager)
    {
        if (!state.Maps.TryGetValue(villager.Map, out MapState? map))
        {
            return null;
        }

        Cell at = new((int)villager.X, (int)villager.Y);

        foreach ((Direction side, int x, int y) in (ReadOnlySpan<(Direction, int, int)>)[(Direction.Down, 0, 1), (Direction.Left, -1, 0), (Direction.Right, 1, 0), (Direction.Up, 0, -1)])
        {
            if (map.GroundAt(new Cell(at.X + x, at.Y + y)) == Ground.Water)
            {
                return side;
            }
        }

        return null;
    }

    // Whether the window is of a home whose owner is in it and asleep.
    private bool Turned(GameState state, Sprite2D window)
        => households.TryGetValue(window, out string? owner) && state.Villagers.TryGetValue(owner, out VillagerState? villager)
            && villager.Map == "house_" + owner && villager.Asleep(state.Minutes);

    private Cell? BedBy(MapState map, PlayerState player)
    {
        Cell at = new((int)MathF.Floor(player.X), (int)MathF.Floor(player.Y));

        // Whoever turned in may have stood beside either tile of the bed, or at its foot or a corner of it.
        foreach ((int x, int y) in (ReadOnlySpan<(int, int)>)[(0, -2), (-1, 0), (1, 0), (-1, -1), (1, -1), (0, -1), (0, 0), (0, 1), (-1, -2), (1, -2)])
        {
            Cell cell = new(at.X + x, at.Y + y);

            if (map.ObjectAt(cell)?.Kind == ObjectKind.Bed && beds.Add(cell))
            {
                return cell;
            }
        }

        return null;
    }

    private DinerState? Meal(GameState state, string villager)
    {
        foreach (DinerState diner in state.Supper.Diners)
        {
            if (diner.Villager == villager)
            {
                return diner;
            }
        }

        return null;
    }

    private bool Talking(GameState state, string villager)
    {
        foreach (PlayerState player in state.Players.Values)
        {
            // Everyone in a scene has put their work down, not only the one it is about.
            if (player.Conversation is { } talk && (talk.Villager == villager || talk.Cast.Contains(villager)))
            {
                return true;
            }
        }

        foreach (MatchState match in state.Matches)
        {
            if (match.Neighbor == villager)
            {
                return true;
            }
        }

        return false;
    }

    // A wanderer stands beside their cart on the plaza in the attire the weather asks for.
    private void DrawTraders(GameState state, PlayerState self, HashSet<string> seen, float delta)
    {
        if (shownMap != "settlement" || !state.Maps.TryGetValue(shownMap, out MapState? plaza))
        {
            return;
        }

        foreach (BuildingState cart in plaza.Buildings.Where(building => building.Id == "visitor"))
        {
            if (catalog.Visitors.FirstOrDefault(known => "visitor_" + known.Id == cart.Sprite) is not { } visitor)
            {
                continue;
            }

            AttireKind kind = state.IsCold(shownMap, shownMap) ? AttireKind.Cold : AttireKind.Warm;
            Vector2 spot = new((cart.X + 3.5f) * 16, (cart.Y + 1.6f) * 16);

            if (Actor($"trader:{visitor.Id}:{kind}", visitor.Attires.Worn(kind, false), seen) is { } trader)
            {
                bool close = MathF.Abs(spot.X - (self.X * 16)) < 64 && MathF.Abs(spot.Y - (self.Y * 16)) < 64;
                trader.Pose(spot, Direction.Left, close ? visitor.Name : "", "", delta);
                trader.Animate(new ActorStatus { Map = shownMap, Fidgets = true }, 0, delta);
            }
        }
    }

    // Travellers at supper are no villagers, so they are drawn from their seats alone.
    private void DrawGuests(GameState state, HashSet<string> seen, float delta)
    {
        if (shownMap != "tavern_room" || !state.Maps.TryGetValue(shownMap, out MapState? room))
        {
            return;
        }

        foreach (DinerState diner in state.Supper.Diners.Where(diner => diner.Villager is null))
        {
            Cell seat = room.Places["seat_" + diner.Seat];
            if (Actor("diner:" + diner.Id, diner.Appearance, seen) is not { } actor)
            {
                continue;
            }

            actor.Pose(new Vector2((seat.X * 16) + 8, (seat.Y * 16) + 15.6f), diner.Seat % 2 == 0 ? Direction.Right : Direction.Left, "", diner.Waiting ? "" : "Lovely!", delta);
            actor.Animate(new ActorStatus { Seated = true, Dining = !diner.Waiting, Held = diner.Waiting ? null : diner.Dish }, 0, delta);
        }
    }

    // Over each diner: what they want, framed green when this farmer carries it.
    private void DrawOrders(GameState state, MapState map, PlayerState self)
    {
        HashSet<int> seen = [];

        foreach (DinerState diner in shownMap == "tavern_room" ? state.Supper.Diners : [])
        {
            seen.Add(diner.Id);

            if (!orders.TryGetValue(diner.Id, out (Node2D Node, Sprite2D Card, Sprite2D Dish) order))
            {
                Cell seat = map.Places["seat_" + diner.Seat];
                Node2D node = new() { Position = new Vector2((seat.X * 16) + 8, (seat.Y * 16) - 7), ZIndex = 22 };
                Sprite2D card = new() { Centered = false, Offset = new Vector2(-10, -24) };
                Sprite2D dish = new() { Position = new Vector2(0, -15) };
                node.AddChild(card);
                node.AddChild(dish);
                sorted.AddChild(node);
                orders[diner.Id] = order = (node, card, dish);
            }

            order.Card.Texture = art.Get(diner.Waiting && self.Inventory.CountOf(diner.Dish) > 0 ? "order_card_ready" : "order_card");
            order.Dish.Texture = art.Get(diner.Waiting ? "item_" + diner.Dish : "heart");
        }

        foreach (int gone in orders.Keys.Where(id => !seen.Contains(id)).ToList())
        {
            orders[gone].Node.QueueFree();
            orders.Remove(gone);
        }
    }

    // Babies lie in their cradles; older children stand about the home.
    private void DrawChildren(GameState state, PlayerState self, HashSet<string> seen, float delta)
    {
        HashSet<int> lying = [];

        foreach (ChildState child in state.World.Children.Where(_ => shownMap == "home"))
        {
            if (child.IsBaby(state.World.Day))
            {
                lying.Add(child.Id);

                if (!cradles.TryGetValue(child.Id, out Sprite2D? cradle))
                {
                    cradles[child.Id] = cradle = Standing("child_baby", Vector2.Zero);
                }

                cradle.Position = new Vector2(child.X * 16, (child.Y * 16) - 3);
                continue;
            }

            if (Actor("child:" + child.Id, child.Appearance, seen) is not { } actor)
            {
                continue;
            }

            float across = self.X - child.X;
            float down = self.Y - child.Y;
            bool near = MathF.Abs(across) < 3 && MathF.Abs(down) < 3;
            bool greeting = Greeting("child:" + child.Id, MathF.Abs(across) < 2.5f && MathF.Abs(down) < 2.5f && self.Conversation is null, delta);
            string? gesture = greeting ? "wave" : near ? chores.Play("child:" + child.Id, clock) : null;
            Direction facing = !near ? Direction.Down : MathF.Abs(across) > MathF.Abs(down) ? (across < 0 ? Direction.Left : Direction.Right) : (down < 0 ? Direction.Up : Direction.Down);
            bool joining = Dancing(state, child.X, child.Y);
            (Direction turned, float hop) = joining ? Step(child.Id) : (facing, 0);
            actor.Pose(new Vector2(child.X * 16, (child.Y * 16) + 2), turned, near ? child.Name : "", "", delta);
            actor.Animate(new ActorStatus { Fidgets = !joining, Gesture = joining ? "cheer" : gesture, Lift = hop }, 0, delta);
        }

        foreach (int gone in cradles.Keys.Where(id => !lying.Contains(id)).ToList())
        {
            cradles[gone].QueueFree();
            cradles.Remove(gone);
        }
    }

    // A few new characters a frame, since each one's first picture is painted when it first shows; the rest come in on the next frames. A boat is broader than the room the game gives it, and banks curve into the tiles beside them, so a rower, like the ripple round a bather, is drawn a little further out than they are. It comes on gently, as they near the bank.
    private Vector2 Ashore(PlayerState player, Vector2 stands, float delta)
    {
        bool soaking = player.Activity == PlayerActivity.Soaking;

        if (!player.Afloat && !soaking)
        {
            adrift.Remove(player.Id);
            return stands;
        }

        bool sideways = player.Facing is Direction.Left or Direction.Right;
        Vector2 middle = new(0, soaking ? -3 : sideways ? 1 : -3);
        Vector2 reach = soaking ? new Vector2(11, 4) : player.Map == "sea" ? new Vector2(20, 12) : sideways ? new Vector2(15, 6) : new Vector2(11, 9);
        Vector2 wanted = waters.Clear(stands + middle, reach, 14) - (stands + middle);
        Vector2 shown = adrift.GetValueOrDefault(player.Id).MoveToward(wanted, delta * 40);
        adrift[player.Id] = shown;
        return stands + shown.Round();
    }

    private ActorSprite? Actor(string id, Appearance look, HashSet<string> seen)
    {
        seen.Add(id);

        if (!actors.TryGetValue(id, out ActorSprite? actor))
        {
            if (spawned++ >= 4)
            {
                return null;
            }

            actors[id] = actor = new ActorSprite(art, characters, look);
            ActorSprite walker = actor;
            actor.Footfall = () => Footfall(id, walker);
            sorted.AddChild(actor);
        }

        return actor;
    }

    /// <summary>Shakes the view for a moment, unless the player asked for less motion.</summary>
    /// <param name="pixels">How far it moves at most.</param>
    /// <param name="seconds">How long it lasts.</param>
    public void Shake(float pixels, float seconds)
    {
        if (!art.Access.ReducedMotion && pixels >= shakePower * (shakeLeft / MathF.Max(0.01f, shakeTotal)))
        {
            (shakePower, shakeLeft, shakeTotal) = (pixels, seconds, seconds);
        }
    }

    private void Footfall(string id, ActorSprite walker)
    {
        if (Stepped is null || standing is null || !IsInstanceValid(walker))
        {
            return;
        }

        Cell cell = new((int)MathF.Floor(walker.Position.X / 16), (int)MathF.Floor((walker.Position.Y - 1) / 16));
        Stepped(standing.GroundAt(cell), walker.Position.DistanceTo(earAt) / 16, id.StartsWith(ownPrefix, StringComparison.Ordinal));
    }

    // A child waves once when the player comes close, then lets a minute and a half go by before waving again.
    private bool Greeting(string id, bool close, float delta)
    {
        (float wave, float rest) = greetings.GetValueOrDefault(id);
        wave = MathF.Max(0, wave - delta);
        rest = MathF.Max(0, rest - delta);

        if (close && wave <= 0 && rest <= 0)
        {
            wave = 1.3f;
            rest = 90;
        }

        greetings[id] = (wave, rest);
        return wave > 0;
    }

    // A catch is held up over the head, and the state only says that something was caught, so it is the fish that came into the pack.
    private string? PrizeOf(PlayerState player)
    {
        fishNow.Clear();

        foreach (ItemStack? slot in player.Inventory)
        {
            if (slot is not null && catalog.Items.TryGetValue(slot.Item, out ItemInfo? info) && info.Kind == ItemKind.Fish)
            {
                fishNow[slot.Item] = fishNow.GetValueOrDefault(slot.Item) + slot.Count;
            }
        }

        if (!fishPacks.TryGetValue(player.Id, out Dictionary<string, int>? before))
        {
            fishPacks[player.Id] = new Dictionary<string, int>(fishNow);
        }
        else
        {
            foreach ((string item, int count) in fishNow)
            {
                if (count > before.GetValueOrDefault(item))
                {
                    prizes[player.Id] = item;
                }
            }

            before.Clear();

            foreach ((string item, int count) in fishNow)
            {
                before[item] = count;
            }
        }

        if (player.Act != PlayerAct.Catching)
        {
            prizes.Remove(player.Id);
        }

        return prizes.GetValueOrDefault(player.Id);
    }

    // A turn to each side with a hop on every beat; the offset keeps a crowd from moving as one.
    private (Direction Facing, float Lift) Step(int offset)
    {
        Direction[] turns = [Direction.Down, Direction.Left, Direction.Down, Direction.Right, Direction.Down, Direction.Left, Direction.Up, Direction.Right];
        float beat = (clock * 3.5f) + offset;
        return (turns[(int)beat % turns.Length], MathF.Round(MathF.Abs(MathF.Sin(beat * MathF.PI)) * 3));
    }

    // An instrument that is sounding bobs to the beat and gives off notes, and a band sets those standing by dancing.
    private void PlayOn(MapState map, float delta)
    {
        for (int index = revels.Count - 1; index >= 0; index--)
        {
            revels[index] = (revels[index].Tile, revels[index].Left - delta);

            if (revels[index].Left <= 0)
            {
                revels.RemoveAt(index);
            }
        }

        foreach ((Cell cell, (float left, float note)) in tunes.Count > 0 ? tunes.ToList() : [])
        {
            if (left <= delta || !objects.TryGetValue(map.Index(cell), out (string Sprite, Sprite2D Node) shown))
            {
                if (objects.TryGetValue(map.Index(cell), out (string Sprite, Sprite2D Node) still))
                {
                    still.Node.Scale = Vector2.One;
                }

                tunes.Remove(cell);
                continue;
            }

            float squash = MathF.Max(0, MathF.Sin(clock * MathF.PI * 4)) * 0.07f;
            shown.Node.Scale = new Vector2(1 + squash, 1 - squash);
            float next = note - delta;

            if (next <= 0)
            {
                float aside = sparks.Next(2) == 0 ? -1 : 1;
                float top = art.Region(shown.Sprite.Split('|')[0]).Size.Y / 16;
                Spark("note", cell.X + 0.5f + (aside * sparks.Next(3, 9) / 16f), cell.Y + 1 - top - (sparks.Next(6) / 16f));
                next = 0.45f;
            }

            tunes[cell] = (left - delta, next);
        }
    }

    // Only somebody standing about with nothing else to do can dance.
    private bool Free(PlayerState player)
        => player is { Moving: false, Mounted: false, Afloat: false, Act: PlayerAct.None, Activity: PlayerActivity.Idle };

    private bool Dancing(GameState state, float x, float y)
    {
        foreach ((Vector2 tile, float _) in revels)
        {
            if (MathF.Abs(tile.X - x) < 6.5f && MathF.Abs(tile.Y - y) < 6.5f)
            {
                return true;
            }
        }

        foreach ((string id, (string kind, float _)) in gestures)
        {
            if (kind == "dance" && state.Players.TryGetValue(id, out PlayerState? dancer)
                && dancer.Connected && Free(dancer) && dancer.Map == shownMap && MathF.Abs(dancer.X - x) < 3.5f && MathF.Abs(dancer.Y - y) < 3.5f)
            {
                return true;
            }
        }

        return false;
    }

    // What a neighbor does about a gesture made close by, and which way they turn to do it: nothing for a dance, which is joined, or for an angel, which is only watched.
    private (string Gesture, Direction Toward)? Answered(GameState state, VillagerState villager)
    {
        foreach ((string id, (string kind, float seconds)) in gestures)
        {
            if (seconds <= 1.9f && kind is not ("dance" or "angel") && state.Players.TryGetValue(id, out PlayerState? player) && player.Map == shownMap
                && MathF.Abs(player.X - villager.X) < 3 && MathF.Abs(player.Y - villager.Y) < 3)
            {
                float across = player.X - villager.X;
                float along = player.Y - villager.Y;
                return (kind, MathF.Abs(across) > MathF.Abs(along) ? (across < 0 ? Direction.Left : Direction.Right) : along < 0 ? Direction.Up : Direction.Down);
            }
        }

        return null;
    }

    // Notes drift up from a dancer twice a second.
    private void Hum(string player, float x, float y, float delta)
    {
        float left = hums.GetValueOrDefault(player) - delta;

        if (left <= 0)
        {
            // To one side or the other of the dancer, where they are not lost against the head.
            float aside = sparks.Next(2) == 0 ? -1 : 1;
            Spark("note", x + (aside * sparks.Next(10, 16) / 16f), y - 0.9f - (sparks.Next(8) / 16f));
            left = 0.5f;
        }

        hums[player] = left;
    }

    // Waving and cheering last a little over a second of the gesture's two and a half.
    private ActorStatus StatusOf(PlayerState player, (string Kind, float Seconds)? shown)
    {
        // Asked every time, whatever they are doing, as it tells a fresh catch by what has been added to the pack.
        string? caught = PrizeOf(player);

        // Both arms are busy in the snow, so nothing is held or carried while they sweep.
        bool sweeping = shown is { Kind: "angel" };

        return new()
        {
            Activity = player.Activity,
            // What is over the fire turns from raw to done about half way through. A painter's hands are full of palette and brush.
            Held = sweeping || (!player.Moving && player.Act == PlayerAct.Painting) ? null
                    : !player.Moving && player.Act == PlayerAct.Roasting && player.ActItem is { } raw ? "skewer_" + (player.ActSeconds > 1.8f ? raw : catalog.Roasts.GetValueOrDefault(raw, raw))
                    : !player.Moving && player.Act is not (PlayerAct.None or PlayerAct.Gathering) && player.ActItem is { } used ? used : player.Held,
            Style = catalog.WeaponOf(player.Held) is { } armed ? catalog.ClassOf(armed).Animation : null,
            Moving = player.Moving,
            Sprinting = player.Sprinting,
            Runs = true,
            Map = shownMap,
            Mounted = player.Mounted,
            Driving = player.Driving,
            RidePaint = player.RidePaint,
            Afloat = player.Afloat,
            Act = player.Act,
            Swings = player.Swings,
            Rolling = player.Rolling,
            Guarding = player.Guarding,
            Charging = player.Charge > 0,
            Tethered = true,
            Drinking = player.Act == PlayerAct.Eating && player.ActItem is { } sipped && catalog.Drinks.Contains(sipped),
            // As in Stardew Valley, tools (the pan among them) and hats stay out of sight and everything else goes over the head; an umbrella has its own look.
            Carries = !sweeping && player.Held is { } load && load is not ("umbrella" or "gold_pan") && catalog.Items.TryGetValue(load, out ItemInfo? carried) && carried.Kind is not (ItemKind.Tool or ItemKind.Hat),
            Gesture = shown is { Kind: not "dance" } now ? now.Kind : null,
            Prize = player.Act == PlayerAct.Gathering ? player.ActItem : caught,
            Seconds = player.Rolling > 0 ? player.Rolling : player.Activity == PlayerActivity.Swinging || player.Activity == PlayerActivity.Soaking ? player.ActivitySeconds : player.ActSeconds,
        };
    }

    // Those standing together, beasts among them, would write their names over one another, so whoever is behind has theirs moved up.
    private void PartNames()
    {
        IEnumerable<(Vector2 Feet, Rect2 Area, Action<float> Raise)> people = actors.Values
            .Where(actor => actor.NameArea.HasArea())
            .Select(actor => (actor.Position, actor.NameArea, (Action<float>)actor.RaiseName));
        IEnumerable<(Vector2 Feet, Rect2 Area, Action<float> Raise)> beasts = animals.Values
            .Where(beast => beast.Name.Text.Length > 0)
            .Select(beast => (beast.Body.Position, NameArea(beast.Body, beast.Name), (Action<float>)(by => beast.Name.Position -= new Vector2(0, by))));
        List<Rect2> written = [];

        foreach ((Vector2 _, Rect2 start, Action<float> raise) in people.Concat(beasts).OrderByDescending(named => named.Feet.Y).ThenBy(named => named.Feet.X))
        {
            Rect2 area = start;

            // Names side by side keep well over a word space between them, or two would read as one.
            while (written.FirstOrDefault(other => other.Intersects(area.GrowIndividual(9, 0, 9, 0))) is { } over && over.HasArea())
            {
                float by = area.End.Y - over.Position.Y + 1;
                raise(by);
                area.Position -= new Vector2(0, by);
            }

            written.Add(area);
        }
    }

    // Those talking side by side would cover one another's words. Whoever is in front keeps their place.
    private void PartSpeech()
    {
        List<ActorSprite> talking = [.. actors.Values.Where(actor => actor.SpeechArea.HasArea()).OrderByDescending(actor => actor.Position.Y).ThenBy(actor => actor.Position.X)];

        if (talking.Count == 0)
        {
            return;
        }

        Rect2 kept = Kept.HasArea() ? new Rect2(Corner + Kept.Position, Kept.Size) : default;
        IReadOnlyList<Vector2> moves = Bubbles.Part([.. talking.Select(actor => (actor.SpeechArea, actor.Position.X))], ViewArea(), kept);

        for (int i = 0; i < talking.Count; i++)
        {
            talking[i].MoveSpeech(moves[i].Round());
        }
    }

    private Rect2 NameArea(Sprite2D body, Label name)
    {
        float wide = name.LabelSettings.Font.GetStringSize(name.Text, HorizontalAlignment.Left, -1, name.LabelSettings.FontSize).X;
        return new Rect2(body.Position + name.Position + new Vector2((name.Size.X - wide) / 2, 1), new Vector2(wide, 8));
    }

    // An effect of several pictures (its name, then _1, _2 and so on) goes through them over its life.
    private Texture2D[] Burst(string sprite)
    {
        List<Texture2D> frames = [art.Get(sprite)];

        while (art.Has($"{sprite}_{frames.Count}"))
        {
            frames.Add(art.Get($"{sprite}_{frames.Count}"));
        }

        return [.. frames];
    }

    // What the windows of a room look out on, which is the part of the day and its weather; a fine afternoon is the window as it is painted.
    private void LookOut(GameState state)
    {
        (string[] Frames, float Pace)? outside = state.World.Weather switch
        {
            Weather.Rain or Weather.Storm => (["window_rain", "window_rain_1"], 6),
            Weather.Snow => (["window_snow", "window_snow_1"], 2),
            _ => state.Phase switch
            {
                DayPhase.Morning => (["window_morning"], 1),
                DayPhase.Evening => (["window_evening", "window_evening", "window_evening_1"], 1.3f),
                _ => null,
            },
        };

        views.RemoveAll(view => !IsInstanceValid(view.Node));

        foreach ((Sprite2D node, int column) in views)
        {
            node.Visible = outside is not null;

            if (outside is { } scene)
            {
                node.Texture = art.Get(Capped(scene.Frames[(int)((clock * scene.Pace) + (column * 0.7f)) % scene.Frames.Length]));
            }
        }
    }

    // The area about the farmer, in pixels of the map, which is as far as the view can reach when the camera is held back at an edge.
    private Rect2 Around(PlayerState self)
    {
        Vector2 size = GetViewportRect().Size;
        return new Rect2(new Vector2(self.X * 16, self.Y * 16) - size, size * 2);
    }

    // The area on view, in pixels of the map.
    private Rect2 ViewArea()
    {
        Vector2 size = GetViewportRect().Size;
        return new Rect2(camera.Position - (size / 2), size);
    }

    // What the picture makes a sound of is heard from the middle of the view, where the player stands.
    private void Sound(string name, Vector2 at)
        => Sounded?.Invoke(name, camera.Position.DistanceTo(at) / 16);

    // Beasts far beyond the view are not drawn, which nobody could see; the one that comes near is drawn from where it then stands.
    private void DrawEnemies(GameState state, Rect2 near)
    {
        HashSet<int> seen = seenEnemies;
        seen.Clear();

        foreach (EnemyState enemy in state.Enemies)
        {
            if (enemy.Map != shownMap)
            {
                continue;
            }

            seen.Add(enemy.Id);

            if (!near.HasPoint(new Vector2(enemy.X * 16, enemy.Y * 16)))
            {
                if (enemies.TryGetValue(enemy.Id, out Sprite2D? far))
                {
                    far.Position = new Vector2(enemy.X * 16, enemy.Y * 16);
                }

                continue;
            }

            // The cave dwellers among the slimes show their own colour, which is what a jar will hold. The other kinds met in numbers come in a few colours too, which are only for looks.
            Rect2 region = art.Region(enemy.Disguised ? "enemy_mimic_doze" : enemy.Kind == "slime" && shownMap.IsMine ? "enemy_slime_blue" : art.Coat(Named(enemy.Kind), enemy.Id));
            Vector2 frame = new(region.Size.X / 2, region.Size.Y);

            if (!enemies.TryGetValue(enemy.Id, out Sprite2D? node))
            {
                enemies[enemy.Id] = node = new Sprite2D { Texture = art.Sheet, RegionEnabled = true, Centered = false, Offset = new Vector2(-frame.X / 2, -frame.Y + 3) };
                node.AddChild(Footing());
                node.AddChild(new Sprite2D { Name = "Mark", Material = unshaded, ZIndex = 20, Visible = false });
                node.Position = new Vector2(enemy.X * 16, enemy.Y * 16);
                sorted.AddChild(node);
            }

            // A blow squashes it for the moment that it shows; one gathering itself crouches, and one on the run stretches.
            node.Scale = enemy.Hurt > 0 || enemy.Act == EnemyAct.Winding ? new Vector2(1.15f, 0.85f)
                : enemy.Act == EnemyAct.Charging ? new Vector2(1.1f, 0.92f)
                : Vector2.One;
            // What flies rises and sinks over its shadow, unless it is too dazed to stay up.
            float hover = airborne.Contains(enemy.Kind) && enemy.Act != EnemyAct.Dazed ? MathF.Round(MathF.Sin((clock * 3.5f) + enemy.Id) * 1.5f) - 2 : 0;
            bool trembles = enemy.Act == EnemyAct.Winding && !art.Access.ReducedMotion && (int)(clock * 20) % 2 == 0;
            node.Offset = new Vector2((-frame.X / 2) + (trembles ? 1 : 0), -frame.Y + 3 + hover);
            Regalia(node, enemy, frame.Y, hover);
            Mark(node.GetChild<Sprite2D>(1), enemy, frame.Y);
            Reach(enemy);

            // A blow that throws a monster back does not turn it around.
            float step = (enemy.X * 16) - node.Position.X;

            if (enemy.Hurt <= 0 && MathF.Abs(step) > 0.1f)
            {
                leftward[enemy.Id] = step < 0;
            }

            node.FlipH = leftward.TryGetValue(enemy.Id, out bool left) && (left ? drawnRightward : drawnLeftward).Contains(enemy.Kind);
            node.Position = node.Position.Lerp(new Vector2(enemy.X * 16, enemy.Y * 16), 0.5f);
            // What lies in wait holds its second picture, the one that gives it away, for only a blink in every few seconds. Legs go faster on a run and stand still in a daze.
            int beat = (int)((clock * (enemy.Act == EnemyAct.Charging ? 14 : enemy.Act == EnemyAct.Winding ? 9 : enemy.Act == EnemyAct.Dazed ? 0 : 4)) + enemy.Id);
            node.RegionRect = new Rect2(region.Position + new Vector2((enemy.Disguised ? beat % 18 == 0 ? 1 : 0 : beat % 2) * frame.X, 0), frame);
            node.SelfModulate = enemy.Hurt > 0.12f && !art.Access.ReducedMotion ? new Color(5, 5, 5) : enemy.Hurt > 0 ? new Color(2, 0.8f, 0.8f) : enemy.Act == EnemyAct.Winding ? new Color(1.35f, 1.1f, 0.8f) : Colors.White;
        }

        leaving.Clear();

        foreach (int id in slams.Keys)
        {
            if (!seen.Contains(id))
            {
                leaving.Add(id);
            }
        }

        foreach (int id in leaving)
        {
            slams[id].QueueFree();
            slams.Remove(id);
        }

        for (int index = defeats.Count - 1; index >= 0; index--)
        {
            if (clock - defeats[index].When > 0.5f)
            {
                defeats.RemoveAt(index);
            }
        }

        for (int index = departed.Count - 1; index >= 0; index--)
        {
            if (clock - departed[index].When > 0.5f)
            {
                departed.RemoveAt(index);
            }
        }

        leaving.Clear();

        foreach (int id in enemies.Keys)
        {
            if (!seen.Contains(id))
            {
                leaving.Add(id);
            }
        }

        foreach (int id in leaving)
        {
            Depart(enemies[id]);
            enemies[id].QueueFree();
            enemies.Remove(id);
            leftward.Remove(id);
        }
    }

    private string Named(string kind)
    {
        if (!enemyArt.TryGetValue(kind, out string? name))
        {
            enemyArt[kind] = name = "enemy_" + kind;
        }

        return name;
    }

    // The word of a defeat and the state without the monster come in either order, so each is kept a moment for the other.
    private void Beaten(Vector2 at)
    {
        int found = departed.FindIndex(left => left.At.DistanceTo(at) < 14);

        if (found < 0)
        {
            defeats.Add((at, clock));
            return;
        }

        Collapse(departed[found].At, departed[found].Region, departed[found].Offset, departed[found].Flip);
        departed.RemoveAt(found);
    }

    // One beaten goes down where it stood, while one that merely left is simply taken away.
    private void Depart(Sprite2D node)
    {
        if (defeats.Any(defeat => defeat.At.DistanceTo(node.Position) < 14))
        {
            Collapse(node.Position, node.RegionRect, node.Offset, node.FlipH);
            return;
        }

        departed.Add((node.Position, clock, node.RegionRect, node.Offset, node.FlipH));
    }

    // Flattens and whitens what is left of a beaten monster under its puff of smoke.
    private void Collapse(Vector2 at, Rect2 region, Vector2 offset, bool flip)
    {
        Sprite2D node = new() { Texture = art.Sheet, RegionEnabled = true, RegionRect = region, Centered = false, Offset = offset, FlipH = flip, Position = at, SelfModulate = new Color(2.2f, 2.2f, 2.2f) };
        sorted.AddChild(node);
        Tween tween = node.CreateTween().SetParallel();
        tween.TweenProperty(node, "scale", new Vector2(1.4f, 0.15f), 0.22f);
        tween.TweenProperty(node, "self_modulate", new Color(1, 1, 1, 0.3f), 0.22f);
        tween.Chain().TweenCallback(Callable.From(node.QueueFree));
    }

    // Where a slam will come down, drawn on the ground while the monster rears up, clearer as the blow nears.
    private void Reach(EnemyState enemy)
    {
        bool rearing = enemy.Act == EnemyAct.Winding && (enemy.Doing != EnemyMove.None ? enemy.Doing : catalog.Enemies[enemy.Kind].Move) == EnemyMove.Slam;

        if (!slams.TryGetValue(enemy.Id, out Sprite2D? ring))
        {
            if (!rearing)
            {
                return;
            }

            slams[enemy.Id] = ring = new Sprite2D { Material = unshaded };
            marks.AddChild(ring);
        }

        ring.Visible = rearing;
        ring.Position = new Vector2(enemy.X * 16, enemy.Y * 16);
        ring.Texture = art.Get((int)(clock * 8) % 2 == 0 ? "fx_slam_ring" : "fx_slam_ring_1");
        ring.Modulate = new Color(1, 1, 1, Math.Clamp(1.1f - enemy.ActSeconds, 0.45f, 1));
    }

    // What a monster is about, shown over its head: an alarm while it gathers itself and circling stars while it is dazed.
    private void Mark(Sprite2D mark, EnemyState enemy, float height)
    {
        mark.Visible = enemy.Act is EnemyAct.Winding or EnemyAct.Dazed;

        if (!mark.Visible)
        {
            return;
        }

        mark.Texture = art.Get(enemy.Act == EnemyAct.Winding ? "fx_alert" : (int)(clock * 8) % 2 == 0 ? "fx_dazed" : "fx_dazed_1");
        mark.Position = new Vector2(0, (enemy.Act == EnemyAct.Winding ? -height - 3 : 3 - height) - (enemy.Champion ? 6 : 0));
    }

    // A champion stands in a glow of its own, under a crown.
    private void Regalia(Sprite2D node, EnemyState enemy, float height, float hover)
    {
        if (!enemy.Champion)
        {
            return;
        }

        if (node.GetNodeOrNull<Sprite2D>("Crown") is null)
        {
            node.AddChild(new Sprite2D { Name = "Aura", Texture = art.Sheet, RegionEnabled = true, ShowBehindParent = true, Material = unshaded });
            node.AddChild(new Sprite2D { Name = "Crown", Texture = art.Sheet, RegionEnabled = true, Material = unshaded, ZIndex = 20 });
        }

        int beat = (int)((clock * 4) + enemy.Id) % 2;
        Sprite2D aura = node.GetNode<Sprite2D>("Aura");
        Sprite2D crown = node.GetNode<Sprite2D>("Crown");
        Rect2 glow = art.Region("champion_aura");
        Rect2 gold = art.Region("champion_crown");
        aura.RegionRect = new Rect2(glow.Position + new Vector2(beat * glow.Size.X / 2, 0), new Vector2(glow.Size.X / 2, glow.Size.Y));
        crown.RegionRect = new Rect2(gold.Position + new Vector2(beat * gold.Size.X / 2, 0), new Vector2(gold.Size.X / 2, gold.Size.Y));
        aura.Position = new Vector2(0, 1);
        crown.Position = new Vector2(0, -height - 1 + hover);
    }

    // The soft shadow under a creature's feet, behind its picture so that it does not float.
    private Sprite2D Footing()
        => new() { Name = "Shadow", Texture = art.Get("shadow"), ShowBehindParent = true };

    private void DrawDrops(GameState state)
    {
        HashSet<int> seen = [];

        foreach (DropState drop in state.Drops.Where(drop => drop.Map == shownMap))
        {
            seen.Add(drop.Id);

            if (!drops.TryGetValue(drop.Id, out Sprite2D? node))
            {
                drops[drop.Id] = node = new Sprite2D { Texture = art.Get("item_" + drop.Item), Scale = new Vector2(0.7f, 0.7f) };
                sorted.AddChild(node);
            }

            node.Position = new Vector2(drop.X * 16, drop.Y * 16);
            node.Offset = new Vector2(0, -3 + MathF.Sin((clock * 4) + drop.Id));
        }

        foreach (int gone in drops.Keys.Where(id => !seen.Contains(id)).ToList())
        {
            drops[gone].QueueFree();
            drops.Remove(gone);
        }
    }

    private void DrawAnimals(GameState state, PlayerState self)
    {
        HashSet<int> seen = [];

        // A pet out walking with somebody stays awake, and only what is out to pasture grazes.
        IEnumerable<(int Id, string Sprite, string Name, float X, float Y, bool Left, bool Moving, bool Settles, bool Feeds, bool Munches)> shown = state.Pets
            .Where(pet => pet.Map == shownMap)
            .Select(pet => (pet.Id, art.Coat("pet_" + pet.Kind, pet.Id), pet.Name, pet.X, pet.Y, pet.FacingLeft, pet.Moving, pet.Follows is null, false, pet.Munching > 0));

        // Only those out in the yard graze; inside, they stand about on the boards.
        shown = shown.Concat(state.Animals.Where(animal => animal.Map == shownMap).Select(animal => (animal.Id, art.Beast(animal, state.World.Day), animal.Name, animal.X, animal.Y, animal.FacingLeft, animal.Moving, true, animal.Map == "overworld", animal.Munching > 0)));

        if (Home(state) is not null)
        {
            shown = shown.Concat(state.Slimes.Select(slime => (slime.Id, "slime_" + slime.Colour, "", slime.X, slime.Y, slime.FacingLeft, slime.Moving, false, false, false)));
        }

        foreach ((int Id, string Sprite, string Name, float X, float Y, bool Left, bool Moving, bool Settles, bool Feeds, bool Munches) animal in shown)
        {
            seen.Add(animal.Id);
            Rect2 region = art.Region(animal.Sprite);
            Vector2 frame = new(region.Size.X / 2, region.Size.Y);
            Vector2 target = new(animal.X * 16, animal.Y * 16);

            if (!animals.TryGetValue(animal.Id, out (Sprite2D Body, Label Name, Sprite2D Snooze) node))
            {
                Sprite2D body = new() { Texture = art.Sheet, RegionEnabled = true, Centered = false, Offset = new Vector2(-frame.X / 2, -frame.Y + 3), Position = target };
                Label name = new()
                {
                    Material = unshaded,
                    Position = new Vector2(-40, -frame.Y - 8),
                    Size = new Vector2(80, 10),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    ZIndex = 20,
                    LabelSettings = new LabelSettings { Font = art.Lettering(6), FontSize = art.LetteringSize, OutlineSize = 3, OutlineColor = new Color(0.1f, 0.07f, 0.1f) },
                };
                Sprite2D snooze = new() { Texture = art.Sheet, RegionEnabled = true, ZIndex = 20, Visible = false };
                body.AddChild(name);
                body.AddChild(snooze);
                body.AddChild(Footing());
                sorted.AddChild(body);
                animals[animal.Id] = node = (body, name, snooze);
            }

            // One that has grown up overnight needs its feet put back under it.
            node.Body.Offset = new Vector2(-frame.X / 2, -frame.Y + 3);
            node.Body.Position = node.Body.Position.Lerp(target, 0.5f);
            string facing = Heading(animal.Id, target) switch { > 0 => "_down", < 0 => "_up", _ => "" };
            string rest = animal.Munches ? "_graze" : Repose(state, animal.Id, animal.Settles, animal.Feeds, animal.Moving);
            PetState? tame = state.Pets.FirstOrDefault(pet => pet.Id == animal.Id);
            bool left = animal.Left;

            if (tame is not null && rest.Length == 0)
            {
                (rest, left) = Seat(state, tame);
            }

            // Only the furrier pets have a picture of sitting head on.
            if (rest == "_down_sit" && !art.Has(animal.Sprite + rest))
            {
                rest = "_sit";
            }

            string pose = rest.Length > 0 && art.Has(animal.Sprite + rest) ? rest : facing.Length > 0 && art.Has(animal.Sprite + facing) ? facing : "";
            // The wind-up owl stays in the air, so its wings never quite stop.
            bool hovers = animal.Sprite.StartsWith("pet_cogowl", StringComparison.Ordinal) && pose != "_sleep";
            float pace = pose switch
            {
                "_sleep" => 0.8f,
                "_graze" => 3,
                "_sit" or "_down_sit" => tame?.Kind == "dog" ? 4 : 1.2f,
                _ => animal.Moving ? hovers ? 7 : 4 : hovers ? 3 : 0,
            };

            if (hovers)
            {
                node.Body.Offset += new Vector2(0, MathF.Round(MathF.Sin((clock * 3) + animal.Id) * 1.5f) - 1);
            }

            // Asleep on the porch it shows no light, however well wound.
            if (animal.Sprite.StartsWith("pet_cogowl", StringComparison.Ordinal))
            {
                Kindle(node.Body, hovers && state.Pets.Any(pet => pet.Id == animal.Id && pet.Petted && pet.Follows is not null));
            }
            node.Body.FlipH = pose is not ("_down" or "_up" or "_down_sit") && left;
            // Standing is the first beat: the second is mid step.
            int beat = pace > 0 ? (int)((clock * pace) + animal.Id) % 2 : 0;

            // Now and then one standing about blinks or stirs, where it has a picture for that. One eating with no picture for feeding bobs through those instead.
            int? stir = animal.Munches && pose != "_graze" ? (int)(clock * 6) % 2 : Fidget(animal.Id);

            if (!animal.Moving && !hovers && stir is { } fidget && art.Has(animal.Sprite + pose + "_idle"))
            {
                pose += "_idle";
                beat = fidget;
            }

            bool rolling = false;

            if (tame is { Trick: not PetTrick.None } performer)
            {
                (pose, beat, rolling) = Perform(node.Body, animal.Sprite, performer);
            }

            node.Body.RegionRect = new Rect2(art.Region(animal.Sprite + pose).Position + new Vector2(beat * frame.X, 0), frame);
            node.Snooze.Visible = pose == "_sleep" && !rolling;

            if (node.Snooze.Visible)
            {
                float drift = ((clock * 0.6f) + (animal.Id * 0.37f)) % 1;
                Rect2 letters = art.Region("snooze");
                node.Snooze.RegionRect = new Rect2(letters.Position + new Vector2(drift < 0.5f ? 0 : letters.Size.X / 2, 0), new Vector2(letters.Size.X / 2, letters.Size.Y));
                node.Snooze.Position = new Vector2((animal.Left ? -1 : 1) * frame.X / 4, (-frame.Y * 0.6f) - (drift * 8));
                node.Snooze.Modulate = new Color(1, 1, 1, 1 - (drift * drift));
            }

            // Put back every time, since a name moved clear of another's stays where it was moved to.
            node.Name.Position = new Vector2(-40, -frame.Y - 8);
            node.Name.Text = MathF.Abs(animal.X - self.X) < 2.5f && MathF.Abs(animal.Y - self.Y) < 2.5f ? animal.Name : "";
        }

        foreach (int gone in animals.Keys.Where(id => !seen.Contains(id)).ToList())
        {
            animals[gone].Body.QueueFree();
            animals.Remove(gone);
            headings.Remove(gone);
            walked.Remove(gone);
        }
    }

    // A pet that has stood a moment sits: at somebody's heels it turns to them, and at home it gets up again now and then.
    private (string Pose, bool Left) Seat(GameState state, PetState pet)
    {
        if (pet.Moving || !walked.ContainsKey(pet.Id))
        {
            walked[pet.Id] = clock;
        }

        if (clock - walked[pet.Id] < 3)
        {
            return ("", pet.FacingLeft);
        }

        if (pet.Follows is { } owner && state.Players.TryGetValue(owner, out PlayerState? person))
        {
            float across = person.X - pet.X;
            return person.Y - pet.Y > MathF.Abs(across) ? ("_down_sit", false) : ("_sit", across < 0);
        }

        return ((clock + (pet.Id * 2.3f)) % 13 < 6 ? "_sit" : "", pet.FacingLeft);
    }

    // A trick is acted by hopping, wriggling, turning about and lying down, with the pictures the pet already has.
    private (string Pose, int Beat, bool Rolling) Perform(Sprite2D body, string sprite, PetState pet)
    {
        float elapsed = Math.Max(0, 2.4f - pet.Performing);
        float lift = 0;
        float aside = 0;
        string pose = "";

        switch (pet.Trick)
        {
            case PetTrick.Greet:
                lift = MathF.Abs(MathF.Sin(elapsed * 6)) * 4;
                break;
            case PetTrick.Love:
                aside = MathF.Round(MathF.Sin(elapsed * 14));
                break;
            case PetTrick.Laugh:
                lift = MathF.Abs(MathF.Sin(elapsed * 15)) * 2;
                break;
            case PetTrick.Watch:
                lift = elapsed < 0.4f ? MathF.Sin(elapsed / 0.4f * MathF.PI) * 7 : 0;
                pose = elapsed >= 0.4f && art.Has(sprite + "_sit") ? "_sit" : "";
                break;
            case PetTrick.Spin:
                // Front, one side, back and the other side, over and over.
                int quarter = (int)(elapsed / 0.14f) % 4;
                string turned = quarter == 0 ? "_down" : quarter == 2 ? "_up" : "";
                pose = turned.Length > 0 && art.Has(sprite + turned) ? turned : "";
                body.FlipH = quarter == 3;
                lift = MathF.Abs(MathF.Sin(elapsed * 9)) * 2;
                break;
            case PetTrick.Roll when art.Has(sprite + "_sleep"):
                pose = "_sleep";
                body.FlipH = (int)(elapsed / 0.3f) % 2 == 0;
                aside = MathF.Round(MathF.Sin(elapsed * 10) * 2);
                break;
        }

        body.Offset += new Vector2(aside, -MathF.Round(lift));
        return (pose, 0, pet.Trick == PetTrick.Roll);
    }

    // A wound owl at somebody's heels carries its lantern lit.
    private void Kindle(Sprite2D body, bool lit)
    {
        PointLight2D? lamp = body.GetNodeOrNull<PointLight2D>("Lantern");

        if (lit && lamp is null)
        {
            lamp = new PointLight2D { Name = "Lantern", Texture = glow, TextureScale = 1.6f, Color = new Color(1, 0.86f, 0.55f), Position = new Vector2(0, -8), Energy = 0 };
            body.AddChild(lamp);
            lamps.Add(lamp);
        }
        else if (!lit && lamp is not null)
        {
            lamps.Remove(lamp);
            lamp.Name = "Spent";
            lamp.QueueFree();
        }
    }

    // Which picture of its standing sheet a beast shows just now: 0 a blink, 1 a nod or a twitch, twice over, or neither.
    private int? Fidget(int id)
        => ((clock + (id * 1.7f)) % 6.2f) switch
        {
            < 0.15f => 0,
            (>= 3 and < 3.2f) or (>= 3.4f and < 3.6f) => 1,
            _ => null,
        };

    // What a beast standing still does with itself: it dozes off for the evening, and on a fine day out of winter it puts its head down to feed for a few seconds now and then, each in its own time.
    private string Repose(GameState state, int id, bool settles, bool feeds, bool moving)
    {
        if (moving)
        {
            return "";
        }

        if (state.Phase == DayPhase.Evening)
        {
            return settles ? "_sleep" : "";
        }

        bool fine = state.World.Weather == Weather.Sunny && state.World.Season != Season.Winter;
        return feeds && fine && (clock + (id * 2.3f)) % 7 < 4 ? "_graze" : "";
    }

    // Which way a beast was last seen walking: 1 toward the screen, -1 away from it and 0 across it. It keeps that while it stands.
    private int Heading(int id, Vector2 at)
    {
        (Vector2 before, int way) = headings.TryGetValue(id, out (Vector2 At, int Way) last) ? last : (at, 0);
        Vector2 step = at - before;

        if (step.LengthSquared() > 0.0001f)
        {
            way = MathF.Abs(step.Y) > MathF.Abs(step.X) ? MathF.Sign(step.Y) : 0;
        }

        headings[id] = (at, way);
        return way;
    }

    // Where the settlement's own coordinates begin, when the settlement is on the map shown.
    private Cell? Home(GameState state)
        => state.Maps.TryGetValue(shownMap, out MapState? map) && map.Has("settlement") && map.HoldsArea("settlement") ? map.Origin("settlement") : null;

    // What is set out on the plaza for a festival; it is only for show, so nobody bumps into it.
    private void DrawDecorations(GameState state)
    {
        Cell? home = Home(state);
        bool festive = home is not null && state.World.Festival.Length > 0;

        if (festive && decorations.Count == 0)
        {
            (string, float, float)[] pieces = [("bunting_post", 28, 22), ("bunting_post", 31, 22), ("bunting_post", 34, 22), ("bunting_post", 37, 22), ("bunting", 29.5f, 22), ("bunting", 32.5f, 22), ("bunting", 35.5f, 22), ("lantern_post", 28.5f, 25), ("lantern_post", 36.5f, 25), ("banquet_table", 32, 29)];

            if (state.World.Holiday == "Lantern Night")
            {
                pieces = [.. pieces, ("lantern_line", 30.5f, 26), ("lantern_line", 32.5f, 26), ("lantern_line", 34.5f, 26)];
            }

            foreach ((string name, float x, float y) in pieces)
            {
                Sprite2D node = Standing(name, new Vector2((x + home!.Value.X) * 16, (y + home.Value.Y) * 16));
                decorations.Add(node);

                if (Stirring(name, "") is { } motion)
                {
                    stirring.Add((node, [.. motion.Frames.Select(frame => art.Get(Capped(frame)))], motion.Pace));
                }

                if (name == "bunting")
                {
                    node.Offset -= new Vector2(0, 24);
                }
                else if (name is "lantern_post" or "lantern_line")
                {
                    PointLight2D lamp = new() { Texture = glow, Position = new Vector2(3, -18), Energy = 0 };
                    node.AddChild(lamp);
                    lamps.Add(lamp);
                }
            }
        }
        else if (!festive && decorations.Count > 0)
        {
            foreach (Sprite2D node in decorations)
            {
                node.QueueFree();
            }

            decorations.Clear();
        }
    }

    // A neighbor who has gone without a meal or is unhappy carries a small bubble over their head, which bobs, so that it is seen without opening the board.
    private void DrawMoods(GameState state)
    {
        HashSet<string> shown = [];

        foreach (VillagerState villager in state.Villagers.Values.Where(villager => villager.Arrived && villager.Map == shownMap && (villager.Mood is "hungry" or "unhappy" or "delighted" or "playful" || state.World.Total("sick_" + villager.Id) > 0)))
        {
            shown.Add(villager.Id);
            string sprite = state.World.Total("sick_" + villager.Id) > 0 ? "mood_sick" : "mood_" + villager.Mood;

            if (!moods.TryGetValue(villager.Id, out Sprite2D? node))
            {
                node = new Sprite2D { Texture = art.Get(sprite), Centered = false, Offset = new Vector2(-8, -16), ZIndex = 5 };
                sorted.AddChild(node);
                moods[villager.Id] = node;
            }
            else if (node.Texture != art.Get(sprite))
            {
                node.Texture = art.Get(sprite);
            }

            node.Position = new Vector2(villager.X * 16, (villager.Y * 16) - 34 + MathF.Round(MathF.Sin((clock * 3) + villager.Id.Length) * 1.5f));
        }

        foreach (string id in moods.Keys.Where(id => !shown.Contains(id)).ToList())
        {
            moods[id].QueueFree();
            moods.Remove(id);
        }
    }

    // A sign stands where something can be built by bringing materials, and shows whether any have been brought. The list is looked at twice a second, which is plenty for what changes with a delivery or a day.
    private void DrawPlots(GameState state)
    {
        if (Plotter is null || Home(state) is null)
        {
            foreach ((Sprite2D node, _) in signs.Values)
            {
                node.QueueFree();
            }

            signs.Clear();
            plotted = -1;
            return;
        }

        if (plotted >= 0 && clock - plotted < 0.5f)
        {
            return;
        }

        plotted = clock;
        List<PlotInfo> open = [.. Plotter(state).Where(plot => plot.Started)];
        Dictionary<string, string> wanted = open.ToDictionary(plot => plot.Id, plot => Capped($"plot_sign{plot.Group switch { "Tents" => "_tent", "Homes" => "_home", _ => "" }}{(plot.Stocked ? "_1" : "")}"));

        foreach (string id in signs.Keys.Where(id => !wanted.TryGetValue(id, out string? sprite) || signs[id].Sprite != sprite).ToList())
        {
            signs[id].Node.QueueFree();
            signs.Remove(id);
        }

        foreach (PlotInfo plot in open.Where(plot => !signs.ContainsKey(plot.Id)))
        {
            signs[plot.Id] = (Standing(wanted[plot.Id], new Vector2((plot.Site.X + 0.5f) * 16, (plot.Site.Y + 1) * 16)), wanted[plot.Id]);
        }
    }

    // Low posts mark out where the slimes are kept, below the hutch wherever it stands, without standing in anyone's way.
    private void DrawPen(GameState state)
    {
        BuildingState? hutch = Home(state) is null ? null : state.Maps[shownMap].Buildings.FirstOrDefault(building => building.Id == "hutch");
        Cell? at = hutch is null ? null : new Cell(hutch.X, hutch.Y);

        if (at == penAt && (at is null || penPosts.Count > 0))
        {
            return;
        }

        foreach (Sprite2D post in penPosts)
        {
            post.QueueFree();
        }

        penPosts.Clear();
        penAt = at;

        if (hutch is null)
        {
            return;
        }

        Footprint area = catalog.Projects.First(known => known.Id == "hutch").AreaOf(hutch);
        float left = area.X;
        float right = area.X + area.Width;
        float top = hutch.Y + hutch.Height;
        float bottom = area.Y + area.Height;
        float door = hutch.X + (hutch.Width / 2f);

        for (float x = left + 1; x < right; x += 2)
        {
            if (MathF.Abs(x - door) > 1.5f)
            {
                penPosts.Add(Standing("slime_post", new Vector2(x * 16, (top + 0.4f) * 16)));
            }

            penPosts.Add(Standing("slime_post", new Vector2(x * 16, bottom * 16)));
        }

        for (float y = top + 2; y < bottom; y += 2)
        {
            penPosts.Add(Standing("slime_post", new Vector2(left * 16, y * 16)));
            penPosts.Add(Standing("slime_post", new Vector2(right * 16, y * 16)));
        }
    }

    // The horse waits by the stable while nobody is out riding.
    private void DrawIdleHorse(GameState state, PlayerState self)
    {
        BuildingState? stable = Home(state) is null ? null : state.Maps[shownMap].Buildings.FirstOrDefault(building => building.Id == "stable");
        bool waiting = stable is not null && !state.Players.Values.Any(player => player.Connected && player.Mounted && player.Ride == "horse");

        if (waiting && idleHorse is null)
        {
            idleHorse = new Sprite2D { Texture = art.Sheet, RegionEnabled = true, Centered = false, Offset = new Vector2(-16, -29) };
            sorted.AddChild(idleHorse);
        }
        else if (!waiting && idleHorse is not null)
        {
            idleHorse.QueueFree();
            idleHorse = null;
        }

        // Each sees the horse at the stable in the coat they ride it in.
        if (idleHorse is not null && stable is not null)
        {
            idleHorse.Position = new Vector2((stable.X + (stable.Width / 2f)) * 16, ((stable.Y + stable.Height + 1) * 16) - 3);
            idleHorse.RegionRect = new Rect2(art.Region("horse".Painted(self.PaintOf("horse"))).Position + new Vector2(0, 32), new Vector2(32, 32));
        }
    }

    // A balloon hangs over its own shadow at the height a gyrocopter flies, swaying as it goes.
    private void DrawBalloons(GameState state)
    {
        HashSet<int> seen = [];

        foreach (BalloonState balloon in state.Balloons.Where(balloon => balloon.Map == shownMap))
        {
            seen.Add(balloon.Id);

            if (!balloons.TryGetValue(balloon.Id, out Sprite2D? node))
            {
                balloons[balloon.Id] = node = new Sprite2D { Texture = art.Sheet, RegionEnabled = true, Centered = false, ZIndex = 6 };
                node.AddChild(new Sprite2D { Texture = art.Get("shadow"), ZIndex = -6 });
                sorted.AddChild(node);
            }

            float time = clock + (balloon.Id * 0.7f);
            Rect2 region = art.Region("balloon_" + balloon.Colour);
            node.Position = new Vector2(balloon.X * 16, balloon.Y * 16).Round();
            node.RegionRect = new Rect2(region.Position + new Vector2((int)(time * 2) % 2 * 24, 0), new Vector2(24, 40));
            node.Offset = new Vector2(-12, -54 + MathF.Round(MathF.Sin(time * 1.6f) * 2));
        }

        foreach (int gone in balloons.Keys.Where(id => !seen.Contains(id)).ToList())
        {
            balloons[gone].QueueFree();
            balloons.Remove(gone);
        }
    }

    private void DrawBombs(GameState state)
    {
        HashSet<int> seen = [];

        foreach (BombState bomb in state.Bombs.Where(bomb => bomb.Map == shownMap))
        {
            seen.Add(bomb.Id);

            if (!bombs.TryGetValue(bomb.Id, out Sprite2D? node))
            {
                bombs[bomb.Id] = node = new Sprite2D { Texture = art.Sheet, RegionEnabled = true, Position = new Vector2((bomb.X * 16) + 8, (bomb.Y * 16) + 8) };
                sorted.AddChild(node);
            }

            Rect2 region = art.Region("bomb");
            node.RegionRect = new Rect2(region.Position + new Vector2((int)(clock * 8) % 2 * 16, 0), new Vector2(16, 16));
        }

        foreach (int gone in bombs.Keys.Where(id => !seen.Contains(id)).ToList())
        {
            bombs[gone].QueueFree();
            bombs.Remove(gone);
        }
    }

    // Treasure marks lie flat on the ground, under everyone's feet, and each hunter's shows to all.
    private void DrawMarks(GameState state)
    {
        HashSet<string> seen = [];

        foreach (PlayerState player in state.Players.Values.Where(player => player.Connected && player.Treasure?.Map == shownMap))
        {
            seen.Add(player.Id);

            if (!crosses.TryGetValue(player.Id, out Sprite2D? node))
            {
                crosses[player.Id] = node = new Sprite2D { Texture = art.Get("treasure_mark"), Centered = false };
                marks.AddChild(node);
            }

            node.Position = new Vector2(player.Treasure!.X * 16, player.Treasure.Y * 16);
        }

        foreach (string gone in crosses.Keys.Where(id => !seen.Contains(id)).ToList())
        {
            crosses[gone].QueueFree();
            crosses.Remove(gone);
        }
    }

    // What a farmer has let into a tank swims, flutters or crawls about in it. Each hangs from the tank's own picture, so it is drawn just over the glass and goes when the tank does.
    private void DrawTanks(MapState map)
    {
        HashSet<int> seen = [];

        foreach ((int index, MapObject found) in kept)
        {
            if (found is not { Kind: ObjectKind.Placed, Contents: { } contents } || !found.Item.IsTank || !objects.TryGetValue(index, out (string Sprite, Sprite2D Node) tank))
            {
                continue;
            }

            seen.Add(index);
            string kept = string.Join(',', contents.Select(slot => slot?.Item));
            bool water = found.Item.HoldsWater;

            if (!tanks.TryGetValue(index, out (string Kept, ulong Tank, List<Sprite2D> Living) shown) || shown.Kept != kept || shown.Tank != tank.Node.GetInstanceId())
            {
                Empty(index);
                shown = (kept, tank.Node.GetInstanceId(), []);

                foreach (ItemStack? slot in contents)
                {
                    if (slot is null)
                    {
                        continue;
                    }

                    // An insect's picture holds two frames side by side, and only one is shown at a time.
                    Sprite2D living = water
                        ? new Sprite2D { Texture = art.Get(slot.Item.IsTankDecor ? slot.Item : "tank_" + slot.Item) }
                        : new Sprite2D { Texture = art.Sheet, RegionEnabled = true };
                    living.SetMeta("kind", slot.Item);
                    tank.Node.AddChild(living);
                    shown.Living.Add(living);
                }

                tanks[index] = shown;
            }

            for (int number = 0; number < shown.Living.Count; number++)
            {
                Sprite2D living = shown.Living[number];
                // Every one keeps its own pace, and no two tanks move together.
                float time = (clock * (0.9f + (number * 0.23f))) + (number * 2.1f) + (index % 7);

                if (water && living.GetMeta("kind").AsString().IsTankDecor)
                {
                    living.Position = new Vector2(0, -8);
                    continue;
                }

                if (water)
                {
                    living.Position = new Vector2(MathF.Round(MathF.Sin(time) * (2 + (number % 2))), -13.5f + ((number % 4) * 3) + MathF.Round(MathF.Sin(time * 2.3f) * 0.6f));
                    living.FlipH = MathF.Cos(time) < 0;
                    continue;
                }

                string kind = living.GetMeta("kind").AsString();
                Rect2 region = art.Region("tank_" + kind);
                Vector2 frame = new(region.Size.X / 2, region.Size.Y);
                bool crawls = kind is "ladybug" or "stag_beetle" or "glow_beetle" or "cricket" or "grasshopper" or "scarab" or "water_strider" or "mantis" or "rose_chafer" or "hercules_beetle" or "brass_scarab" or "walking_leaf" or "ember_beetle" or "tiger_beetle" or "frost_beetle" or "cave_weta" or "click_beetle" or "katydid";
                // Those on foot keep to the moss, and the rest flit about above it.
                living.Position = crawls
                    ? new Vector2(MathF.Round(MathF.Sin(time * 0.5f) * 3) + ((number - 1) * 2), -8.5f)
                    : new Vector2(MathF.Round(MathF.Sin(time) * 3) + ((number - 1) * 2), -14 + (number * 2) + MathF.Round(MathF.Sin(time * 2.7f)));
                living.FlipH = MathF.Cos(crawls ? time * 0.5f : time) < 0;
                living.RegionRect = new Rect2(region.Position + new Vector2((int)(time * (crawls ? 3 : 8)) % 2 * frame.X, 0), frame);
            }
        }

        foreach (int gone in tanks.Keys.Where(index => !seen.Contains(index)).ToList())
        {
            Empty(gone);
        }
    }

    // While someone paints at an easel, the finished scene on it gives way to a canvas that fills in as they work.
    private void DrawCanvases(GameState state, MapState map)
    {
        HashSet<int> seen = [];

        foreach (PlayerState painter in state.Players.Values.Where(player => player.Connected && player.Map == shownMap && player.Act == PlayerAct.Painting))
        {
            int index = map.Index(painter.Easel);

            if (map.ObjectAt(painter.Easel) is not { Kind: ObjectKind.Placed, Item: "easel" } || !objects.TryGetValue(index, out (string Sprite, Sprite2D Node) easel))
            {
                continue;
            }

            seen.Add(index);
            // A third each: bare sketch, sky and ground laid in, and the details.
            Texture2D stage = art.Get($"easel_stage{(painter.ActSeconds > 4 ? 0 : painter.ActSeconds > 2 ? 1 : 2)}");

            if (!canvases.TryGetValue(index, out Sprite2D? wet) || !IsInstanceValid(wet) || wet.GetParent() != easel.Node)
            {
                Dry(index);
                canvases[index] = wet = new Sprite2D { Centered = false, Offset = easel.Node.Offset };
                easel.Node.AddChild(wet);
            }

            wet.Texture = stage;
        }

        foreach (int gone in canvases.Keys.Where(index => !seen.Contains(index)).ToList())
        {
            Dry(gone);
        }
    }

    private void Dry(int index)
    {
        // An easel that has been drawn anew took the canvas with it.
        if (canvases.Remove(index, out Sprite2D? wet) && IsInstanceValid(wet))
        {
            wet.QueueFree();
        }
    }

    // A supply box with nothing yet in it for the day wears an alarm over its lid.
    private void DrawSupplyMarks(GameState state, MapState map)
    {
        foreach ((int index, MapObject found) in kept)
        {
            if (found.Kind != ObjectKind.Supplies || !objects.TryGetValue(index, out (string Sprite, Sprite2D Node) box))
            {
                continue;
            }

            bool empty = state.Villagers.TryGetValue(found.Text ?? "", out VillagerState? owner) && owner.Arrived && (owner.FedDay < state.World.Day || owner.Neglect > 0);
            Sprite2D? notice = box.Node.GetNodeOrNull<Sprite2D>("Notice");

            if (!empty)
            {
                notice?.QueueFree();
                continue;
            }

            if (notice is null)
            {
                notice = new Sprite2D { Name = "Notice", Texture = art.Get("fx_alert"), Material = unshaded, ZIndex = 20 };
                box.Node.AddChild(notice);
            }

            notice.Position = new Vector2(0, -art.Region(found.Item).Size.Y - 5 + MathF.Round(MathF.Sin((clock * 4f) + index)));
        }
    }

    // What stands in a vase fans out from its mouth, behind the vase itself so that the stalks go down into it, and nods a little in whatever air there is. Dried flowers are brown and hold still.
    private void DrawVases(MapState map)
    {
        HashSet<int> seen = [];

        foreach ((int index, MapObject found) in kept)
        {
            if (found is not { Kind: ObjectKind.Placed, Contents: not null } || !catalog.Vases.ContainsKey(found.Item) || !objects.TryGetValue(index, out (string Sprite, Sprite2D Node) vase))
            {
                continue;
            }

            IReadOnlyList<string> blooms = found.Blooms;

            if (blooms.Count == 0)
            {
                continue;
            }

            seen.Add(index);
            bool dried = found.IsDried;
            string kept = string.Join(',', blooms) + (dried ? "|dried" : "");

            if (!vases.TryGetValue(index, out (string Kept, ulong Vase, List<Sprite2D> Stems) shown) || shown.Kept != kept || shown.Vase != vase.Node.GetInstanceId())
            {
                Wither(index);
                shown = (kept, vase.Node.GetInstanceId(), []);

                for (int number = 0; number < blooms.Count; number++)
                {
                    Sprite2D stem = new() { Texture = art.Get("bloom_" + blooms[number]), Centered = false, Offset = new Vector2(-4, -8), ShowBehindParent = true, SelfModulate = dried ? new Color(0.78f, 0.62f, 0.46f) : Colors.White };
                    // The first stands tallest in the middle and the rest lean out on either side of it, lower as they go.
                    vase.Node.AddChild(stem);
                    shown.Stems.Add(stem);
                }

                vases[index] = shown;
            }

            float top = -art.Region(found.Item).Size.Y + 3;
            float mouth = found.Item switch { "posy_jar" => 14, "glazed_vase" => 10, _ => 15 };

            for (int number = 0; number < shown.Stems.Count; number++)
            {
                (int aside, int low) = (number % 5) switch { 0 => (0, 0), 1 => (-4, 2), 2 => (4, 2), 3 => (-6, 5), _ => (6, 5) };
                float nod = dried ? 0 : MathF.Round(MathF.Sin((clock * 1.7f) + (number * 1.9f) + (index % 11)) * 0.7f);
                shown.Stems[number].Position = new Vector2(aside + nod, top + mouth - 3 + low);
            }
        }

        foreach (int gone in vases.Keys.Where(index => !seen.Contains(index)).ToList())
        {
            Wither(gone);
        }
    }

    private void Wither(int index)
    {
        if (!vases.Remove(index, out (string Kept, ulong Vase, List<Sprite2D> Stems) shown))
        {
            return;
        }

        // A vase that has been drawn anew took its stems with it.
        foreach (Sprite2D stem in shown.Stems.Where(IsInstanceValid))
        {
            stem.QueueFree();
        }
    }

    // A blanket with food on it is shaken right out, its dishes down either side and room in the middle to sit.
    private void DrawSpreads(GameState state, MapState map)
    {
        HashSet<int> seen = [];

        foreach ((int index, MapObject found) in kept)
        {
            if (found is not { Kind: ObjectKind.Placed, Item: "picnic_blanket", Contents: { } dishes } || dishes.All(dish => dish is null))
            {
                continue;
            }

            seen.Add(index);
            string laid = $"{found.Dye}:{string.Join(',', dishes.Select(dish => dish?.Item))}";

            if (spreads.TryGetValue(index, out (string Laid, Sprite2D Cloth, Node2D Dishes) shown) && shown.Laid == laid)
            {
                continue;
            }

            Fold(index);
            Cell cell = map.CellAt(index);
            Vector2 middle = new((cell.X * 16) + 8, (cell.Y * 16) + 8);
            Sprite2D cloth = new() { Texture = art.Get("picnic_spread"), Position = middle, Modulate = found.Dye is { } dye ? Dyed(dye) ?? Colors.White : Colors.White };
            water.AddChild(cloth);
            // Sorted just in front of whoever sits in the middle.
            Node2D set = new() { Position = middle + new Vector2(0, 7) };
            sorted.AddChild(set);

            for (int slot = 0; slot < dishes.Count; slot++)
            {
                if (dishes[slot] is { } dish)
                {
                    set.AddChild(new Sprite2D { Texture = art.Get("spread_" + dish.Item), Centered = false, Position = new Vector2(slot % 2 == 0 ? -16 : 6, slot / 2 == 0 ? -15 : -6) });
                }
            }

            spreads[index] = (laid, cloth, set);
        }

        foreach (int gone in spreads.Keys.Where(index => !seen.Contains(index)).ToList())
        {
            Fold(gone);
        }
    }

    private void Fold(int index)
    {
        if (spreads.Remove(index, out (string Laid, Sprite2D Cloth, Node2D Dishes) shown))
        {
            shown.Cloth.QueueFree();
            shown.Dishes.QueueFree();
        }
    }

    private void Empty(int index)
    {
        if (!tanks.Remove(index, out (string Kept, ulong Tank, List<Sprite2D> Living) shown))
        {
            return;
        }

        foreach (Sprite2D living in shown.Living.Where(living => IsInstanceValid(living)))
        {
            living.QueueFree();
        }
    }

    // What stands on a pedestal floats over it, and a signpost's words show to whoever is near enough to read them.
    private void DrawShows(MapState map, PlayerState self)
    {
        HashSet<int> seen = [];

        foreach ((int index, MapObject found) in kept)
        {
            // A scarecrow wears its hat rather than showing it, and a bird feeder's food is in its tray.
            if (found is not { Kind: ObjectKind.Placed, Text: { } text } || found.Item is "scarecrow" or "bird_feeder")
            {
                continue;
            }

            Cell cell = map.CellAt(index);
            bool sign = found.Item == "signpost";

            if (sign && (MathF.Abs(cell.X + 0.5f - self.X) > 3.5f || MathF.Abs(cell.Y + 0.5f - self.Y) > 3.5f))
            {
                continue;
            }

            seen.Add(index);

            if (!shows.TryGetValue(index, out (string Text, Node2D Node) shownAt) || shownAt.Text != text)
            {
                shownAt.Node?.QueueFree();
                Node2D made = sign
                    ? new Node2D { ZIndex = 3 }
                    : new Sprite2D { Texture = art.Get("item_" + text), Scale = new Vector2(0.75f, 0.75f), Offset = new Vector2(0, -22) };

                if (sign)
                {
                    // Wrapping is asked for before the size, or one long line widens the label off to one side.
                    made.AddChild(new Label
                    {
                        Material = unshaded,
                        AutowrapMode = TextServer.AutowrapMode.WordSmart,
                        LabelSettings = new LabelSettings { Font = art.Lettering(6), FontSize = art.LetteringSize, LineSpacing = 0, OutlineSize = 3, OutlineColor = new Color(0.1f, 0.07f, 0.1f) },
                        Text = text,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Bottom,
                        Position = new Vector2(-48, -56),
                        Size = new Vector2(96, 30),
                    });
                }

                made.Position = new Vector2((cell.X * 16) + 8, ((cell.Y + 1) * 16) - 2);
                sorted.AddChild(made);
                shows[index] = (text, made);
            }
        }

        foreach (int gone in shows.Keys.Where(index => !seen.Contains(index)).ToList())
        {
            shows[gone].Node.QueueFree();
            shows.Remove(gone);
        }
    }

    // The flag to make for stands bright, the one after it faintly, and an arrow shows the way from the runner.
    private void DrawCourse(PlayerState self)
    {
        DashState? run = self.Dash?.Map == shownMap ? self.Dash : null;
        flag.Visible = run is not null && run.Next < run.Flags.Count - 1;
        following.Visible = run is not null && run.Next < run.Flags.Count - 2;
        pointer.Visible = false;

        if (run is null || run.Next >= run.Flags.Count)
        {
            return;
        }

        Vector2 At(Cell cell) => new((cell.X * 16) + 8, (cell.Y * 16) + 13);
        flag.Position = At(run.Flags[run.Next]);
        following.Position = At(run.Flags[Math.Min(run.Next + 1, run.Flags.Count - 1)]);
        Vector2 feet = new(self.X * 16, (self.Y * 16) - 6);
        Vector2 way = At(run.Flags[run.Next]) - new Vector2(0, 8) - feet;
        pointer.Visible = way.Length() > 40;
        pointer.Rotation = way.Angle();
        pointer.Position = feet + (way.Normalized() * 22);
    }

    // Insects come and go on the host's word, but nobody sees one pop into or out of the air: one that comes out where it can be seen flies in from beyond the edge of the screen, and one whose time is over flies off out of sight first. Those there as the map is first shown come with it, and one netted goes into the net.
    private void DrawCritters(GameState state, Rect2 view, float delta)
    {
        HashSet<int> seen = [];
        bool fresh = !crittersShown;
        crittersShown = true;
        Rect2 sight = view.Grow(16);

        foreach (CritterState critter in state.Critters.Where(critter => critter.Map == shownMap))
        {
            seen.Add(critter.Id);
            Rect2 region = art.Region("critter_" + critter.Kind);
            Vector2 frame = new(region.Size.X / 2, region.Size.Y);
            Vector2 target = new(critter.X * 16, critter.Y * 16);

            if (!critters.TryGetValue(critter.Id, out Sprite2D? node))
            {
                Vector2 start = target;

                if (!fresh && sight.HasPoint(target))
                {
                    start = Beyond(target, view);
                    arriving.Add(critter.Id);
                }

                critters[critter.Id] = node = new Sprite2D { Texture = art.Sheet, RegionEnabled = true, Position = start };
                node.AddChild(new Sprite2D { Name = "CritterShadow", Texture = art.Get("shadow"), Scale = new Vector2(0.45f, 0.6f), ShowBehindParent = true });
                sorted.AddChild(node);

                // These give themselves away in the dark.
                if (critter.Kind is "firefly" or "glow_beetle" or "lantern_bug" or "ember_beetle")
                {
                    PointLight2D lamp = new() { Texture = glow, TextureScale = 0.3f, Color = critter.Kind is "lantern_bug" or "ember_beetle" ? new Color(1, 0.7f, 0.35f) : new Color(0.8f, 1, 0.5f), Energy = 0, Position = new Vector2(0, critter.Kind == "firefly" ? -12 : -4) };
                    node.AddChild(lamp);
                    lamps.Add(lamp);
                }
            }

            if (arriving.Contains(critter.Id))
            {
                node.FlipH = target.X < node.Position.X;
                node.Position = node.Position.MoveToward(target, wingSpeed * delta);

                if (node.Position.DistanceTo(target) < 2)
                {
                    arriving.Remove(critter.Id);
                }
            }
            else
            {
                node.Position = node.Position.Lerp(target, 0.5f);
                node.FlipH = critter.DriftX < 0;
            }

            // A walker stands with its feet on its tile; the rest hover and bob well clear of the shadow they throw.
            node.Offset = catalog.Critters.FirstOrDefault(info => info.Id == critter.Kind)?.Crawls == true ? new Vector2(0, -6) : new Vector2(0, -14 + (MathF.Sin((clock * 5) + critter.Id) * 2));
            node.RegionRect = new Rect2(region.Position + new Vector2((int)((clock * 7) + critter.Id) % 2 * frame.X, 0), frame);
        }

        foreach (int gone in critters.Keys.Where(id => !seen.Contains(id)).ToList())
        {
            Sprite2D node = critters[gone];
            critters.Remove(gone);
            arriving.Remove(gone);
            List<Vector2> people = [.. state.Players.Values.Where(player => player.Connected && player.Map == shownMap).Select(player => new Vector2(player.X * 16, player.Y * 16))];
            bool netted = state.Players.Values.Any(player => player.Map == shownMap && player.Held == "net" && new Vector2(player.X * 16, player.Y * 16).DistanceTo(node.Position) < 40);

            if (netted || !sight.HasPoint(node.Position))
            {
                node.QueueFree();
                continue;
            }

            Vector2 from = people.Count == 0 ? node.Position + Vector2.Down : people.MinBy(person => person.DistanceTo(node.Position));
            Vector2 away = from.DistanceTo(node.Position) < 1 ? Vector2.Right : (node.Position - from).Normalized();
            departing.Add((node, (away + Vector2.Up).Normalized()));
        }

        for (int index = departing.Count - 1; index >= 0; index--)
        {
            (Sprite2D node, Vector2 away) = departing[index];
            node.Position += away * wingSpeed * delta;
            node.FlipH = away.X < 0;

            if (!sight.HasPoint(node.Position))
            {
                node.QueueFree();
                departing.RemoveAt(index);
            }
        }
    }

    // The nearest place just past the edge of the screen to a point on it.
    private Vector2 Beyond(Vector2 point, Rect2 view)
    {
        float margin = 24;
        (float Gap, Vector2 Place)[] edges =
        [
            (point.X - view.Position.X, new Vector2(view.Position.X - margin, point.Y)),
            (view.End.X - point.X, new Vector2(view.End.X + margin, point.Y)),
            (point.Y - view.Position.Y, new Vector2(point.X, view.Position.Y - margin)),
            (view.End.Y - point.Y, new Vector2(point.X, view.End.Y + margin)),
        ];

        return edges.MinBy(edge => edge.Gap).Place;
    }

    private void DrawBirds(GameState state)
    {
        HashSet<int> seen = [];

        foreach (BirdState bird in state.Birds.Where(bird => bird.Map == shownMap))
        {
            seen.Add(bird.Id);

            if (!birds.TryGetValue(bird.Id, out Sprite2D? node))
            {
                // It sits on the tray, in front of the feeder, and faces a way of its own.
                birds[bird.Id] = node = new Sprite2D { Texture = art.Get("bird_" + bird.Kind), Position = new Vector2((bird.X * 16) + 8, (bird.Y * 16) - 4), ZIndex = 1, FlipH = bird.Id % 2 == 0 };
                sorted.AddChild(node);
            }

            node.Offset = new Vector2(0, MathF.Sin((clock * 4) + bird.Id) > 0.92f ? -1 : 0);

            // Now and then it pecks twice or so at the tray; a hummingbird never stops beating its wings.
            bool busy = bird.Kind == "hummingbird" || MathF.Sin((clock * 1.3f) + (bird.Id * 2.3f)) > 0.75f;
            bool down = busy && (int)(clock * (bird.Kind == "hummingbird" ? 14 : 5)) % 2 == 0;
            node.Texture = art.Get(down ? $"bird_{bird.Kind}_peck" : $"bird_{bird.Kind}");
        }

        foreach (int gone in birds.Keys.Where(id => !seen.Contains(id)).ToList())
        {
            birds[gone].QueueFree();
            birds.Remove(gone);
        }
    }

    private void DrawArrows(GameState state)
    {
        HashSet<int> seen = [];

        foreach (ArrowState arrow in state.Arrows.Where(arrow => arrow.Map == shownMap))
        {
            seen.Add(arrow.Id);

            if (!arrows.TryGetValue(arrow.Id, out Sprite2D? node))
            {
                arrows[arrow.Id] = node = new Sprite2D { Texture = art.Get(arrow.Kind != "arrow" && art.Has("fx_" + arrow.Kind) ? "fx_" + arrow.Kind : "fx_arrow"), ZIndex = 2, Rotation = MathF.Atan2(arrow.DriftY, arrow.DriftX) };
                sorted.AddChild(node);
            }

            node.Position = new Vector2(arrow.X * 16, arrow.Y * 16);
        }

        foreach (int gone in arrows.Keys.Where(id => !seen.Contains(id)).ToList())
        {
            arrows[gone].QueueFree();
            arrows.Remove(gone);
        }
    }

    private void DrawShots(GameState state)
    {
        HashSet<int> seen = [];

        foreach (ShotState shot in state.Shots.Where(shot => shot.Map == shownMap))
        {
            seen.Add(shot.Id);

            if (!shots.TryGetValue(shot.Id, out Sprite2D? node))
            {
                shots[shot.Id] = node = new Sprite2D { ZIndex = 2, Material = shot.Kind == "ember" ? unshaded : null, Position = new Vector2(shot.X * 16, shot.Y * 16) };
                sorted.AddChild(node);
            }

            node.Texture = art.Get((int)(clock * 8) % 2 == 0 ? "shot_" + shot.Kind : $"shot_{shot.Kind}_1");
            node.Position = node.Position.Lerp(new Vector2(shot.X * 16, shot.Y * 16), 0.6f);
        }

        foreach (int gone in shots.Keys.Where(id => !seen.Contains(id)).ToList())
        {
            shots[gone].QueueFree();
            shots.Remove(gone);
        }
    }

    // The floats of anglers and what is waiting to be collected.
    private void DrawExtras(GameState state, MapState map)
    {
        HashSet<string> seen = seenExtras;
        seen.Clear();

        foreach ((int index, MapObject machine) in kept)
        {
            if (machine is { Making: not null, Age: <= 0 })
            {
                Cell cell = map.CellAt(index);
                Waiting(Cached("made:", index), Cached("item_", machine.Making), new Vector2((cell.X * 16) + 8, (cell.Y * 16) - 12), index, seen);
            }
        }

        // A nursery with a gem in it twinkles, faster once the copy is grown.
        foreach ((int index, MapObject nursery) in kept)
        {
            if (nursery is { Item: "gem_nursery", Making: not null })
            {
                Cell cell = map.CellAt(index);
                Sprite2D twinkle = Extra(Cached("twinkle:", index), Cached("fx_twinkle_", (int)((clock * (nursery.Age <= 0 ? 9 : 4)) + index) % 12), seen);
                twinkle.ZIndex = 0;
                // Sorted from just in front of the nursery, and drawn up over its bell.
                twinkle.Position = new Vector2((cell.X * 16) + 8, (cell.Y * 16) + 14);
                twinkle.Offset = new Vector2(0, -15);
            }
        }

        // Each updraft is a column of rising wind, sorted as though it stood on its tile.
        foreach (Warp draft in map.Warps)
        {
            if (draft.Map != map.Id)
            {
                continue;
            }

            Sprite2D column = Extra(Cached("draft:", map.Index(draft.From)), Cached("updraft_", (int)((clock * 8) + draft.From.X) % 4), seen);
            column.ZIndex = 0;
            column.Position = new Vector2((draft.From.X * 16) + 8, (draft.From.Y * 16) + 10);
            column.Offset = new Vector2(0, -11);
        }

        foreach (AnimalState animal in state.Animals)
        {
            if (animal.Ready && animal.Map == shownMap)
            {
                Waiting(Cached("given:", animal.Id), Cached("item_", catalog.Animals[animal.Kind].Product), new Vector2(animal.X * 16, (animal.Y * 16) - 24), animal.Id, seen);
            }
        }

        if (Home(state) is not null)
        {
            foreach (SlimeState slime in state.Slimes)
            {
                if (slime.Ready)
                {
                    Waiting(Cached("given:", slime.Id), Cached("item_", catalog.Slimes.First(known => known.Id == slime.Colour).Product), new Vector2(slime.X * 16, (slime.Y * 16) - 20), slime.Id, seen);
                }
            }
        }

        foreach ((string area, ShoalState shoal) in state.Shoals)
        {
            if (map.Has(area) && map.HoldsArea(area))
            {
                Sprite2D stir = Extra(Cached("shoal:", area), Cached("shoal_", (int)(clock * 8) % 8), seen);
                stir.ZIndex = 0;
                stir.Position = Waterborne(new Vector2((shoal.X * 16) + 8, (shoal.Y * 16) + 6), new Vector2(0, 2), new Vector2(13, 7));
            }
        }

        foreach ((string area, ShoalState glint) in state.Glints)
        {
            if (map.Has(area) && map.HoldsArea(area))
            {
                Sprite2D wink = Extra(Cached("glint:", area), Cached("glint_", (int)(clock * 7) % 6), seen);
                wink.ZIndex = 0;
                wink.Position = Waterborne(new Vector2((glint.X * 16) + 8, (glint.Y * 16) + 8), new Vector2(0, 3), new Vector2(8, 5));
            }
        }

        foreach (PlayerState player in state.Players.Values)
        {
            if (player.Connected && player.Map == shownMap && player.Activity is PlayerActivity.Casting or PlayerActivity.Reeling)
            {
                Sprite2D bobber = Extra(Cached("bobber:", player.Id), "bobber", seen);
                bool biting = player.Activity == PlayerActivity.Reeling;
                bobber.Position = Waterborne(new Vector2((player.Bobber.X * 16) + 8, (player.Bobber.Y * 16) + 8), Vector2.Zero, new Vector2(3, 4)) + new Vector2(0, MathF.Sin(clock * (biting ? 18 : 3)));

                Line2D cord = Cord(bobber);
                ActorSprite? angler = playerKeys.TryGetValue(player.Id, out (Appearance Look, string Key) known) ? actors.GetValueOrDefault(known.Key) : null;
                cord.Visible = angler?.Tip is not null;

                if (angler?.Tip is { } tip)
                {
                    // Slack while waiting, and drawn straight once something is on it.
                    Vector2 from = angler.Position + tip - bobber.Position;
                    Vector2 to = new(0, -3);
                    cord.Points = [from, ((from + to) / 2) + new Vector2(0, biting ? 0 : 3), to];
                }
            }
        }

        leavingExtras.Clear();

        foreach (string id in extras.Keys)
        {
            if (!seen.Contains(id))
            {
                leavingExtras.Add(id);
            }
        }

        foreach (string id in leavingExtras)
        {
            extras[id].QueueFree();
            extras.Remove(id);
        }
    }

    private string Cached(string prefix, int number)
    {
        if (!numbered.TryGetValue((prefix, number), out string? text))
        {
            numbered[(prefix, number)] = text = prefix + number;
        }

        return text;
    }

    private string Cached(string prefix, string tail)
    {
        if (!joined.TryGetValue((prefix, tail), out string? text))
        {
            joined[(prefix, tail)] = text = prefix + tail;
        }

        return text;
    }

    // Where a picture goes so that the part of it that sits in the water, set off from its middle, is clear of the banks.
    private Vector2 Waterborne(Vector2 position, Vector2 sits, Vector2 reach)
        => waters.Clear(position + sits, reach, 10) - sits;

    private void Waiting(string id, string sprite, Vector2 position, int phase, HashSet<string> seen)
    {
        Sprite2D node = Extra(id, sprite, seen);
        node.Scale = new Vector2(0.7f, 0.7f);
        node.Position = position + new Vector2(0, MathF.Sin((clock * 3) + phase) * 1.5f);
    }

    // The line to a float belongs to the float, and goes when it does.
    private Line2D Cord(Sprite2D bobber)
    {
        if (bobber.GetChildOrNull<Line2D>(0) is { } made)
        {
            return made;
        }

        Line2D cord = new() { Width = 0.5f, DefaultColor = new Color("ece8da", 0.9f) };
        bobber.AddChild(cord);
        return cord;
    }

    private Sprite2D Extra(string id, string sprite, HashSet<string> seen)
    {
        seen.Add(id);

        if (!extras.TryGetValue(id, out Sprite2D? node))
        {
            extras[id] = node = new Sprite2D { ZIndex = 2 };
            sorted.AddChild(node);
        }

        node.Texture = art.Get(sprite);
        return node;
    }

    private void Frame(GameState state, MapState map, PlayerState self, float delta)
    {
        Vector2 view = GetViewportRect().Size;
        Vector2 size = new(map.Width * 16, map.Height * 16);
        Vector2 wanted = new(self.X * 16, (self.Y * 16) - 8);
        Vector2 framed = new(
            size.X <= view.X ? size.X / 2 : Math.Clamp(wanted.X, view.X / 2, size.X - (view.X / 2)),
            size.Y <= view.Y ? size.Y / 2 : Math.Clamp(wanted.Y, view.Y / 2, size.Y - (view.Y / 2)));
        raised = Mathf.MoveToward(raised, Rise(state, self, framed.Y - (view.Y / 2), view.Y - Covered), delta * (art.Access.ReducedMotion ? 4000 : 400));
        camera.Position = (framed + new Vector2(0, raised)).Round();
        shakeLeft = MathF.Max(0, shakeLeft - delta);
        float fading = shakeLeft / MathF.Max(0.01f, shakeTotal);
        camera.Offset = shakeLeft > 0 ? new Vector2(MathF.Round(MathF.Sin(clock * 95) * shakePower * fading), MathF.Round(MathF.Cos(clock * 83) * shakePower * fading)) : Vector2.Zero;
    }

    // While a talk covers the foot of the screen, the view moves down the map until both of those talking stand clear of it, though never so far that the one further up leaves the top.
    private float Rise(GameState state, PlayerState self, float top, float clear)
    {
        if (Covered <= 0 || self.Conversation is not { } talk)
        {
            return 0;
        }

        float other = state.Villagers.GetValueOrDefault(talk.Villager) is { } villager && villager.Map == self.Map ? villager.Y : self.Y;
        float lowest = (MathF.Max(self.Y, other) * 16) + 6;
        float highest = (MathF.Min(self.Y, other) * 16) - 30;
        return Math.Clamp(lowest - (top + clear), 0, MathF.Max(0, highest - top));
    }

    // Indoors takes a little of the sky's color by day, and is left to its lamps and hearth once it is dark.
    private Color Sheltered()
        => (new Color(1, 0.95f, 0.87f) * Colors.White.Lerp(outdoors, 0.35f)).Lerp(new Color(0.55f, 0.43f, 0.46f), Math.Clamp((0.9f - outdoors.Luminance) * 2.5f, 0, 1));

    private void Shade(GameState state, MapState map, float delta)
    {
        Color color;
        Color wanted = DayPhase.Tint(state.Minutes, map.Snowbound(state.World.Season, watching));

        // The moon's light comes in as the dusk falls, and the darkest nights are the darker for having none.
        float night = DayPhase.Nightfall(state.Minutes);

        if (night > 0)
        {
            float glow = state.World.Moon.Glow;
            wanted = wanted.Lerp(glow < 0 ? wanted.Lerp(Colors.Black, -glow) : wanted.Lerp(new Color(0.42f, 0.48f, 0.7f), glow), night);
        }

        // The light follows the clock, and the view eases into it over a couple of seconds when a place or a day is changed.
        outdoors = shaded ? outdoors.Lerp(wanted, Math.Min(1, delta * 1.5f)) : wanted;
        shaded = true;

        if (map.IsIndoors)
        {
            color = map.Id.IsMine ? new Color(0.62f, 0.58f, 0.74f) : map.Id.IsBarrow ? new Color(0.78f, 0.68f, 0.6f)
                : map.Id.IsVault ? new Color(0.62f, 0.68f, 0.8f)
                : map.Id == "reef" ? new Color(0.6f, 0.8f, 0.96f)
                : map.Id.IsRoom || map.Id is "greenhouse" or "coop" or "barn" ? Sheltered()
                : new Color(1, 0.95f, 0.87f);
        }
        else
        {
            color = outdoors;

            if (map.Falling(state.World.Weather, watching) is Weather.Rain or Weather.Storm)
            {
                // Cloud takes less from a light that is already low, or a wet evening could not be seen in.
                color *= Colors.White.Lerp(new Color(0.66f, 0.72f, 0.88f), Math.Clamp(outdoors.Luminance, 0.3f, 1));
            }

            // The glow of the lava keeps the volcano warm, and never quite dark.
            if (watching == "volcano")
            {
                color = color.Lerp(new Color(1, 0.7f, 0.55f), 0.35f);
            }

            // The northern lights wash the night with green.
            if (state.Overhead == SkyEvent.Aurora)
            {
                color = color.Lerp(new Color(0.3f, 0.6f, 0.54f), 0.55f);
            }
        }

        light.Color = color;

        // The aether lamps light themselves as the day draws in.
        foreach (Sprite2D post in aetherLamps)
        {
            if (IsInstanceValid(post))
            {
                post.Texture = art.Get(Capped(state.Phase == DayPhase.Evening ? "aether_lamp_lit" : "aether_lamp"));
            }
        }

        // The beacon burns through the evening once it has been lit.
        if (buildings.TryGetValue("lighthouse", out Sprite2D? tower) && IsInstanceValid(tower))
        {
            bool burning = state.World.BeaconLit && state.Phase == DayPhase.Evening;
            tower.Texture = art.Get(Capped(burning ? "lighthouse_lit" : "lighthouse"));

            if (beacon is not null && IsInstanceValid(beacon))
            {
                beacon.Energy = burning ? 1.2f : 0;
            }
        }

        // Lamps only show once the light dims, which it does for the evening.
        float dark = 1 - color.Luminance;
        lamps.RemoveAll(lamp => !IsInstanceValid(lamp));
        aetherLamps.RemoveAll(post => !IsInstanceValid(post));

        // The windows of houses glow once the light has dimmed.
        float glowing = Math.Clamp((dark - 0.25f) * 6.5f, 0, 1);
        lava.Light(glowing);
        windows.RemoveAll(window => !IsInstanceValid(window));

        foreach (Sprite2D window in windows)
        {
            window.Visible = glowing > 0 && !Turned(state, window);
            window.Modulate = new Color(1, 1, 1, glowing);
        }

        // Daylight falls through the windows of a room in slanting beams, paler under cloud and gone by the evening.
        float day = Math.Clamp((outdoors.Luminance - 0.64f) * 3, 0, 1) * (map.Falling(state.World.Weather, watching) is Weather.Rain or Weather.Storm ? 0.4f : 1);
        beams.RemoveAll(beam => !IsInstanceValid(beam));

        foreach (Sprite2D beam in beams)
        {
            beam.Visible = day > 0;
            beam.Modulate = new Color(1, 1, 1, day);
        }

        LookOut(state);

        // Flames never burn quite steadily, each in its own rhythm.
        for (int index = 0; index < lamps.Count; index++)
        {
            float flicker = 1 + (0.07f * MathF.Sin((clock * 11) + (index * 2.3f))) + (0.05f * MathF.Sin((clock * 17.3f) + (index * 5.1f)));
            lamps[index].Energy = Math.Clamp((dark - 0.1f) * 2.2f, 0, 0.9f) * flicker;
        }

        Night = map.IsIndoors ? 0 : Math.Clamp((dark - 0.4f) * 3, 0, 1);

        // The fires themselves lick about, and the few other things that stir do so at their own pace, neighbours out of step.
        stirring.RemoveAll(thing => !IsInstanceValid(thing.Node));

        for (int index = 0; index < stirring.Count; index++)
        {
            (Sprite2D node, Texture2D[] frames, float pace) = stirring[index];
            node.Texture = frames[((int)(clock * pace) + index) % frames.Length];
        }

        flag.Texture = following.Texture = art.Get((int)(clock * 3) % 2 == 0 ? "race_flag" : "race_flag_1");
    }
}
