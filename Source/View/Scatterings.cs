namespace Markwardt.TownSim;

/// <summary>What each season leaves lying to be walked through: dandelion clocks in spring, tufts where butterflies rest in summer, heaps of leaves under the trees in the fall and drifts where snow lies. They only move pictures, so each machine lays and scatters its own, anew each day.</summary>
internal interface IScatterings
{
    /// <summary>Forgets the pictures of a map that is being left.</summary>
    void Clear();

    /// <summary>Lays what the season leaves on a map and scatters what is walked through.</summary>
    /// <param name="layer">The node the pictures are put in, which sorts them with everything else.</param>
    /// <param name="state">The game.</param>
    /// <param name="map">The map being shown.</param>
    /// <param name="area">The area of the map the viewer stands in, whose weather and season it shows.</param>
    /// <returns>Where something has just flown apart, in pixels, or null when nothing has.</returns>
    Vector2? Step(Node2D layer, GameState state, MapState map, string area);
}

/// <inheritdoc />
internal sealed class Scatterings(IArt art) : IScatterings
{
    private readonly Random random = new();
    private readonly Dictionary<Cell, Sprite2D> lying = [];
    private readonly HashSet<(string Map, Cell Cell)> scattered = [];
    private readonly Color[] leaves = [new Color(0.96f, 0.56f, 0.2f), new Color(0.86f, 0.36f, 0.16f), new Color(0.96f, 0.8f, 0.28f), new Color(0.66f, 0.36f, 0.16f)];
    private readonly Color[] wings = [new Color(0.98f, 0.72f, 0.24f), new Color(0.56f, 0.72f, 1), new Color(1, 0.96f, 0.9f), new Color(0.96f, 0.52f, 0.68f)];
    // About one tile of open grass in this many has something lying on it.
    private readonly int sparse = 70;
    private (string Map, int Day, string Kind) laid = ("", 0, "");
    private int day;

    /// <inheritdoc />
    public void Clear()
    {
        foreach (Sprite2D picture in lying.Values)
        {
            picture.QueueFree();
        }

        lying.Clear();
        laid = ("", 0, "");
    }

    /// <inheritdoc />
    public Vector2? Step(Node2D layer, GameState state, MapState map, string area)
    {
        if (Kind(state.World.Season, map, area) is not { } kind)
        {
            Clear();
            return null;
        }

        if (day != state.World.Day)
        {
            scattered.Clear();
            day = state.World.Day;
        }

        if (laid != (map.Id, day, kind))
        {
            Lay(layer, map, kind);
        }

        // Something set down or dug where one lay takes its place.
        foreach (Cell taken in lying.Keys.Where(cell => !Lies(map, cell)).ToList())
        {
            lying[taken].QueueFree();
            lying.Remove(taken);
        }

        Vector2? burst = null;

        foreach (PlayerState player in state.Players.Values.Where(player => player.Connected && player.Map == map.Id && player.Moving && !player.Flying))
        {
            burst = Kick(layer, map, kind, player.X, player.Y) ?? burst;
        }

        foreach (VillagerState villager in state.Villagers.Values.Where(villager => villager.Arrived && villager.Map == map.Id && villager.Moving))
        {
            burst = Kick(layer, map, kind, villager.X, villager.Y) ?? burst;
        }

        foreach (PetState pet in state.Pets.Where(pet => pet.Map == map.Id && pet.Moving))
        {
            burst = Kick(layer, map, kind, pet.X, pet.Y) ?? burst;
        }

        return burst;
    }

    // The kind is also the name of its picture, and of the one left behind with "_scatter" after it.
    private string? Kind(Season season, MapState map, string area)
        => map.IsIndoors ? null
            // It is always spring above the clouds.
            : map.Id == "skyholm" ? "dandelions"
            : map.Snowbound(season, area) ? "snow_drift"
            : season switch { Season.Spring => "dandelions", Season.Summer => "meadow_tuft", Season.Fall => "leaf_pile", _ => null };

    private bool Lies(MapState map, Cell cell)
        => map.Contains(cell) && map.GroundAt(cell) is Ground.Grass or Ground.Alpine or Ground.Heath or Ground.Snow
            && map.ObjectAt(cell) is null && map.SoilAt(cell) is null && map.BuildingAt(cell) is null;

