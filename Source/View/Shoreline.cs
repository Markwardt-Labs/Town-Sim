namespace Markwardt.TownSim;

/// <summary>Shapes and colors the banks of pools, lava and coasts, and the edges of ice and thawed ground, so that they curve smoothly across tiles rather than follow their edges.</summary>
internal interface IShoreline
{
    /// <summary>Measures how far each pixel of a tile lies inside the liquid, from the tile and the eight round it.</summary>
    /// <param name="wet">Which of the nine tiles hold the liquid: a bit for each, row by row from the top left, the tile itself being bit 4.</param>
    /// <param name="drift">How many pixels the liquid reaches further at a pixel of the tile, or less far where negative.</param>
    /// <param name="depths">Filled with 256 distances in pixels from the bank, row by row, negative where the pixel is dry.</param>
    void Shape(int wet, Func<int, int, float> drift, Span<float> depths);

    /// <summary>Colors one wet pixel.</summary>
    /// <param name="kind">What the bank is made of.</param>
    /// <param name="depth">The distance of the pixel from the bank, not negative.</param>
    /// <param name="at">The pixel on the map, which places the stones and flecks of a bank.</param>
    /// <param name="frame">The frame of the liquid's animation.</param>
    /// <param name="liquid">The color of the open liquid at the pixel.</param>
    /// <returns>The color.</returns>
    Color Paint(ShoreKind kind, float depth, Vector2I at, int frame, Color liquid);

    /// <summary>Gets how far in from its edge a bank is painted over the liquid.</summary>
    /// <param name="kind">What the bank is made of.</param>
    /// <returns>The pixels that do not yet look like open liquid.</returns>
    float Bank(ShoreKind kind);
}

/// <inheritdoc cref="IShoreline" />
internal sealed class Shoreline : IShoreline
{
    // One color to each pixel of depth from the bank.
    private readonly Dictionary<ShoreKind, Color[]> rims = new()
    {
        [ShoreKind.Earth] = [new("a98550"), new("6e5030"), new("d2eff8"), new("96d2eca0"), new("6eb4e050")],
        [ShoreKind.Frozen] = [new("e4f6ff"), new("b4dcf0"), new("6c9cc4"), new("2c5c8c")],
        [ShoreKind.Floe] = [new("f8fcff"), new("8cb4d8"), new("a8ccea90")],
        [ShoreKind.Thaw] = [new("eef2f8c0"), new("b8b4c0a0"), new("5c4a4060")],
        [ShoreKind.Lava] = [new("8c746c"), new("3c2830"), new("6c2418"), new("fcc030c8")],
        [ShoreKind.Deep] = [new("a8c4a4"), new("4c6c6c"), new("4c6c6c"), new("2c4058"), new("1c2c4c96"), new("3c5c7070"), new("3c5c7050"), new("3c5c7038"), new("3c5c7020")],
    };

    // The banks of loose stones: their three shades, the gaps between them and the shade they throw on the liquid.
    private readonly Dictionary<ShoreKind, Color[]> stones = new()
    {
        [ShoreKind.Rock] = [new("6a5e78"), new("8e8298"), new("bcaec4"), new("231a2c"), new("14203c90")],
        [ShoreKind.DeepRock] = [new("4e4670"), new("6c6294"), new("9a8ebc"), new("181228"), new("0c1030a0")],
        [ShoreKind.Spring] = [new("4c4458"), new("7c7484"), new("a8a2ac"), new("5c5468"), new("2c6c7ca0")],
        [ShoreKind.Bath] = [new("8c7c70"), new("c4b4a0"), new("e8dcc8"), new("9c8c80"), new("3c8c8ca0")],
        [ShoreKind.SnowBath] = [new("8c7c70"), new("c4b4a0"), new("f4f8fc"), new("9c8c80"), new("3c8c8ca0")],
    };

