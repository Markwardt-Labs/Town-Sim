namespace Markwardt.TownSim;

/// <summary>Soft shadows on the ground under trees, bushes, buildings and the things that stand in the open, each centred under its thing, and longer or shorter with the sun: long in the morning, short in the afternoon and longest at dusk. They are purely cosmetic, drawn on each machine alone, under everything that stands.</summary>
internal sealed partial class ShadowLayer(IArt art) : Node2D
{
    private readonly List<Patch> patches = [];
    private readonly StyleBoxTexture block = new();
    private readonly HashSet<string> poles = ["lamp_post", "lantern_post", "torch", "tiki_torch", "wisp_lantern", "starfish_mobile", "signpost", "scarecrow", "scarecrow_bare", "harbor_lamp", "star_lamp", "lightning_rod", "windcatcher", "weathervane", "whale_vane", "pinwheel", "race_post", "champion_standard", "aether_lamp", "gear_lamp", "aurel_pillar"];
    private readonly HashSet<string> lumps = ["rock", "stump", "barrel", "chest", "crate", "furnace", "sawmill", "workbench", "bench", "keg", "cask", "drying_rack", "drying_rack_full", "well", "loom", "cheese_press", "mayo_maker", "preserves_jar", "seed_maker", "bee_house", "bug_hotel", "kiln", "fish_smoker", "oil_press", "mill", "cauldron", "cauldron_brewing", "compost_bin", "recycling_machine", "worm_bin", "hay_bale", "mushroom_log", "stone_lantern", "bird_bath", "fountain", "sundial", "gnome", "topiary", "farm_stand", "founder_statue", "slime_statue", "coral_lamp", "firefly_jar", "harvest_golem", "potters_wheel", "dye_vat", "garden_urn", "clay_pot", "ice_sculpture", "obsidian_obelisk", "snowman_1", "snowman_2", "snowman_3", "milk_churn", "feed_sack", "water_trough", "gem_nursery", "cairn", "smokehouse", "smoke_shed", "water_mill", "hay_loft", "stable_stall", "orchard_shed", "well_house", "cistern", "flower_press", "aether_condenser", "salvage_sorter", "stove", "oven", "dog_house", "cat_tree", "tiered_fountain", "lion_fountain", "hare_statue", "heron_statue", "knight_statue", "angel_statue", "farmer_statue", "dragon_statue", "iron_lamp", "paper_lamp", "crystal_lamp", "mushroom_lamp", "bamboo_lamp", "copper_lamp", "flower_arch"];
    private Rect2 covered;
    private bool primed;

    /// <summary>Gets how many shadows are laid.</summary>
    public int Count => patches.Count;

    /// <summary>Gets how strong the shadows are now, from 0 for none to 1 for a bright morning.</summary>
    public float Strength { get; private set; }

    /// <summary>Gets how low the sun is and how long the shadows are now, easing between the looks of the phases.</summary>
    public Slant Aim { get; private set; } = new(1, 1.25f);

    /// <inheritdoc />
    public override void _Ready()
    {
        block.Texture = art.Sheet;
        block.RegionRect = art.Region("shadow_house");
        block.SetTextureMarginAll(5);
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        foreach (Patch patch in patches)
        {
            Rect2 area = patch.Area(Aim);

            if (!area.Intersects(covered))
            {
                continue;
            }

            if (patch.Sprite == "shadow_house")
            {
                DrawStyleBox(block, area);
            }
            else
            {
                DrawTextureRect(art.Get(patch.Sprite), area, false);
            }
        }
    }

    /// <summary>Gets where a shadow lies now.</summary>
    /// <param name="index">Which shadow, in the order they were laid.</param>
    /// <returns>The area in pixels.</returns>
    public Rect2 Area(int index)
        => patches[index].Area(Aim);

    /// <summary>Gets how much light there is to cast a shadow.</summary>
    /// <param name="phase">The part of the day.</param>
    /// <param name="weather">The weather.</param>
    /// <param name="map">The map shown.</param>
    /// <returns>A strength from 0, with 1 for a bright morning. Rooms, caves and rain have none.</returns>
    public float Light(DayPhase phase, Weather weather, MapState map)
        => map.IsIndoors || weather is Weather.Rain or Weather.Storm
            ? 0
            : (phase switch { DayPhase.Morning => 1, DayPhase.Afternoon => 0.85f, _ => 0.3f }) * (weather == Weather.Snow ? 0.6f : 1);

    /// <summary>Gets how low the sun is and how long the shadows are.</summary>
    /// <param name="phase">The part of the day.</param>
    /// <param name="map">The map shown.</param>
    /// <returns>Low with long shadows in the morning, high with short ones in the afternoon, low with the longest in the evening, and plain in a room or a mine.</returns>
    public Slant Slanting(DayPhase phase, MapState map)
        => map.IsIndoors
            ? new Slant(0, 1)
            : phase switch
            {
                DayPhase.Morning => new Slant(1, 1.25f),
                DayPhase.Afternoon => new Slant(0.3f, 0.8f),
                _ => new Slant(1, 1.7f),
            };

    /// <summary>Forgets every shadow.</summary>
    public void Clear()
    {
        Uproot();
        primed = false;
    }

    /// <summary>Takes up every shadow to be laid anew on the same map, leaving the light to carry on easing from where it is.</summary>
    public void Uproot()
    {
        patches.Clear();
        covered = default;
    }

