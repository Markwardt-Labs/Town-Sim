namespace Markwardt.TownSim;

/// <summary>The sun winking off open water, here and there, while there is sun to wink. Nothing here is state, so each machine draws its own.</summary>
internal interface ISparkles
{
    /// <summary>Lets time pass, lighting a sparkle on the water in view now and then.</summary>
    /// <param name="layer">The node the sparkles are put in, which lies over the water.</param>
    /// <param name="state">The game.</param>
    /// <param name="map">The map being shown.</param>
    /// <param name="waters">Where that map's open water is.</param>
    /// <param name="view">The area seen, in pixels.</param>
    /// <param name="delta">The seconds since the last call.</param>
    void Step(Node2D layer, GameState state, MapState map, IWaters waters, Rect2 view, float delta);
}

/// <inheritdoc />
internal sealed class Sparkles(IArt art) : ISparkles
{
    private readonly Random random = new();
    private readonly Vector2 reach = new(3, 3);
    private readonly float every = 0.15f;
    // Points tried each time, so that a map with little water in view sparkles less than a lake does.
    private readonly int tries = 4;
    private float wait;

    /// <inheritdoc />
    public void Step(Node2D layer, GameState state, MapState map, IWaters waters, Rect2 view, float delta)
    {
        wait -= delta;

        if (wait > 0)
        {
            return;
        }

        wait = every;

        if (map.IsIndoors || state.World.Weather != Weather.Sunny || state.Phase == DayPhase.Evening)
        {
            return;
        }

        for (int attempt = 0; attempt < tries; attempt++)
        {
            Vector2 at = (view.Position + new Vector2(random.NextSingle() * view.Size.X, random.NextSingle() * view.Size.Y)).Floor();
            Cell cell = new((int)MathF.Floor(at.X / 16), (int)MathF.Floor(at.Y / 16));

            if (!map.Contains(cell) || map.GroundAt(cell) != Ground.Water || !waters.Holds(at, reach))
            {
                continue;
            }

            layer.AddChild(new Effect { Texture = art.Get("fx_sparkle"), Position = at + new Vector2(0.5f, 0.5f), Life = 0.7f, Linger = 0.2f });
            return;
        }
    }
}
