namespace Markwardt.TownSim;

/// <summary>A felled tree going over from its cut, landing and fading away.</summary>
internal sealed partial class TopplingTree : Node2D
{
    private readonly float falling = 1f;
    private readonly float fading = 0.45f;
    private readonly Sprite2D crown = new() { Centered = false, RegionEnabled = true };
    private float age;
    private bool landed;

    /// <summary>Makes the tree from the picture it stood as.</summary>
    /// <param name="sheet">The picture it is cut from.</param>
    /// <param name="region">Where the whole tree lies on it.</param>
    /// <param name="stump">The pixels at its foot that stay behind.</param>
    /// <param name="way">1 to fall to the right, -1 to the left.</param>
    /// <param name="flipped">Whether it stood mirrored.</param>
    public TopplingTree(Texture2D sheet, Rect2 region, float stump, int way, bool flipped)
    {
        Way = way;
        Reach = region.Size.Y * 0.62f;
        crown.Texture = sheet;
        crown.RegionRect = new Rect2(region.Position, new Vector2(region.Size.X, region.Size.Y - stump));
        crown.Offset = new Vector2(-region.Size.X / 2, -(region.Size.Y - stump));
        crown.FlipH = flipped;
        crown.Position = new Vector2(0, -stump);
        AddChild(crown);
    }

    /// <summary>Gets the side it falls to.</summary>
    public int Way { get; }

    /// <summary>Gets how far from its foot the middle of its crown comes down.</summary>
    public float Reach { get; }

    /// <summary>Gets or sets what is done as it hits the ground, told where its crown lies.</summary>
    public Action<Vector2>? Landed { get; set; }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        age += (float)delta;
        float fallen = Math.Min(1, age / falling);
        // It leans slowly at first and comes down faster and faster.
        crown.Rotation = Way * MathF.PI * 0.49f * fallen * fallen * fallen;

        if (fallen < 1)
        {
            return;
        }

        if (!landed)
        {
            landed = true;
            Landed?.Invoke(Position + new Vector2(Way * Reach, -4));
        }

        Modulate = Modulate with { A = 1 - ((age - falling) / fading) };

        if (age >= falling + fading)
        {
            QueueFree();
        }
    }
}
