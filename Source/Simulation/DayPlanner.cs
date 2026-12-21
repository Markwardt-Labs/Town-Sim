namespace Markwardt.TownSim;

/// <summary>Puts together every villager's day: timed stretches from the first light to bedtime, drawn from what they like, what the settlement has, the weather, the season and who else is free to join them.</summary>
internal interface IDayPlanner
{
    /// <summary>Composes the day of every villager of the catalog who has a life in the game.</summary>
    /// <param name="context">The game, whose world and day decide the plan: the same game on the same day always gives the same plan.</param>
    /// <returns>Each villager's stretches of the day, in order, by identifier.</returns>
    IReadOnlyDictionary<string, List<ScheduleEntry>> Compose(ISimContext context);

    /// <summary>Composes the day of some villagers, who need nothing written for them beyond their routine.</summary>
    /// <param name="context">The game.</param>
    /// <param name="cast">The villagers.</param>
    /// <returns>Each villager's stretches of the day, in order, by identifier.</returns>
    IReadOnlyDictionary<string, List<ScheduleEntry>> Compose(ISimContext context, IReadOnlyList<VillagerInfo> cast);

    /// <summary>Finds what a villager likes to do: what is written for them, or else what their trade and routine suggest.</summary>
    /// <param name="catalog">The content.</param>
    /// <param name="info">The villager.</param>
    /// <returns>The habits, with their identifier.</returns>
    HabitInfo Habits(ICatalog catalog, VillagerInfo info);
}

/// <inheritdoc />
internal sealed class DayPlanner(IVenues venues) : IDayPlanner
{
    private readonly (string Word, string Tags)[] trades =
    [
        ("fish", "fishing calm"), ("trap", "foraging hiking nature fighting"), ("heal", "healing herbs"), ("herb", "herbs foraging nature"), ("surgeon", "healing herbs"),
        ("ferry", "sailing fishing weather"), ("potter", "crafting art"), ("carpent", "building crafting nature"), ("smith", "crafting mining building"), ("warden", "fighting hiking"),
        ("privateer", "sailing fighting games"), ("tinker", "tinkering crafting building"), ("kennel", "animals hiking"), ("ranch", "animals farming"), ("beekeep", "animals nature herbs"),
        ("mason", "building mining crafting"), ("caravan", "trading hiking gossip"), ("quartermaster", "trading games"), ("courier", "hiking gossip trading"), ("trader", "trading gossip"),
        ("merchant", "trading farming gossip"), ("astronom", "stargazing weather reading"), ("minstrel", "music gossip"), ("alchem", "brewing herbs reading"), ("tailor", "crafting art"),
        ("lighthouse", "weather sailing stargazing"), ("bath", "healing calm"), ("scholar", "reading history writing"), ("cartograph", "hiking history art"), ("inn", "cooking gossip"),
        ("kiln", "crafting tinkering"), ("fire", "cooking crafting"), ("vent", "mining weather"), ("farm", "farming nature"), ("sail", "sailing"), ("miner", "mining"),
    ];

    private readonly (string Word, string Tags)[] doings =
    [
        ("fish", "fishing"), ("star", "stargazing"), ("read", "reading"), ("sketch", "art"), ("draw", "art"), ("tea", "tea"), ("sing", "music"), ("song", "music"), ("tune", "music"),
        ("busk", "music"), ("scale", "music"), ("cook", "cooking"), ("bread", "cooking"), ("stew", "cooking"), ("soup", "cooking"), ("herb", "herbs"), ("forag", "foraging"),
        ("sew", "crafting"), ("cloth", "crafting"), ("hammer", "crafting building"), ("forge", "crafting building"), ("saw", "crafting building"), ("whittl", "crafting"),
        ("mine", "mining"), ("ore", "mining"), ("stone", "mining building"), ("dog", "animals"), ("lamb", "animals"), ("animal", "animals"), ("weather", "weather"), ("wind", "weather"),
        ("gossip", "gossip"), ("stories", "gossip"), ("haggl", "trading"), ("sell", "trading"), ("ledger", "writing"), ("account", "writing"), ("chart", "art writing"),
        ("brew", "brewing"), ("boil", "brewing"), ("crop", "farming"), ("seed", "farming"),
    ];

