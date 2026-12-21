namespace Markwardt.TownSim;

/// <summary>The events that run over two or three mornings: which one is on, which stage it is at, and what each stage brings.</summary>
internal interface IEpisodes
{
    /// <summary>Moves the running event on to its next stage or ends it, and now and then begins a new one, as the day turns.</summary>
    /// <param name="context">The game.</param>
    void NewDay(ISimContext context);

    /// <summary>Lists the events that could begin today: what the season, the weather, the places the players can get to and how long ago each last ran allow.</summary>
    /// <param name="context">The game.</param>
    /// <returns>The events, or none while one is running.</returns>
    IReadOnlyList<EpisodeInfo> Options(ISimContext context);

    /// <summary>Begins an event now if it could.</summary>
    /// <param name="context">The game.</param>
    /// <param name="id">The event.</param>
    /// <returns>True when it began.</returns>
    bool Start(ISimContext context, string id);
}

/// <inheritdoc />
internal sealed class Episodes(ICombat combat, ILanding landing) : IEpisodes
{
    private readonly int chance = 18;

    /// <inheritdoc />
    public void NewDay(ISimContext context)
    {
        WorldFacts world = context.State.World;

        if (world.Episode.Length > 0)
        {
            if (context.Catalog.Episodes.FirstOrDefault(found => found.Id == world.Episode) is not { } running || world.EpisodeStage + 1 >= running.Stages.Count)
            {
                Finish(context);
            }
            else
            {
                world.EpisodeStage++;
                Run(context, running, world.EpisodeStage);

                if (world.EpisodeStage + 1 >= running.Stages.Count)
                {
                    Finish(context);
                }
            }

            return;
        }

        if (world.Day < 3 || context.Random.Next(100) >= chance)
        {
            return;
        }

        List<EpisodeInfo> options = [.. Options(context)];

        if (options.Count > 0)
        {
            int pick = context.Random.Next(options.Sum(option => option.Weight));
            Begin(context, options.First(option => (pick -= option.Weight) < 0));
        }
    }

    /// <inheritdoc />
    public IReadOnlyList<EpisodeInfo> Options(ISimContext context)
    {
        WorldFacts world = context.State.World;

        if (world.Episode.Length > 0)
        {
            return [];
        }

        return [.. context.Catalog.Episodes.Where(found => (found.Seasons.Count == 0 || found.Seasons.Contains(world.Season)) && (found.Weathers.Count == 0 || found.Weathers.Contains(world.Weather))
            && (!world.Happened.TryGetValue("ep_" + found.Id, out int last) || world.Day - last >= found.Rest) && Open(context, found))];
    }

    /// <inheritdoc />
    public bool Start(ISimContext context, string id)
        => context.Catalog.Episodes.FirstOrDefault(found => found.Id == id) is { } found && Options(context).Contains(found) && Begin(context, found);

    private bool Open(ISimContext context, EpisodeInfo found)
        => found.Stages.Select(stage => stage.Area ?? found.Area).Distinct().All(area => context.State.ZoneOf(area) is not null
            && !context.Catalog.Obstacles.Any(obstacle => obstacle.Area == (area == "seacave" ? "headland" : area) && !context.State.World.Cleared.Contains(obstacle.Id)));

    private bool Begin(ISimContext context, EpisodeInfo found)
    {
        WorldFacts world = context.State.World;
        world.Episode = found.Id;
        world.EpisodeStage = 0;
        world.Happened["ep_" + found.Id] = world.Day;
        world.Count("episodes_begun");
        Run(context, found, 0);

        if (found.Stages.Count == 1)
        {
            Finish(context);
        }

        return true;
    }

    private void Run(ISimContext context, EpisodeInfo found, int index)
    {
        EpisodeStage stage = found.Stages[index];

        if (context.State.ZoneOf(stage.Area ?? found.Area) is { } zone)
        {
            foreach (HappeningSpawn spawn in stage.Spawns)
            {
                landing.Place(context, zone, spawn.Count, () => new MapObject { Kind = spawn.Kind, Item = spawn.Items[context.Random.Next(spawn.Items.Count)], Health = spawn.Health }, true);
            }

            foreach (HappeningBeast beast in stage.Beasts)
            {
                if (combat.Scatter(context, beast.Kind, zone.Map, beast.Count, zone.Id) > 0 && beast.Champion)
                {
                    combat.Promote(context.State.Enemies[^1]);
                }
            }
        }

        WorldFacts world = context.State.World;
        world.Money += stage.Money;

        if (stage.Parcel is { } parcel && world.LettersToday < 3)
        {
            world.LettersToday++;
            world.Letters.Add(new Letter { Id = world.NextId++, From = parcel.From, Text = parcel.Text, Gift = parcel.Gift, Day = world.Day });
        }

        if (stage.Voice is { } voice && context.State.Villagers.TryGetValue(voice.Villager, out VillagerState? speaker) && speaker.Arrived)
        {
            speaker.Say(voice.Text);
        }

        context.Announce(stage.Text);
    }

    private void Finish(ISimContext context)
    {
        WorldFacts world = context.State.World;
        string id = world.Episode;
        world.Episode = "";
        world.EpisodeStage = 0;
        world.Count("episodes");

        if (world.Lore.Add("ep_" + id))
        {
            world.Count("lore");
        }
    }
}