    /// <summary>Lays the shadow of a tree, a bush, a pole, a rock, a length of fence or any other thing that stands in the open, and nothing for any other picture.</summary>
    /// <param name="sprite">The picture of the thing.</param>
    /// <param name="feet">The middle of the foot of the thing.</param>
    public void Plant(string sprite, Vector2 feet)
    {
        // Another look of an ornament stands as the ornament does.
        if (sprite.IndexOf("_look", StringComparison.Ordinal) is > 0 and int look)
        {
            sprite = sprite[..look];
        }

        bool tree = sprite.StartsWith("tree_", StringComparison.Ordinal) && !sprite.StartsWith("tree_tea", StringComparison.Ordinal);

        if (tree || sprite.StartsWith("bush", StringComparison.Ordinal) || sprite.StartsWith("tree_tea", StringComparison.Ordinal))
        {
            string name = tree ? "shadow_tree" : "shadow_bush";
            float wide = art.Region(sprite).Size.X;
            Vector2 size = (art.Region(name).Size * wide / (tree ? 48 : wide > 16 ? 32 : 22)).Round();
            patches.Add(new Patch(name, feet, size));
        }
        else if (sprite.StartsWith("fence", StringComparison.Ordinal) || sprite.Contains("_fence", StringComparison.Ordinal))
        {
            // Nearly a tile wide and low, so that the shadows of a run read as one strip.
            patches.Add(new Patch("shadow_rock", feet, new Vector2(15, 6)));
        }
        else if (poles.Contains(sprite))
        {
            Vector2 picture = art.Region(sprite).Size;
            patches.Add(new Patch("shadow_pole", feet, new Vector2(picture.Y * 0.75f, 4 + (picture.X * 0.1f)).Round()));
        }
        else if (lumps.Contains(sprite) || sprite.StartsWith("gem_nursery_", StringComparison.Ordinal) || sprite.StartsWith("ore_", StringComparison.Ordinal) || sprite.StartsWith("giant_", StringComparison.Ordinal))
        {
            Vector2 picture = art.Region(sprite).Size;
            Vector2 size = new((picture.X * 0.8f) + (picture.Y * 0.25f), Math.Clamp((picture.X * 0.35f) + (picture.Y * 0.08f), 6, 16));
            patches.Add(new Patch("shadow_rock", feet, size.Round()));
        }
        else
        {
            return;
        }

        covered = default;
    }

    /// <summary>Lays the small shadow of something lying to be picked up, which would otherwise seem to float.</summary>
    /// <param name="feet">The middle of the foot of the tile it lies on.</param>
    public void Rest(Vector2 feet)
    {
        patches.Add(new Patch("shadow_rock", feet - new Vector2(0, 1), new Vector2(11, 5)));
        covered = default;
    }

    /// <summary>Lays the shadow of a building along its front, centred under it.</summary>
    /// <param name="feet">The middle of the foot of the building.</param>
    /// <param name="footprint">The ground it stands on, in pixels.</param>
    /// <param name="wide">How wide its picture is.</param>
    public void Building(Vector2 feet, Vector2 footprint, float wide)
    {
        float half = MathF.Max(footprint.X, wide) / 2;
        float bottom = feet.Y + 3;
        float top = feet.Y - (footprint.Y * 0.7f) + 8;
        patches.Add(new Patch("shadow_house", new Vector2(feet.X - half, top), new Vector2(half * 2, bottom - top)));
        covered = default;
    }

    /// <summary>Eases the strength and the slant, and draws again when either has changed or the view has moved past what was drawn.</summary>
    /// <param name="view">The area seen, in pixels.</param>
    /// <param name="wanted">The strength to ease toward, which snaps on the first call after a clear.</param>
    /// <param name="slant">The slant to ease toward, which snaps on the first call after a clear.</param>
    /// <param name="delta">The seconds since the last call.</param>
    public void Step(Rect2 view, float wanted, Slant slant, float delta)
    {
        Slant before = Aim;
        Strength = primed ? Mathf.MoveToward(Strength, wanted, delta * 0.7f) : wanted;
        Aim = primed ? new Slant(Mathf.MoveToward(before.Low, slant.Low, delta * 1.2f), Mathf.MoveToward(before.Length, slant.Length, delta * 0.6f)) : slant;
        primed = true;
        Visible = Strength > 0.01f;
        Modulate = Colors.White with { A = Strength };

        if (Aim != before)
        {
            covered = default;
        }

        if (Visible && !covered.Encloses(view))
        {
            covered = view.Grow(96);
            QueueRedraw();
        }
    }

    /// <summary>How low the sun is and how long the shadows are.</summary>
    /// <param name="Low">How low the sun is, from 0 overhead, when a shadow lies furthest below the foot of its thing, to 1 at the horizon.</param>
    /// <param name="Length">How long they are, where a bright morning is 1.25.</param>
    internal readonly record struct Slant(float Low, float Length);

    /// <summary>One shadow: its picture, where its thing stands and its size at a bright morning.</summary>
    private readonly record struct Patch(string Sprite, Vector2 Feet, Vector2 Size)
    {
        /// <summary>Gets where and how big the shadow lies under a slant.</summary>
        /// <param name="slant">The slant of the shadows.</param>
        /// <returns>The area in pixels.</returns>
        public Rect2 Area(Slant slant)
        {
            float stretch = 0.5f + (0.4f * slant.Length);
            float drop = 1 - slant.Low;

            if (Sprite == "shadow_house")
            {
                return new Rect2(Feet.Round(), Size + new Vector2(0, drop * 3));
            }

            // An even width keeps the shadow's middle on the foot, which is on a pixel's edge.
            Vector2 size = new(MathF.Round(Size.X * stretch / 2) * 2, MathF.Round(Size.Y));
            // Its middle lies at the foot of the thing, which hides the far half: a shadow wholly below the foot reads as the thing hovering over it.
            Vector2 middle = Feet + new Vector2(0, (drop * Size.Y * 0.15f) - 1);
            return new Rect2((middle - (size / 2)).Round(), size);
        }
    }
}
