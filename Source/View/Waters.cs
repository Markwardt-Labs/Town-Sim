namespace Markwardt.TownSim;

/// <summary>Where the open water of the map shown lies, curving banks and all, so that whatever floats or swims keeps off the land.</summary>
internal interface IWaters
{
    /// <summary>Gets how far a point lies out in the open water.</summary>
    /// <param name="at">The point on the map, in pixels.</param>
    /// <returns>The pixels past the edge of the bank, negative on a bank or on land.</returns>
    float Depth(Vector2 at);

    /// <summary>Gets whether something has nothing but water under it.</summary>
    /// <param name="centre">The middle of what of it sits in the water, in pixels.</param>
    /// <param name="reach">Half its width and half its height there.</param>
    /// <returns>True when no part of it is over a bank or land.</returns>
    bool Holds(Vector2 centre, Vector2 reach);

    /// <summary>Finds the nearest place to show something where it is clear of the land, or as nearly clear as the water allows.</summary>
    /// <param name="wanted">The middle of what of it sits in the water, in pixels, where it would be shown.</param>
    /// <param name="reach">Half its width and half its height there.</param>
    /// <param name="limit">The furthest in pixels it may be moved.</param>
    /// <returns>Where its middle goes.</returns>
    Vector2 Clear(Vector2 wanted, Vector2 reach, float limit);
}

/// <inheritdoc />
/// <param name="depth">How far a point of the map, in pixels, lies out past its bank.</param>
internal sealed class Waters(Func<Vector2, float> depth) : IWaters
{
    // The middle and eight points round the rim, as shares of the reach.
    private readonly Vector2[] rim = [Vector2.Zero, new(1, 0), new(0.7f, 0.7f), new(0, 1), new(-0.7f, 0.7f), new(-1, 0), new(-0.7f, -0.7f), new(0, -1), new(0.7f, -0.7f)];

    /// <inheritdoc />
    public float Depth(Vector2 at)
        => depth(at);

    /// <inheritdoc />
    public bool Holds(Vector2 centre, Vector2 reach)
        => rim.All(point => depth(centre + (point * reach)) >= 0);

    /// <inheritdoc />
    public Vector2 Clear(Vector2 wanted, Vector2 reach, float limit)
    {
        Vector2 offset = Vector2.Zero;
        Vector2 best = Vector2.Zero;
        float bestShortfall = float.MaxValue;

        // Each dry point pushes away from its own side, so that in a narrow channel the two banks leave it in the middle.
        for (int step = 0; step <= (int)limit * 2; step++)
        {
            Vector2 push = Vector2.Zero;
            float shortfall = 0;

            foreach (Vector2 point in rim)
            {
                float under = depth(wanted + offset + (point * reach));

                if (under < 0)
                {
                    shortfall += MathF.Min(-under, 8);
                    push -= point;
                }
            }

            if (shortfall < bestShortfall)
            {
                (best, bestShortfall) = (offset, shortfall);
            }

            if (shortfall == 0 || push.LengthSquared() < 0.01f)
            {
                break;
            }

            offset = (offset + push.Normalized()).LimitLength(limit);
        }

        return wanted + best;
    }
}
