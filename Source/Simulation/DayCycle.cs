namespace Markwardt.TownSim;

/// <summary>What happens between going to bed and waking up.</summary>
internal interface IDayCycle
{
    /// <summary>Gets or sets how many minutes of the day pass in a second of the world running, or null for the catalog's pace; a game under test holds the clock still with 0.</summary>
    float? Pace { get; set; }

    /// <summary>Ends the day and starts the next.</summary>
    /// <param name="context">The game.</param>
    void Advance(ISimContext context);

    /// <summary>Lets the clock run on while the world does, moving the day on to each part its minute reaches.</summary>
    /// <param name="context">The game.</param>
    /// <param name="seconds">The time passed.</param>
    void Tick(ISimContext context, float seconds);

    /// <summary>Moves a day on from morning to afternoon, or from afternoon to evening.</summary>
    /// <param name="context">The game.</param>
    void NextPhase(ISimContext context);

    /// <summary>Gets a likely weather for a day.</summary>
    /// <param name="context">The game.</param>
    /// <param name="season">The season.</param>
    /// <returns>The weather.</returns>
    Weather Roll(ISimContext context, Season season);
}

/// <inheritdoc />
internal sealed class DayCycle(ISettlement settlement, ICombat combat, IVillagerLife villagers, IActions actions,
    IRanch ranch, IMachines machines, IOrchard orchard, IFestivals festivals, IGiantCrops giants, IMerchant merchant, IPets pets, IFamily family, ISewingCircle sewing, IFarmhands farmhands, IExpeditions expeditions, ISky sky, ICompanions companions, ICrossBreeding crosses, IKeepsakes keepsakes, IDiving diving, IVolcano volcano, IShow show, IHutch hutch, IArena arena, IPastimes pastimes, ISupper supper, ILighthouse lighthouse, IWonders wonders, IFlorist florist, IHideAndSeek hideAndSeek, IPost post, IInventions inventions, IBalloons balloons, ITidePools tidePools, IHappenings happenings, IIslands islands, IFarmTroubles troubles, ITimetable timetable, IBonds bonds) : IDayCycle
{
    private readonly int phaseHunger = 120;
    private readonly int wakeHunger = 100;

    /// <inheritdoc />
    public float? Pace { get; set; }

    /// <inheritdoc />
    public void Tick(ISimContext context, float seconds)
    {
        GameState state = context.State;
        int cap = context.Catalog.ClockCap;

        if (state.Minutes >= cap)
        {
            return;
        }

        float before = state.Minutes;
        float target = MathF.Min(cap, state.Minutes + (seconds * (Pace ?? context.Catalog.ClockPace)));

        // Each part passed is moved on to with the clock at its beginning, however much time was taken at once.
        while (state.Phase.Following is { } next && target >= next.Begins)
        {
            state.Minutes = next.Begins;
            NextPhase(context);
        }

        state.Minutes = MathF.Max(state.Minutes, target);
        happenings.Hour(context, before, state.Minutes);
    }

    /// <inheritdoc />
    public void Advance(ISimContext context)
    {
        GameState state = context.State;
        WorldFacts world = state.World;
        MapState farm = state.MapOf("settlement")!;
        int asleep = state.Players.Values.Count(player => player.Activity == PlayerActivity.Sleeping);
        HashSet<PlayerState> rested = [.. state.Players.Values.Where(player => player.Activity == PlayerActivity.Sleeping && state.Minutes < 1200 && player.Perks.Contains("soundsleeper"))];

        if (asleep > 0)
        {
            world.Count(state.Minutes < 1200 ? "early_beds" : state.Minutes >= 1350 ? "late_beds" : "ordinary_beds", asleep);
        }

        // Before the day turns, so that the pot counts against today's purse.
        arena.Close(context);
        // Whoever is still hidden has won, and comes out before anyone is sent home.
        hideAndSeek.End(context);
        // The tables are cleared before anyone is sent home for the night.
        supper.Close(context);
        festivals.Conclude(context);
        show.Judge(context);
        // Tomorrow's courses are laid anew.
        world.Courses.Clear();
        // Before the day turns back to morning, so that the day spent together is still counted.
        companions.Dismiss(context);
        MapState? glass = state.Maps.GetValueOrDefault("greenhouse");
        Grow(context, farm, context.State.World.Heated);

        if (glass is not null)
        {
            Grow(context, glass, true);
        }

        Weather before = world.Weather;
        world.Day++;
        world.Count("days", world.Day - world.Total("days"));
        state.Phase = DayPhase.Morning;
        state.Minutes = DayPhase.Morning.Begins;
        world.Weather = world.Forecast;
        Chime(context);
        world.Forecast = Roll(context, (Season)(world.Day / 28 % 4));
        world.Festival = "";
        world.LettersToday = 0;
        world.EncountersToday = 0;
        world.MomentsToday = 0;
        world.AnnouncementsToday = 0;
        world.NotesToday = 0;

        // Old mail is thrown out, though never while a present is still waiting in it.
        for (int index = 0; world.Letters.Count > 20 && index < world.Letters.Count;)
        {
            if (world.Letters[index].Read || world.Letters[index].Gift is null)
            {
                world.Letters.RemoveAt(index);
            }
            else
            {
                index++;
            }
        }

        inventions.NewDay(context);
        // After the workshop, so that they are up the very morning there is something to catch them with.
        balloons.NewDay(context);
        Water(context, farm, true);

        if (glass is not null)
        {
            Water(context, glass, false);
        }

        troubles.NewDay(context);
        giants.Sprout(context, farm);

        if (glass is not null)
        {
            giants.Sprout(context, glass);
        }

        // Before the golems, which would otherwise carry off the blooms that were to seed it.
        crosses.NewDay(context);
        // After the giants, so that a ripe patch has had its night to grow into one.
        farmhands.NewDay(context);
        Wild(context);
        settlement.Nightfall(context);
        settlement.CheckArrivals(context);
        settlement.Grow(context);
        post.Deliver(context);
        sewing.NewDay(context);
        expeditions.NewDay(context);

        foreach (PlayerState player in context.Active.Where(player => world.Letters.Any(letter => !letter.Read && (letter.To is null || letter.To == player.Id))))
        {
            context.Toast(player.Id, $"{context.Catalog.Villager(post.Courier)!.Name} has post for you.");
        }

        world.StandBuyers.Clear();
        world.StandVisit = 0;

        foreach (VillagerState villager in state.Villagers.Values)
        {
            villager.Map = farm.Id;
            villager.Path = [];
            villager.Goal = default;
            villager.Bubble = "";
            villager.Mood = villager.Unhappy ? "unhappy" : villager.Neglect > 0 ? "hungry" : "content";

            if (villager.Arrived)
            {
                Cell door = farm.PlaceOf("settlement", "door_" + villager.Id);
                villager.X = door.X + 0.5f;
                villager.Y = door.Y + 0.6f;
            }
        }

        MapState home = actions.Map(context, "home");
        int bed = 0;

        foreach (PlayerState player in state.Players.Values)
        {
            foreach (Relationship bond in player.Relationships.Values)
            {
                bond.TalkedToday = false;
                bond.GiftedToday = false;
                bond.WalkedToday = false;
                bond.Servings = 0;
                bond.Chats = 0;

                if (world.Day % 7 == 1)
                {
                    bond.GiftsThisWeek = 0;
                }
            }

            // What a meal, a brew, a soak or a song did lasts the day, for whoever rests through the night as much as for a sleeper.
            player.Buffs.Clear();
            player.Meal = "";
            player.MellowUntil = 0;
            player.BrewUntil = 0;
            player.StrideUntil = 0;

            if (player is { Activity: PlayerActivity.Sleeping, Resting: true })
            {
                Rise(context, player, rested.Contains(player));
                continue;
            }

            player.Conversation = null;
            player.Visiting = null;
            player.Hooked = null;
            player.Activity = PlayerActivity.Idle;
            player.Moving = false;
            Rise(context, player, rested.Contains(player));
            player.Mounted = false;
            player.Afloat = false;
            player.Dash = null;
            // Nobody wakes with a tool already in hand.
            player.Stowed = true;
            player.Map = "home";
            // The first wakes right above the door, the others beside them.
            Cell spawn = home.Places["spawn"];
            Cell woken = home.OpenNear(new Cell(spawn.X + ((bed % 3) switch { 0 => 0, 1 => -1, _ => 1 }), spawn.Y));
            player.X = woken.X + 0.5f;
            player.Y = woken.Y + 0.5f;
            player.Facing = Direction.Down;
            bed++;
        }

        state.Enemies.Clear();
        state.Bombs.Clear();
        state.Critters.Clear();
        state.Birds.Clear();
        state.Netted.Clear();
        state.Arrows.Clear();
        state.Shots.Clear();
        state.Matches.Clear();
        // A full pack leaves things lying: what lay on a floor that is about to be lost is carried up to the doorstep, and only the newest of the rest are kept.
        Cell doorstep = farm.PlaceOf("settlement", "door_player");

        foreach (DropState left in state.Drops.Where(drop => drop.Map.IsUnderground))
        {
            (left.Map, left.X, left.Y) = (farm.Id, doorstep.X + 0.5f, doorstep.Y + 0.5f);
        }

        HashSet<DropState> stale = [.. state.Drops.Where(drop => context.Catalog.Items[drop.Item] is { Stacks: true, IsAward: false } && drop.Item != "champion_standard").SkipLast(60)];
        state.Drops.RemoveAll(stale.Contains);

        foreach (string floor in state.Maps.Keys.Where(id => id.IsUnderground).ToList())
        {
            // Marked though it is gone, so that other players drop their copy of it.
            context.Touch(state.Maps[floor]);
            state.Maps.Remove(floor);
        }

        // Yesterday's passing sights go first, so that they stand in nothing's way this morning.
        wonders.Clear(context);
        Populate(context);
        bonds.Close(context);
        villagers.Plan(context);
        Wake(context, home);
        festivals.NewDay(context);
        bonds.Open(context);
        timetable.Open(context);
        Birthdays(context);
        MarketCalls(context);
        ranch.NewDay(context);
        hutch.NewDay(context);
        machines.NewDay(context, before);
        florist.NewDay(context);
        orchard.NewDay(context);
        merchant.NewDay(context);
        pets.NewDay(context);
        family.NewDay(context, home);
        sky.NewDay(context, before);
        lighthouse.NewDay(context);
        keepsakes.NewDay(context);
        pastimes.NewDay(context);
        // Last, so that the reef draws on chance after everything else.
        diving.NewDay(context);
        show.Remind(context);
        volcano.NewDay(context);
        wonders.NewDay(context, before);
        happenings.NewDay(context);
        tidePools.NewDay(context);

        foreach (MapState map in state.Maps.Values)
        {
            context.Touch(map);
        }

        context.Events.Add(new SimEvent { Kind = SimEventKind.DayStarted, Value = world.Day, Text = $"Day {world.DayOfSeason} of {world.Season}" });
    }

    /// <inheritdoc />
    public void NextPhase(ISimContext context)
    {
        GameState state = context.State;

        if (state.Phase.Following is not { } next)
        {
            return;
        }

        hideAndSeek.End(context);
        // Moving on never sets the clock back, and from before the next part begins it reaches the beginning.
        float at = MathF.Max(state.Minutes, next.Begins);
        state.Phase = next;
        state.Minutes = at;
        // Under the aether lamps everyone picks up sooner.
        int share = state.World.Works.Contains("lamps") ? 2 : 3;

        foreach (PlayerState player in state.Players.Values)
        {
            if (player.Hunger != Hunger.Starving)
            {
                player.Health = Math.Min(player.MaxHealth, player.Health + (player.MaxHealth / share));
            }

            player.Burn(phaseHunger);
        }

        state.Critters.Clear();
        state.Birds.Clear();
        Chime(context);
        family.NextPhase(context, actions.Map(context, "home"));
        merchant.NextPhase(context);
        timetable.NextPhase(context);
        context.Toast(null, next == DayPhase.Afternoon ? "The day settles into the afternoon." : state.World.Works.Contains("lamps") ? "Evening comes on, and the aether lamps wake along the roads." : "Evening comes on, and the lamps are lit.");
        context.Events.Add(new SimEvent { Kind = SimEventKind.PhaseChanged, Value = (int)next, Text = next.Label });
    }

    /// <inheritdoc />
    public Weather Roll(ISimContext context, Season season)
    {
        int roll = context.Random.Next(100);
        return season == Season.Winter
            ? (roll < 40 ? Weather.Snow : Weather.Sunny)
            : roll < 4 ? Weather.Storm : roll < 22 ? Weather.Rain : Weather.Sunny;
    }

    // A night's sleep mends the body unless the stomach is empty, and the morning's hunger comes after.
    private void Rise(ISimContext context, PlayerState player, bool rested)
    {
        if (player.Hunger != Hunger.Starving)
        {
            player.Health = player.MaxHealth;
        }

        if (!rested)
        {
            player.Burn(wakeHunger * (100 - Math.Min(80, context.Bonus(player, GearEffect.Comfort))) / 100);
        }
    }

    // A grandfather clock strikes wherever it stands as the day turns on, which the players near it hear.
    private void Chime(ISimContext context)
    {
        foreach (MapState map in context.State.Maps.Values)
        {
            foreach (int index in map.Objects.Where(pair => pair.Value is { Kind: ObjectKind.Placed, Item: "grandfather_clock" }).Select(pair => pair.Key).Take(6))
            {
                Cell at = map.CellAt(index);
                context.Sound("bell", map.Id, at.X + 0.5f, at.Y + 0.5f);
            }
        }
    }

    // Husbands and wives start the day indoors with their families, not out at their old doors.
    private void Wake(ISimContext context, MapState home)
    {
        foreach (VillagerState villager in context.State.Villagers.Values.Where(villager => villager.Schedule.FirstOrDefault()?.Place == "player_home"))
        {
            Cell stand = context.State.StandingRoom(home, villager.Id);
            villager.Map = "home";
            villager.X = stand.X + 0.5f;
            villager.Y = stand.Y + 0.6f;
            villager.Facing = Direction.Down;
        }
    }

    // Indoors every crop is in season. Outdoors one out of season only rests where it stands, and picks up when its season returns; empty beds stay tilled.
    private void Grow(ISimContext context, MapState farm, bool indoors)
    {
        WorldFacts world = context.State.World;
        Season next = (Season)(world.Day / 28 % 4);
        bool blessed = context.State.Villagers["cassius"].Arrived;
        int resting = 0;
        List<Cell> lamps = [.. farm.Objects.Where(pair => pair.Value.Item == "grow_lamp").Select(pair => farm.CellAt(pair.Key))];

        foreach ((int place, SoilState soil) in farm.Soil)
        {
            if (soil.Crop is not { } crop)
            {
                continue;
            }

            bool[] suits = [indoors || context.Catalog.Crops[crop].Seasons.Contains(world.Season), indoors || context.Catalog.Crops[crop].Seasons.Contains(next)];

            if (!suits[1])
            {
                resting++;
            }

            // Either side of the night will do, so that no watering at the turn of a season is ever wasted.
            if ((suits[0] || suits[1]) && soil.Watered)
            {
                soil.Days += (blessed && context.Random.Next(8) == 0 ? 2 : 1) + (soil.Fertilized && context.Random.Next(3) == 0 ? 1 : 0)
                    + (world.Boons.Contains("verdant") && context.Random.Next(6) == 0 ? 1 : 0) + (context.Fortune(BookEffect.Growth) ? 1 : 0)
                    + (lamps.Any(lamp => Math.Abs(farm.CellAt(place).X - lamp.X) <= 4 && Math.Abs(farm.CellAt(place).Y - lamp.Y) <= 4) && context.Random.Next(3) == 0 ? 1 : 0);
            }
        }

        if (resting > 0 && next != world.Season)
        {
            context.Toast(null, $"{resting} of your plants {(resting == 1 ? "is resting out of season. It carries on when its" : "are resting out of season. They carry on when their")} season comes round again.");
        }
    }

    private void Water(ISimContext context, MapState farm, bool open)
    {
        // The steam pump reaches every bed on the farm; those under glass are fed as ever by sprinklers.
        bool rain = open && (context.State.World.Weather is Weather.Rain or Weather.Storm || context.State.World.Works.Contains("pump"));

        foreach (SoilState soil in farm.Soil.Values)
        {
            // Mulched ground that was damp yesterday is as often as not damp still.
            soil.Watered = rain || (soil.Mulched && soil.Watered && context.Random.Next(2) == 0);
        }

        foreach ((int index, MapObject sprinkler) in farm.Objects.Where(pair => pair.Value.Item is { } kind && context.Catalog.Sprinklers.ContainsKey(kind)))
        {
            Cell at = farm.CellAt(index);
            int reach = context.Catalog.Sprinklers[sprinkler.Item!];

            for (int dy = -reach; dy <= reach; dy++)
            {
                for (int dx = -reach; dx <= reach; dx++)
                {
                    if (farm.SoilAt(new Cell(at.X + dx, at.Y + dy)) is { } soil)
                    {
                        soil.Watered = true;
                    }
                }
            }
        }

        // Each husband or wife helps with a few of the thirsty plants on the farm.
        int helpers = context.State.Players.Values.Sum(player => player.Relationships.Values.Count(bond => bond.Status == RelationshipStatus.Married));

        foreach (SoilState soil in farm.Soil.Values.Where(soil => soil.Thirsts(context.Catalog, context.State.World.Season, context.State.World.Heated)).Take(open ? helpers * 8 : 0))
        {
            soil.Watered = true;
        }
    }

    private void Birthdays(ISimContext context)
    {
        foreach (VillagerInfo info in context.Catalog.Villagers.Where(info => context.State.Villagers[info.Id].Arrived && info.BornOn(context.State.World)))
        {
            context.Announce($"It is {info.Name}'s birthday. A gift would mean a lot today.");
        }
    }

    // The first morning of a week, the open market says what it wants, and what it will want after that.
    private void MarketCalls(ISimContext context)
    {
        WorldFacts world = context.State.World;

        if ((world.Day - 1) % 7 == 0 && world.Called(context.Catalog, world.Week) is { } called && world.Called(context.Catalog, world.Week + 1) is { } coming)
        {
            context.Announce($"The market is calling for {called.Name} this week, and pays half as much again for it. Next week: {coming.Name}.");
        }
    }

    private void Wild(ISimContext context)
    {
        Season season = context.State.World.Season;
        IReadOnlyList<string> finds = context.Catalog.ForageFinds[(int)season];

        // What nobody picked goes over with its season, or it would take the room of what grows in the next.
        if (context.State.World.DayOfSeason == 1)
        {
            foreach (MapState map in context.State.Maps.Values)
            {
                foreach (int index in map.Objects.Where(pair => pair.Value.Kind == ObjectKind.Forage && pair.Value.Item != "black_pearl").Select(pair => pair.Key).ToList())
                {
                    map.Objects.Remove(index);
                }
            }
        }

        foreach (Zone zone in context.State.Zones().Where(zone => zone.Id is "settlement" or "forest" or "river" or "coast" or "marsh" or "isle" or "headland"))
        {
            Drift(context, zone, season);
        }

        foreach (Zone zone in context.State.Zones().Where(zone => zone.Id is "settlement" or "forest" or "river" or "ruins" or "coast" or "highlands" or "marsh" or "dunes" or "isle" or "frostpeak" or "headland" or "seacave" or "hollow" or "skyholm"))
        {
            MapState map = zone.Map;
            string[] gleaned = [.. context.Catalog.Gleanings.Where(gleaning => gleaning.Area == zone.Id && gleaning.Seasons.Contains(season)).Select(gleaning => gleaning.Item)];

            if (gleaned.Length > 0)
            {
                Sprout(context, zone, 2, () => new MapObject { Kind = ObjectKind.Forage, Item = gleaned[context.Random.Next(gleaned.Length)], Health = 1 }, 24);
            }

            if (zone.Id == "highlands")
            {
                string[] alpine = season == Season.Winter ? ["snow_flower", "holly"] : season == Season.Spring ? ["edelweiss", "mint_herb"] : ["edelweiss", "cloudberry", "cloudberry"];
                Sprout(context, zone, 4, () => new MapObject { Kind = ObjectKind.Forage, Item = alpine[context.Random.Next(alpine.Length)], Health = 1 }, 14);
                Sprout(context, zone, 3, () => new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 }, 70);
                Sprout(context, zone, 2, () => new MapObject { Kind = ObjectKind.Ore, Item = context.Random.Next(3) == 0 ? "ore_gold" : "ore_iron", Health = 4 }, 16);
                continue;
            }

            if (zone.Id == "headland")
            {
                string[] shore = ["samphire", "sea_thrift", "limpet", "gannet_egg"];
                Sprout(context, zone, 4, () => new MapObject { Kind = ObjectKind.Forage, Item = shore[context.Random.Next(shore.Length)], Health = 1 }, 14);
                Sprout(context, zone, 2, () => new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 }, 40);
                Sprout(context, zone, 2, () => new MapObject { Kind = ObjectKind.Ore, Item = "ore_lodestone", Health = 5 }, 10);
                Sprout(context, zone, 1, () => new MapObject { Kind = ObjectKind.DigSpot, Item = "dig_spot", Health = 1 }, 3);
                continue;
            }

            if (zone.Id == "skyholm")
            {
                string[] airy = ["skyberry", "cloud_cap", "drift_down", "skyberry"];
                Sprout(context, zone, 4, () => new MapObject { Kind = ObjectKind.Forage, Item = airy[context.Random.Next(airy.Length)], Health = 1 }, 16);
                Sprout(context, zone, 1, () => new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 }, 10);
                Sprout(context, zone, 2, () => new MapObject { Kind = ObjectKind.Ore, Item = "ore_skystone", Health = 6 }, 8);
                Sprout(context, zone, 1, () => new MapObject { Kind = ObjectKind.DigSpot, Item = "dig_spot", Health = 1 }, 2);
                continue;
            }

            if (zone.Id == "hollow")
            {
                string[] steamy = ["steam_fern", "yuzu", "steam_fern", "onsen_cress"];
                Sprout(context, zone, 4, () => new MapObject { Kind = ObjectKind.Forage, Item = steamy[context.Random.Next(steamy.Length)], Health = 1 }, 14);
                Sprout(context, zone, 2, () => new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 }, 30);
                Sprout(context, zone, 1, () => new MapObject { Kind = ObjectKind.Ore, Item = "ore_sulphur", Health = 4 }, 8);
                Sprout(context, zone, 1, () => new MapObject { Kind = ObjectKind.Ore, Item = "ore_saltcrust", Health = 4 }, 7);
                Sprout(context, zone, 1, () => new MapObject { Kind = ObjectKind.DigSpot, Item = "dig_spot", Health = 1 }, 3);
                continue;
            }

            if (zone.Id == "seacave")
            {
                Sprout(context, zone, 3, () => new MapObject { Kind = ObjectKind.Forage, Item = "limpet", Health = 1 }, 10);
                Sprout(context, zone, 2, () => new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 }, 14);
                Sprout(context, zone, 2, () => new MapObject { Kind = ObjectKind.Ore, Item = "ore_lodestone", Health = 5 }, 10);

                // A moonstone is rarer than a lodestone, so a vein of one only forms now and then.
                if (context.Random.Next(3) == 0)
                {
                    Sprout(context, zone, 1, () => new MapObject { Kind = ObjectKind.Ore, Item = "ore_moonstone", Health = 8 }, 10);
                }

                continue;
            }

            if (zone.Id == "frostpeak")
            {
                string[] cold = ["frostberry", "pine_nut", "frostberry", "pine_nut", "ice_bloom"];
                Sprout(context, zone, 4, () => new MapObject { Kind = ObjectKind.Forage, Item = cold[context.Random.Next(cold.Length)], Health = 1 }, 14);
                Sprout(context, zone, 2, () => new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 }, 55);
                Sprout(context, zone, 3, () => new MapObject { Kind = ObjectKind.Ore, Item = "ore_frost", Health = 5 }, 20);
                Sprout(context, zone, 1, () => new MapObject { Kind = ObjectKind.DigSpot, Item = "dig_spot", Health = 1 }, 3);
                continue;
            }

            if (zone.Id == "marsh")
            {
                string[] bog = season == Season.Winter ? ["bog_myrtle", "glowcap"] : season == Season.Summer ? ["cattail", "lotus", "bog_myrtle"] : ["cattail", "bog_myrtle", "wild_mushroom"];
                Sprout(context, zone, 4, () => new MapObject { Kind = ObjectKind.Forage, Item = bog[context.Random.Next(bog.Length)], Health = 1 }, 14);
                Sprout(context, zone, 3, () => new MapObject { Kind = ObjectKind.Weed, Item = context.Random.Next(2) == 0 ? "reeds" : "weed", Health = 1 }, 120);
                Sprout(context, zone, 1, () => new MapObject { Kind = ObjectKind.DigSpot, Item = "dig_spot", Health = 1 }, 3);
                continue;
            }

            if (zone.Id == "dunes")
            {
                Sprout(context, zone, 4, () => new MapObject { Kind = ObjectKind.Forage, Item = context.Random.Next(4) == 0 ? "desert_rose" : "cactus_fruit", Health = 1 }, 14);
                Sprout(context, zone, 2, () => new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 }, 50);
                Sprout(context, zone, 2, () => new MapObject { Kind = ObjectKind.Ore, Item = context.Random.Next(3) == 0 ? "ore_crystal" : "ore_gold", Health = 5 }, 14);
                Sprout(context, zone, 2, () => new MapObject { Kind = ObjectKind.DigSpot, Item = "dig_spot", Health = 1 }, 10);
                continue;
            }

            if (zone.Id == "isle")
            {
                Sprout(context, zone, 6, () => new MapObject { Kind = ObjectKind.Forage, Item = context.Random.Next(2) == 0 ? "pineapple" : "banana", Health = 1 }, 14);
                Sprout(context, zone, 3, () => new MapObject { Kind = ObjectKind.DigSpot, Item = "dig_spot", Health = 1 }, 9);

                // Now and then the tide leaves something far rarer.
                if (context.Random.Next(5) == 0 && !map.Objects.Values.Any(found => found.Item == "black_pearl"))
                {
                    Sprout(context, zone, 1, () => new MapObject { Kind = ObjectKind.Forage, Item = "black_pearl", Health = 1 }, 40);
                }

                continue;
            }

            if (zone.Id == "coast")
            {
                string[] tide = season == Season.Winter ? ["shell", "coral", "seaweed"] : ["shell", "coral", "seaweed", "coconut"];
                Sprout(context, zone, 5, () => new MapObject { Kind = ObjectKind.Forage, Item = tide[context.Random.Next(tide.Length)], Health = 1 }, 12);
                Sprout(context, zone, 1, () => new MapObject { Kind = ObjectKind.DigSpot, Item = "dig_spot", Health = 1 }, 3);
                continue;
            }

            foreach ((int index, MapObject sapling) in zone.Objects.Where(pair => pair.Value.Kind == ObjectKind.Sapling).ToList())
            {
                // One with somebody sitting on it waits for another night.
                if (++sapling.Age >= 4 && !context.Occupied(map, map.CellAt(index)))
                {
                    sapling.Kind = ObjectKind.Tree;
                    // A sown one grows true to its seed; one that came up by itself is the tree that grows wild there.
                    sapling.Item = sapling.Yield switch { 1 => "tree_oak", 2 => "tree_pine", _ => context.Catalog.Biomes.TryGetValue(zone.Id, out BiomeInfo? biome) ? biome.Tree : "tree_oak" };
                    sapling.Yield = 0;
                    sapling.Health = 6;
                }
            }

            bool wild = zone.Id != "settlement";
            Sprout(context, zone, wild ? 5 : 3, () => new MapObject { Kind = ObjectKind.Forage, Item = finds[context.Random.Next(finds.Count)], Health = 1 }, 12);

            // The first neighbors are fed from the briars, so there are always berries at hand in every season.
            if (!wild && zone.Objects.Count(pair => pair.Value is { Kind: ObjectKind.Forage, Item: "blackberry" }) < 6)
            {
                Sprout(context, zone, 2, () => new MapObject { Kind = ObjectKind.Forage, Item = "blackberry", Health = 1 }, int.MaxValue);
            }

            // Grown trees count against the room there is, or the woods would close over everything in a year.
            Sprout(context, zone, Math.Min(wild ? 4 : 1, Math.Max(0, map.Woodland(zone.Id) - map.Woods(zone.Id))), () => new MapObject { Kind = ObjectKind.Sapling, Item = "sapling", Health = 1 }, map.Woodland(zone.Id));
            Sprout(context, zone, wild ? 3 : 2, () => new MapObject { Kind = ObjectKind.Weed, Item = "weed", Health = 1 }, 200);

            if (season != Season.Winter)
            {
                Meadow(context, zone);
            }

            Sprout(context, zone, wild ? 3 : 2, () => new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 }, 100);
            Sprout(context, zone, 1, () => new MapObject { Kind = ObjectKind.DigSpot, Item = "dig_spot", Health = 1 }, 2);
        }
    }

    // A few things drift on open water each day, too far out to be had without a boat. Sea glass washes about the salt water all year.
    private void Drift(ISimContext context, Zone zone, Season season)
    {
        MapState map = zone.Map;
        IReadOnlyList<string> finds = zone.Id is "coast" or "isle" or "headland" ? [.. context.Catalog.DriftFinds[(int)season], "sea_glass"] : context.Catalog.DriftFinds[(int)season];
        int afloat = zone.Objects.Count(pair => pair.Value.Kind == ObjectKind.Forage && map.GroundAt(map.CellAt(pair.Key)) == Ground.Water);
        int wanted = Math.Min(2, 5 - afloat);

        for (int attempt = 0; attempt < 200 && wanted > 0; attempt++)
        {
            if (zone.Pick(context.Random, 2) is not { } cell)
            {
                break;
            }

            if (map.ObjectAt(cell) is null && OpenWater(map, cell))
            {
                map.Objects[map.Index(cell)] = new MapObject { Kind = ObjectKind.Forage, Item = finds[context.Random.Next(finds.Count)], Health = 1 };
                context.Touch(map, cell);
                wanted--;
            }
        }
    }

    private bool OpenWater(MapState map, Cell cell)
    {
        for (int y = cell.Y - 2; y <= cell.Y + 2; y++)
        {
            for (int x = cell.X - 2; x <= cell.X + 2; x++)
            {
                if (map.GroundAt(new Cell(x, y)) != Ground.Water)
                {
                    return false;
                }
            }
        }

        return true;
    }

    private void Sprout(ISimContext context, Zone zone, int count, Func<MapObject> make, int limit)
    {
        MapState map = zone.Map;
        ObjectKind kind = make().Kind;

        // Fallen star shards are gone before the day starts, so they take no room, and tall grass is counted by itself.
        if (zone.Objects.Count(pair => pair.Value.Kind == kind && pair.Value.Item is not ("star_shard" or "tall_grass")) >= limit)
        {
            return;
        }

        // Much of an island's ground is sea, so it takes many picks to find room for them all.
        for (int attempt = 0; attempt < count * 100 && count > 0; attempt++)
        {
            if (zone.Pick(context.Random, 2) is not { } cell)
            {
                break;
            }

            if (Fertile(context, map, cell))
            {
                MapObject made = make();

                if ((made.IsTree || made.IsWide) && !map.Fits(cell, made))
                {
                    continue;
                }

                map.Objects[map.Index(cell)] = made;
                count--;
            }
        }
    }

    // Nothing sprouts on the farm plot, the paths, the animal yards, beside anything else, at a door or on a way in.
    private bool Fertile(ISimContext context, MapState map, Cell cell)
    {
        Ground ground = map.GroundAt(cell);

        return (ground is Ground.Grass or Ground.Alpine || (ground == Ground.Sand && map.AreaAt(cell) is "coast" or "isle") || ground is Ground.Mud or Ground.Dune or Ground.Snow or Ground.Heath or Ground.Shingle || (ground == Ground.Brine && map.AreaAt(cell) == "seacave") || (ground == Ground.Tuff && !map.BesidePool(cell)))
            && map.ObjectAt(cell) is null && map.SoilAt(cell) is null && map.BuildingAt(cell) is null
            && !context.State.IsWayThrough(map, cell)
            && !context.Occupied(map, cell)
            && !map.IsReserved(cell);
    }

    // Tall grass creeps a few tiles a night from what already stands, and a patch mown down to little comes up again elsewhere.
    private void Meadow(ISimContext context, Zone zone)
    {
        MapState map = zone.Map;
        int limit = zone.Id switch { "settlement" => 60, "forest" => 80, "river" => 40, "ruins" => 30, _ => 0 };
        List<Cell> tufts = [.. zone.Objects.Where(pair => pair.Value.Item == "tall_grass").Select(pair => map.CellAt(pair.Key))];
        int count = tufts.Count;
        int spread = 0;

        for (int attempt = 0; attempt < 30 && spread < 4 && count < limit && tufts.Count > 0; attempt++)
        {
            Cell from = tufts[context.Random.Next(tufts.Count)];
            (int dx, int dy) = context.Random.Next(4) switch { 0 => (1, 0), 1 => (-1, 0), 2 => (0, 1), _ => (0, -1) };

            if (Seed(context, map, new Cell(from.X + dx, from.Y + dy)))
            {
                spread++;
                count++;
            }
        }

        for (int attempt = 0; attempt < 40 && count < limit / 2; attempt++)
        {
            if (zone.Pick(context.Random, 3) is not { } middle)
            {
                break;
            }

            for (int y = -1; y <= 1; y++)
            {
                for (int x = -1; x <= 1; x++)
                {
                    if (context.Random.Next(3) > 0 && Seed(context, map, new Cell(middle.X + x, middle.Y + y)))
                    {
                        count++;
                    }
                }
            }
        }
    }

    private bool Seed(ISimContext context, MapState map, Cell cell)
    {
        if (cell.X < 2 || cell.Y < 2 || cell.X >= map.Width - 2 || cell.Y >= map.Height - 2 || map.GroundAt(cell) != Ground.Grass || !Fertile(context, map, cell))
        {
            return false;
        }

        map.Objects[map.Index(cell)] = new MapObject { Kind = ObjectKind.Weed, Item = "tall_grass", Health = 1 };
        return true;
    }

    private void Populate(ISimContext context)
    {
        Dictionary<string, MapState> maps = context.State.Maps;
        foreach (PopulationInfo population in context.Catalog.Populations)
        {
            combat.Scatter(context, population.Kind, context.State.MapOf(population.Area)!, population.Count, population.Area);
        }

        // Skyholm is only laid out once someone has been up.
        if (maps.TryGetValue("skyholm", out MapState? sky))
        {
            combat.Scatter(context, "gustling", sky, 4);
            combat.Scatter(context, "weathercock", sky, 2);
        }

        islands.Populate(context);

        // The golem returns a week after it falls.
        if (context.State.World.Total("golem_day") == 0 || context.State.World.Day - context.State.World.Total("golem_day") >= 7)
        {
            combat.Spawn(context, "golem", context.State.MapOf("ruins")!, context.State.MapOf("ruins")!.PlaceOf("ruins", "boss"));
        }
    }
}
