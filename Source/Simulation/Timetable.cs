namespace Markwardt.TownSim;

/// <summary>Makes where and when villagers are matter: the hours their shops and services keep, who is found somewhere only at a time of day, and the occasions a player has to be in the right place at the right time for.</summary>
internal interface ITimetable
{
    /// <summary>Gets or sets a value indicating whether shops keep their hours; a game under test turns it off to trade at any time.</summary>
    bool Enforced { get; set; }

    /// <summary>Puts today's appearances and occasions into the plans, once they are made.</summary>
    /// <param name="context">The game.</param>
    void Open(ISimContext context);

    /// <summary>Keeps each shop's sign right as the villagers move about.</summary>
    /// <param name="context">The game.</param>
    /// <param name="seconds">The time passed.</param>
    void Update(ISimContext context, float seconds);

    /// <summary>Brings what the new part of the day changes: the signs, and the visitors who come and go with it.</summary>
    /// <param name="context">The game.</param>
    void NextPhase(ISimContext context);

    /// <summary>Tells whether a villager's shop or service can be used now.</summary>
    /// <param name="context">The game.</param>
    /// <param name="villager">The keeper.</param>
    /// <returns>How it stands; shops with no hours are always open.</returns>
    ShopStanding Standing(ISimContext context, string villager);

    /// <summary>Finds the occasion a player can join by talking to a villager now.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="villager">The host.</param>
    /// <returns>The occasion, or null when none is on where the host is, in its hours.</returns>
    OccasionState? Joinable(ISimContext context, PlayerState player, string villager);

    /// <summary>Finds yesterday's occasion a player missed, which the host can tell them of today.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="villager">The host.</param>
    /// <returns>The occasion, or null when there is none to tell of.</returns>
    OccasionState? Missed(ISimContext context, PlayerState player, string villager);

    /// <summary>Joins an occasion, or hears how a missed one went, as the host is talked to.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="what">The occasion's identifier, or "recap:" and the identifier of a missed one.</param>
    void Attend(ISimContext context, PlayerState player, string what);

    /// <summary>Lists what is on today as it is posted on the board, in the settlement's own words.</summary>
    /// <param name="context">The game.</param>
    /// <returns>The notices.</returns>
    IReadOnlyList<string> Notices(ISimContext context);
}

/// <inheritdoc />
internal sealed class Timetable(ICinema cinema, IGossip gossip) : ITimetable
{
    private float waited;

    /// <inheritdoc />
    public bool Enforced { get; set; } = true;

    /// <inheritdoc />
    public void Open(ISimContext context)
    {
        GameState state = context.State;
        WorldFacts world = state.World;
        state.Folk.Occasions.RemoveAll(held => held.Day < world.Day - 1);
        HashSet<(string Villager, DayPhase Phase)> busy = [];

        foreach (AppearanceInfo appearance in context.Catalog.Folk.Appearances.Where(known => Appears(context, known)))
        {
            VillagerState villager = state.Villagers[appearance.Villager];
            state.Reschedule(villager, appearance.From, appearance.To, [new ScheduleEntry { Start = appearance.From, End = appearance.To, Place = appearance.Place, Activity = appearance.Doing }]);
            villager.Aimed = null;
            busy.Add((appearance.Villager, DayPhase.At(appearance.From)));
        }

        foreach (OccasionInfo info in context.Catalog.Folk.Occasions)
        {
            foreach (string host in info.Birthday ? context.Catalog.Villagers.Where(villager => context.Lives(villager.Id) && villager.BornOn(world)).Select(villager => villager.Id) : [info.Host ?? ""])
            {
                if (Held(context, info, host) && !busy.Contains((host, info.Phase)))
                {
                    Hold(context, info, host, busy);
                }
            }
        }

        Refresh(context);
    }

    /// <inheritdoc />
    public void Update(ISimContext context, float seconds)
    {
        waited += seconds;

        if (waited >= 1)
        {
            waited = 0;
            Refresh(context);
        }
    }

    /// <inheritdoc />
    public void NextPhase(ISimContext context)
        => Refresh(context);

