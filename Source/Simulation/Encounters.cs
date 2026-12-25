namespace Markwardt.TownSim;

/// <summary>The wayfarers, finds and troubles of the open country: which of them each area has for the day and the hour, and what a player's answer to one comes to.</summary>
internal interface IEncounters
{
    /// <summary>Clears yesterday's wayfarers away and lays out today's, at most one to an area.</summary>
    /// <param name="context">The game.</param>
    void NewDay(ISimContext context);

    /// <summary>Sends away what the new stretch of the day does not suit and brings what it does, as the clock passes the beginning of a stretch.</summary>
    /// <param name="context">The game.</param>
    /// <param name="before">The minute the clock was at.</param>
    /// <param name="after">The minute it is at now.</param>
    void Hour(ISimContext context, float before, float after);

    /// <summary>Starts the talk with an encounter a player has walked up to.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="map">The map.</param>
    /// <param name="target">The tile of the encounter.</param>
    /// <param name="fixture">The encounter's fixture.</param>
    void Use(ISimContext context, PlayerState player, MapState map, Cell target, MapObject fixture);

    /// <summary>Takes a player's answer in a talk with an encounter; what is not one of the choices on offer is ignored.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="said">The choice.</param>
    void Answer(ISimContext context, PlayerState player, string said);

    /// <summary>Lists what an area could have now: what the season, weather, hour, progress and how long ago each last came allow.</summary>
    /// <param name="context">The game.</param>
    /// <param name="area">The area.</param>
    /// <returns>The encounters.</returns>
    IReadOnlyList<EncounterInfo> Options(ISimContext context, string area);

    /// <summary>Lays a named encounter in its area if it could be there now and the area has none.</summary>
    /// <param name="context">The game.</param>
    /// <param name="id">The encounter.</param>
    /// <returns>True when it was laid.</returns>
    bool Send(ISimContext context, string id);

    /// <summary>Gets the text of a choice with its cost, as it is shown and answered.</summary>
    /// <param name="catalog">The catalog.</param>
    /// <param name="option">The choice.</param>
    /// <returns>The words.</returns>
    string Label(ICatalog catalog, EncounterOption option);
}

/// <inheritdoc />
internal sealed class Encounters(ICombat combat, ILanding landing, ISkills skills) : IEncounters
{
    private readonly int dawnChance = 55;
    private readonly int hourChance = 30;
    private readonly string leave = "Walk on";
    private readonly string carry = "Continue";
    private readonly int recent = 2;

    /// <inheritdoc />
    public void NewDay(ISimContext context)
    {
        foreach (MapState map in context.State.Maps.Values)
        {
            foreach (int index in map.Objects.Where(pair => IsEncounter(pair.Value)).Select(pair => pair.Key).ToList())
            {
                map.Objects.Remove(index);
            }

            context.Touch(map);
        }

        if (context.State.World.Day < 2)
        {
            return;
        }

        foreach (string area in Areas(context))
        {
            if (context.Random.Next(100) < dawnChance)
            {
                Lay(context, area);
            }
        }
    }

    /// <inheritdoc />
    public void Hour(ISimContext context, float before, float after)
    {
        if (context.State.World.Day < 2 || !Enum.GetValues<HourWindow>().Any(window => window.Begins > before && window.Begins <= after))
        {
            return;
        }

        foreach (string area in Areas(context))
        {
            if (context.State.ZoneOf(area) is not { } zone)
            {
                continue;
            }

            foreach (KeyValuePair<int, MapObject> pair in zone.Objects.Where(pair => IsEncounter(pair.Value)).ToList())
            {
                EncounterInfo? held = context.Catalog.Encounters.FirstOrDefault(found => found.Id == pair.Value.Text);

                if (held is null || !Suits(context, held))
                {
                    zone.Map.Objects.Remove(pair.Key);
                    context.Touch(zone.Map);
                }
            }

            if (!zone.Objects.Any(pair => IsEncounter(pair.Value)) && context.Random.Next(100) < hourChance)
            {
                Lay(context, area);
            }
        }
    }

    /// <inheritdoc />
    public void Use(ISimContext context, PlayerState player, MapState map, Cell target, MapObject fixture)
    {
        if (player.Conversation is not null || player.InMenu || context.Catalog.Encounters.FirstOrDefault(found => found.Id == fixture.Text) is not { } info)
        {
            return;
        }

        DayDice dice = new(context.State.World.Seed, context.State.World.Day);
        string line = info.Lines[dice.Below(info.Lines.Count, "encounter_line", info.Id)];
        player.Conversation = new Conversation
        {
            Villager = "",
            Speaker = info.Name,
            Encounter = info.Id,
            Spot = $"{map.Id}|{target.X}|{target.Y}",
            Line = line,
            Choices = [.. info.Options.Select(option => Label(context.Catalog, option)), leave],
            Ticket = context.State.World.NextId++,
        };
    }

