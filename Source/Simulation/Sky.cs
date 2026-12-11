namespace Markwardt.TownSim;

/// <summary>What happens overhead: which days and nights have something to see, and what it does.</summary>
internal interface ISky
{
    /// <summary>Draws what the sky holds for a day.</summary>
    /// <param name="context">The game.</param>
    /// <param name="season">The season of the day.</param>
    /// <param name="before">The weather of the day before.</param>
    /// <param name="weather">The weather of the day.</param>
    /// <returns>The event, often none.</returns>
    SkyEvent Roll(ISimContext context, Season season, Weather before, Weather weather);

    /// <summary>Brings in the day's sky, decides tomorrow's and clears up after the night.</summary>
    /// <param name="context">The game, already on the new day and its weather.</param>
    /// <param name="before">The weather of the day that ended.</param>
    void NewDay(ISimContext context, Weather before);

    /// <summary>Does what the evening sky does, once every ten minutes after eight.</summary>
    /// <param name="context">The game.</param>
    void Update(ISimContext context);

    /// <summary>Has the astronomer being talked to tell what is coming.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who asks.</param>
    void Foretell(ISimContext context, PlayerState player);
}

/// <inheritdoc />
internal sealed class Sky : ISky
{
    private readonly string astronomer = "ione";
    private readonly string shard = "star_shard";
    private readonly int nightfall = 1200;
    private readonly int mostLying = 6;
    private readonly int leftByDawn = 3;
    private readonly int auroraEnergy = 3;
    private readonly int ringEnergy = 2;

    /// <inheritdoc />
    public SkyEvent Roll(ISimContext context, Season season, Weather before, Weather weather)
    {
        if (weather != Weather.Sunny)
        {
            return SkyEvent.None;
        }

        if (SkyEvent.Rainbow.Suits(season, before, weather) && context.Random.Next(2) == 0)
        {
            return SkyEvent.Rainbow;
        }

        int roll = context.Random.Next(100);
        return season switch
        {
            Season.Winter => roll < 22 ? SkyEvent.Aurora : roll < 30 ? SkyEvent.MeteorShower : SkyEvent.None,
            Season.Summer => roll < 12 ? SkyEvent.MeteorShower : SkyEvent.None,
            _ => roll < 12 ? SkyEvent.Fog : roll < 19 ? SkyEvent.MeteorShower : SkyEvent.None,
        };
    }

    /// <inheritdoc />
    public void NewDay(ISimContext context, Weather before)
    {
        WorldFacts world = context.State.World;
        bool starlit = world.Sky == SkyEvent.MeteorShower;
        world.Sky = world.SkyTomorrow.Suits(world.Season, before, world.Weather) ? world.SkyTomorrow : SkyEvent.None;
        // The day was already advanced, so this is the season of the day after it.
        world.SkyTomorrow = Roll(context, (Season)(world.Day / 28 % 4), world.Weather, world.Forecast);
        world.SkyBeats = 0;
        Gather(context);

        // Some of what fell is still lying about for those who slept through it.
        for (int fallen = 0; starlit && fallen < leftByDawn; fallen++)
        {
            Fall(context, context.State.Maps["settlement"], null);
        }

        if (world.Sky == SkyEvent.Fog)
        {
            context.Announce("Mist lies over the valley this morning.");
        }
        else if (world.Sky == SkyEvent.Rainbow)
        {
            context.Announce("A rainbow stands over the valley!");
        }
    }

    /// <inheritdoc />
    public void Update(ISimContext context)
    {
        GameState state = context.State;
        int due = state.Minutes < nightfall ? 0 : ((int)(state.Minutes - nightfall) / 10) + 1;

        if (due <= state.World.SkyBeats)
        {
            return;
        }

        bool first = state.World.SkyBeats == 0;
        state.World.SkyBeats = due;
        SkyEvent overhead = state.Overhead;

        if (first && overhead == SkyEvent.MeteorShower)
        {
            context.Announce("Stars are falling! Look for their shards on the ground.");
        }
        else if (first && overhead == SkyEvent.Aurora)
        {
            context.Announce("The northern lights are out. Stand under them a while.");
        }

        foreach (PlayerState player in context.Active)
        {
            int gained = (overhead == SkyEvent.Aurora && !state.Maps[player.Map].IsIndoors ? auroraEnergy : 0) + (player.Ring == "star_ring" ? ringEnergy : 0);
            player.Energy = Math.Min(player.MaxEnergy, player.Energy + gained);
        }

        if (overhead == SkyEvent.MeteorShower && due % 2 == 1)
        {
            // A star comes down near somebody who is out to see it, or else on the farm.
            List<PlayerState> outside = [.. context.Active.Where(player => !state.Maps[player.Map].IsIndoors)];
            PlayerState? watcher = outside.Count > 0 ? outside[context.Random.Next(outside.Count)] : null;
            MapState map = state.Maps[watcher?.Map ?? "settlement"];

            if (Fall(context, map, watcher) is { } landed)
            {
                context.Effect("starfall", map.Id, landed.X + 0.5f, landed.Y + 0.5f);
                context.Sound("starfall", map.Id, landed.X, landed.Y);
            }
        }
    }

    /// <inheritdoc />
    public void Foretell(ISimContext context, PlayerState player)
    {
        if (player.Conversation?.Villager != astronomer)
        {
            return;
        }

        WorldFacts world = context.State.World;
        string tonight = world.Sky.IsNightly && context.State.Minutes < nightfall ? $"Tonight, {world.Sky.Omen}. " : "";
        context.Toast(player.Id, $"{context.Catalog.Villager(astronomer)!.Name}: \"{tonight}Tomorrow, {world.SkyTomorrow.Omen}.\"");
    }

    // Shards burn out with the next dawn, so they never pile up.
    private void Gather(ISimContext context)
    {
        foreach (MapState map in context.State.Maps.Values)
        {
            foreach (int index in map.Objects.Where(pair => IsShard(pair.Value)).Select(pair => pair.Key).ToList())
            {
                map.Objects.Remove(index);
                context.Touch(map, map.CellAt(index));
            }
        }
    }

    private bool IsShard(MapObject found)
        => found.Kind == ObjectKind.Forage && found.Item == shard;

    private Cell? Fall(ISimContext context, MapState map, PlayerState? watcher)
    {
        if (map.Objects.Values.Count(IsShard) >= mostLying)
        {
            return null;
        }

        for (int attempt = 0; attempt < 60; attempt++)
        {
            Cell cell = watcher is null
                ? new Cell(context.Random.Next(2, map.Width - 2), context.Random.Next(2, map.Height - 2))
                : new Cell((int)watcher.X + context.Random.Next(-7, 8), (int)watcher.Y + context.Random.Next(-5, 6));

            if (!map.Contains(cell) || map.IsBlocked(cell) || map.ObjectAt(cell) is not null || map.SoilAt(cell) is not null || map.BuildingAt(cell) is not null || context.State.IsWayThrough(map, cell))
            {
                continue;
            }

            map.Objects[map.Index(cell)] = new MapObject { Kind = ObjectKind.Forage, Item = shard, Health = 1 };
            context.Touch(map, cell);
            return cell;
        }

        return null;
    }
}