    /// <inheritdoc />
    public ShopStanding Standing(ISimContext context, string villager)
    {
        if (!Enforced || context.Catalog.Folk.HoursOf(villager) is not { } hours || context.State.Villagers.GetValueOrDefault(villager) is not { Arrived: true } keeper || keeper.Following is not null)
        {
            return ShopStanding.Open;
        }

        ScheduleEntry? entry = keeper.Doing(context.State.Minutes);

        if (entry is null || !hours.Phases.Contains(context.State.Phase))
        {
            return ShopStanding.Closed;
        }

        return hours.Posts.Contains(entry.Place) ? ShopStanding.Open : hours.Roads.Contains(entry.Place) ? ShopStanding.Road : ShopStanding.Closed;
    }

    /// <inheritdoc />
    public OccasionState? Joinable(ISimContext context, PlayerState player, string villager)
    {
        GameState state = context.State;

        return state.Folk.Occasions.FirstOrDefault(held => held.Day == state.World.Day && held.Host == villager && !held.Attended.Contains(player.Id)
            && context.Catalog.Folk.Occasions.FirstOrDefault(known => known.Id == held.Id) is { } info
            && state.Minutes >= info.From && state.Minutes < info.To
            && state.Villagers.GetValueOrDefault(villager) is { Arrived: true } host && host.Map == player.Map && host.Following is null
            && host.Doing(state.Minutes) is { } doing && doing.Place == PlaceOf(info, held));
    }

    /// <inheritdoc />
    public OccasionState? Missed(ISimContext context, PlayerState player, string villager)
        => context.State.Folk.Occasions.FirstOrDefault(held => held.Day == context.State.World.Day - 1 && held.Host == villager && !held.Attended.Contains(player.Id)
            && !context.State.Folk.Played.ContainsKey(Recapped(player, held)));

    /// <inheritdoc />
    public void Attend(ISimContext context, PlayerState player, string what)
    {
        if (player.Conversation is not { Staged: false } talk)
        {
            return;
        }

        bool recap = what.StartsWith("recap:", StringComparison.Ordinal);
        string id = recap ? what["recap:".Length..] : what;
        OccasionInfo? info = context.Catalog.Folk.Occasions.FirstOrDefault(known => known.Id == id);
        OccasionState? held = recap ? Missed(context, player, talk.Villager) : Joinable(context, player, talk.Villager);

        if (info is null || held is null || held.Id != id || held.Host != talk.Villager)
        {
            return;
        }

        if (recap)
        {
            context.State.Folk.Played[Recapped(player, held)] = context.State.World.Day;
            player.Relationship(held.Host).Points = Math.Clamp(player.Relationship(held.Host).Points + 20, 0, 2500);
            talk.Line = Name(context, held.Host) is { } host ? info.Recap.Replace("{host}", host, StringComparison.Ordinal) : info.Recap;
            talk.Choices = ["See you around."];
            context.State.World.Count("occasion_recaps");
            return;
        }

        string play = info.Birthday ? "birthday_" + held.Host : id;

        if (context.Catalog.Play(play) is null)
        {
            return;
        }

        if (!cinema.Begin(context, player, new SceneRun { Play = play, Kind = SceneKind.Occasion, Villager = held.Host, Task = id, Personal = true }))
        {
            return;
        }

        if (context.State.Scene?.Play != play)
        {
            return;
        }

        held.Attended.Add(player.Id);
        context.State.World.Count("occasions");
        context.State.World.Count("occasion_" + id);

        if (info.Gossip is { Length: > 0 } topic)
        {
            gossip.Start(context, topic, held.Host);
        }

        foreach (string guest in held.Guests)
        {
            Warm(context, held.Host, guest, info.Cheer);
        }
    }

    /// <inheritdoc />
    public IReadOnlyList<string> Notices(ISimContext context)
        => [.. context.State.Folk.Occasions.Where(held => held.Day == context.State.World.Day).Select(held => (Held: held, Info: context.Catalog.Folk.Occasions.FirstOrDefault(known => known.Id == held.Id)))
            .Where(pair => pair.Info is not null).Select(pair => pair.Info!.Notice.Replace("{host}", Name(context, pair.Held.Host) ?? pair.Held.Host, StringComparison.Ordinal))];

    private string Recapped(PlayerState player, OccasionState held)
        => $"recap:{player.Id}:{held.Id}:{held.Host}:{held.Day}";

