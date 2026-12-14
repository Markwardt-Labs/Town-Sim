namespace Markwardt.TownSim;

/// <summary>A short-lived sprite that drifts and fades.</summary>
internal sealed partial class Effect : Sprite2D
{
    private float age;
    private float fallen;

    /// <summary>Gets or sets the pictures it goes through once over its life; a single one, or none, leaves its picture as it is.</summary>
    public IReadOnlyList<Texture2D> Frames { get; set; } = [];

    /// <summary>Gets or sets the drift in pixels per second.</summary>
    public Vector2 Drift { get; set; }

    /// <summary>Gets or sets the seconds it lasts.</summary>
    public float Life { get; set; } = 0.4f;

    /// <summary>Gets or sets the seconds it waits, unseen, before it begins.</summary>
    public float Delay { get; set; }

    /// <summary>Gets or sets the seconds it stays fully clear before it starts to fade.</summary>
    public float Linger { get; set; }

    /// <summary>Gets or sets the pixels per second its drift gains downwards every second, as of a spark falling.</summary>
    public float Gravity { get; set; }

    /// <summary>Gets or sets how many pixels it sways up and down while it lasts.</summary>
    public float Sway { get; set; }

    /// <summary>Gets or sets how much its scale grows every second, as of smoke spreading or a ripple opening.</summary>
    public float Grow { get; set; }

    /// <summary>Gets or sets the pixels per second it drifts from side to side, as of a leaf falling.</summary>
    public float Wobble { get; set; }

    /// <summary>Gets or sets where in its side to side drift it begins, in radians.</summary>
    public float Phase { get; set; }

    /// <summary>Gets or sets whether it may drift to a place, as of a lantern on water; anywhere when null.</summary>
    public Func<Vector2, bool>? Room { get; set; }

    /// <summary>Gets or sets what is done when it has run its course.</summary>
    public Action<Vector2>? Ended { get; set; }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        if (Delay > 0)
        {
            Delay -= (float)delta;
            Visible = Delay <= 0;
            return;
        }

        float step = (float)delta;
        age += step;
        fallen += Gravity * step;
        Vector2 next = Position + ((Drift + new Vector2(Wobble * MathF.Sin((age * 3.1f) + Phase), fallen)) * step);

        if (Room is null || Room(next))
        {
            Position = next;
        }

        if (Frames.Count > 1)
        {
            Texture = Frames[Math.Min(Frames.Count - 1, (int)(age / Life * Frames.Count))];
        }

        if (Grow != 0)
        {
            Scale += new Vector2(Grow, Grow) * step;
        }


        // Only what sways is moved off its rest, so that a picture hung off its sorting point stays there.
        if (Sway != 0)
        {
            Offset = new Vector2(Offset.X, Sway * MathF.Sin(age * 2.4f));
        }

        Modulate = Modulate with { A = age <= Linger ? 1 : 1 - ((age - Linger) / MathF.Max(0.01f, Life - Linger)) };

        if (age >= Life)
        {
            Ended?.Invoke(Position);
            QueueFree();
        }
    }
}
