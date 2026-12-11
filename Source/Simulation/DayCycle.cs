namespace Markwardt.TownSim;

/// <summary>What happens between going to bed and waking up.</summary>
internal interface IDayCycle
{
    /// <summary>Ends the day and starts the next.</summary>
    /// <param name="context">The game.</param>
    /// <param name="exhausted">Whether the players stayed up too late.</param>
    void Advance(ISimContext context, bool exhausted);

    /// <summary>Gets a likely weather for a day.</summary>
    /// <param name="context">The game.</param>
    /// <param name="season">The season.</param>
    /// <returns>The weather.</returns>
    Weather Roll(ISimContext context, Season season);
}

/// <inheritdoc />
internal sealed class DayCycle(ISettlement settlement, ICombat combat, IVillagerLife villagers, IActions actions,
    IRanch ranch, IMachines machines, IOrchard orchard, IFestivals festivals, IGiantCrops giants, IMerchant merchant, IPets pets, IFamily family, IOrders orders, IFarmhands farmhands, IExpeditions expeditions, ISky sky, ICompanions companions, ICrossBreeding crosses, IKeepsakes keepsakes, IDiving diving, IVolcano volcano, IShow show, IHutch hutch, IArena arena, IPastimes pastimes, ISupper supper, ILighthouse lighthouse) : IDayCycle
{
    /// <inheritdoc />
    public void Advance(ISimContext context, bool exhausted)
    {
        GameState state = context.State;
        WorldFacts world = state.World;
        MapState farm = state.Maps["settlement"];
        // Before the day turns, so that the pot counts against today's purse.
        arena.Close(context);
        // The tables are cleared before anyone is sent home for the night.
        supper.Close(context);
        festivals.Conclude(context);
        show.Judge(context);
        // Tomorrow's courses are laid anew.
        world.Courses.Clear();
        // Before the clock turns back, so that the day spent together is still counted.
        companions.Dismiss(context);
        MapState? glass = state.Maps.GetValueOrDefault("greenhouse");
        Grow(context, farm, false);

        if (glass is not null)
        {
            Grow(context, glass, true);
        }

        Weather before = world.Weather;
        world.Day++;
        state.Minutes = 360;
        world.Weather = world.Forecast;
        world.Forecast = Roll(context, (Season)(world.Day / 28 % 4));
        world.Festival = "";
        world.LettersToday = 0;
        world.EncountersToday = 0;
        world.AnnouncementsToday = 0;
        world.Requests.RemoveAll(request => request.LastDay < world.Day);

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

        Water(context, farm, true);

        if (glass is not null)
        {
            Water(context, glass, false);
        }

        Crows(context, farm);
        giants.Sprout(context, farm);

        if (glass is not null)
        {
            giants.Sprout(context, glass);
        }

        // After the crows, so that a new flower has a day before they can find it, and before the golems, which would
        // otherwise carry off the blooms that were to seed it.
        crosses.NewDay(context);
        // After the giants, so that a ripe patch has had its night to grow into one.
        farmhands.NewDay(context);
        Wild(context);
        settlement.CheckArrivals(context);
        settlement.Grow(context);
        orders.NewDay(context);
        expeditions.NewDay(context);
        world.StandBuyers.Clear();
        world.StandHour = 0;

        foreach (VillagerState villager in state.Villagers.Values)
        {
            villager.Map = "settlement";
            villager.Path = [];
            villager.Goal = default;
            villager.Bubble = "";
            villager.Mood = "content";

            if (villager.Arrived)
            {
                Cell door = farm.Places["door_" + villager.Id];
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

            // Only those still up when the day ran out wake tired.
            bool tired = exhausted && player.Connected && player.Activity != PlayerActivity.Sleeping;
            player.Conversation = null;
            player.Hooked = null;
            player.Activity = PlayerActivity.Idle;
            player.Moving = false;
            player.Health = player.MaxHealth;
            player.Energy = tired ? player.MaxEnergy / 2 : player.MaxEnergy;
            player.BuffUntil = 0;
            player.MellowUntil = 0;
            player.BrewUntil = 0;
            player.StrideUntil = 0;
            player.Mounted = false;
            player.AirUsed = 0;
            player.Dash = null;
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
        // A full pack leaves things lying: only the newest are kept and the dungeons are lost, but hats and the arena's standard are only given once.
        Cell doorstep = state.Maps["settlement"].Places["door_player"];

        foreach (DropState hat in state.Drops.Where(drop => !context.Catalog.Items[drop.Item].Stacks && drop.Map.IsUnderground))
        {
            (hat.Map, hat.X, hat.Y) = ("settlement", doorstep.X + 0.5f, doorstep.Y + 0.5f);
        }

        state.Drops.RemoveAll(drop => drop.Map.IsUnderground);
        HashSet<DropState> stale = [.. state.Drops.Where(drop => context.Catalog.Items[drop.Item].Stacks && drop.Item != "champion_standard").SkipLast(60)];
        state.Drops.RemoveAll(stale.Contains);

        foreach (string floor in state.Maps.Keys.Where(id => id.IsUnderground).ToList())
        {
            // Marked though it is gone, so that other players drop their copy of it.
            context.Touch(state.Maps[floor]);
            state.Maps.Remove(floor);
        }

        Populate(context);
        villagers.Plan(context);
        Wake(context, home);
        festivals.NewDay(context);
        Birthdays(context);
        ranch.NewDay(context);
        hutch.NewDay(context);
        machines.NewDay(context);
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

        foreach (MapState map in state.Maps.Values)
        {
            context.Touch(map);
        }

        context.Events.Add(new SimEvent { Kind = SimEventKind.DayStarted, Value = world.Day, Text = $"Day {world.DayOfSeason} of {world.Season}" });
    }

    /// <inheritdoc />
    public Weather Roll(ISimContext context, Season season)
    {
        int roll = context.Random.Next(100);
        return season == Season.Winter
            ? (roll < 40 ? Weather.Snow : Weather.Sunny)
            : roll < 4 ? Weather.Storm : roll < 22 ? Weather.Rain : Weather.Sunny;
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

    // Indoors every crop is in season, and empty beds stay tilled.
    private void Grow(ISimContext context, MapState farm, bool indoors)
    {
        WorldFacts world = context.State.World;
        Season next = (Season)(world.Day / 28 % 4);
        bool blessed = context.State.Villagers["cassius"].Arrived;

        foreach ((int index, SoilState soil) in farm.Soil.ToList())
        {
            if (soil.Crop is { } crop)
            {
                if (!indoors && !context.Catalog.Crops[crop].Seasons.Contains(next))
                {
                    soil.Crop = null;
                    soil.Days = 0;
                    soil.Fertilized = false;
                    soil.Mulched = false;
                    soil.Fed = false;
                }
                else if (soil.Watered)
                {
                    soil.Days += (blessed && context.Random.Next(8) == 0 ? 2 : 1) + (soil.Fertilized && context.Random.Next(3) == 0 ? 1 : 0)
                        + (world.Boons.Contains("verdant") && context.Random.Next(6) == 0 ? 1 : 0);
                }
            }
            else if (!indoors && context.Random.Next(4) == 0)
            {
                farm.Soil.Remove(index);
            }
        }
    }

    private void Water(ISimContext context, MapState farm, bool open)
    {
        bool rain = open && context.State.World.Weather is Weather.Rain or Weather.Storm;

        foreach (SoilState soil in farm.Soil.Values)
        {
            // Mulched ground that was damp yesterday is as often as not damp still.
            soil.Watered = rain || (soil.Mulched && soil.Watered && context.Random.Next(2) == 0);
        }

        foreach ((int index, MapObject sprinkler) in farm.Objects.Where(pair => pair.Value.Item is "sprinkler" or "great_sprinkler"))
        {
            Cell at = farm.CellAt(index);
            int reach = sprinkler.Item == "great_sprinkler" ? 2 : 1;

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

        foreach (SoilState soil in farm.Soil.Values.Where(soil => soil.Crop is not null && !soil.Watered).Take(open ? helpers * 8 : 0))
        {
            soil.Watered = true;
        }
    }

    // Crows find a big enough field; anything within four tiles of a scarecrow is safe from them.
    private void Crows(ISimContext context, MapState farm)
    {
        List<Cell> guards = [.. farm.Objects.Where(pair => pair.Value.Item == "scarecrow").Select(pair => farm.CellAt(pair.Key))];
        List<SoilState> exposed = [.. farm.Soil
            .Where(pair => pair.Value.Crop is not null && !guards.Any(guard => Math.Abs(guard.X - farm.CellAt(pair.Key).X) <= 4 && Math.Abs(guard.Y - farm.CellAt(pair.Key).Y) <= 4))
            .Select(pair => pair.Value)];

        // A cat about the place sees the crows off.
        if (exposed.Count < 12 || context.State.Pets.Any(pet => pet.Kind == "cat" && pet.Affection >= 30) || context.Random.Next(4) != 0)
        {
            return;
        }

        SoilState eaten = exposed[context.Random.Next(exposed.Count)];
        context.Toast(null, $"Crows ate a {context.Catalog.Items[eaten.Crop!].Name.ToLowerInvariant()} plant in the night. A scarecrow would keep them off.");
        eaten.Crop = null;
        eaten.Days = 0;
        eaten.Harvested = false;
        eaten.Fertilized = false;
        eaten.Mulched = false;
        eaten.Fed = false;
    }

    private void Birthdays(ISimContext context)
    {
        foreach (VillagerInfo info in context.Catalog.Villagers.Where(info => context.State.Villagers[info.Id].Arrived && info.BornOn(context.State.World)))
        {
            context.Announce($"It is {info.Name}'s birthday. A gift would mean a lot today.");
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

        foreach (MapState map in context.State.Maps.Values.Where(map => map.Id is "settlement" or "forest" or "river" or "ruins" or "coast" or "highlands" or "marsh" or "dunes" or "isle" or "frostpeak" or "headland" or "seacave" or "hollow"))
        {
            if (map.Id == "highlands")
            {
                string[] alpine = season == Season.Winter ? ["snow_flower", "holly"] : season == Season.Spring ? ["edelweiss", "mint_herb"] : ["edelweiss", "cloudberry", "cloudberry"];
                Sprout(context, map, 4, () => new MapObject { Kind = ObjectKind.Forage, Item = alpine[context.Random.Next(alpine.Length)], Health = 1 }, 14);
                Sprout(context, map, 3, () => new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 }, 70);
                Sprout(context, map, 2, () => new MapObject { Kind = ObjectKind.Ore, Item = context.Random.Next(3) == 0 ? "ore_gold" : "ore_iron", Health = 4 }, 16);
                continue;
            }

            if (map.Id == "headland")
            {
                string[] shore = ["samphire", "sea_thrift", "limpet", "gannet_egg"];
                Sprout(context, map, 4, () => new MapObject { Kind = ObjectKind.Forage, Item = shore[context.Random.Next(shore.Length)], Health = 1 }, 14);
                Sprout(context, map, 2, () => new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 }, 40);
                Sprout(context, map, 2, () => new MapObject { Kind = ObjectKind.Ore, Item = "ore_lodestone", Health = 5 }, 10);
                Sprout(context, map, 1, () => new MapObject { Kind = ObjectKind.DigSpot, Item = "dig_spot", Health = 1 }, 3);
                continue;
            }

            if (map.Id == "hollow")
            {
                string[] steamy = ["steam_fern", "yuzu", "steam_fern", "onsen_cress"];
                Sprout(context, map, 4, () => new MapObject { Kind = ObjectKind.Forage, Item = steamy[context.Random.Next(steamy.Length)], Health = 1 }, 14);
                Sprout(context, map, 2, () => new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 }, 30);
                Sprout(context, map, 1, () => new MapObject { Kind = ObjectKind.Ore, Item = "ore_sulphur", Health = 4 }, 8);
                Sprout(context, map, 1, () => new MapObject { Kind = ObjectKind.Ore, Item = "ore_saltcrust", Health = 4 }, 7);
                Sprout(context, map, 1, () => new MapObject { Kind = ObjectKind.DigSpot, Item = "dig_spot", Health = 1 }, 3);
                continue;
            }

            if (map.Id == "seacave")
            {
                Sprout(context, map, 3, () => new MapObject { Kind = ObjectKind.Forage, Item = "limpet", Health = 1 }, 10);
                Sprout(context, map, 2, () => new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 }, 14);
                Sprout(context, map, 2, () => new MapObject { Kind = ObjectKind.Ore, Item = "ore_lodestone", Health = 5 }, 10);

                // A moonstone is rarer than a lodestone, so a vein of one only forms now and then.
                if (context.Random.Next(3) == 0)
                {
                    Sprout(context, map, 1, () => new MapObject { Kind = ObjectKind.Ore, Item = "ore_moonstone", Health = 8 }, 10);
                }

                continue;
            }

            if (map.Id == "frostpeak")
            {
                string[] cold = ["frostberry", "pine_nut", "frostberry", "pine_nut", "ice_bloom"];
                Sprout(context, map, 4, () => new MapObject { Kind = ObjectKind.Forage, Item = cold[context.Random.Next(cold.Length)], Health = 1 }, 14);
                Sprout(context, map, 2, () => new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 }, 55);
                Sprout(context, map, 3, () => new MapObject { Kind = ObjectKind.Ore, Item = "ore_frost", Health = 5 }, 20);
                Sprout(context, map, 1, () => new MapObject { Kind = ObjectKind.DigSpot, Item = "dig_spot", Health = 1 }, 3);
                continue;
            }

            if (map.Id == "marsh")
            {
                string[] bog = season == Season.Winter ? ["bog_myrtle", "glowcap"] : season == Season.Summer ? ["cattail", "lotus", "bog_myrtle"] : ["cattail", "bog_myrtle", "wild_mushroom"];
                Sprout(context, map, 4, () => new MapObject { Kind = ObjectKind.Forage, Item = bog[context.Random.Next(bog.Length)], Health = 1 }, 14);
                Sprout(context, map, 3, () => new MapObject { Kind = ObjectKind.Weed, Item = context.Random.Next(2) == 0 ? "reeds" : "weed", Health = 1 }, 120);
                Sprout(context, map, 1, () => new MapObject { Kind = ObjectKind.DigSpot, Item = "dig_spot", Health = 1 }, 3);
                continue;
            }

            if (map.Id == "dunes")
            {
                Sprout(context, map, 4, () => new MapObject { Kind = ObjectKind.Forage, Item = context.Random.Next(4) == 0 ? "desert_rose" : "cactus_fruit", Health = 1 }, 14);
                Sprout(context, map, 2, () => new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 }, 50);
                Sprout(context, map, 2, () => new MapObject { Kind = ObjectKind.Ore, Item = context.Random.Next(3) == 0 ? "ore_crystal" : "ore_gold", Health = 5 }, 14);
                Sprout(context, map, 2, () => new MapObject { Kind = ObjectKind.DigSpot, Item = "dig_spot", Health = 1 }, 10);
                continue;
            }

            if (map.Id == "isle")
            {
                Sprout(context, map, 6, () => new MapObject { Kind = ObjectKind.Forage, Item = context.Random.Next(2) == 0 ? "pineapple" : "banana", Health = 1 }, 14);
                Sprout(context, map, 3, () => new MapObject { Kind = ObjectKind.DigSpot, Item = "dig_spot", Health = 1 }, 9);

                // Now and then the tide leaves something far rarer.
                if (context.Random.Next(5) == 0 && !map.Objects.Values.Any(found => found.Item == "black_pearl"))
                {
                    Sprout(context, map, 1, () => new MapObject { Kind = ObjectKind.Forage, Item = "black_pearl", Health = 1 }, 40);
                }

                continue;
            }

            if (map.Id == "coast")
            {
                string[] tide = season == Season.Winter ? ["shell", "coral", "seaweed"] : ["shell", "coral", "seaweed", "coconut"];
                Sprout(context, map, 5, () => new MapObject { Kind = ObjectKind.Forage, Item = tide[context.Random.Next(tide.Length)], Health = 1 }, 12);
                Sprout(context, map, 1, () => new MapObject { Kind = ObjectKind.DigSpot, Item = "dig_spot", Health = 1 }, 3);
                continue;
            }

            foreach ((int _, MapObject sapling) in map.Objects.Where(pair => pair.Value.Kind == ObjectKind.Sapling).ToList())
            {
                if (++sapling.Age >= 4)
                {
                    sapling.Kind = ObjectKind.Tree;
                    // A sown one grows true to its seed; one that came up by itself may be either.
                    sapling.Item = sapling.Yield == 2 || (sapling.Yield == 0 && context.Random.Next(3) == 0) ? "tree_pine" : "tree_oak";
                    sapling.Yield = 0;
                    sapling.Health = 6;
                }
            }

            bool wild = map.Id != "settlement";
            Sprout(context, map, wild ? 5 : 3, () => new MapObject { Kind = ObjectKind.Forage, Item = finds[context.Random.Next(finds.Count)], Health = 1 }, 12);
            // Grown trees count against the room there is, or the woods would close over everything in a year.
            Sprout(context, map, Math.Min(wild ? 4 : 1, Math.Max(0, map.Woodland - map.Woods)), () => new MapObject { Kind = ObjectKind.Sapling, Item = "sapling", Health = 1 }, map.Woodland);
            Sprout(context, map, wild ? 3 : 2, () => new MapObject { Kind = ObjectKind.Weed, Item = "weed", Health = 1 }, 200);
            Sprout(context, map, wild ? 3 : 2, () => new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 }, 100);
            Sprout(context, map, 1, () => new MapObject { Kind = ObjectKind.DigSpot, Item = "dig_spot", Health = 1 }, 2);
        }
    }

    private void Sprout(ISimContext context, MapState map, int count, Func<MapObject> make, int limit)
    {
        ObjectKind kind = make().Kind;

        // Fallen star shards are gone before the day starts, so they take no room.
        if (map.Objects.Values.Count(found => found.Kind == kind && found.Item != "star_shard") >= limit)
        {
            return;
        }

        for (int attempt = 0; attempt < count * 30 && count > 0; attempt++)
        {
            Cell cell = new(context.Random.Next(2, map.Width - 2), context.Random.Next(2, map.Height - 2));

            // Nothing sprouts on the farm plot, the paths, the animal yards, beside anything else, at a door or on a way in.
            Ground ground = map.GroundAt(cell);

            if ((ground is Ground.Grass or Ground.Alpine || (ground == Ground.Sand && map.Id is "coast" or "isle") || ground is Ground.Mud or Ground.Dune or Ground.Snow or Ground.Heath or Ground.Shingle || (ground == Ground.Brine && map.Id == "seacave") || (ground == Ground.Tuff && !map.BesidePool(cell))) && map.ObjectAt(cell) is null && map.SoilAt(cell) is null && map.BuildingAt(cell) is null
                && !context.State.IsWayThrough(map, cell)
                && !(map.Id == "settlement" && ((cell.X is >= 7 and <= 38 && cell.Y is >= 13 and <= 43) || (cell.X is >= 49 and <= 62 && cell.Y is >= 38 and <= 46)
                    || (cell.X is >= 1 and <= 8 && cell.Y is >= 28 and <= 33) || (cell.X is >= 1 and <= 8 && cell.Y is >= 35 and <= 40) || (cell.X is >= 33 and <= 40 && cell.Y is >= 31 and <= 39))))
            {
                map.Objects[map.Index(cell)] = make();
                count--;
            }
        }
    }

    private void Populate(ISimContext context)
    {
        Dictionary<string, MapState> maps = context.State.Maps;
        combat.Scatter(context, "slime", maps["forest"], 6);
        combat.Scatter(context, "boar", maps["forest"], 3);
        combat.Scatter(context, "sporeling", maps["forest"], 2);
        combat.Scatter(context, "slime", maps["river"], 3);
        combat.Scatter(context, "crab", maps["coast"], 5);
        combat.Scatter(context, "ghost", maps["ruins"], 2);
        combat.Scatter(context, "wisp", maps["ruins"], 6);
        combat.Scatter(context, "skeleton", maps["ruins"], 3);
        combat.Scatter(context, "ram", maps["highlands"], 5);
        combat.Scatter(context, "hawk", maps["highlands"], 4);
        combat.Scatter(context, "toad", maps["marsh"], 5);
        combat.Scatter(context, "mosquito", maps["marsh"], 4);
        combat.Scatter(context, "scorpion", maps["dunes"], 5);
        combat.Scatter(context, "serpent", maps["dunes"], 4);
        combat.Scatter(context, "monkey", maps["isle"], 6);
        combat.Scatter(context, "frost_wolf", maps["frostpeak"], 5);
        combat.Scatter(context, "yeti", maps["frostpeak"], 3);
        combat.Scatter(context, "petrel", maps["headland"], 4);
        combat.Scatter(context, "drowned", maps["headland"], 2);
        combat.Scatter(context, "drowned", maps["seacave"], 3);
        combat.Scatter(context, "wrackling", maps["seacave"], 4);
        combat.Scatter(context, "vapor_wisp", maps["hollow"], 4);
        combat.Scatter(context, "tuskhog", maps["hollow"], 2);

        // The golem returns a week after it falls.
        if (context.State.World.Total("golem_day") == 0 || context.State.World.Day - context.State.World.Total("golem_day") >= 7)
        {
            combat.Spawn(context, "golem", maps["ruins"], maps["ruins"].Places["boss"]);
        }
    }
}