    /// <inheritdoc />
    public void Answer(ISimContext context, PlayerState player, string said)
    {
        if (player.Conversation is not { Encounter.Length: > 0 } talk || talk.Thinking || !talk.Choices.Contains(said))
        {
            return;
        }

        if (talk.Closing || said == leave || said == carry)
        {
            player.Conversation = null;
            return;
        }

        string[] spot = talk.Spot.Split('|');

        if (context.Catalog.Encounters.FirstOrDefault(found => found.Id == talk.Encounter) is not { } info
            || spot.Length != 3 || !context.State.Maps.TryGetValue(spot[0], out MapState? map)
            || !int.TryParse(spot[1], out int column) || !int.TryParse(spot[2], out int row))
        {
            player.Conversation = null;
            return;
        }

        Cell cell = new(column, row);

        if (map.ObjectAt(cell) is not { } fixture || !IsEncounter(fixture) || fixture.Text != info.Id)
        {
            player.Conversation = null;
            context.Refuse(player, $"{info.Name} has gone.");
            return;
        }

        int number = talk.Choices.IndexOf(said);
        EncounterOption option = info.Options[number];

        if (Lacks(context, player, option) is { } missing)
        {
            context.Refuse(player, missing);
            return;
        }

        if (!option.Spare)
        {
            if (option.Item is { } item)
            {
                player.Inventory.Remove(item, option.Count);
            }

            context.State.World.Money -= option.Gold;
        }

        foreach (string outcome in option.Outcomes)
        {
            Apply(context, player, map, cell, outcome);
        }

        context.State.World.Count("encounters");
        talk.Line = option.Reply;
        talk.Choices = [carry];
        talk.Closing = true;
        talk.Ticket = context.State.World.NextId++;

        if (option.Stays)
        {
            return;
        }

        map.Objects.Remove(map.Index(cell));
        context.Touch(map);
        context.State.World.Happened["enc_" + info.Id] = context.State.World.Day;

        if (context.State.World.Lore.Add("enc_" + info.Id))
        {
            context.Events.Add(new SimEvent { Kind = SimEventKind.Learned, Player = player.Id, Text = "Wayfarer Noted" });
        }
    }

    /// <inheritdoc />
    public IReadOnlyList<EncounterInfo> Options(ISimContext context, string area)
    {
        WorldFacts world = context.State.World;
        List<string> latest = [.. context.Catalog.Encounters.Where(found => found.Area == area && world.Happened.ContainsKey("enc_" + found.Id))
            .OrderByDescending(found => world.Happened["enc_" + found.Id]).Take(recent).Select(found => found.Id)];
        return [.. context.Catalog.Encounters.Where(found => found.Area == area && !latest.Contains(found.Id) && Suits(context, found)
            && (!world.Happened.TryGetValue("enc_" + found.Id, out int last) || world.Day - last >= found.Rest))];
    }

    /// <inheritdoc />
    public bool Send(ISimContext context, string id)
    {
        if (context.Catalog.Encounters.FirstOrDefault(found => found.Id == id) is not { } info || !Areas(context).Contains(info.Area) || !Options(context, info.Area).Contains(info)
            || context.State.ZoneOf(info.Area) is not { } zone || zone.Objects.Any(pair => IsEncounter(pair.Value)))
        {
            return false;
        }

        return Put(context, zone, info);
    }

    /// <inheritdoc />
    public string Label(ICatalog catalog, EncounterOption option)
    {
        List<string> costs = [];

        if (option.Gold > 0)
        {
            costs.Add($"{option.Gold}g");
        }

        if (option.Item is { } item)
        {
            costs.Add($"{option.Count} {catalog.Items[item].Name.InSentence.Counted(option.Count)}");
        }

        return costs.Count == 0 ? option.Label : $"{option.Label}, {string.Join(" and ", costs)}";
    }

    private bool IsEncounter(MapObject found)
        => found.Kind == ObjectKind.Fixture && found.Item.StartsWith("encounter_", StringComparison.Ordinal);

    private IEnumerable<string> Areas(ISimContext context)
        => context.Catalog.Encounters.Select(found => found.Area).Distinct().Where(area => context.State.ZoneOf(area) is not null
            && !context.Catalog.Obstacles.Any(obstacle => obstacle.Area == area && !context.State.World.Cleared.Contains(obstacle.Id)));