    private string? Name(ISimContext context, string villager)
        => context.Catalog.Villager(villager)?.Name.Split(' ')[0];

    private string PlaceOf(OccasionInfo info, OccasionState held)
        => info.Birthday || info.Place == "door" ? "door_" + held.Host : info.Place == "work" ? "work_" + held.Host : info.Place;

    private void Warm(ISimContext context, string one, string other, int amount)
    {
        if (context.State.Folk.Tie(one, other) is { } tie)
        {
            tie.Strength = Math.Clamp(tie.Strength + amount, -100, 100);
            tie.Touched = context.State.World.Day;
        }
    }

    private bool Appears(ISimContext context, AppearanceInfo appearance)
    {
        WorldFacts world = context.State.World;

        return context.State.Villagers.GetValueOrDefault(appearance.Villager) is { Arrived: true, Following: null }
            && (appearance.Weekdays.Count == 0 || appearance.Weekdays.Contains(world.Day % 7))
            && (appearance.Seasons.Count == 0 || appearance.Seasons.Contains(world.Season))
            && (appearance.Weathers.Count == 0 || appearance.Weathers.Contains(world.Weather))
            && !(world.Festival.Length > 0 && appearance.To > DayPhase.Evening.Begins)
            && context.Holds(appearance.Needs);
    }

    private bool Held(ISimContext context, OccasionInfo info, string host)
    {
        WorldFacts world = context.State.World;

        return context.Lives(host)
            && (info.Birthday || info.Weekdays.Contains(world.Day % 7))
            && (info.Seasons.Count == 0 || info.Seasons.Contains(world.Season))
            && !(world.Festival.Length > 0 && info.To > DayPhase.Evening.Begins)
            && context.State.Villagers[host].Following is null
            && context.Holds(info.Needs)
            && context.State.Folk.Occasions.All(held => held.Day != world.Day || held.Id != info.Id || held.Host != host);
    }

    private List<string> Friends(ISimContext context, string host)
        => [.. context.State.Folk.Ties.Where(tie => tie.Other(host).Length > 0 && tie.Kind is TieKind.Friends or TieKind.Family or TieKind.Coworkers or TieKind.Sweethearts or TieKind.Engaged && tie.Strength >= 20 && context.Lives(tie.Other(host)))
            .OrderByDescending(tie => tie.Strength).Select(tie => tie.Other(host)).Take(3)];

    private void Hold(ISimContext context, OccasionInfo info, string host, HashSet<(string Villager, DayPhase Phase)> busy)
    {
        GameState state = context.State;
        List<string> guests = [.. (info.Birthday ? Friends(context, host) : info.Guests.Where(context.Lives)).Where(guest => guest != host && state.Villagers[guest].Following is null && !busy.Contains((guest, info.Phase)))];
        OccasionState held = new() { Id = info.Id, Day = state.World.Day, Host = host, Guests = guests };
        state.Folk.Occasions.Add(held);
        string place = PlaceOf(info, held);
        string hostName = Name(context, host) ?? host;

        foreach (string member in (string[])[host, .. guests])
        {
            VillagerState villager = state.Villagers[member];
            string doing = member == host ? info.Doing : info.Birthday ? $"at {hostName}'s birthday party" : info.Doing;
            state.Reschedule(villager, info.From, info.To, [new ScheduleEntry { Start = info.From, End = info.To, Place = place, Activity = doing, Companions = [.. new[] { host }.Concat(guests).Where(other => other != member)] }]);
            villager.Aimed = null;
            busy.Add((member, info.Phase));
        }
    }

    private void Refresh(ISimContext context)
    {
        foreach (VillagerState villager in context.State.Villagers.Values.Where(known => known.Arrived))
        {
            ShopStanding standing = Standing(context, villager.Id);
            villager.Closed = standing == ShopStanding.Closed;
            villager.Road = standing == ShopStanding.Road;
        }
    }
}

