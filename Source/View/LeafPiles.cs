namespace Markwardt.TownSim;

/// <summary>The heaps of leaves under the trees in the fall, which fly apart when somebody walks through them. They only move pictures, so each machine heaps and scatters its own, and they are raked up anew each day.</summary>
internal interface ILeafPiles
{
    /// <summary>Forgets the pictures of a map that is being left.</summary>
    void Clear();

    /// <summary>Heaps the leaves of a map and scatters what is walked through.</summary>
    /// <param name="layer">The node the pictures are put in, which sorts them with everything else.</param>
    /// <param name="state">The game.</param>
    /// <param name="map">The map being shown.</param>
    /// <returns>Where a heap has just flown apart, in pixels, or null when none has.</returns>
    Vector2? Step(Node2D layer, GameState state, MapState map);
}

/// <inheritdoc />
internal sealed class LeafPiles(IArt art) : ILeafPiles
{
    private readonly Random random = new();
    private readonly Dictionary<Cell, Sprite2D> heaps = [];
    private readonly HashSet<(string Map, Cell Cell)> scattered = [];
    private readonly Color[] colours = [new Color(0.96f, 0.56f, 0.2f), new Color(0.86f, 0.36f, 0.16f), new Color(0.96f, 0.8f, 0.28f), new Color(0.66f, 0.36f, 0.16f)];
    private (string Map, int Day) heaped = ("", 0);
    private int day;

    /// <inheritdoc />
    public void Clear()
    {
        foreach (Sprite2D heap in heaps.Values)
        {
            heap.QueueFree();
        }

        heaps.Clear();
        heaped = ("", 0);
    }

    /// <inheritdoc />
    public Vector2? Step(Node2D layer, GameState state, MapState map)
    {
        if (state.World.Season != Season.Fall || map.IsIndoors || map.Snowbound(state.World.Season))
        {
            Clear();
            return null;
        }

        if (day != state.World.Day)
        {
            scattered.Clear();
            day = state.World.Day;
        }

        if (heaped != (map.Id, day))
        {
            Heap(layer, map);
        }

        // Something set down or dug where a heap lay takes its place.
        foreach (Cell taken in heaps.Keys.Where(cell => !Lies(map, cell)).ToList())
        {
            heaps[taken].QueueFree();
            heaps.Remove(taken);
        }

        Vector2? burst = null;

        foreach (PlayerState player in state.Players.Values.Where(player => player.Connected && player.Map == map.Id && player.Moving))
        {
            burst = Kick(layer, map, player.X, player.Y) ?? burst;
        }

        foreach (VillagerState villager in state.Villagers.Values.Where(villager => villager.Arrived && villager.Map == map.Id && villager.Moving))
        {
            burst = Kick(layer, map, villager.X, villager.Y) ?? burst;
        }

        foreach (PetState pet in state.Pets.Where(pet => pet.Map == map.Id))
        {
            burst = Kick(layer, map, pet.X, pet.Y) ?? burst;
        }

        return burst;
    }

    private bool Lies(MapState map, Cell cell)
        => map.Contains(cell) && map.GroundAt(cell) is Ground.Grass or Ground.Alpine && map.ObjectAt(cell) is null && map.SoilAt(cell) is null && map.BuildingAt(cell) is null;

    // About one broadleaf tree in three has its leaves heaped below it, a little to one side or the other.
    private void Heap(Node2D layer, MapState map)
    {
        Clear();
        heaped = (map.Id, day);

        foreach ((int index, MapObject found) in map.Objects)
        {
            if (found.Kind != ObjectKind.FruitTree && !(found.Kind == ObjectKind.Tree && found.Item == "tree_oak"))
            {
                continue;
            }

            Cell trunk = map.CellAt(index);
            int roll = Math.Abs((trunk.X * 31) + (trunk.Y * 17) + day);
            Cell cell = new(trunk.X + (roll / 3 % 3) - 1, trunk.Y + 1);

            if (roll % 3 != 0 || heaps.ContainsKey(cell) || !Lies(map, cell))
            {
                continue;
            }

            // A heap is sorted near the top of its tile, so that whoever stands in it is drawn over it.
            Sprite2D heap = new() { Texture = art.Get(scattered.Contains((map.Id, cell)) ? "leaf_scatter" : "leaf_pile"), Position = new Vector2((cell.X * 16) + 8, (cell.Y * 16) + 6), Offset = new Vector2(0, 4) };
            layer.AddChild(heap);
            heaps[cell] = heap;
        }
    }

    private Vector2? Kick(Node2D layer, MapState map, float x, float y)
    {
        Cell cell = new((int)MathF.Floor(x), (int)MathF.Floor(y - 0.1f));

        if (!heaps.TryGetValue(cell, out Sprite2D? heap) || !scattered.Add((map.Id, cell)))
        {
            return null;
        }

        heap.Texture = art.Get("leaf_scatter");
        Vector2 at = heap.Position + heap.Offset;

        for (int leaf = 0; leaf < 12; leaf++)
        {
            layer.AddChild(new Effect
            {
                Texture = art.Get("fx_leaf_bit"),
                Position = at + new Vector2(random.Next(-6, 7), random.Next(-2, 4)),
                Drift = new Vector2(random.Next(-34, 35), -random.Next(30, 75)),
                Gravity = 140,
                Wobble = 10,
                Phase = random.NextSingle() * MathF.Tau,
                Life = 0.7f + (random.NextSingle() * 0.5f),
                Linger = 0.45f,
                Modulate = colours[random.Next(colours.Length)],
                ZIndex = 4,
            });
        }

        return at;
    }
}