    private readonly Dictionary<string, string> spots = new()
    {
        ["pond"] = "fishing calm",
        ["river_path"] = "fishing sailing",
        ["forest_edge"] = "foraging nature",
        ["mine_entrance"] = "mining hiking",
        ["ruins_gate"] = "history",
        ["market"] = "trading gossip",
        ["well"] = "gossip",
        ["tavern"] = "gossip",
        ["plaza"] = "gossip",
        ["ranch"] = "animals",
        ["farm"] = "farming",
        ["post"] = "trading hiking",
    };

    private readonly double[] pace = [0.15, 0.7, 1.0, 1.3, 1.0, 1.3, 0.7];

    /// <inheritdoc />
    public IReadOnlyDictionary<string, List<ScheduleEntry>> Compose(ISimContext context)
        => Compose(context, [.. context.Catalog.Villagers.Where(info => context.State.Villagers.ContainsKey(info.Id))]);

    /// <inheritdoc />
    public IReadOnlyDictionary<string, List<ScheduleEntry>> Compose(ISimContext context, IReadOnlyList<VillagerInfo> cast)
    {
        WorldFacts world = context.State.World;
        DayDice dice = new(world.Seed, world.Day);
        Planning day = new()
        {
            Context = context,
            Dice = dice,
            Open = venues.Open(context),
            Weather = world.Weather,
            Season = world.Season,
            DayOfSeason = world.DayOfSeason,
            Week = (world.DayOfSeason - 1) % 7,
            Tiles = Tiles(dice),
            People = [.. cast.Select((info, order) => Profile(context, info, order))],
        };

        foreach (Tile tile in day.Tiles.Where(tile => tile.Kind != DayPart.Wake))
        {
            Gather(day, tile);
        }

        Dictionary<string, List<ScheduleEntry>> plans = [];

        foreach (Person person in day.People)
        {
            plans[person.Info.Id] = Day(day, person);
        }

        return plans;
    }

    /// <inheritdoc />
    public HabitInfo Habits(ICatalog catalog, VillagerInfo info)
    {
        if (catalog.Habit(info.Id) is { } written)
        {
            return written;
        }

        HashSet<string> tags = [];
        string role = info.Role.ToLowerInvariant();

        foreach (string kinds in trades.Where(trade => role.Contains(trade.Word, StringComparison.Ordinal)).Select(trade => trade.Tags))
        {
            tags.UnionWith(kinds.Split(' '));
        }

        foreach (RoutineStop stop in info.Routine)
        {
            string text = stop.Activity.ToLowerInvariant();

            foreach (string kinds in doings.Where(doing => text.Contains(doing.Word, StringComparison.Ordinal)).Select(doing => doing.Tags))
            {
                tags.UnionWith(kinds.Split(' '));
            }

            if (spots.TryGetValue(stop.Place, out string? place))
            {
                tags.UnionWith(place.Split(' '));
            }
        }

        if (tags.Count == 0)
        {
            tags.UnionWith(["gossip", "walking"]);
        }

        int busy = info.Routine.Count(stop => stop.Place is "plaza" or "market" or "tavern" or "well");
        bool sleepsIn = info.Routine.FirstOrDefault()?.Place == "home";

        return new HabitInfo { Id = info.Id, Tags = [.. tags.Order(StringComparer.Ordinal)], Chronotype = sleepsIn ? Chronotype.NightOwl : Chronotype.Steady, Sociability = Math.Clamp(40 + (busy * 6), 20, 85) };
    }

