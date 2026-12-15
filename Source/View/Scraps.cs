namespace Markwardt.TownSim;

/// <summary>The bits that fly from where a tool lands or something is picked: leaves, chips of stone, splinters, cut grass and glints. Nothing here is state, so each machine throws its own.</summary>
internal interface IScraps
{
    /// <summary>Throws what an effect scatters.</summary>
    /// <param name="layer">The node the pieces are put in, which sorts them with everything else.</param>
    /// <param name="name">The effect.</param>
    /// <param name="at">Where it happens, in pixels.</param>
    /// <param name="foliage">The season the leaves there are in, which is winter where snow lies.</param>
    /// <returns>False when the effect scatters nothing, and is left to the caller to show.</returns>
    bool Throw(Node2D layer, string name, Vector2 at, Season foliage);
}

/// <inheritdoc />
internal sealed class Scraps(IArt art) : IScraps
{
    private readonly Random random = new();
    private readonly Color green = new(0.5f, 0.82f, 0.34f);
    private readonly Color gold = new(1, 0.9f, 0.45f);

    /// <inheritdoc />
    public bool Throw(Node2D layer, string name, Vector2 at, Season foliage)
    {
        switch (name)
        {
            case "leaf":
                Shed(layer, at, foliage);
                return true;
            case "chip":
                layer.AddChild(new Effect { Texture = art.Get("fx_spark"), Position = at, Life = 0.12f, ZIndex = 5 });
                Fling(layer, at, 5, ["fx_chip", "fx_chip_b"], 44, (40, 75), 260, 0.42f, Colors.White, 0);
                return true;
            case "clods":
                Fling(layer, at, 5, ["fx_clod"], 34, (28, 58), 230, 0.42f, Colors.White, 0);
                return true;
            case "splinter":
                Fling(layer, at, 5, ["fx_splinter", "fx_splinter_b"], 48, (35, 75), 240, 0.5f, Colors.White, 0);
                return true;
            case "cut":
                Fling(layer, at, 8, ["fx_blade", "fx_blade_b"], 38, (28, 66), 170, 0.55f, Colors.White, 5);
                return true;
            case "harvest":
                Fling(layer, at, 4, ["fx_leaf_bit"], 30, (30, 55), 150, 0.55f, green, 6);
                Fling(layer, at, 3, ["fx_clod"], 26, (25, 45), 220, 0.35f, Colors.White, 0);
                Glint(layer, at, 3, gold);
                return true;
            case "pluck":
                Fling(layer, at, 4, ["fx_blade", "fx_blade_b"], 24, (25, 45), 160, 0.45f, Colors.White, 4);
                Glint(layer, at, 3, Colors.White);
                return true;
            case "glitter" or "sparkle":
                Glint(layer, at, 7, gold);
                return true;
            default:
                return false;
        }
    }

    // What comes down from a shaken thing: leaves, turned ones in the fall, and the snow off bare boughs.
    private void Shed(Node2D layer, Vector2 at, Season foliage)
    {
        if (foliage == Season.Winter)
        {
            Fling(layer, at, 6, ["fx_snow"], 26, (4, 28), 90, 0.7f, Colors.White, 4);
        }
        else if (foliage == Season.Fall)
        {
            Fling(layer, at, 3, ["fx_fall_leaf"], 24, (8, 34), 70, 0.75f, new Color(0.96f, 0.56f, 0.2f), 8);
            Fling(layer, at, 2, ["fx_fall_leaf"], 22, (6, 30), 70, 0.8f, new Color(0.86f, 0.36f, 0.16f), 8);
        }
        else
        {
            Fling(layer, at, 5, ["fx_leaf"], 24, (8, 34), 70, 0.75f, Colors.White, 8);
        }
    }

    // Pieces thrown up and out, taken in turn from the pictures given, which fall back as they fade.
    private void Fling(Node2D layer, Vector2 at, int count, string[] pictures, int aside, (int Least, int Most) up, float gravity, float life, Color tint, float wobble)
    {
        for (int index = 0; index < count; index++)
        {
            // Spread evenly from one side to the other, so that no throw goes all one way.
            float across = ((index + random.NextSingle()) / count * 2) - 1;
            layer.AddChild(new Effect
            {
                Texture = art.Get(pictures[index % pictures.Length]),
                Position = at + new Vector2(across * 4, random.Next(-2, 3)),
                Drift = new Vector2(across * aside, -random.Next(up.Least, up.Most + 1)),
                Gravity = gravity,
                Wobble = wobble,
                Phase = random.NextSingle() * MathF.Tau,
                Life = life * (0.8f + (random.NextSingle() * 0.35f)),
                Linger = life * 0.55f,
                ZIndex = 5,
                Modulate = tint,
                FlipH = random.Next(2) == 0,
            });
        }
    }

    // Small stars that wink about the place, one after another, rising a little.
    private void Glint(Node2D layer, Vector2 at, int count, Color tint)
    {
        for (int index = 0; index < count; index++)
        {
            layer.AddChild(new Effect
            {
                Texture = art.Get("fx_sparkle"),
                Position = at + new Vector2(random.Next(-7, 8), random.Next(-10, 3)),
                Drift = new Vector2(0, -10),
                Delay = index * 0.07f,
                Visible = index == 0,
                Life = 0.4f,
                Linger = 0.2f,
                ZIndex = 6,
                Modulate = tint,
            });
        }
    }
}
