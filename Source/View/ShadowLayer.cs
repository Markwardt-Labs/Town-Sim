namespace Markwardt.TownSim;

/// <summary>Soft shadows on the ground beside trees, bushes and buildings, thrown toward the lower right as if the light came from the top left. They are purely cosmetic, drawn on each machine alone, under everything that stands.</summary>
internal sealed partial class ShadowLayer(IArt art) : Node2D
{
    private readonly List<Patch> patches = [];
    private readonly StyleBoxTexture block = new();
    private Rect2 covered;
    private bool primed;

    /// <summary>Gets how many shadows are laid.</summary>
    public int Count => patches.Count;

    /// <summary>Gets how strong the shadows are now, from 0 for none to 1 for a bright morning.</summary>
    public float Strength { get; private set; }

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
        foreach (Patch patch in patches.Where(patch => patch.Area.Intersects(covered)))
        {
            if (patch.Sprite == "shadow_house")
            {
                DrawStyleBox(block, patch.Area);
            }
            else
            {
                DrawTextureRect(art.Get(patch.Sprite), patch.Area, false);
            }
        }
    }

    /// <summary>Gets how much light there is to cast a shadow.</summary>
    /// <param name="phase">The part of the day.</param>
    /// <param name="weather">The weather.</param>
    /// <param name="map">The map shown.</param>
    /// <returns>A strength from 0, with 1 for a bright morning. Rooms, caves and rain have none.</returns>
    public float Light(DayPhase phase, Weather weather, MapState map)
        => map.IsIndoors || weather is Weather.Rain or Weather.Storm
            ? 0
            : (phase switch { DayPhase.Morning => 1, DayPhase.Afternoon => 0.85f, _ => 0.3f }) * (weather == Weather.Snow ? 0.6f : 1);

    /// <summary>Forgets every shadow.</summary>
    public void Clear()
    {
        patches.Clear();
        covered = default;
        primed = false;
    }

    /// <summary>Lays the shadow of a tree or a bush, and nothing for any other picture.</summary>
    /// <param name="sprite">The picture of the thing.</param>
    /// <param name="feet">The middle of the foot of the thing.</param>
    public void Plant(string sprite, Vector2 feet)
    {
        bool tree = sprite.StartsWith("tree_", StringComparison.Ordinal);

        if (!tree && !sprite.StartsWith("bush", StringComparison.Ordinal))
        {
            return;
        }

        string name = tree ? "shadow_tree" : "shadow_bush";
        float wide = art.Region(sprite).Size.X;
        Vector2 size = (art.Region(name).Size * wide / (tree ? 48 : 32)).Round();
        Vector2 middle = feet + new Vector2(wide * (tree ? 0.2f : 0.16f), 1);
        patches.Add(new Patch(name, new Rect2((middle - (size / 2)).Round(), size)));
        covered = default;
    }

    /// <summary>Lays the shadow of a building along its right side and its front.</summary>
    /// <param name="feet">The middle of the foot of the building.</param>
    /// <param name="footprint">The ground it stands on, in pixels.</param>
    /// <param name="wide">How wide its picture is.</param>
    public void Building(Vector2 feet, Vector2 footprint, float wide)
    {
        float half = MathF.Max(footprint.X, wide) / 2;
        float bottom = feet.Y + 3;
        float top = feet.Y - (footprint.Y * 0.7f) + 8;
        patches.Add(new Patch("shadow_house", new Rect2(feet.X - half + 6, top, (half * 2) + 1, bottom - top)));
        covered = default;
    }

    /// <summary>Eases the strength and draws again when the view has moved past what was drawn.</summary>
    /// <param name="view">The area seen, in pixels.</param>
    /// <param name="wanted">The strength to ease toward, which snaps on the first call after a clear.</param>
    /// <param name="delta">The seconds since the last call.</param>
    public void Step(Rect2 view, float wanted, float delta)
    {
        Strength = primed ? Mathf.MoveToward(Strength, wanted, delta * 0.7f) : wanted;
        primed = true;
        Visible = Strength > 0.01f;
        Modulate = Colors.White with { A = Strength };

        if (Visible && !covered.Encloses(view))
        {
            covered = view.Grow(96);
            QueueRedraw();
        }
    }

    private readonly record struct Patch(string Sprite, Rect2 Area);
}