    private Person Profile(ISimContext context, VillagerInfo info, int order)
    {
        HabitInfo habits = Habits(context.Catalog, info);
        VillagerState? state = context.State.Villagers.GetValueOrDefault(info.Id);
        string? spouse = null;

        if (state?.Partner is { } partner && context.State.Players.TryGetValue(partner, out PlayerState? player) && player.Relationship(info.Id).Status == RelationshipStatus.Married)
        {
            spouse = player.Name;
        }

        HashSet<string> tags = [.. habits.Tags, habits.Chronotype == Chronotype.EarlyBird ? "early" : habits.Chronotype == Chronotype.NightOwl ? "late" : "steady"];

        return new Person
        {
            Info = info,
            Tags = tags,
            Chronotype = habits.Chronotype,
            Sociability = habits.Sociability,
            Friends = [.. habits.Friends],
            Order = order,
            Present = state?.Arrived ?? false,
            Spouse = spouse,
            Bed = habits.Chronotype switch { Chronotype.EarlyBird => 1290, Chronotype.NightOwl => 1380, _ => 1320 },
        };
    }

    // The day is cut into the same stretches for everyone, a little different each day, so that those who go out together do so at the same minute.
    private List<Tile> Tiles(DayDice dice)
    {
        int lunch = 720 + ((dice.Below(3, "lunch") - 1) * 15);
        int supper = 1080 + ((dice.Below(3, "supper") - 1) * 15);
        List<Tile> tiles = [new() { Start = 360, End = 450, Kind = DayPart.Wake }];
        Cut(tiles, 450, lunch, 3, dice, "morning");
        tiles.Add(new() { Start = lunch, End = lunch + 60, Kind = DayPart.Lunch });
        Cut(tiles, lunch + 60, supper, 3, dice, "afternoon");
        tiles.Add(new() { Start = supper, End = supper + 60, Kind = DayPart.Supper });
        Cut(tiles, supper + 60, 1320, 2, dice, "evening");
        tiles.Add(new() { Start = 1320, End = 1380, Kind = DayPart.Free, Late = true });

        for (int index = 0; index < tiles.Count; index++)
        {
            tiles[index].Index = index;
        }

        return tiles;
    }

    private void Cut(List<Tile> tiles, int from, int to, int parts, DayDice dice, string key)
    {
        int[] lengths = [.. Enumerable.Repeat((to - from) / parts / 15 * 15, parts)];
        int steps = (to - from - lengths.Sum()) / 15;

        for (int step = 0; step < steps; step++)
        {
            lengths[step % parts] += 15;
        }

        for (int cut = 1; cut < parts; cut++)
        {
            int shift = (dice.Below(3, key, cut) - 1) * 15;

            if (lengths[cut - 1] + shift is >= 60 and <= 120 && lengths[cut] - shift is >= 60 and <= 120)
            {
                lengths[cut - 1] += shift;
                lengths[cut] -= shift;
            }
        }

        int at = from;

        foreach (int length in lengths)
        {
            tiles.Add(new() { Start = at, End = at + length, Kind = DayPart.Free });
            at += length;
        }
    }

    private bool Busy(Planning day, Person person, Tile tile)
    {
        if (tile.Kind != DayPart.Free || tile.Late || person.Info.Routine.Count == 0)
        {
            return false;
        }

        double share = (tile.Start < 1080 ? 0.62 : 0.18) * Pace(day, person) * (day.Weather == Weather.Sunny ? 1 : 0.6);
        return day.Dice.Chance(Math.Min(share, 0.9) * 100, "work", tile.Index, person.Info.Id);
    }

    private double Pace(Planning day, Person person)
        => pace[(day.Week + (int)(day.Dice.Roll("rest", person.Info.Id) % 7)) % 7];

    private bool Awake(Person person, Tile tile)
        => tile.Start < person.Bed - 15 && (!tile.Late || person.Bed >= 1380);

    private bool Forced(Person person, Tile tile)
        => person.Spouse is not null && tile.Kind is DayPart.Wake or DayPart.Supper;

