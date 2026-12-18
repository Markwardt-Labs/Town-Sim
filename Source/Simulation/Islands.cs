namespace Markwardt.TownSim;

/// <summary>The dangerous islands ships sail to: their laying out, their beasts and chests each day, and which of them a ship can reach.</summary>
internal interface IIslands
{
    /// <summary>Lays out an island for the first time, with its beasts about.</summary>
    /// <param name="context">The game.</param>
    /// <param name="island">The island.</param>
    /// <returns>The island's map.</returns>
    MapState Make(ISimContext context, IslandInfo island);

    /// <summary>Sets the beasts out on every island that has been laid out, and fills what regrows or was looted a week ago.</summary>
    /// <param name="context">The game.</param>
    void Populate(ISimContext context);

    /// <summary>Lists the islands whose ship has been built.</summary>
    /// <param name="context">The game.</param>
    /// <returns>The islands.</returns>
    IReadOnlyList<IslandInfo> Moored(ISimContext context);

    /// <summary>Gets a farmer ready to sail from a ship at the coast, which takes the ship to be built and a farmer with nothing in hand.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who sails.</param>
    /// <param name="island">The island's identifier.</param>
    /// <returns>True when they may go.</returns>
    bool Sail(ISimContext context, PlayerState player, string island);
}

/// <inheritdoc />
internal sealed class Islands(IMapGenerator generator, ICombat combat) : IIslands
{
    /// <inheritdoc />
    public MapState Make(ISimContext context, IslandInfo island)
    {
        MapState made = generator.Island(island, context.State.World.Seed);
        Muster(context, made, island);
        return made;
    }

    /// <inheritdoc />
    public void Populate(ISimContext context)
    {
        foreach (IslandInfo island in context.Catalog.Islands.Where(island => context.State.Maps.ContainsKey(island.Id)))
        {
            MapState map = context.State.Maps[island.Id];
            Muster(context, map, island);
            Regrow(context, map, island);
            WorldFacts world = context.State.World;
            int looted = world.Total($"looted_{island.Id}");

            if (map.Objects.Values.Count(found => found.Kind == ObjectKind.Treasure) < island.Chests && (looted == 0 || world.Day - looted >= 7))
            {
                generator.Bury(map, island.Chests - map.Objects.Values.Count(found => found.Kind == ObjectKind.Treasure), unchecked(world.Seed + (world.Day * 104729)));
            }

            context.Touch(map);
        }
    }

    /// <inheritdoc />
    public IReadOnlyList<IslandInfo> Moored(ISimContext context)
        => [.. context.Catalog.Islands.Where(island => context.State.World.Cleared.Contains(island.Hull))];

    /// <inheritdoc />
    public bool Sail(ISimContext context, PlayerState player, string island)
    {
        if (!Moored(context).Any(known => known.Id == island) || context.State.AreaOf(player) != "coast" || player.Activity != PlayerActivity.Idle)
        {
            return false;
        }

        player.Mounted = false;
        return true;
    }

    private void Muster(ISimContext context, MapState map, IslandInfo island)
    {
        foreach (HappeningBeast beast in island.Beasts)
        {
            if (combat.Scatter(context, beast.Kind, map, beast.Count, map.Id) > 0 && beast.Champion)
            {
                combat.Promote(context.State.Enemies[^1]);
            }
        }
    }

    // What was gathered or quarried is back in places by morning, in a little of every kind the island grows.
    private void Regrow(ISimContext context, MapState map, IslandInfo island)
    {
        int land = map.Tiles.Count(tile => (Ground)tile == island.Land.Land);

        foreach (GrowthScatter scatter in island.Land.Scatter.Where(scatter => scatter.Kind is ObjectKind.Forage or ObjectKind.Weed or ObjectKind.Rock or ObjectKind.Ore or ObjectKind.DigSpot))
        {
            int present = map.Objects.Values.Count(found => found.Kind == scatter.Kind && scatter.Items.Contains(found.Item));
            int wanted = Math.Min(Math.Max(1, scatter.Per * land / 1000 / 10), (scatter.Per * land / 1000) - present);
            Ground on = scatter.On ?? island.Land.Land;

            for (int attempt = 0; attempt < wanted * 12 && wanted > 0; attempt++)
            {
                Cell cell = new(context.Random.Next(2, map.Width - 2), context.Random.Next(2, map.Height - 2));

                if (map.GroundAt(cell) == on && map.ObjectAt(cell) is null && Math.Abs(cell.X - map.Places["spawn"].X) + Math.Abs(cell.Y - map.Places["spawn"].Y) >= 6)
                {
                    map.Objects[map.Index(cell)] = new MapObject { Kind = scatter.Kind, Item = scatter.Items[context.Random.Next(scatter.Items.Count)], Health = scatter.Health };
                    wanted--;
                }
            }
        }
    }
}
