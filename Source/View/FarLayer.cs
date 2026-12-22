namespace Markwardt.TownSim;

/// <summary>The far-off landmarks past the edge of the land of a map out of doors: a lighthouse and its beam, smoke over the isles, a mountain range and snow peaks, a ruined tower, a ship and the glow of a far town at night. They are only ever drawn, never part of a map, never saved or sent, and stand wherever the catalog puts them, so every machine sees the same. Each slides a little with the view, the further the less, and is shown only where the tile under its feet is dark. It is sorted by its feet with whatever stands about it, unless it hangs over the country. One sprite is kept for each, made when a map is shown, and only moved after that.</summary>
internal sealed partial class FarLayer(IArt art, ICatalog catalog) : Node2D
{
    private readonly List<Stand> stands = [];
    private string shown = "";
    private MapState? map;
    private float swing;

    /// <summary>Gets how many landmarks are kept for the map shown.</summary>
    public int Count => stands.Count;

    /// <summary>Gets how many landmarks are in view at the moment.</summary>
    public int Showing => stands.Count(stand => stand.Body.Visible);

    /// <summary>Lists the landmarks that stand beyond a map's land, whichever machine asks.</summary>
    /// <param name="catalog">The catalog.</param>
    /// <param name="shown">The map, whose tiles say where the land ends.</param>
    /// <returns>The landmarks of the map whose feet are on dark tiles.</returns>
    public static IEnumerable<FarInfo> Beyond(ICatalog catalog, MapState shown)
        => catalog.FarLandmarks.Where(landmark => landmark.Map == shown.Id && shown.Contains(new Cell(landmark.X, landmark.Y)) && shown.GroundAt(new Cell(landmark.X, landmark.Y)) == Ground.Void);

    /// <summary>Gets where a landmark is drawn when the view is centred on a point.</summary>
    /// <param name="landmark">The landmark.</param>
    /// <param name="centre">The middle of the view, in pixels.</param>
    /// <returns>The place of its feet, drawn between where it stands and where it would sit on the screen.</returns>
    public Vector2 Where(FarInfo landmark, Vector2 centre)
    {
        (float x, float y) = landmark.Feet;
        return new Vector2(x + ((centre.X - x) * landmark.Parallax), y - landmark.Rise + ((centre.Y - y + landmark.Rise) * landmark.Parallax));
    }

    /// <summary>Makes the landmarks of a map ready, once for each map shown and each time its tiles change.</summary>
    /// <param name="shownMap">The map.</param>
    public void Show(MapState shownMap)
    {
        if (ReferenceEquals(map, shownMap) && shown == shownMap.Id)
        {
            return;
        }

        map = shownMap;
        shown = shownMap.Id;

        foreach (Stand stand in stands)
        {
            stand.Body.QueueFree();
            stand.Beam?.QueueFree();
        }

        stands.Clear();

        foreach (FarInfo landmark in Beyond(catalog, shownMap))
        {
            Sprite2D body = Pooled(landmark.Id);
            Sprite2D? beam = landmark.Beam is { } beamSprite ? Pooled(beamSprite) : null;
            body.ZIndex = landmark.Aloft ? 1 : 0;

            if (beam is not null)
            {
                beam.ZIndex = 1;
            }

            stands.Add(new Stand(landmark, body, beam));
        }
    }

    /// <summary>Moves the landmarks for a frame.</summary>
    /// <param name="view">What the camera sees, in pixels.</param>
    /// <param name="phase">The part of the day.</param>
    /// <param name="delta">The seconds since the last frame.</param>
    public void Step(Rect2 view, DayPhase phase, double delta)
    {
        swing += (float)delta;
        Vector2 centre = view.Position + (view.Size / 2);
        float night = phase == DayPhase.Evening ? 1 : 0;

        foreach (Stand stand in stands)
        {
            Vector2 feet = Where(stand.Landmark, centre);
            Rect2 area = new(feet.X - stand.Half.X, feet.Y - stand.Half.Y, stand.Half.X * 2, stand.Half.Y);
            bool seen = (!stand.Landmark.Night || night > 0) && area.Intersects(view);
            stand.Body.Visible = seen;

            if (stand.Beam is { } beam)
            {
                beam.Visible = seen && night > 0;
            }

            if (!seen)
            {
                continue;
            }

            stand.Body.Position = feet;

            if (stand.Beam is { } lit && lit.Visible)
            {
                lit.Position = feet - new Vector2(0, stand.Half.Y - 23);
                lit.Modulate = new Color(1, 1, 1, 0.35f + (0.35f * MathF.Abs(MathF.Sin(swing * 0.6f))));
                lit.Scale = new Vector2(MathF.Cos(swing * 0.6f) >= 0 ? 1 : -1, 1);
            }
        }
    }

    private Sprite2D Pooled(string sprite)
    {
        Rect2 region = art.Region(sprite);
        Sprite2D node = new() { Texture = art.Get(sprite), Centered = false, Offset = new Vector2(-region.Size.X / 2, -region.Size.Y), Visible = false };
        AddChild(node);
        return node;
    }

    private sealed class Stand(FarInfo landmark, Sprite2D body, Sprite2D? beam)
    {
        public FarInfo Landmark { get; } = landmark;

        public Sprite2D Body { get; } = body;

        public Sprite2D? Beam { get; } = beam;

        public Vector2 Half { get; } = new(body.Texture.GetWidth() / 2f, body.Texture.GetHeight());
    }
}