    private bool Fits(Planning day, ActivityInfo activity, Tile tile)
    {
        int length = tile.End - tile.Start;
        DayPart part = tile.Kind;

        return activity.Part == part && activity.From <= tile.Start && tile.Start <= activity.To && activity.Shortest <= length && length <= activity.Longest
            && (activity.Seasons.Count == 0 || activity.Seasons.Contains(day.Season))
            && (activity.Days.Count == 0 || activity.Days.Contains(day.DayOfSeason))
            && (activity.Weathers.Count > 0 ? activity.Weathers.Contains(day.Weather) : activity.Cover >= (day.Weather switch { Weather.Sunny => Cover.Open, Weather.Rain => Cover.Roofed, _ => Cover.Indoors }))
            && day.Open.Has(activity.Needs) && activity.Places.Any(place => place is "home" or "work" or "door" || day.Open.Resolve(place).Count > 0);
    }

    private int Overlap(Person person, IReadOnlyList<string> tags)
        => tags.Count(person.Tags.Contains);

    private double Liking(Person person, ActivityInfo activity)
        => activity.Tags.Count == 0 ? activity.Weight : activity.Weight * (Overlap(person, activity.Tags) is > 0 and int shared ? 1 + (2 * shared) : 0);

    private bool Friends(Person one, Person other)
        => one.Friends.Contains(other.Info.Id) || other.Friends.Contains(one.Info.Id);

    private string? PlaceFor(Planning day, Person person, ActivityInfo activity, Tile tile, string key)
    {
        List<string> choices = [];

        foreach (string place in activity.Places)
        {
            if (place is "home" or "work")
            {
                choices.Add(place);
            }
            else if (place == "door")
            {
                if (day.Open.Places.Contains("door_" + person.Info.Id))
                {
                    choices.Add("door_" + person.Info.Id);
                }
            }
            else
            {
                choices.AddRange(day.Open.Resolve(place));
            }
        }

        return choices.Count == 0 ? null : choices[day.Dice.Below(choices.Count, "place", activity.Id, person.Info.Id, tile.Index, key)];
    }

    private string Wording(Planning day, ActivityInfo activity, string place, params object[] keys)
        => activity.Texts[day.Dice.Below(activity.Texts.Count, ["text", activity.Id, .. keys])].Replace("{place}", Named(place), StringComparison.Ordinal);

    private string Named(string place)
    {
        int cut = place.LastIndexOf('_');
        string name = cut > 0 && int.TryParse(place[(cut + 1)..], out _) ? place[..cut] : place;
        return name[(name.IndexOf(':') + 1)..].Replace('_', ' ');
    }

    private string Sheltered(Planning day, string text, ActivityInfo? activity = null)
        => activity?.Weathers.Count > 0 ? text : day.Weather switch
        {
            Weather.Sunny => text,
            Weather.Snow => "watching the snow fall, " + text,
            Weather.Storm => "sheltering from the storm, " + text,
            _ => "waiting out the rain, " + text,
        };

    private void Gather(Planning day, Tile tile)
    {
        List<Person> pool = [.. day.People.Where(person => person.Present && Awake(person, tile) && tile.End <= person.Bed && !Forced(person, tile) && !Busy(day, person, tile))];
        List<ActivityInfo> options = [.. day.Context.Catalog.Activities.Where(activity => activity.Most >= 2 && Fits(day, activity, tile))];

        if (pool.Count < 2 || options.Count == 0)
        {
            return;
        }

        HashSet<string> taken = [];

        foreach (Person leader in pool.OrderBy(person => day.Dice.Roll("order", tile.Index, person.Info.Id)))
        {
            double kind = tile.Late ? 0.9 : tile.Kind == DayPart.Lunch ? 0.8 : tile.Kind == DayPart.Supper ? 0.85 : tile.Start >= 1140 ? 0.95 : tile.Start >= 780 ? 0.65 : 0.55;

            if (taken.Contains(leader.Info.Id) || !day.Dice.Chance(leader.Sociability * kind * (1.15 - (0.3 * Math.Min(Pace(day, leader), 1.3))), "join", tile.Index, leader.Info.Id))
            {
                continue;
            }

            List<(ActivityInfo Option, double Weight)> liked = [.. options.Select(activity => (activity, Liking(leader, activity)))];

            for (int attempt = 0; attempt < 3; attempt++)
            {
                if (day.Dice.Pick(liked, "pick", tile.Index, leader.Info.Id, attempt) is not { } activity)
                {
                    break;
                }

                liked.RemoveAll(pair => pair.Option == activity);

                if (Form(day, tile, leader, activity, pool, taken) is { } group)
                {
                    foreach (Person member in group.Members)
                    {
                        taken.Add(member.Info.Id);
                        day.Groups[(tile.Index, member.Info.Id)] = group;
                    }

                    day.Used[(tile.Index, group.Place)] = day.Used.GetValueOrDefault((tile.Index, group.Place)) + 1;
                    break;
                }
            }
        }
    }

