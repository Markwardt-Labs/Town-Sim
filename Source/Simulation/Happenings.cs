namespace Markwardt.TownSim;

/// <summary>The things that turn up in the different areas on random days: a flush of mushrooms after rain, a wolf pack coming down off the peak, shifting dunes baring buried things.</summary>
internal interface IHappenings
{
    /// <summary>Lets something happen somewhere on some mornings, once the day and its weather are settled.</summary>
    /// <param name="context">The game.</param>
    void NewDay(ISimContext context);

    /// <summary>Lays the day's condition over an underground floor as it is made: extra ore or enemies on the floors it touches.</summary>
    /// <param name="context">The game.</param>
    /// <param name="floor">The new floor.</param>
    void Delve(ISimContext context, MapState floor);

    /// <summary>Lists what could happen today: what the season, the weather, the places the players can get to and how long ago it last happened allow.</summary>
    /// <param name="context">The game.</param>
    /// <returns>The happenings.</returns>
    IReadOnlyList<HappeningInfo> Options(ISimContext context);

    /// <summary>Has a happening take place, if it could today.</summary>
    /// <param name="context">The game.</param>
    /// <param name="id">The happening.</param>
    /// <returns>True when it did.</returns>
    bool Run(ISimContext context, string id);
}

/// <inheritdoc />
internal sealed class Happenings(ICombat combat, ILanding landing) : IHappenings
{
    private readonly int chance = 55;
    private readonly int another = 20;
    private readonly int delveChance = 40;
    private readonly int firstDay = 2;
    private readonly int most = 3;

    /// <inheritdoc />
    public void NewDay(ISimContext context)
    {
        Linger(context);
        Choose(context);

        if (context.State.World.Day < firstDay || context.Random.Next(100) >= chance)
        {
            return;
        }

        int happened = 0;

        do
        {
            IReadOnlyList<HappeningInfo> options = Options(context);

            if (options.Count == 0)
            {
                return;
            }

            int pick = context.Random.Next(options.Sum(option => option.Weight));
            HappeningInfo chosen = options.First(option => (pick -= option.Weight) < 0);
            Happen(context, chosen);
            happened++;
        }
        while (happened < 2 && context.Random.Next(100) < another);
    }

    /// <inheritdoc />
    public void Delve(ISimContext context, MapState floor)
    {
        string kind = floor.Id.IsMine ? "mine" : floor.Id.IsBarrow ? "barrow" : "vault";

        if (context.Catalog.Delves.FirstOrDefault(found => found.Id == context.State.World.Delve && found.Floors == kind) is not { } delve)
        {
            return;
        }

        Zone zone = new(floor, floor.Id);

        foreach (HappeningSpawn spawn in delve.Spawns)
        {
            landing.Place(context, zone, spawn.Count, () => new MapObject { Kind = spawn.Kind, Item = spawn.Items[context.Random.Next(spawn.Items.Count)], Health = spawn.Health }, true);
        }

        foreach (HappeningBeast beast in delve.Beasts)
        {
            if (combat.Scatter(context, beast.Kind, floor, beast.Count, floor.Id) > 0 && beast.Champion)
            {
                combat.Promote(context.State.Enemies[^1]);
            }
        }
    }

    /// <inheritdoc />
    public IReadOnlyList<HappeningInfo> Options(ISimContext context)
        => context.State.World.EncountersToday >= most ? [] : [.. context.Catalog.Happenings.Where(happening => Could(context, happening))];

    /// <inheritdoc />
    public bool Run(ISimContext context, string id)
        => context.Catalog.Happenings.FirstOrDefault(happening => happening.Id == id) is { } found && context.State.World.EncountersToday < most && Could(context, found) && Happen(context, found);

    private bool Could(ISimContext context, HappeningInfo happening)
    {
        WorldFacts world = context.State.World;

        if ((happening.Seasons.Count > 0 && !happening.Seasons.Contains(world.Season)) || (happening.Weathers.Count > 0 && !happening.Weathers.Contains(world.Weather)))
        {
            return false;
        }

        if (world.Happened.TryGetValue(happening.Id, out int last) && world.Day - last < happening.Rest)
        {
            return false;
        }

        // News of something where nobody can get to would only puzzle the players. The sea cave opens off the headland, and an island's map exists only once a ship has reached it.
        string way = happening.Area == "seacave" ? "headland" : happening.Area;
        return context.State.ZoneOf(happening.Area) is not null
            && !context.Catalog.Obstacles.Any(obstacle => obstacle.Area == way && !world.Cleared.Contains(obstacle.Id));
    }

    private void Choose(ISimContext context)
    {
        WorldFacts world = context.State.World;
        world.Delve = "";

        if (world.Day < firstDay || context.Random.Next(100) >= delveChance)
        {
            return;
        }

        IReadOnlyList<DelveInfo> delves = context.Catalog.Delves;
        int pick = context.Random.Next(delves.Sum(delve => delve.Weight));
        DelveInfo chosen = delves.First(delve => (pick -= delve.Weight) < 0);
        world.Delve = chosen.Id;
        context.Announce(chosen.Text);
    }

    private int Bring(ISimContext context, HappeningInfo happening, Zone zone)
    {
        int found = 0;

        foreach (HappeningBeast beast in happening.Beasts)
        {
            int came = combat.Scatter(context, beast.Kind, zone.Map, beast.Count, zone.Id);
            found += came;

            if (beast.Champion && came > 0)
            {
                combat.Promote(context.State.Enemies[^1]);
            }
        }

        return found;
    }

    private void Linger(ISimContext context)
    {
        WorldFacts world = context.State.World;

        foreach ((string id, int until) in world.Lingering.ToList())
        {
            HappeningInfo? happening = context.Catalog.Happenings.FirstOrDefault(found => found.Id == id);

            if (happening is null || until < world.Day)
            {
                world.Lingering.Remove(id);
                continue;
            }

            if (world.Happened.GetValueOrDefault(id) != world.Day && context.State.ZoneOf(happening.Area) is { } zone && Bring(context, happening, zone) > 0)
            {
                context.Announce(happening.Lingering ?? happening.Text);
            }
        }
    }

    private bool Happen(ISimContext context, HappeningInfo happening)
    {
        if (context.State.ZoneOf(happening.Area) is not { } zone)
        {
            return false;
        }

        int found = 0;

        foreach (HappeningSpawn spawn in happening.Spawns)
        {
            found += landing.Place(context, zone, spawn.Count, () => new MapObject { Kind = spawn.Kind, Item = spawn.Items[context.Random.Next(spawn.Items.Count)], Health = spawn.Health }, happening.Clustered);
        }

        found += Bring(context, happening, zone);

        if (happening.Parcel is { } parcel && context.State.World.LettersToday < 3)
        {
            context.State.World.LettersToday++;
            context.State.World.Letters.Add(new Letter { Id = context.State.World.NextId++, From = parcel.From, Text = parcel.Text, Gift = parcel.Gift, Day = context.State.World.Day });
            found++;
        }

        // Nothing is announced or counted that nobody would find.
        if (found == 0)
        {
            return false;
        }

        if (happening.Voice is { } voice && context.State.Villagers.TryGetValue(voice.Villager, out VillagerState? speaker) && speaker.Arrived)
        {
            speaker.Bubble = voice.Text;
            speaker.BubbleSeconds = 8;
        }

        context.State.World.Happened[happening.Id] = context.State.World.Day;

        if (happening.Lingers > 0)
        {
            context.State.World.Lingering[happening.Id] = context.State.World.Day + happening.Lingers;
        }

        context.State.World.EncountersToday++;
        context.Announce(happening.Text);
        return true;
    }
}