    private bool Suits(ISimContext context, EncounterInfo info)
    {
        WorldFacts world = context.State.World;

        if ((info.Seasons.Count > 0 && !info.Seasons.Contains(world.Season)) || (info.Weathers.Count > 0 && !info.Weathers.Contains(world.Weather)))
        {
            return false;
        }

        return (info.Hours.Count == 0 || info.Hours.Any(window => window.Holds(context.State.Minutes))) && info.Needs.All(need => Met(world, need));
    }

    private bool Met(WorldFacts world, string need)
    {
        string[] parts = need.Split(':');
        return parts[0] switch
        {
            "cleared" => world.Cleared.Contains(parts[1]),
            "day" => world.Day >= int.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture),
            "lore" => world.Lore.Contains(parts[1]),
            "total" => world.Total(parts[1]) >= int.Parse(parts[2], System.Globalization.CultureInfo.InvariantCulture),
            _ => false,
        };
    }

    private void Lay(ISimContext context, string area)
    {
        if (context.State.ZoneOf(area) is not { } zone || zone.Objects.Any(pair => IsEncounter(pair.Value)))
        {
            return;
        }

        List<EncounterInfo> options = [.. Options(context, area)];

        if (options.Count == 0)
        {
            return;
        }

        int pick = context.Random.Next(options.Sum(option => option.Weight));
        Put(context, zone, options.First(option => (pick -= option.Weight) < 0));
    }

    private bool Put(ISimContext context, Zone zone, EncounterInfo info)
        => landing.Place(context, zone, 1, () => new MapObject { Kind = ObjectKind.Fixture, Item = "encounter_" + info.Kind.ToString().ToLowerInvariant(), Health = 1, Text = info.Id }) > 0;

    private string? Lacks(ISimContext context, PlayerState player, EncounterOption option)
    {
        if (option.Gold > context.State.World.Money)
        {
            return $"{option.Gold}g needed.";
        }

        return option.Item is { } item && player.Inventory.CountOf(item) < option.Count ? $"{option.Count} {context.Catalog.Items[item].Name.InSentence.Counted(option.Count)} needed." : null;
    }

    private void Apply(ISimContext context, PlayerState player, MapState map, Cell cell, string outcome)
    {
        string[] parts = outcome.Split(':');
        WorldFacts world = context.State.World;
        int Number(int at)
            => int.Parse(parts[at], System.Globalization.CultureInfo.InvariantCulture);

        switch (parts[0])
        {
            case "item":
                context.Give(player, parts[1], parts.Length > 2 ? Number(2) : 1);
                break;
            case "gold":
                world.Money += Number(1);
                break;
            case "lose":
                world.Money = Math.Max(0, world.Money - Number(1));
                break;
            case "lore" when world.Lore.Add(parts[1]):
                world.Count("lore");
                context.Events.Add(new SimEvent { Kind = SimEventKind.Learned, Player = player.Id, Text = "Lore Found" });
                break;
            case "heal":
                player.Health = Math.Min(player.MaxHealth, player.Health + Number(1));
                break;
            case "hurt":
                player.Health = Math.Max(Math.Min(10, player.Health), player.Health - Number(1));
                break;
            case "feed":
                player.Feed(Enum.Parse<BuffKind>(parts[1], true), Number(2));
                break;
            case "points" when context.State.Villagers.ContainsKey(parts[1]):
                Relationship bond = player.Relationship(parts[1]);
                bond.Points = Math.Clamp(bond.Points + Number(2), 0, 2500);
                break;
            case "skill":
                skills.Practice(context, player, Enum.Parse<SkillKind>(parts[1], true), Number(2));
                break;
            case "letter":
                world.Letters.Add(new Letter { Id = world.NextId++, From = parts[1], Text = parts.Length > 3 ? string.Join(':', parts[3..]) : "A word of thanks from the road, and a small gift.", Gift = parts[2], Day = world.Day });
                break;
            case "count":
                world.Count(parts[1]);
                break;
            case "fight":
                Fight(context, map, cell, parts[1], Number(2), parts.Length > 3);
                break;
        }
    }

    private void Fight(ISimContext context, MapState map, Cell cell, string kind, int count, bool champion)
    {
        if (!context.Catalog.Enemies.ContainsKey(kind))
        {
            return;
        }

        for (int one = 0; one < count; one++)
        {
            combat.Spawn(context, kind, map, map.OpenNear(new Cell(cell.X + context.Random.Next(-3, 4), cell.Y + context.Random.Next(-3, 4))));

            if (champion && one == 0)
            {
                combat.Promote(context.State.Enemies[^1]);
            }
        }
    }
}