    private Group? Form(Planning day, Tile tile, Person leader, ActivityInfo activity, List<Person> pool, HashSet<string> taken)
    {
        bool Willing(Person other)
            => Friends(leader, other)
                ? day.Dice.Chance(85, "friend", tile.Index, leader.Info.Id, other.Info.Id)
                : (activity.Tags.Count == 0 || Overlap(other, activity.Tags) > 0) && day.Dice.Chance(other.Sociability + 30, "willing", tile.Index, leader.Info.Id, other.Info.Id);

        int Rank(Person other)
            => (Friends(leader, other) ? 30 : 0) + (Overlap(other, activity.Tags) * 5) + (Overlap(other, [.. leader.Tags]) * 2) + day.Dice.Below(10, "rank", tile.Index, leader.Info.Id, other.Info.Id);

        List<string> places = [];

        foreach (string pattern in activity.Places)
        {
            if (pattern == "door")
            {
                if (day.Open.Places.Contains("door_" + leader.Info.Id))
                {
                    places.Add("door_" + leader.Info.Id);
                }
            }
            else if (pattern is not ("home" or "work"))
            {
                places.AddRange(day.Open.Resolve(pattern));
            }
        }

        string? place = places.OrderBy(known => day.Dice.Roll("meet", tile.Index, leader.Info.Id, known)).FirstOrDefault(known => day.Used.GetValueOrDefault((tile.Index, known)) < 1);

        if (place is null)
        {
            return null;
        }

        List<Person> partners = [.. pool.Where(other => other != leader && !taken.Contains(other.Info.Id) && Willing(other) && Near(day, place, other)).OrderByDescending(Rank)];

        int size = Math.Min(activity.Fewest + day.Dice.Below(activity.Most - activity.Fewest + 1, "size", tile.Index, leader.Info.Id, activity.Id), 1 + partners.Count);

        if (size < activity.Fewest)
        {
            return null;
        }

        List<Person> members = [.. new[] { leader }.Concat(partners.Take(size - 1)).OrderBy(member => member.Order)];
        return new Group { Activity = activity, Place = place, Text = Wording(day, activity, place, tile.Index, leader.Info.Id), Members = members };
    }

    // Nobody is asked to cross the whole town for a gathering that is not theirs to host.
    private bool Near(Planning day, string place, Person other)
        => !day.Open.Spots.TryGetValue(place, out Cell spot) || !day.Open.Spots.TryGetValue("door_" + other.Info.Id, out Cell home) || Math.Abs(spot.X - home.X) + Math.Abs(spot.Y - home.Y) <= 80;

    private List<ScheduleEntry> Day(Planning day, Person person)
    {
        List<Slot> slots = [];
        ActivityInfo? previous = null;

        foreach (Tile tile in day.Tiles)
        {
            int end = Math.Min(tile.End, person.Bed);

            if (!Awake(person, tile) || end - tile.Start < 45)
            {
                break;
            }

            Slot slot = Forced(person, tile) ? Married(person, tile) : day.Groups.TryGetValue((tile.Index, person.Info.Id), out Group? group) ? Together(day, person, group) : Alone(day, person, tile, previous, slots.Count == 0 ? null : slots[^1].Entry);
            slot.Entry.Start = tile.Start;
            slot.Entry.End = end;
            slots.Add(slot);
            previous = slot.Activity ?? previous;
        }

        int home = slots[^1].Entry.End;
        ScheduleEntry night = person.Spouse is { } name
            ? new ScheduleEntry { Place = "player_home", Activity = $"settling in at home with {name}", Id = "night_spouse" }
            : Home(day, person);
        night.Start = home;
        night.End = 1440;
        slots.Add(new Slot { Entry = night });

        Tidy(day, person, slots);
        return [.. slots.Select(slot => slot.Entry)];
    }

