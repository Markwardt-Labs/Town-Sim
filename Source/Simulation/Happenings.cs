namespace Markwardt.TownSim;

/// <summary>The things that turn up in the different areas on random days: a flush of mushrooms after rain, a wolf pack coming down off the peak, shifting dunes baring buried things.</summary>
internal interface IHappenings
{
    /// <summary>Lets something happen somewhere on some mornings, once the day and its weather are settled.</summary>
    /// <param name="context">The game.</param>
    void NewDay(ISimContext context);

    /// <summary>Takes a player's answer in a talk with a wayfarer of the open country.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="said">The choice.</param>
    void Answer(ISimContext context, PlayerState player, string said);

    /// <summary>Lays the day's condition over an underground floor as it is made, and the floor's own room and lesser master: extra ore or enemies on the floors it touches.</summary>
    /// <param name="context">The game.</param>
    /// <param name="floor">The new floor.</param>
    void Delve(ISimContext context, MapState floor);

    /// <summary>Uses a fixture standing on a dungeon floor.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="map">The floor.</param>
    /// <param name="target">The tile of the fixture.</param>
    /// <param name="fixture">The fixture.</param>
    void Fixture(ISimContext context, PlayerState player, MapState map, Cell target, MapObject fixture);

    /// <summary>Tells what is special about a dungeon floor today, if anything.</summary>
    /// <param name="context">The game.</param>
    /// <param name="floor">The floor.</param>
    /// <returns>A few words on what is to be seen, or an empty string.</returns>
    string Sight(ISimContext context, MapState floor);

    /// <summary>Lets what belongs to an hour of the day happen as the clock passes the minute today's dice give it.</summary>
    /// <param name="context">The game.</param>
    /// <param name="before">The minute the clock was at.</param>
    /// <param name="after">The minute it is at now.</param>
    void Hour(ISimContext context, float before, float after);

    /// <summary>Finds the minute of today that a happening with a window would take place at, which only the world's seed and the day decide.</summary>
    /// <param name="context">The game.</param>
    /// <param name="happening">The happening.</param>
    /// <returns>The minute, or null for one with no window or one the dice leave out today.</returns>
    int? Moment(ISimContext context, HappeningInfo happening);

    /// <summary>Lists what could happen now: what the season, the weather, the hour, the places the players can get to and how long ago it last happened allow.</summary>
    /// <param name="context">The game.</param>
    /// <returns>The happenings.</returns>
    IReadOnlyList<HappeningInfo> Options(ISimContext context);

    /// <summary>Lists the wayfarers and multi-day events the storyteller could bring in now, as their identifiers with the area each is in.</summary>
    /// <param name="context">The game.</param>
    /// <returns>The identifiers.</returns>
    IReadOnlyList<string> Offers(ISimContext context);

    /// <summary>Brings in a wayfarer or begins a multi-day event, if it could be now and the day's three things are not used up.</summary>
    /// <param name="context">The game.</param>
    /// <param name="id">The wayfarer or event.</param>
    /// <returns>True when it did.</returns>
    bool Bring(ISimContext context, string id);

    /// <summary>Has a happening take place, if it could today.</summary>
    /// <param name="context">The game.</param>
    /// <param name="id">The happening.</param>
    /// <returns>True when it did.</returns>
    bool Run(ISimContext context, string id);
}

/// <inheritdoc />
internal sealed class Happenings(ICombat combat, ILanding landing, IFloorEvents floors, ISecrets secrets, IEncounters encounters, IEpisodes episodes, IPuzzles puzzles, IChallenges challenges, ITownLife townLife) : IHappenings
{
    private readonly int chance = 55;
    private readonly int another = 20;
    private readonly int delveChance = 40;
    private readonly int firstDay = 2;
    private readonly int most = 3;
    private readonly int moments = 2;
    private readonly int momentChance = 3;