/// <summary>What shops sell and what players can tell of where villagers are.</summary>
internal static class TimetableExtensions
{
    extension(ICatalog catalog)
    {
        /// <summary>Says in a plain fact when a keeper's shop is open and where, for when they are away.</summary>
        /// <param name="villager">The keeper.</param>
        /// <returns>The words.</returns>
        public string Closing(string villager)
            => catalog.Folk.HoursOf(villager) is not { } hours ? "Closed."
                : $"Closed. Open {string.Join(" and ", hours.Phases.Select(phase => phase.Label.ToLowerInvariant() + "s"))} at {catalog.Folk.Place(hours.Posts[0])}.";

        /// <summary>Gets everything a keeper sells now: their shelf, with what they only sell in this part of the day, and for one who is out and about only what is cheap enough to carry.</summary>
        /// <param name="state">The game.</param>
        /// <param name="villager">The keeper.</param>
        /// <returns>The wares.</returns>
        public IReadOnlyList<ShopItem> Wares(GameState state, VillagerInfo villager)
        {
            IEnumerable<ShopItem> wares = catalog.Shelf(state.World, villager)
                .Concat(catalog.Folk.Wares.Where(ware => ware.Villager == villager.Id && ware.Phases.Contains(state.Phase)).Select(ware => new ShopItem { Item = ware.Item, Price = ware.Price }))
                // What is also sold fresh at this time of day goes at the lower price, listed once.
                .GroupBy(ware => ware.Item)
                .Select(offers => offers.MinBy(ware => ware.Price)!);

            return state.Villagers.GetValueOrDefault(villager.Id) is { Road: true } && catalog.Folk.HoursOf(villager.Id) is { } hours
                ? [.. wares.Where(ware => ware.Price <= hours.Pocket)]
                : [.. wares];
        }
    }

    extension(GameState state)
    {
        /// <summary>Tells what a player has learned of where a villager is: where they are now once the two have talked, where they usually are by the time of day from a friend, and how their day is planned from a closer one.</summary>
        /// <param name="catalog">The content.</param>
        /// <param name="player">The player.</param>
        /// <param name="villager">The villager.</param>
        /// <returns>Short facts, none for a stranger.</returns>
        public IReadOnlyList<string> Whereabouts(ICatalog catalog, PlayerState player, string villager)
        {
            Relationship? bond = player.Relationships.GetValueOrDefault(villager);
            VillagerState? other = state.Villagers.GetValueOrDefault(villager);
            VillagerInfo? info = catalog.Villager(villager);

            if (bond is null || bond.Level < 1 || other is not { Arrived: true } || info is null)
            {
                return [];
            }

            List<string> facts = [];
            string Spoken(string place)
                => place.StartsWith("door_", StringComparison.Ordinal) && catalog.Villager(place["door_".Length..]) is { } owner
                    ? owner.Id == villager ? "their own doorstep" : $"{owner.Name}'s doorstep"
                    : catalog.Folk.Place(place);

            if (other.Following is null && other.Doing(state.Minutes) is { } doing)
            {
                facts.Add($"Now: {Spoken(doing.Place)}{(other.Closed && catalog.Folk.HoursOf(villager) is not null ? ", shop closed" : "")}.");
            }

            if (bond.Level >= 2)
            {
                foreach (DayPhase phase in Enum.GetValues<DayPhase>())
                {
                    string[] places = [.. info.Routine.Where(stop => stop.Phase == phase).Select(stop => Spoken(stop.Place)).Distinct()];

                    if (places.Length > 0)
                    {
                        facts.Add($"{phase.Label}s: {string.Join(" or ", places)}.");
                    }
                }
            }

            if (bond.Level >= 3 && other.Schedule.Count > 0)
            {
                IEnumerable<string> today = Enum.GetValues<DayPhase>().Select(phase => (Phase: phase, Places: other.Schedule.Where(entry => entry.Place != "home" && DayPhase.At(entry.Start) == phase).Select(entry => Spoken(entry.Place)).Distinct().ToArray()))
                    .Where(day => day.Places.Length > 0).Select(day => $"{day.Phase.Label}: {string.Join(", then ", day.Places)}");
                facts.Add("Today: " + string.Join(". ", today) + ".");
            }

            if (bond.Level >= 1 && catalog.Folk.HoursOf(villager) is { } hours)
            {
                facts.Add($"Open {string.Join(" and ", hours.Phases.Select(phase => phase.Label.ToLowerInvariant() + "s"))}.");
            }

            return facts;
        }
    }
}
