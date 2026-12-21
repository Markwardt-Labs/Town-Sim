namespace Markwardt.TownSim;

/// <summary>Rain, snow, lightning and the day's sky events drawn over the view, which stay where they are on the map as the view moves over it.</summary>
internal sealed partial class WeatherOverlay : Control
{
    private readonly Color[] bows = [new(0.95f, 0.3f, 0.3f), new(0.98f, 0.6f, 0.2f), new(0.98f, 0.9f, 0.3f), new(0.35f, 0.85f, 0.4f), new(0.3f, 0.65f, 0.98f), new(0.4f, 0.4f, 0.9f), new(0.7f, 0.45f, 0.9f)];
    private Weather weather;
    private SkyEvent overhead;
    private SkyEvent shown;
    private float fade;
    private float time;
    private readonly Random luck = new(5);
    private float strikeIn = 4;
    private float thunderIn;
    private float flash;
    private Vector2 boltAt;
    private int bolts;

    /// <summary>Gets or sets where the pictures of what passes overhead come from.</summary>
    public IArt? Art { get; set; }

    /// <summary>Gets or sets what is told when the thunder of a stroke of lightning reaches the ear.</summary>
    public Action? Thundered { get; set; }

    /// <summary>Gets a value indicating whether the weather is thinned and the lightning is a dim steady glow, as the player chose.</summary>
    public bool Reduced => Art?.Access.ReducedMotion == true;

    /// <summary>Gets how brightly the last stroke of lightning still shows, from 1 as it strikes to 0.</summary>
    public float Flash => flash;

    /// <summary>Gets or sets the point of the map, in pixels, at the top left of the screen.</summary>
    public Vector2 Corner { get; set; }

    /// <summary>Gets or sets what is falling.</summary>
    public Weather Falling
    {
        get => weather;
        set
        {
            weather = value;
            QueueRedraw();
        }
    }

    /// <summary>Gets or sets what is to be seen in the sky.</summary>
    public SkyEvent Overhead
    {
        get => overhead;
        set
        {
            overhead = value;
            QueueRedraw();
        }
    }

    /// <summary>Gets the sky event still drawn, which outlasts <see cref="Overhead"/> while it fades.</summary>
    public SkyEvent Showing => shown;

    /// <summary>Puts the sky event out of sight at once, as under a roof, where it has no time to fade.</summary>
    public void Dismiss()
    {
        overhead = SkyEvent.None;

        if (shown != SkyEvent.None)
        {
            (shown, fade) = (SkyEvent.None, 0);
            QueueRedraw();
        }
    }

    /// <inheritdoc />
    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Ignore;
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        time += (float)delta;

        // A sky event fades in and out over about a second as the day moves on, instead of switching on.
        if (overhead != SkyEvent.None)
        {
            shown = overhead;
        }

        fade = overhead == SkyEvent.None ? MathF.Max(0, fade - ((float)delta * 1.2f)) : MathF.Min(1, fade + ((float)delta * 1.2f));

        // Once faded right out it is forgotten, or rain and snow, which show at full strength, would bring it back.
        if (fade == 0 && shown != SkyEvent.None)
        {
            shown = SkyEvent.None;
            QueueRedraw();
        }
        SelfModulate = new Color(1, 1, 1, weather == Weather.Sunny ? fade : 1);

        Strike((float)delta);

        if (weather != Weather.Sunny || fade > 0)
        {
            QueueRedraw();
        }
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        switch (shown)
        {
            case SkyEvent.MeteorShower:
                Stars();
                break;
            case SkyEvent.Aurora:
                Lights();
                break;
            case SkyEvent.Rainbow:
                Bow();
                break;
            case SkyEvent.Fog:
                Mist();
                break;
            case SkyEvent.Whales:
                Whales();
                break;
        }

        if (weather == Weather.Sunny)
        {
            return;
        }

        bool snow = weather == Weather.Snow;

