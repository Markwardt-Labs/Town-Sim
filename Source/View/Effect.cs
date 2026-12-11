namespace Markwardt.TownSim;

/// <summary>A short-lived sprite that drifts and fades.</summary>
internal sealed partial class Effect : Sprite2D
{
    private float age;

    /// <summary>Gets or sets the drift in pixels per second.</summary>
    public Vector2 Drift { get; set; }

    /// <summary>Gets or sets the seconds it lasts.</summary>
    public float Life { get; set; } = 0.4f;

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        age += (float)delta;
        Position += Drift * (float)delta;
        Modulate = Modulate with { A = 1 - (age / Life) };

        if (age >= Life)
        {
            QueueFree();
        }
    }
}