    /// <inheritdoc />
    public void NewDay(ISimContext context)
    {
        secrets.NewDay(context);
        puzzles.NewDay(context);
        challenges.NewDay(context);
        encounters.NewDay(context);
        Linger(context);
        Choose(context);
        episodes.NewDay(context);
        townLife.NewDay(context);

        if (context.State.World.Day < firstDay || context.Random.Next(100) >= chance)
        {
            return;
        }

        int happened = 0;

        do
        {
            List<HappeningInfo> options = [.. Options(context).Where(option => option.From == 0)];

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
    public string Sight(ISimContext context, MapState floor)
        => floors.Rolled(context, floor) is { } found ? $". {char.ToUpperInvariant(found.Sight[0])}{found.Sight[1..]}" : "";

    /// <inheritdoc />
    public void Fixture(ISimContext context, PlayerState player, MapState map, Cell target, MapObject fixture)
    {
        if (fixture.Item.StartsWith("secret_", StringComparison.Ordinal))
        {
            secrets.Use(context, player, map, target, fixture);
            return;
        }

        if (fixture.Item.StartsWith("encounter_", StringComparison.Ordinal))
        {
            encounters.Use(context, player, map, target, fixture);
            return;
        }

        if (fixture.Item.StartsWith("challenge_", StringComparison.Ordinal))
        {
            challenges.Use(context, player, map, target, fixture);
            return;
        }

        floors.Use(context, player, map, target, fixture);
    }

    /// <inheritdoc />
    public void Answer(ISimContext context, PlayerState player, string said)
        => encounters.Answer(context, player, said);

    /// <inheritdoc />
    public void Delve(ISimContext context, MapState floor)
    {
        floors.Decorate(context, floor);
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
    public void Hour(ISimContext context, float before, float after)
    {
        WorldFacts world = context.State.World;
        encounters.Hour(context, before, after);

        if (world.Day < firstDay || world.MomentsToday >= moments)
        {
            return;
        }

        List<(HappeningInfo Happening, int At)> due = [];

        foreach (HappeningInfo happening in context.Catalog.Happenings.Where(found => found.From > 0 && found.From <= after && found.To > before))
        {
            if (Moment(context, happening) is { } at && at > before && at <= after)
            {
                due.Add((happening, at));
            }
        }

        foreach ((HappeningInfo happening, int at) in due.OrderBy(pair => pair.At))
        {
            if (world.MomentsToday >= moments)
            {
                return;
            }

            if (Could(context, happening, at))
            {
                Happen(context, happening);
            }
        }
    }

    /// <inheritdoc />
    public int? Moment(ISimContext context, HappeningInfo happening)
    {
        DayDice dice = new(context.State.World.Seed, context.State.World.Day);
        return happening.From > 0 && dice.Chance(Math.Min(60, happening.Weight * momentChance), "moment", happening.Id)
            ? happening.From + dice.Below(happening.To - happening.From + 1, "moment_at", happening.Id)
            : null;
    }

    /// <inheritdoc />
    public IReadOnlyList<HappeningInfo> Options(ISimContext context)
        => [.. context.Catalog.Happenings.Where(happening => Room(context, happening) && Could(context, happening, context.State.Minutes))];

    /// <inheritdoc />
    public IReadOnlyList<string> Offers(ISimContext context)
        => [.. context.Catalog.Encounters.Select(found => found.Area).Distinct().SelectMany(area => encounters.Options(context, area)).Select(found => $"{found.Id} ({found.Area})"),
            .. episodes.Options(context).Select(found => $"{found.Id} ({found.Area})")];

    /// <inheritdoc />
    public bool Bring(ISimContext context, string id)
    {
        WorldFacts world = context.State.World;

        if (world.EncountersToday >= most || !(encounters.Send(context, id) || episodes.Start(context, id)))
        {
            return false;
        }

        world.EncountersToday++;
        return true;
    }

    /// <inheritdoc />
    public bool Run(ISimContext context, string id)
        => context.Catalog.Happenings.FirstOrDefault(happening => happening.Id == id) is { } found && Room(context, found) && Could(context, found, context.State.Minutes) && Happen(context, found);

    private bool Room(ISimContext context, HappeningInfo happening)
        => happening.From > 0 ? context.State.World.MomentsToday < moments : context.State.World.EncountersToday < most;

    private bool Could(ISimContext context, HappeningInfo happening, float minute)
    {
        WorldFacts world = context.State.World;

        if (happening.From > 0 && (minute < happening.From || minute > happening.To))
        {
            return false;
        }

        if ((happening.Seasons.Count > 0 && !happening.Seasons.Contains(world.Season)) || (happening.Weathers.Count > 0 && !happening.Weathers.Contains(world.Weather)))
        {
            return false;
        }

        if (world.Happened.TryGetValue(happening.Id, out int last) && world.Day - last < happening.Rest)
        {
            return false;
        }

        // A present signed by a neighbor comes only once they live here.
        if (happening.Parcel is { } parcel && context.Catalog.Villagers.FirstOrDefault(villager => villager.Name == parcel.From) is { } sender && context.State.Villagers.GetValueOrDefault(sender.Id)?.Arrived != true)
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

        // Only the dungeons somebody can get into have news.
        DelveInfo[] delves = [.. context.Catalog.Delves.Where(delve => !context.Catalog.Obstacles.Any(obstacle => obstacle.Area == delve.Floors + "1" && !world.Cleared.Contains(obstacle.Id)))];

        if (world.Day < firstDay || context.Random.Next(100) >= delveChance || delves.Length == 0)
        {
            return;
        }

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
            speaker.Say(voice.Text);
        }

        context.State.World.Happened[happening.Id] = context.State.World.Day;

        if (happening.Lingers > 0)
        {
            context.State.World.Lingering[happening.Id] = context.State.World.Day + happening.Lingers;
        }

        if (happening.From > 0)
        {
            context.State.World.MomentsToday++;
        }
        else
        {
            context.State.World.EncountersToday++;
        }

        if (happening.Witness is { } witnessed && context.Active.Any(player => context.State.AreaOf(player) == happening.Area))
        {
            context.State.World.Count(witnessed);
        }

        context.Announce(happening.Text);
        return true;
    }
}
