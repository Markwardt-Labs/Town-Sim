namespace Markwardt.TownSim;

/// <summary>The life of the town as a whole: the standing it earns, the chronicle it keeps and the happenings that come round in each season.</summary>
internal interface ITownLife
{
    /// <summary>Notes what the town has become overnight and carries its happening forward a day, or begins one.</summary>
    /// <param name="context">The game.</param>
    void NewDay(ISimContext context);

    /// <summary>Tells the name of the happening that is on, or an empty one.</summary>
    /// <param name="world">What is known of the world.</param>
    /// <returns>The identifier.</returns>
    string Current(WorldFacts world);
}

/// <inheritdoc />
internal sealed class TownLife(ICombat combat, ISpots spots) : ITownLife
{
    /// <inheritdoc />
    public void NewDay(ISimContext context)
    {
        Chronicle(context);
        Standings(context);
        Gates(context);
        Dress(context);
        Happening(context);
    }

    /// <inheritdoc />
    public string Current(WorldFacts world)
        => world.Totals.Where(pair => pair.Key.StartsWith("tev_on_", StringComparison.Ordinal) && pair.Value > 0).Select(pair => pair.Key["tev_on_".Length..]).FirstOrDefault() ?? "";

    private int Hash(int year, string id)
        => id.Aggregate(year * 31, (sum, letter) => (sum * 31) + letter) & 0x7fffffff;

    private void Chronicle(ISimContext context)
    {
        WorldFacts world = context.State.World;
        bool first = world.Total("annal_init") == 0;
        world.Totals["annal_init"] = 1;

        foreach (string project in world.Projects.Order(StringComparer.Ordinal))
        {
            if (world.Total("annal_built_" + project) > 0)
            {
                continue;
            }

            world.Totals["annal_built_" + project] = 1;

            if (context.Catalog.CivicOf(project) is { } civic)
            {
                foreach ((string axis, int points) in civic.Gains)
                {
                    world.Count("rep_" + axis, points);
                }

                if (!first)
                {
                    world.Annal("built", civic.Chronicle);
                }
            }
            else if (!first && context.Catalog.Projects.FirstOrDefault(known => known.Id == project) is { } info)
            {
                world.Annal("built", $"The {info.Name.ToLowerInvariant()} was raised.");
            }
        }

        foreach (VillagerState villager in context.State.Villagers.Values.Where(villager => villager.Arrived))
        {
            if (world.Total("annal_arr_" + villager.Id) > 0)
            {
                continue;
            }

            world.Totals["annal_arr_" + villager.Id] = 1;

            if (!first && context.Catalog.Villager(villager.Id) is { } info)
            {
                world.Annal("arrival", $"{info.Name} the {info.Role.ToLowerInvariant()} came to the town.");
            }
        }

        int felled = world.Total("bosses") + world.Total("mini_bosses") + world.Total("ward_bosses");

        if (felled > world.Total("annal_bosses"))
        {
            world.Totals["annal_bosses"] = felled;
            world.Annal("boss", felled == 1 ? "A great beast was felled." : $"{felled} great beasts have been felled.");
        }

        if (world.Holiday is { } holiday && world.Total($"annal_fest_{world.Year}_{holiday}") == 0)
        {
            world.Totals[$"annal_fest_{world.Year}_{holiday}"] = 1;
            world.Annal("festival", $"{holiday} was kept.");
        }
    }

    private void Standings(ISimContext context)
    {
        WorldFacts world = context.State.World;

        foreach (StandingInfo standing in context.Catalog.Standings)
        {
            int level = context.Catalog.StandingLevel(world, standing.Id);
            int seen = world.Total("rep_seen_" + standing.Id);

            if (level <= seen)
            {
                continue;
            }

            world.Totals["rep_seen_" + standing.Id] = level;

            if (world.Total("annal_init") > 0 && world.Day > 1)
            {
                world.Annal("standing", $"{standing.Name} reached {standing.Levels[level - 1]}.");

                foreach (PlayerState player in context.Active)
                {
                    context.Events.Add(new SimEvent { Kind = SimEventKind.Learned, Player = player.Id, Text = $"{standing.Name} Raised" });
                }
            }
        }
    }