    private ScheduleEntry Home(Planning day, Person person)
    {
        List<(ActivityInfo Option, double Weight)> options = [.. day.Context.Catalog.Activities.Where(activity => activity.Part == DayPart.Night && activity.Fewest == 1).Select(activity => (activity, Liking(person, activity)))];
        ActivityInfo chosen = day.Dice.Pick(options, "night", person.Info.Id) ?? options[0].Option;
        return new ScheduleEntry { Id = chosen.Id, Place = "home", Activity = Wording(day, chosen, "home", person.Info.Id, "night") };
    }

    private Slot Married(Person person, Tile tile)
        => new()
        {
            Entry = tile.Kind == DayPart.Wake
                ? new ScheduleEntry { Id = "wake_spouse", Place = "player_home", Activity = $"having breakfast with {person.Spouse}" }
                : new ScheduleEntry { Id = "supper_spouse", Place = "player_home", Activity = $"having supper with {person.Spouse}" },
        };

    private Slot Together(Planning day, Person person, Group group)
    {
        List<string> others = [.. group.Members.Where(member => member != person).Select(member => member.Info.Id)];
        return new Slot { Entry = new ScheduleEntry { Id = group.Activity.Id, Place = group.Place, Activity = Sheltered(day, group.Text, group.Activity), Companions = others }, Activity = group.Activity, Together = true };
    }

    private Slot Alone(Planning day, Person person, Tile tile, ActivityInfo? previous, ScheduleEntry? last)
    {
        bool working = Busy(day, person, tile);
        List<(Choice Option, double Weight)> options = [];
        double pace = Pace(day, person);
        DayPhase phase = DayPhase.At((tile.Start + tile.End) / 2f);

        if (tile.Kind is DayPart.Free or DayPart.Supper)
        {
            foreach (RoutineStop stop in person.Info.Routine.Where(stop => stop.Phase == phase || (tile.Kind == DayPart.Supper && stop.Phase == DayPhase.Evening)))
            {
                string place = stop.Place == "tavern" && !day.Open.Facts.Contains("project:tavern") ? "plaza" : stop.Place;
                string text = stop.Place == "tavern" && place == "plaza" ? "relaxing on the plaza" : stop.Activity;
                bool indoors = place is "home" or "tavern";

                if (!indoors && day.Weather != Weather.Sunny)
                {
                    continue;
                }

                if (place is not ("home" or "work") && !day.Open.Places.Contains(place))
                {
                    place = "plaza";
                }

                double weight = (place == "work" ? 16 * pace : 12 * (0.6 + (0.4 * pace))) * (working ? 1 : 0.3) * (tile.Kind == DayPart.Supper ? 0.6 : 1) * (last?.Place == place && last.Activity == Sheltered(day, text) ? 0 : 1);
                options.Add((new Choice { Id = "routine", Place = place, Text = text }, weight));
            }
        }

        if (!working || options.Count == 0)
        {
            foreach (ActivityInfo activity in day.Context.Catalog.Activities.Where(activity => activity.Fewest == 1 && activity != previous && Fits(day, activity, tile)))
            {
                double weight = Liking(person, activity);

                if (weight <= 0 || PlaceFor(day, person, activity, tile, "solo") is not { } place)
                {
                    continue;
                }

                if (activity.Places.Count == 1 && activity.Places[0] == "home" && tile.Kind == DayPart.Free && day.Weather == Weather.Sunny)
                {
                    weight *= tile.Start < 1080 ? 0.5 : 1.5;
                }

                weight /= 1 + (2 * day.Uses.GetValueOrDefault((person.Info.Id, activity.Id)));
                options.Add((new Choice { Id = activity.Id, Place = place, Text = Wording(day, activity, place, person.Info.Id, tile.Index), Activity = activity }, weight));
            }
        }

        Choice? chosen = day.Dice.Pick(options, "solo", person.Info.Id, tile.Index);

        if (chosen is null)
        {
            chosen = new Choice { Id = "home", Place = "home", Text = "keeping to themselves" };
        }

        day.Uses[(person.Info.Id, chosen.Id)] = day.Uses.GetValueOrDefault((person.Info.Id, chosen.Id)) + 1;
        string said = Sheltered(day, chosen.Text, chosen.Activity);
        return new Slot { Entry = new ScheduleEntry { Id = chosen.Id, Place = chosen.Place, Activity = said }, Activity = chosen.Activity, Movable = tile.Kind != DayPart.Wake };
    }

