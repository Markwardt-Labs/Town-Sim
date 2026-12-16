namespace Markwardt.TownSim;

/// <summary>The water that lies on the paths on a wet day: pocked with rings while it rains and splashing underfoot. It is only for show, so each machine lays its own.</summary>
internal interface IPuddles
{
    /// <summary>Forgets the puddles of a map that is being left.</summary>
    void Clear();

    /// <summary>Lays or dries the puddles of a map, and lets time pass over them.</summary>
    /// <param name="ground">The node the water lies in, beneath everything that stands.</param>
    /// <param name="layer">The node splashes are put in, which sorts them with everything else.</param>
    /// <param name="state">The game.</param>
    /// <param name="map">The map being shown.</param>
    /// <param name="area">The area of the map the viewer stands in, whose weather and season it shows.</param>
    /// <param name="view">The area seen, in pixels.</param>
    /// <param name="delta">The seconds since the last call.</param>
    /// <returns>Where somebody has just stepped into the water, in pixels, or null when nobody has.</returns>
    Vector2? Step(Node2D ground, Node2D layer, GameState state, MapState map, string area, Rect2 view, float delta);
}

/// <inheritdoc />
internal sealed class Puddles(IArt art) : IPuddles
{
    private readonly Random random = new();
    private readonly Dictionary<Cell, Sprite2D> lying = [];
    private readonly Dictionary<string, Cell> stood = [];
    // About one tile of bare path in this many holds water.
    private readonly int sparse = 9;
    private readonly float drop = 0.12f;
    private (string Map, int Day) laid = ("", 0);
    private float wait;

    /// <inheritdoc />
    public void Clear()
    {
        foreach (Sprite2D puddle in lying.Values)
        {
            puddle.QueueFree();
        }

        lying.Clear();
        stood.Clear();
        laid = ("", 0);
    }

    /// <inheritdoc />
    public Vector2? Step(Node2D ground, Node2D layer, GameState state, MapState map, string area, Rect2 view, float delta)
    {
        bool raining = map.Falling(state.World.Weather, area) is Weather.Rain or Weather.Storm;

        // The water still stands under the rainbow that follows a wet day.
        if ((!raining && state.Overhead != SkyEvent.Rainbow) || map.IsIndoors || area is "dunes" or "volcano" or "skyholm" || map.Snowbound(state.World.Season, area))
        {
            Clear();
            return null;
        }

        if (laid != (map.Id, state.World.Day))
        {
            Lay(ground, map, state.World.Day);
        }

        // Whatever is set down or dug where water lay takes its place.
        foreach (Cell taken in lying.Keys.Where(cell => !Holds(map, cell)).ToList())
        {
            lying[taken].QueueFree();
            lying.Remove(taken);
        }

        if (raining)
        {
            Patter(ground, view, delta);
        }

        Vector2? splash = null;

        foreach (PlayerState player in state.Players.Values.Where(player => player.Connected && player.Map == map.Id))
        {
            splash = Wade(layer, "player:" + player.Id, player.X, player.Y, player.Moving && !player.Flying) ?? splash;
        }

        foreach (VillagerState villager in state.Villagers.Values.Where(villager => villager.Arrived && villager.Map == map.Id))
        {
            splash = Wade(layer, "villager:" + villager.Id, villager.X, villager.Y, villager.Moving) ?? splash;
        }

        foreach (PetState pet in state.Pets.Where(pet => pet.Map == map.Id))
        {
            splash = Wade(layer, "pet:" + pet.Id, pet.X, pet.Y, pet.Moving) ?? splash;
        }

        return splash;
    }

    private bool Holds(MapState map, Cell cell)
        => map.Contains(cell) && map.GroundAt(cell) is Ground.Path or Ground.Dirt or Ground.Stone or Ground.Mud
            && map.ObjectAt(cell) is null && map.SoilAt(cell) is null && map.BuildingAt(cell) is null;

    // The hollows are in other places after each day's rain.
    private void Lay(Node2D ground, MapState map, int day)
    {
        Clear();
        laid = (map.Id, day);

        foreach (Cell cell in Enumerable.Range(0, map.Width * map.Height).Select(map.CellAt))
        {
            int roll = Roll(cell, day);

            if (roll % sparse != 0 || !Holds(map, cell))
            {
                continue;
            }

            Sprite2D puddle = new() { Texture = art.Get("puddle_" + (roll / sparse % 3)), Position = new Vector2((cell.X * 16) + 8, (cell.Y * 16) + 9), FlipH = roll / sparse / 3 % 2 == 1 };
            ground.AddChild(puddle);
            lying[cell] = puddle;
        }
    }

    // Stirred well, so that the puddles of a straight path do not fall into step with one another.
    private int Roll(Cell cell, int day)
    {
        uint mixed = unchecked(((uint)cell.X * 374761393u) + ((uint)cell.Y * 668265263u) + ((uint)day * 2246822519u));
        mixed = unchecked((mixed ^ (mixed >> 13)) * 1274126177u);
        return (int)((mixed ^ (mixed >> 16)) & int.MaxValue);
    }

    // Drops ring one puddle after another, among those in sight.
    private void Patter(Node2D ground, Rect2 view, float delta)
    {
        wait -= delta;

        if (wait > 0)
        {
            return;
        }

        wait = drop;
        List<Sprite2D> seen = [.. lying.Values.Where(puddle => view.HasPoint(puddle.Position))];

        for (int ring = 0; ring < (seen.Count + 5) / 6; ring++)
        {
            ground.AddChild(Ring(seen[random.Next(seen.Count)].Position + new Vector2(random.Next(-4, 5), random.Next(-2, 3)), 0.25f));
        }
    }

    private Effect Ring(Vector2 at, float size)
        => new() { Texture = art.Get("fx_ripple"), Position = at, Life = 0.5f, Linger = 0.15f, Grow = 1.4f, Scale = new Vector2(size, size) };

    private Vector2? Wade(Node2D layer, string who, float x, float y, bool moving)
    {
        Cell cell = new((int)MathF.Floor(x), (int)MathF.Floor(y - 0.1f));
        bool entered = moving && stood.TryGetValue(who, out Cell before) && before != cell && lying.ContainsKey(cell);
        stood[who] = cell;

        if (!entered)
        {
            return null;
        }

        Vector2 at = lying[cell].Position;
        layer.AddChild(Ring(at, 0.6f));

        for (int bead = 0; bead < 8; bead++)
        {
            layer.AddChild(new Effect { Texture = art.Get("fx_drop"), Position = at + new Vector2(random.Next(-5, 6), random.Next(-2, 3)), Drift = new Vector2(random.Next(-30, 31), -random.Next(25, 60)), Gravity = 220, Life = 0.3f + (random.NextSingle() * 0.2f), Linger = 0.2f, ZIndex = 4 });
        }

        return at;
    }
}