        if (!snow)
        {
            DrawRect(new Rect2(Vector2.Zero, Size), new Color(0.12f, 0.17f, 0.32f, weather == Weather.Storm ? 0.16f : 0.09f));
        }

        for (int drop = 0; drop < (weather == Weather.Storm ? 320 : 200) * (Reduced ? 0.4f : 1); drop++)
        {
            int layer = drop % 3;
            float speed = snow ? 12 + (layer * 12) : 200 + (layer * 70);
            float across = (drop * 97.31f) + (snow ? MathF.Sin((time * (0.6f + (layer * 0.25f))) + drop) * (6 + (layer * 3)) : -time * speed * 0.35f);
            (float x, float y) = Anchored(new Vector2(across, (drop * 53.77f) + (time * speed)), new Vector2(8, 10));

            if (snow)
            {
                Color flake = new(0.97f, 0.99f, 1, 0.55f + (layer * 0.2f));
                DrawRect(new Rect2(MathF.Floor(x), MathF.Floor(y), layer == 0 ? 1 : 2, layer == 0 ? 1 : 2), flake);
            }
            else
            {
                Color streak = new(0.78f, 0.88f, 1, 0.45f + (layer * 0.15f));

                for (int step = 0; step < 3 + layer; step++)
                {
                    DrawRect(new Rect2(MathF.Floor(x) - step, MathF.Floor(y) + (step * 2), 1, 2), step == 0 ? streak with { A = streak.A * 0.5f } : streak);
                }
            }
        }

        if (!snow)
        {
            Splashes();
        }

