namespace Markwardt.TownSim;

/// <summary>Rain and snow falling over the view.</summary>
internal sealed partial class WeatherOverlay : Control
{
    private Weather weather;
    private float time;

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

        if (weather != Weather.Sunny)
        {
            QueueRedraw();
        }
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        if (weather == Weather.Sunny)
        {
            return;
        }

        bool snow = weather == Weather.Snow;
        float speed = snow ? 28 : 260;

        for (int drop = 0; drop < (weather == Weather.Storm ? 220 : 120); drop++)
        {
            float x = (((drop * 97.31f) + (snow ? MathF.Sin(time + drop) * 9 : -time * 40)) % Size.X + Size.X) % Size.X;
            float y = ((drop * 53.77f) + (time * speed)) % Size.Y;

            if (snow)
            {
                DrawRect(new Rect2(x, y, drop % 3 == 0 ? 2 : 1, drop % 3 == 0 ? 2 : 1), new Color(1, 1, 1, 0.85f));
            }
            else
            {
                DrawLine(new Vector2(x, y), new Vector2(x - 2, y + 7), new Color(0.7f, 0.8f, 1, 0.5f), 0.7f);
            }
        }
    }
}