    private void Gates(ISimContext context)
    {
        WorldFacts world = context.State.World;

        foreach (UnlockInfo unlock in context.Catalog.Unlocks.Where(known => known.Effect.StartsWith("gate:stop:", StringComparison.Ordinal) && context.Catalog.Unlocked(world, known.Id)))
        {
            world.Totals["fact_unlock_" + unlock.Id] = 1;
        }
    }

    private void Dress(ISimContext context)
    {
        WorldFacts world = context.State.World;
        MapState? map = context.State.MapOf("settlement");

        if (map is null)
        {
            return;
        }

        foreach (UnlockInfo unlock in context.Catalog.Unlocks.Where(known => (known.Effect.StartsWith("decor:", StringComparison.Ordinal) || known.Effect.StartsWith("monument:", StringComparison.Ordinal)) && context.Catalog.Unlocked(world, known.Id)))
        {
            if (world.Total("dressed_" + unlock.Id) > 0)
            {
                continue;
            }

            world.Totals["dressed_" + unlock.Id] = 1;
            string[] parts = unlock.Effect.Split(':');
            Ring(context, map, parts[1], parts[0] == "monument" ? 1 : 6, "plaza", parts[0] == "monument" ? 2 : 5, "civic");
        }
    }

    private void Happening(ISimContext context)
    {
        WorldFacts world = context.State.World;
        string current = Current(world);

        if (current.Length == 0)
        {
            if (world.Total("tev_gap") > 0)
            {
                world.Totals["tev_gap"]--;
                return;
            }

            foreach (TownEventInfo found in context.Catalog.TownEvents.Where(found => found.Season == world.Season))
            {
                if (world.Total($"tev_year_{found.Id}") == world.Year || context.State.Villagers.GetValueOrDefault(found.Herald)?.Arrived != true || !context.Holds(null, null, found.Needs))
                {
                    continue;
                }

                int start = found.From + (Hash(world.Year, found.Id) % (found.To - found.From + 1));

                if (world.DayOfSeason == start)
                {
                    Begin(context, found);
                    return;
                }
            }

            return;
        }

        TownEventInfo? on = context.Catalog.TownEvents.FirstOrDefault(known => known.Id == current);

        if (on is null)
        {
            world.Totals["tev_on_" + current] = 0;
            return;
        }

        world.Totals["tev_day"] = world.Total("tev_day") + 1;
        int day = world.Total("tev_day");

        if (day > on.Stages.Max(stage => stage.Day))
        {
            End(context, on);
            return;
        }

        Stage(context, on, day);
    }

    private void Begin(ISimContext context, TownEventInfo found)
    {
        WorldFacts world = context.State.World;
        foreach (string fact in found.Facts)
        {
            world.Totals.Remove("fact_" + fact);
        }

        world.Totals["tev_on_" + found.Id] = 1;
        world.Totals["tev_day"] = 0;
        world.Totals["tev_variant"] = Hash(world.Year, found.Id + "v") % Math.Max(1, found.Variants);
        world.Totals[$"tev_year_{found.Id}"] = world.Year;
        Stage(context, found, 0);
    }

    private void Stage(ISimContext context, TownEventInfo found, int day)
    {
        TownEventStage? stage = found.Stages.FirstOrDefault(known => known.Day == day && context.Holds(null, null, known.Needs));

        if (stage is null)
        {
            return;
        }

        context.Announce(stage.Text);
        context.State.World.Record(stage.Text);

        foreach (string effect in stage.Effects)
        {
            Carry(context, found, effect);
        }
    }

    private void End(ISimContext context, TownEventInfo found)
    {
        WorldFacts world = context.State.World;
        world.Totals["tev_on_" + found.Id] = 0;
        world.Totals["tev_day"] = 0;
        world.Totals["tev_gap"] = 2;
        world.Count("tev_" + found.Id);
        world.Count("tev_weathered");
        world.Annal("event", found.Note);

        foreach (string key in world.Totals.Keys.Where(key => key.StartsWith("tev_ware_", StringComparison.Ordinal)).ToList())
        {
            world.Totals.Remove(key);
        }

        if (context.State.MapOf("settlement") is { } map)
        {
            Tidy(context, map);
            Mend(context, map);
        }
    }

