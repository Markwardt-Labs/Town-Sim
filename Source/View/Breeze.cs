namespace Markwardt.TownSim;

/// <summary>The breeze that leans trees, bushes and tall crops. It only moves pictures, so each machine runs its own.</summary>
internal interface IBreeze
{
    /// <summary>Gets how many things are swaying.</summary>
    int Count { get; }

    /// <summary>Gets or sets a value indicating whether the sway is cut back to a faint lean.</summary>
    bool Reduced { get; set; }

    /// <summary>Gets how hard the wind blows on the trees.</summary>
    /// <param name="wind">How hard the wind blows on the day.</param>
    /// <param name="weather">The weather.</param>
    /// <returns>A strength from 0, with 1 for a day of steady breeze.</returns>
    float Strength(Wind wind, Weather weather);

    /// <summary>Makes a picture sway from now on.</summary>
    /// <param name="node">The picture, hung upward from its origin.</param>
    /// <param name="height">The pixels it stands, which set how far its top is led for a lean of a pixel.</param>
    /// <param name="reach">How many pixels its top moves in a calm breeze.</param>
    void Add(Sprite2D node, float height, float reach);

    /// <summary>Lets everything go still.</summary>
    void Clear();

    /// <summary>Rattles whatever stands near a point, as when it is struck.</summary>
    /// <param name="at">Where the blow fell, in pixels.</param>
    /// <returns>True when something was shaken.</returns>
    bool Shake(Vector2 at);

    /// <summary>Leans what is in view.</summary>
    /// <param name="delta">The seconds since the last call.</param>
    /// <param name="wind">How hard the wind blows on the day.</param>
    /// <param name="weather">The weather.</param>
    /// <param name="view">The area seen, in pixels.</param>
    void Step(float delta, Wind wind, Weather weather, Rect2 view);
}

/// <inheritdoc />
internal sealed class Breeze : IBreeze
{
    private readonly List<Sway> swaying = [];
    private float time;
    private float sweep = 2;

    /// <inheritdoc />
    public int Count => swaying.Count;

    /// <inheritdoc />
    public bool Reduced { get; set; }

    /// <inheritdoc />
    public float Strength(Wind wind, Weather weather)
        => (wind switch { Wind.Gale => 3.2f, Wind.Breezy => 1.2f, _ => 0.5f }) * (weather == Weather.Snow ? 0.5f : 1);

    /// <inheritdoc />
    public void Add(Sprite2D node, float height, float reach)
        => swaying.Add(new Sway(node, MathF.Max(8, height), reach, (node.Position.X * 0.045f) + (node.Position.Y * 0.02f), node.Position));

    /// <inheritdoc />
    public void Clear()
        => swaying.Clear();

    /// <inheritdoc />
    public bool Shake(Vector2 at)
    {
        bool shaken = false;

        foreach (Sway sway in swaying)
        {
            if (sway.At.DistanceTo(at) < 12 && GodotObject.IsInstanceValid(sway.Node))
            {
                sway.Struck = time;
                shaken = true;
            }
        }

        return shaken;
    }

    /// <inheritdoc />
    public void Step(float delta, Wind wind, Weather weather, Rect2 view)
    {
        time += delta;
        sweep += delta;
        float strength = Strength(wind, weather) * (Reduced ? 0.2f : 1);
        Rect2 near = view.Grow(48);

        if (sweep >= 2)
        {
            sweep = 0;
            swaying.RemoveAll(sway => !GodotObject.IsInstanceValid(sway.Node));
        }

        foreach (Sway sway in swaying)
        {
            if (!near.HasPoint(sway.At) || !GodotObject.IsInstanceValid(sway.Node))
            {
                continue;
            }

            // A gust leans things one way and lets them back, with each a little behind the one before so that a wave crosses a field.
            float lean = (0.35f + (0.65f * MathF.Sin((time * (0.9f + (strength * 0.35f))) + sway.Phase))) * strength;
            float age = time - sway.Struck;
            float rattle = age < 1.2f ? MathF.Exp(-age * 3.2f) * MathF.Sin(age * 26) * (Reduced ? 0.5f : 2.4f) : 0;
            float tip = MathF.Round(((lean + rattle) * sway.Reach) * 4) / 4;

            if (tip != sway.Tip)
            {
                sway.Tip = tip;
                sway.Node.Skew = MathF.Atan(tip / sway.Height);
            }
        }
    }

    private sealed class Sway(Sprite2D node, float height, float reach, float phase, Vector2 at)
    {
        public Sprite2D Node => node;

        public Vector2 At => at;

        public float Height => height;

        public float Reach => reach;

        public float Phase => phase;

        public float Struck { get; set; } = -10;

        public float Tip { get; set; }
    }
}