    // Stretches that are the same one go on as one, and a villager's own boundaries are moved a little so that nobody sets out at the same minute as everyone else.
    private void Tidy(Planning day, Person person, List<Slot> slots)
    {
        for (int index = slots.Count - 1; index > 0; index--)
        {
            ScheduleEntry before = slots[index - 1].Entry;
            ScheduleEntry after = slots[index].Entry;

            if (!slots[index].Together && !slots[index - 1].Together && before.Place == after.Place && before.Activity == after.Activity && after.End - before.Start <= 120)
            {
                before.End = after.End;
                slots.RemoveAt(index);
            }
        }

        for (int index = 0; index < slots.Count - 1; index++)
        {
            Slot before = slots[index];
            Slot after = slots[index + 1];

            if (!before.Movable || !after.Movable)
            {
                continue;
            }

            int shift = (day.Dice.Below(5, "shift", person.Info.Id, index) - 2) * 15;
            int first = before.Entry.End - before.Entry.Start + shift;
            int second = after.Entry.End - after.Entry.Start - shift;

            if (first is >= 45 and <= 120 && second is >= 45 and <= 120)
            {
                before.Entry.End += shift;
                after.Entry.Start += shift;
            }
        }
    }

    private sealed record Person
    {
        public required VillagerInfo Info { get; init; }

        public required HashSet<string> Tags { get; init; }

        public required Chronotype Chronotype { get; init; }

        public required int Sociability { get; init; }

        public required List<string> Friends { get; init; }

        public required int Order { get; init; }

        public required bool Present { get; init; }

        public required string? Spouse { get; init; }

        public required int Bed { get; init; }
    }

    private sealed record Tile
    {
        public int Index { get; set; }

        public int Start { get; init; }

        public int End { get; init; }

        public DayPart Kind { get; init; }

        public bool Late { get; init; }
    }

    private sealed record Group
    {
        public required ActivityInfo Activity { get; init; }

        public required string Place { get; init; }

        public required string Text { get; init; }

        public required List<Person> Members { get; init; }
    }

    private sealed record Choice
    {
        public required string Id { get; init; }

        public required string Place { get; init; }

        public required string Text { get; init; }

        public ActivityInfo? Activity { get; init; }
    }

    private sealed record Slot
    {
        public required ScheduleEntry Entry { get; init; }

        public ActivityInfo? Activity { get; init; }

        public bool Together { get; init; }

        public bool Movable { get; init; }
    }

    private sealed record Planning
    {
        public required ISimContext Context { get; init; }

        public required DayDice Dice { get; init; }

        public required VenueSet Open { get; init; }

        public required Weather Weather { get; init; }

        public required Season Season { get; init; }

        public required int DayOfSeason { get; init; }

        public required int Week { get; init; }

        public required List<Tile> Tiles { get; init; }

        public required List<Person> People { get; init; }

        public Dictionary<(int Tile, string Person), Group> Groups { get; } = [];

        public Dictionary<(int Tile, string Place), int> Used { get; } = [];

        public Dictionary<(string Person, string Activity), int> Uses { get; } = [];
    }
}