    private void Carry(ISimContext context, TownEventInfo found, string effect)
    {
        WorldFacts world = context.State.World;
        string[] parts = effect.Split(':');
        MapState? map = context.State.MapOf("settlement");
        System.Globalization.CultureInfo culture = System.Globalization.CultureInfo.InvariantCulture;

        switch (parts[0])
        {
            case "fact":
                world.Totals["fact_" + parts[1]] = 1;
                break;
            case "unfact":
                world.Totals.Remove("fact_" + parts[1]);
                break;
            case "rep":
                world.Count("rep_" + parts[1], int.Parse(parts[2], culture));
                break;
            case "gold":
                world.Money = Math.Max(0, world.Money + int.Parse(parts[1], culture));
                break;
            case "give":
                foreach (PlayerState player in context.State.Players.Values)
                {
                    context.Give(player, parts[1], int.Parse(parts[2], culture));
                }

                break;
            case "ware":
                world.Totals["tev_ware_" + parts[1]] = int.Parse(parts[2], culture);
                break;
            case "ring" when map is not null:
                Ring(context, map, parts[1], int.Parse(parts[2], culture), parts[3], parts.Length > 4 ? int.Parse(parts[4], culture) : 4, "tev");
                break;
            case "mud" when map is not null:
                Mire(context, map, parts[1], int.Parse(parts[2], culture));
                break;
            case "mend" when map is not null:
                Mend(context, map);
                break;
            case "tidy" when map is not null:
                Tidy(context, map);
                break;
            case "beasts":
                if (context.State.ZoneOf(parts[3]) is { } zone)
                {
                    combat.Scatter(context, parts[1], zone.Map, int.Parse(parts[2], culture), zone.Id);
                }

                break;
            case "say":
                string[] spoken = effect["say:".Length..].Split('|', 2);

                if (context.State.Villagers.TryGetValue(spoken[0], out VillagerState? speaker) && speaker.Arrived)
                {
                    speaker.Say(spoken[1]);
                }

                break;
        }
    }

    private void Ring(ISimContext context, MapState map, string item, int count, string place, int radius, string mark)
    {
        Cell centre = spots.Anchor(map, place);
        int placed = 0;
        int turns = Math.Max(count, 1) * 8;

        for (int step = 0; step < turns && placed < count; step++)
        {
            double angle = (step * 2 * Math.PI / turns * count) + (placed * 0.37);
            Cell cell = new(centre.X + (int)Math.Round(Math.Cos(angle) * radius), centre.Y + (int)Math.Round(Math.Sin(angle) * radius));

            MapObject made = new() { Kind = ObjectKind.Scenery, Item = item, Text = mark };

            if (Enumerable.Range(0, made.Width).Select(across => cell with { X = cell.X + across })
                .Any(part => !map.Contains(part) || map.IsBlocked(part) || map.ObjectAt(part) is not null || map.GroundAt(part) is not (Ground.Grass or Ground.Dirt or Ground.Mud or Ground.Alpine) || map.BuildingAt(part) is not null))
            {
                continue;
            }

            map.Objects[map.Index(cell)] = made;
            placed++;
        }

        context.Touch(map);
    }

    private void Mire(ISimContext context, MapState map, string place, int radius)
    {
        Cell centre = spots.Anchor(map, place);
        WorldFacts world = context.State.World;

        for (int y = -radius; y <= radius; y++)
        {
            for (int x = -radius; x <= radius; x++)
            {
                Cell cell = new(centre.X + x, centre.Y + y);

                if ((x * x) + (y * y) <= radius * radius && map.Contains(cell) && map.GroundAt(cell) == Ground.Grass && map.ObjectAt(cell) is null && map.BuildingAt(cell) is null)
                {
                    map.SetGround(cell, Ground.Mud);
                    world.Mired.Add(map.Index(cell));
                }
            }
        }

        context.Touch(map);
    }

    private void Mend(ISimContext context, MapState map)
    {
        WorldFacts world = context.State.World;

        foreach (int index in world.Mired)
        {
            Cell cell = new(index % map.Width, index / map.Width);

            if (map.Contains(cell) && map.GroundAt(cell) == Ground.Mud)
            {
                map.SetGround(cell, Ground.Grass);
            }
        }

        world.Mired.Clear();
        context.Touch(map);
    }

    private void Tidy(ISimContext context, MapState map)
    {
        foreach (int index in map.Objects.Where(pair => pair.Value is { Kind: ObjectKind.Scenery, Text: "tev" }).Select(pair => pair.Key).ToList())
        {
            map.Objects.Remove(index);
        }

        context.Touch(map);
    }
}