        if (flash > 0)
        {
            Lightning();
        }
    }

    // A storm strikes now and then, never often, and the thunder follows the light a moment behind.
    private void Strike(float delta)
    {
        flash = MathF.Max(0, flash - (delta * 2.6f));

        if (thunderIn > 0)
        {
            thunderIn -= delta;

            if (thunderIn <= 0)
            {
                Thundered?.Invoke();
            }
        }

        if (weather != Weather.Storm)
        {
            flash = 0;
            thunderIn = 0;
            return;
        }

        strikeIn -= delta;

        if (strikeIn <= 0)
        {
            strikeIn = 9 + (luck.NextSingle() * 14);
            thunderIn = 0.4f + (luck.NextSingle() * 0.9f);
            boltAt = Corner + new Vector2(MathF.Floor(Size.X * (0.36f + (luck.NextSingle() * 0.34f))), 0);
            bolts++;
            flash = 1;
        }
    }

    // A soft flicker over everything, twice, and for the first instant a forked bolt at the top of the view.
    private void Lightning()
    {
        if (Reduced)
        {
            DrawRect(new Rect2(Vector2.Zero, Size), new Color(0.86f, 0.9f, 1, flash * 0.1f));
            return;
        }

        float glare = flash > 0.75f ? (flash - 0.75f) * 1.6f : flash is > 0.3f and < 0.6f ? 0.22f : flash * 0.15f;
        DrawRect(new Rect2(Vector2.Zero, Size), new Color(0.86f, 0.9f, 1, glare));

        if (flash < 0.55f)
        {
            return;
        }

        List<Vector2> path = [(boltAt - Corner).Floor()];

        for (int joint = 1; joint <= 7; joint++)
        {
            float jag = (Scatter(joint, bolts, 41.17f) - 0.5f) * 18;
            path.Add(new Vector2(MathF.Floor(path[^1].X + jag), path[0].Y + MathF.Floor(Size.Y * 0.055f * joint)));
        }

        Color glow = new(0.7f, 0.78f, 1, flash * 0.55f);
        Color core = new(1, 1, 0.94f, flash);

        foreach ((Color colour, float width) in (ReadOnlySpan<(Color, float)>)[(glow, 4), (core, 1.5f)])
        {
            DrawPolyline([.. path], colour, width);
            DrawPolyline([path[3], path[3] + new Vector2(14, 10), path[3] + new Vector2(18, 24)], colour, width * 0.6f);
        }
    }

    // Drops that reach the ground leave a ring that opens and fades, each spot used for a moment and then another.
    private void Splashes()
    {
        for (int splash = 0; splash < (weather == Weather.Storm ? 56 : 34) * (Reduced ? 0.4f : 1); splash++)
        {
            float turn = (time / (0.5f + (splash % 5 * 0.06f))) + (splash * 0.381f);
            float age = turn % 1;
            float round = MathF.Floor(turn);
            Vector2 margin = new(8, 4);
            Vector2 spot = new Vector2(Scatter(splash, round, 12.9898f), Scatter(splash, round, 78.233f)) * (Size + (margin * 2));
            (float x, float y) = Anchored(spot, margin).Floor();
            int reach = (int)(age * 4) + 1;
            Color ring = new(0.82f, 0.92f, 1, (1 - age) * 0.85f);
            DrawRect(new Rect2(x - reach, y, 1, 1), ring);
            DrawRect(new Rect2(x + reach, y, 1, 1), ring);
            DrawRect(new Rect2(x - (reach / 2), y - 1, MathF.Max(1, reach), 1), ring);
            DrawRect(new Rect2(x - (reach / 2), y + 1, MathF.Max(1, reach), 1), ring);
        }
    }

    /// <summary>Gets where on the screen something of the weather is drawn. The pattern repeats every screen and a little over, so that whatever leaves one side comes in again at the other.</summary>
    /// <param name="at">Where it is on the map, in pixels.</param>
    /// <param name="margin">How far past the screen's edges it goes before coming round, so that nothing is seen to jump.</param>
    /// <returns>Where it is on the screen.</returns>
    internal Vector2 Anchored(Vector2 at, Vector2 margin)
        => (at - Corner + margin).PosMod(Size + (margin * 2)) - margin;

    private float Scatter(int index, float round, float seed)
    {
        float noise = MathF.Sin(((index + 1) * seed) + (round * 37.719f)) * 43758.545f;
        return noise - MathF.Floor(noise);
    }

    // Twinkles all over, and streaks that cross at their own pace.
    private void Stars()
    {
        for (int star = 0; star < 40; star++)
        {
            float shine = 0.3f + (0.3f * MathF.Sin((time * 2) + (star * 1.7f)));
            DrawRect(new Rect2(Anchored(new Vector2(star * 163.7f, star * 71.3f), Vector2.One).Floor(), Vector2.One), new Color(1, 1, 0.9f, shine));
        }

        for (int streak = 0; streak < 6; streak++)
        {
            float cycle = 1.7f + (streak * 0.45f);
            float turn = (time + (streak * 0.9f)) / cycle;
            float along = (turn % 1) * 2.2f;

            if (along > 1)
            {
                continue;
            }

            // Each pass starts somewhere new.
            float start = (MathF.Floor(turn) * 217.9f) + (streak * 131.3f);
            float height = (MathF.Floor(turn) * 97.7f) + (streak * 29);
            Vector2 head = Anchored(new Vector2(start, height) + (new Vector2(-150, 105) * along), new Vector2(32, 24));
            float fade = MathF.Sin(along * MathF.PI);
            DrawLine(head, head + new Vector2(30, -21), new Color(0.65f, 0.85f, 1, 0.45f * fade), 1);
            DrawLine(head, head + new Vector2(12, -8.4f), new Color(1, 0.98f, 0.85f, fade), 1.5f);
            DrawRect(new Rect2(head - Vector2.One, new Vector2(2, 2)), new Color(1, 1, 0.9f, fade));
        }
    }

    // Two slow curtains of color hanging from the top of the screen, whose folds keep their places over the map.
    private void Lights()
    {
        for (int curtain = 0; curtain < 2; curtain++)
        {
            Color color = curtain == 0 ? new Color(0.3f, 1, 0.6f) : new Color(0.6f, 0.45f, 1);

            for (float x = -Mathf.PosMod(Corner.X, 8); x < Size.X; x += 8)
            {
                float Hem(float at)
                    => (Size.Y * (0.26f + (curtain * 0.1f))) + (MathF.Sin(((at + Corner.X) * 0.021f) + (time * 0.6f) + (curtain * 2)) * 22) + (MathF.Sin(((at + Corner.X) * 0.057f) - (time * 0.9f)) * 9);

                float strength = 0.2f + (0.12f * MathF.Sin(((x + Corner.X) * 0.09f) + (time * 1.3f) + curtain));
                DrawPolygon(
                    [new(x, 0), new(x + 8, 0), new(x + 8, Hem(x + 8)), new(x, Hem(x))],
                    [color with { A = 0 }, color with { A = 0 }, color with { A = strength }, color with { A = strength }]);
                DrawPolygon(
                    [new(x, Hem(x)), new(x + 8, Hem(x + 8)), new(x + 8, Hem(x + 8) + 18), new(x, Hem(x) + 18)],
                    [color with { A = strength }, color with { A = strength }, color with { A = 0 }, color with { A = 0 }]);
            }
        }
    }

    private void Bow()
    {
        Vector2 center = new(Size.X * 0.62f, Size.Y * 0.82f);

        for (int band = 0; band < bows.Length; band++)
        {
            DrawArc(center, (Size.Y * 0.72f) - (band * 4), MathF.PI * 1.04f, MathF.PI * 1.96f, 96, bows[band] with { A = 0.3f }, 4, true);
        }
    }

    // A pod of sky whales swimming slowly west, their shadows sliding over the ground far below them.
    private void Whales()
    {
        if (Art is null)
        {
            return;
        }

        ReadOnlySpan<(string Kind, Vector2 At, float Speed)> pod =
        [
            ("sky_whale0", new(60, 34), 13),
            ("sky_calf0", new(140, 82), 13),
            ("sky_whale1", new(420, 150), 10),
            ("sky_calf2", new(330, 250), 16),
            ("sky_whale2", new(700, 290), 8),
        ];
        Vector2 margin = new(110, 90);

        for (int whale = 0; whale < pod.Length; whale++)
        {
            (string kind, Vector2 at, float speed) = pod[whale];
            Texture2D picture = Art.Get($"{kind}_{(int)((time * 2.2f) + (whale * 1.3f)) % 4}");
            Vector2 size = picture.GetSize();
            Vector2 swimming = at + new Vector2(-time * speed, MathF.Sin((time * 0.45f) + (whale * 2.1f)) * 7);
            Vector2 spot = Anchored(swimming, margin).Floor();
            DrawSetTransform(spot + new Vector2(size.X * 0.62f, size.Y + 48), 0, new Vector2(1, 0.35f));
            DrawCircle(Vector2.Zero, size.X * 0.34f, new Color(0.05f, 0.08f, 0.18f, 0.16f));
            DrawSetTransform(Vector2.Zero);
            // Far enough off that the ground still shows through them.
            DrawTexture(picture, spot, new Color(1, 1, 1, 0.82f));
        }
    }

    // A pale veil with thicker patches drifting through it, which holds all the morning.
    private void Mist()
    {
        DrawRect(new Rect2(Vector2.Zero, Size), new Color(0.88f, 0.91f, 0.95f, 0.28f));

        for (int patch = 0; patch < 18; patch++)
        {
            Vector2 drifting = new((patch * 137.9f) + (time * (4 + (patch % 4 * 2))), patch * 83.1f);
            DrawSetTransform(Anchored(drifting, new Vector2(80, 32)), 0, new Vector2(2.4f, 1));

            for (int ring = 3; ring > 0; ring--)
            {
                DrawCircle(Vector2.Zero, ring * 10, new Color(0.92f, 0.94f, 0.97f, 0.07f));
            }
        }

        DrawSetTransform(Vector2.Zero);
    }
}
