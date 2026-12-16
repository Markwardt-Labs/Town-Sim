namespace Markwardt.TownSim;

/// <summary>The sun winking off open water, here and there, while there is sun to wink, the full moon doing the same in silver, and bubbles breaking out of lava at any hour. Nothing here is state, so each machine draws its own.</summary>
internal interface ISparkles
{
    /// <summary>Lets time pass, lighting a sparkle on the water and raising a bubble from the lava in view now and then.</summary>
    /// <param name="layer">The node the sparkles are put in, which lies over the water.</param>
    /// <param name="state">The game.</param>
    /// <param name="map">The map being shown.</param>
    /// <param name="area">The area of the map the viewer stands in, whose weather and season it shows.</param>
    /// <param name="waters">Where that map's open water is.</param>
    /// <param name="view">The area seen, in pixels.</param>
    /// <param name="delta">The seconds since the last call.</param>
    void Step(Node2D layer, GameState state, MapState map, string area, IWaters waters, Rect2 view, float delta);
}

/// <inheritdoc />
internal sealed class Sparkles(IArt art) : ISparkles
{
    private readonly Random random = new();
    private readonly Vector2 reach = new(3, 3);
    private readonly float every = 0.15f;
    // Points tried each time, so that a map with little water in view sparkles less than a lake does.
    private readonly int tries = 4;
    private readonly float bubbling = 0.3f;
    private float wait;
    private float bubbleWait;

    /// <inheritdoc />
    public void Step(Node2D layer, GameState state, MapState map, string area, IWaters waters, Rect2 view, float delta)
    {
        Bubble(layer, map, view, delta);
        wait -= delta;

        if (wait > 0)
        {
            return;
        }

        wait = every;

        bool moonlit = state.Phase == DayPhase.Evening && state.World.Moon == MoonPhase.Full;

        if (map.IsIndoors || map.Falling(state.World.Weather, area) != Weather.Sunny || (state.Phase == DayPhase.Evening && !moonlit))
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

            layer.AddChild(new Effect { Texture = art.Get("fx_sparkle"), Position = at + new Vector2(0.5f, 0.5f), Life = 0.7f, Linger = 0.2f, Modulate = moonlit ? new Color(0.78f, 0.88f, 1f) : Colors.White });
            return;
        }
    }

    // Only well inside a pool, so that no bubble bursts over its crust or the rock beside it.
    private void Bubble(Node2D layer, MapState map, Rect2 view, float delta)
    {
        bubbleWait -= delta;

        if (bubbleWait > 0)
        {
            return;
        }

        bubbleWait = bubbling;

        for (int attempt = 0; attempt < tries * 2; attempt++)
        {
            Vector2 at = view.Position + new Vector2(random.NextSingle() * view.Size.X, random.NextSingle() * view.Size.Y);
            Cell cell = new((int)MathF.Floor(at.X / 16), (int)MathF.Floor(at.Y / 16));

            if (!Molten(map, cell) || !Molten(map, new Cell(cell.X - 1, cell.Y)) || !Molten(map, new Cell(cell.X + 1, cell.Y)) || !Molten(map, new Cell(cell.X, cell.Y - 1)) || !Molten(map, new Cell(cell.X, cell.Y + 1)))
            {
                continue;
            }

            Texture2D[] frames = [art.Get("fx_lava_bubble"), art.Get("fx_lava_bubble_1"), art.Get("fx_lava_bubble_2"), art.Get("fx_lava_bubble_3")];
            layer.AddChild(new Effect { Texture = frames[0], Frames = frames, Position = new Vector2((cell.X * 16) + 8, (cell.Y * 16) + 8), Life = 1, Linger = 0.8f });
            return;
        }
    }

    private bool Molten(MapState map, Cell cell)
        => map.Contains(cell) && map.GroundAt(cell) == Ground.Lava;
}
