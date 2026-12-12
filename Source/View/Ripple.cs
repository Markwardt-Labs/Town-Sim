namespace Markwardt.TownSim;

/// <summary>A ring spreading on water and fading, of which only what lies on the water is drawn.</summary>
/// <param name="art">Where its picture is.</param>
/// <param name="waters">Where the water is.</param>
internal sealed partial class Ripple(IArt art, IWaters waters) : Node2D
{
    private float age;

    /// <summary>Gets or sets the seconds it lasts.</summary>
    public float Life { get; set; } = 0.6f;

    /// <summary>Gets or sets the seconds it stays fully clear before it starts to fade.</summary>
    public float Linger { get; set; }

    /// <summary>Gets or sets how much its scale grows every second.</summary>
    public float Grow { get; set; }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        age += (float)delta;

        if (age >= Life)
        {
            QueueFree();
            return;
        }

        Scale += new Vector2(Grow, Grow) * (float)delta;
        Modulate = Modulate with { A = age <= Linger ? 1 : 1 - ((age - Linger) / MathF.Max(0.01f, Life - Linger)) };
        QueueRedraw();
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        Rect2 region = art.Region("fx_ripple");

        for (int y = 0; y < (int)region.Size.Y; y++)
        {
            for (int x = 0; x < (int)region.Size.X; x++)
            {
                Vector2 corner = new Vector2(x, y) - (region.Size / 2);

                if (waters.Depth(Position + ((corner + new Vector2(0.5f, 0.5f)) * Scale)) >= 0)
                {
                    DrawTextureRectRegion(art.Sheet, new Rect2(corner, Vector2.One), new Rect2(region.Position + new Vector2(x, y), Vector2.One));
                }
            }
        }
    }
}
