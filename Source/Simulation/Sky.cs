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

    /// <summary>Welcomes the sky of the phase the day has reached, once: a rainbow or sky whales in the afternoon, and in the evening falling stars and a rest under the lights.</summary>
    /// <param name="context">The game.</param>
    void Update(ISimContext context);

    /// <summary>Has the astronomer being talked to tell what is coming.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who asks.</param>
    void Foretell(ISimContext context, PlayerState player);

    /// <summary>Has the sky whales answer a farmer who dances beneath them, once in a day.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who dances.</param>
    void Hail(ISimContext context, PlayerState player);
}

/// <inheritdoc />
internal sealed class Sky(IWonders wonders) : ISky
{
    private readonly string astronomer = "ione";
    private readonly string shard = "star_shard";
    private readonly string amber = "cloud_amber";
    private readonly int mostLying = 6;
    private readonly int fallen = 5;
    private readonly int leftByDawn = 3;
    private readonly int auroraEnergy = 20;
    private readonly int ringEnergy = 10;
    private readonly int moonEnergy = 25;
    private readonly int moonHealth = 10;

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
            Season.Summer => roll < 12 ? SkyEvent.MeteorShower : roll < 23 ? SkyEvent.Whales : SkyEvent.None,
            _ => roll < 12 ? SkyEvent.Fog : roll < 19 ? SkyEvent.MeteorShower : roll < 29 ? SkyEvent.Whales : SkyEvent.None,
        };
    }

    /// <inheritdoc />
    public void NewDay(ISimContext context, Weather before)
    {
        WorldFacts world = context.State.World;
        bool starlit = world.Sky == SkyEvent.MeteorShower && world.SkyShown == DayPhase.Evening;
        world.Sky = world.SkyTomorrow.Suits(world.Season, before, world.Weather) ? world.SkyTomorrow : SkyEvent.None;
        // The day was already advanced, so this is the season of the day after it.
        world.SkyTomorrow = Roll(context, (Season)(world.Day / 28 % 4), world.Weather, world.Forecast);
        world.SkyShown = null;
        Gather(context);

        // Some of what fell is still lying about for those who slept through it.
        for (int left = 0; starlit && left < leftByDawn; left++)
        {
            Fall(context, context.State.MapOf("settlement")!, null, "settlement");
        }

        if (world.Sky == SkyEvent.Fog)
        {
            context.Announce("Mist lies over the valley this morning.");
        }
    }

    /// <inheritdoc />
    public void Update(ISimContext context)
    {
        GameState state = context.State;
        WorldFacts world = state.World;
        SkyEvent overhead = state.Overhead;

        if (world.SkyShown != state.Phase)
        {
            world.SkyShown = state.Phase;

            if (overhead != SkyEvent.Rainbow)
            {
                wonders.Fade(context);
            }

            if (overhead == SkyEvent.Rainbow)
            {
                context.Announce("A rainbow stands over the valley!");
                wonders.Arch(context);
            }
            else if (overhead == SkyEvent.MeteorShower)
            {
                context.Announce("Stars are falling! Look for their shards on the ground.");
                Shower(context);
            }
            else if (overhead == SkyEvent.Whales)
            {
                context.Announce("Sky whales are passing over the valley! Dance beneath them and they may answer (the pause menu has the dance).");

                foreach (PlayerState player in context.Active.Where(player => !state.Maps[player.Map].IsIndoors))
                {
                    context.Sound("whale", player.Map, player.X, player.Y);
                }
            }
            else if (overhead == SkyEvent.Aurora)
            {
                context.Announce("The northern lights are out. Stand under them a while.");
            }

            if (state.Phase == DayPhase.Evening)
            {
                foreach (PlayerState player in context.Active.Where(player => player.Ring == "star_ring"))
                {
                    player.Energy = Math.Min(player.MaxEnergy, player.Energy + ringEnergy);
                }

                Moonrise(context);
            }
        }

        if (overhead != SkyEvent.Aurora)
        {
            return;
        }

        foreach (PlayerState player in context.Active.Where(player => player.AuroraDay != world.Day && !state.Maps[player.Map].IsIndoors))
        {
            player.AuroraDay = world.Day;
            player.Energy = Math.Min(player.MaxEnergy, player.Energy + auroraEnergy);
            context.Toast(player.Id, "The northern lights wash over you, and you feel rested.");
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
        string tonight = world.Sky.IsNightly && context.State.Phase != DayPhase.Evening ? $"Tonight, {world.Sky.Omen}. " : "";
        context.Toast(player.Id, $"{context.Catalog.Villager(astronomer)!.Name}: \"{tonight}Tomorrow, {world.SkyTomorrow.Omen}.\"");
        context.Toast(player.Id, world.MoonNews);
    }

    /// <inheritdoc />
    public void Hail(ISimContext context, PlayerState player)
    {
        MapState map = context.State.Maps[player.Map];
        int day = context.State.World.Day;

        if (map.IsIndoors || player.Activity != PlayerActivity.Idle || player.Mounted || player.Afloat)
        {
            return;
        }

        if (context.State.Phase == DayPhase.Evening && context.State.World.Moon == MoonPhase.Full && player.MoonDay != day)
        {
            player.MoonDay = day;
            player.Energy = Math.Min(player.MaxEnergy, player.Energy + moonEnergy);
            player.Health = Math.Min(player.MaxHealth, player.Health + moonHealth);
            context.Effect("fairy", map.Id, player.X, player.Y - 1);
            context.Sound("chime", map.Id, player.X, player.Y);
            context.Toast(player.Id, "You dance in the moonlight, and feel mended.");
            return;
        }

        if (context.State.Overhead != SkyEvent.Whales || player.WhaleDay == day)
        {
            return;
        }

        player.WhaleDay = day;
        Cell feet = map.Underfoot(player.X, player.Y);
        context.State.World.Count("whales");
        context.Sound("whale", map.Id, feet.X, feet.Y);
        context.Effect("starfall", map.Id, feet.X + 0.5f, feet.Y + 0.5f);
        context.Drop(amber, 1, map.Id, feet.X + 0.5f, feet.Y + 0.5f);
        context.Toast(player.Id, "A whale dips low and sings back to you, and lets fall a warm lump of cloud amber.");
    }

    // The full moon is welcomed, and on the darkest night a lone star falls for each farmer out to see it.
    private void Moonrise(ISimContext context)
    {
        GameState state = context.State;

        if (state.World.Moon == MoonPhase.Full)
        {
            context.Announce("A full moon rises over the valley. Fish bite sooner by its light, and a dance beneath it mends you (the pause menu has the dance).");
        }
        else if (state.World.Moon == MoonPhase.New)
        {
            context.Announce("There is no moon tonight, and the stars burn sharp.");

            foreach (PlayerState player in context.Active.Where(player => !state.Maps[player.Map].IsIndoors && state.Overhead != SkyEvent.MeteorShower))
            {
                MapState map = state.Maps[player.Map];

                if (Fall(context, map, player, null) is { } landed)
                {
                    context.Effect("starfall", map.Id, landed.X + 0.5f, landed.Y + 0.5f);
                    context.Sound("starfall", map.Id, landed.X, landed.Y);
                }
            }
        }
    }

    // A star comes down near somebody who is out to see it, or else on the farm.
    private void Shower(ISimContext context)
    {
        GameState state = context.State;
        List<PlayerState> outside = [.. context.Active.Where(player => !state.Maps[player.Map].IsIndoors)];

        for (int star = 0; star < fallen; star++)
        {
            PlayerState? watcher = outside.Count > 0 ? outside[context.Random.Next(outside.Count)] : null;
            MapState map = watcher is null ? state.MapOf("settlement")! : state.Maps[watcher.Map];

            if (Fall(context, map, watcher, "settlement") is { } landed)
            {
                context.Effect("starfall", map.Id, landed.X + 0.5f, landed.Y + 0.5f);
                context.Sound("starfall", map.Id, landed.X, landed.Y);
            }
        }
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

    private Cell? Fall(ISimContext context, MapState map, PlayerState? watcher, string? area)
    {
        if (map.Objects.Values.Count(IsShard) >= mostLying)
        {
            return null;
        }

        for (int attempt = 0; attempt < 60; attempt++)
        {
            Cell? picked = watcher is null
                ? (area is null ? new Cell(context.Random.Next(2, map.Width - 2), context.Random.Next(2, map.Height - 2)) : context.State.ZoneOf(area)?.Pick(context.Random, 2))
                : new Cell((int)watcher.X + context.Random.Next(-7, 8), (int)watcher.Y + context.Random.Next(-5, 6));

            if (picked is not { } cell || !map.Contains(cell) || map.IsBlocked(cell) || map.ObjectAt(cell) is not null || map.SoilAt(cell) is not null || map.BuildingAt(cell) is not null || context.State.IsWayThrough(map, cell))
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