    // Leaves fall where there are trees to drop them: about one broadleaf tree in three has a heap below it, a little to one side or the other. The rest are dotted about the open ground, in other places each day.
    private IEnumerable<Cell> Spots(MapState map, string kind)
    {
        if (kind != "leaf_pile")
        {
            return Enumerable.Range(0, map.Width * map.Height).Select(map.CellAt).Where(cell => (((cell.X * 73856093) ^ (cell.Y * 19349663) ^ (day * 83492791)) & int.MaxValue) % sparse == 0);
        }

        return map.Objects
            .Where(pair => pair.Value.Kind == ObjectKind.FruitTree || (pair.Value.Kind == ObjectKind.Tree && pair.Value.Item == "tree_oak"))
            .Select(pair => map.CellAt(pair.Key))
            .Select(trunk => (Trunk: trunk, Roll: Math.Abs((trunk.X * 31) + (trunk.Y * 17) + day)))
            .Where(tree => tree.Roll % 3 == 0)
            .Select(tree => new Cell(tree.Trunk.X + (tree.Roll / 3 % 3) - 1, tree.Trunk.Y + 1));
    }

    private void Lay(Node2D layer, MapState map, string kind)
    {
        Clear();
        laid = (map.Id, day, kind);

        foreach (Cell cell in Spots(map, kind).ToList())
        {
            if (lying.ContainsKey(cell) || !Lies(map, cell))
            {
                continue;
            }

            // It is sorted near the top of its tile, so that whoever stands in it is drawn over it.
            Sprite2D picture = new() { Texture = art.Get(scattered.Contains((map.Id, cell)) ? Look(kind, cell) + "_scatter" : Look(kind, cell)), Position = new Vector2((cell.X * 16) + 8, (cell.Y * 16) + 6), Offset = new Vector2(0, 4) };
            layer.AddChild(picture);
            lying[cell] = picture;
        }
    }

    private Vector2? Kick(Node2D layer, MapState map, string kind, float x, float y)
    {
        Cell cell = new((int)MathF.Floor(x), (int)MathF.Floor(y - 0.1f));

        if (!lying.TryGetValue(cell, out Sprite2D? picture) || !scattered.Add((map.Id, cell)))
        {
            return null;
        }

        picture.Texture = art.Get(Look(kind, cell) + "_scatter");
        Vector2 at = picture.Position + picture.Offset;
        int pieces = kind == "meadow_tuft" ? 3 : 12;

        for (int piece = 0; piece < pieces; piece++)
        {
            layer.AddChild(Piece(kind, at + new Vector2(random.Next(-6, 7), random.Next(-3, 3))));
        }

        return at;
    }

    // Each comes in a few arrangements (its name and _v1, _v2 and so on), picked by the tile it lies on.
    private string Look(string kind, Cell cell)
    {
        int count = 1;

        while (art.Has($"{kind}_v{count}"))
        {
            count++;
        }

        int look = (((cell.X * 374761393) ^ (cell.Y * 668265263)) >>> 7) % count;
        return look > 0 ? $"{kind}_v{look}" : kind;
    }

    private Effect Piece(string kind, Vector2 at)
        => kind switch
        {
            // Seeds drift off slowly and are a long while coming down.
            "dandelions" => new Effect { Texture = art.Get("fx_seed"), Position = at, Drift = new Vector2(random.Next(-6, 19), -random.Next(8, 22)), Gravity = 3, Wobble = 9, Phase = random.NextSingle() * MathF.Tau, Life = 1.8f + random.NextSingle(), Linger = 1.2f, ZIndex = 5 },
            "meadow_tuft" => new Effect { Texture = art.Get("fx_flutter"), Position = at, Drift = new Vector2(random.Next(-18, 19), -random.Next(14, 26)), Wobble = 34, Sway = 4, Phase = random.NextSingle() * MathF.Tau, Life = 2.6f + random.NextSingle(), Linger = 1.8f, Modulate = wings[random.Next(wings.Length)], ZIndex = 5 },
            "snow_drift" => new Effect { Texture = art.Get("fx_mote"), Position = at, Drift = new Vector2(random.Next(-30, 31), -random.Next(16, 46)), Gravity = 130, Life = 0.4f + (random.NextSingle() * 0.3f), Linger = 0.2f, Modulate = new Color(0.94f, 0.97f, 1), ZIndex = 4 },
            _ => new Effect { Texture = art.Get("fx_leaf_bit"), Position = at, Drift = new Vector2(random.Next(-34, 35), -random.Next(30, 75)), Gravity = 140, Wobble = 10, Phase = random.NextSingle() * MathF.Tau, Life = 0.7f + (random.NextSingle() * 0.5f), Linger = 0.45f, Modulate = leaves[random.Next(leaves.Length)], ZIndex = 4 },
        };
}