    /// <inheritdoc />
    public void Shape(int wet, Func<int, int, float> drift, Span<float> depths)
    {
        bool own = (wet & (1 << 4)) != 0;

        // A tile with hardly any of its own kind beside it keeps a round middle, or a lone pool or islet would all but vanish.
        bool alone = ((int[])[1, 3, 5, 7]).Count(bit => (wet & (1 << bit)) != 0 == own) < 2;

        Span<float> across = stackalloc float[3];
        Span<float> down = stackalloc float[3];
        Span<float> acrossSlope = stackalloc float[3];
        Span<float> downSlope = stackalloc float[3];

        for (int y = 0; y < 16; y++)
        {
            Spline((y + 0.5f - 8) / 16, down, downSlope);

            for (int x = 0; x < 16; x++)
            {
                Spline((x + 0.5f - 8) / 16, across, acrossSlope);
                float value = 0;
                float slopeX = 0;
                float slopeY = 0;

                for (int row = 0; row < 3; row++)
                {
                    for (int column = 0; column < 3; column++)
                    {
                        if ((wet & (1 << ((row * 3) + column))) != 0)
                        {
                            value += across[column] * down[row];
                            slopeX += acrossSlope[column] * down[row];
                            slopeY += across[column] * downSlope[row];
                        }
                    }
                }

                float slope = MathF.Max(MathF.Sqrt((slopeX * slopeX) + (slopeY * slopeY)) / 16, 0.04f);
                float depth = ((value - 0.5f) / slope) + drift(x, y);

                if (alone)
                {
                    float far = new Vector2(x + 0.5f - 8, y + 0.5f - 8).Length() / 6;

                    if (far < 1)
                    {
                        depth = own ? MathF.Max(depth, (1 - far) * 6) : MathF.Min(depth, -1);
                    }
                }

                depths[(y * 16) + x] = depth;
            }
        }
    }

    /// <inheritdoc />
    public float Bank(ShoreKind kind)
        => stones.ContainsKey(kind) ? 4 : 2;

    /// <inheritdoc />
    public Color Paint(ShoreKind kind, float depth, Vector2I at, int frame, Color liquid)
    {
        if (stones.TryGetValue(kind, out Color[]? stone))
        {
            return Heap(kind, stone, depth, at, liquid);
        }

        Color[] rim = rims[kind];
        int far = (int)depth;

        if (far < rim.Length)
        {
            return liquid.Blend(rim[far]);
        }

        return kind == ShoreKind.Earth && far == rim.Length && (at.X + at.Y + (frame * 3)) % 7 == 0 ? liquid.Blend(new Color("b4e4f682")) : liquid;
    }

    // The weights of a tile and its two neighbours at a place across the tile, from -0.5 to 0.5, and how fast they change.
    private void Spline(float place, Span<float> weights, Span<float> slopes)
    {
        float before = 0.5f - place;
        float after = 0.5f + place;
        weights[0] = 0.5f * before * before;
        weights[1] = 0.75f - (place * place);
        weights[2] = 0.5f * after * after;
        slopes[0] = -before;
        slopes[1] = -2 * place;
        slopes[2] = after;
    }

    // Stones about five pixels across, scattered one to each cell of a grid, so that they run on from tile to tile.
    private Color Heap(ShoreKind kind, Color[] stone, float depth, Vector2I at, Color liquid)
    {
        if (depth >= 6)
        {
            return liquid;
        }

        float nearest = float.MaxValue;
        float second = float.MaxValue;
        Vector2 middle = Vector2.Zero;

        for (int row = (at.Y / 5) - 1; row <= (at.Y / 5) + 1; row++)
        {
            for (int column = (at.X / 5) - 1; column <= (at.X / 5) + 1; column++)
            {
                int hash = unchecked((column * 73856093) ^ (row * 19349663)) & 0x7fffffff;
                Vector2 point = new((column * 5) + 1 + (hash % 4), (row * 5) + 1 + ((hash >> 8) % 4));
                float far = point.DistanceTo(at);

                if (far < nearest)
                {
                    (second, nearest, middle) = (nearest, far, point);
                }
                else if (far < second)
                {
                    second = far;
                }
            }
        }

        // Each stone juts out as far as its own middle allows, so the edge of the bank is ragged.
        float reach = 2.6f + (((int)(middle.X + (middle.Y * 3))) % 3 * 0.7f);

        if (depth >= reach)
        {
            return depth < reach + 2 ? liquid.Blend(stone[4]) : liquid;
        }

        if (second - nearest < 0.9f || depth >= reach - 0.8f)
        {
            return stone[3];
        }

        if (kind == ShoreKind.SnowBath && at.Y - middle.Y <= 0)
        {
            return stone[2];
        }

        return at.Y - middle.Y < -0.5f ? stone[2] : at.Y - middle.Y > 1 ? stone[0] : stone[1];
    }
}
