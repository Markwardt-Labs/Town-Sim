namespace Markwardt.TownSim;

/// <summary>Describes a game to the AI.</summary>
internal interface IWorldDigest
{
    /// <summary>Describes the whole settlement.</summary>
    /// <param name="context">The game.</param>
    /// <returns>The description as JSON.</returns>
    string World(ISimContext context);

    /// <summary>Describes what a villager knows as a talk goes on.</summary>
    /// <param name="context">The game.</param>
    /// <param name="request">The talk.</param>
    /// <returns>The description, with the instruction to answer.</returns>
    object Talk(ISimContext context, TalkRequest request);
}

/// <inheritdoc />
internal sealed class WorldDigest(ISettlement settlement, IErrands errands, IWards wards, IBonds bonds, ITimetable timetable) : IWorldDigest
{
    // The first steps still ahead of the players, for the director to nudge along, and what the board lists.
    private IReadOnlyList<string> Goals(ISimContext context)
    {
        WorldFacts world = context.State.World;
        List<string> goals = [];

        if (world.Mission < context.Catalog.Missions.Count)
        {
            MissionInfo mission = context.Catalog.Missions[world.Mission];
            goals.Add($"{mission.Title} ({Math.Min(settlement.Progress(context, mission), mission.Target)}/{mission.Target})");
        }

        goals.AddRange(world.Recruits.Select(id => $"{context.Catalog.Villager(id)!.Name} moves in tomorrow."));
        return goals;
    }

    /// <inheritdoc />
    public string World(ISimContext context)
    {
        GameState state = context.State;
        WorldFacts world = state.World;
        return JsonSerializer.Serialize(new
        {
            settlement = world.Name,
            tier = world.Tier,
            day = world.DayOfSeason,
            season = world.Season.ToString(),
            year = world.Year,
            phase = state.Phase.Label,
            time = state.Time,
            weather = world.Weather.ToString(),
            tomorrow = world.Forecast.ToString(),
            sky = world.Sky.ToString(),
            skyTomorrow = world.SkyTomorrow.ToString(),
            moon = world.Moon.ToString(),
            money = world.Money,
            festivalToday = world.Festival,
            // The crop the open market pays half as much again for this week.
            marketCallsFor = world.Called(context.Catalog, world.Week)?.Name,
            anglersCup = Cup(context),
            lostKeepsake = world.LostBy is { } loser ? new { villager = loser, found = world.LostFound } : null,
            birthdaysToday = context.Catalog.Villagers.Where(info => state.Villagers[info.Id].Arrived && info.BornOn(world)).Select(info => info.Name),
            players = context.Active.Select(player => new
            {
                name = player.Name,
                where = player.Map,
                health = player.Health,
                songs = context.Catalog.Songs.Where(song => context.State.World.Songs.Contains(song.Id)).Select(song => song.Name),
                bonds = player.Relationships.Where(pair => state.Villagers[pair.Key].Arrived).ToDictionary(pair => pair.Key, pair => context.Catalog.Bonds[pair.Value.Level].Name),
            }),
            // Everyone who lives here or ever will, so that nobody is invented or given the wrong trade.
            cast = context.Catalog.Villagers.Select(info => new { id = info.Id, name = info.Name, role = info.Role, livesHere = state.Villagers[info.Id].Arrived }),
            residents = state.Villagers.Values.Where(villager => villager.Arrived).Select(villager => new
            {
                id = villager.Id,
                role = context.Catalog.Villager(villager.Id)!.Role,
                mood = villager.Mood,
                cravingToday = settlement.Craving(context, villager.Id) is { } craving ? context.Catalog.Items[craving].Name : null,
                now = villager.Following is null ? Stop(context, villager) : $"out for the day with {state.Players.GetValueOrDefault(villager.Following)?.Name}",
                later = Ahead(context, villager),
                daysHere = world.Day - villager.ArrivalDay,
                outWith = villager.Following is null ? null : state.Players.GetValueOrDefault(villager.Following)?.Name,
                partner = villager.Partner,
                memories = villager.Memories.TakeLast(3),
            }),
            canArriveToday = world.Recruits,
            // What the residents are to one another: warmth runs from -100 (bitter) to 100 (inseparable), and moves with the days they spend together, what happens between them and what the players do.
            ties = state.Folk.Ties.Where(tie => context.Lives(tie.A) && context.Lives(tie.B)).Select(tie => new { a = tie.A, b = tie.B, kind = tie.Kind.ToString(), warmth = tie.Strength }),
            rumorsGoingRound = state.Folk.Rumors.Where(rumor => !rumor.Cleared).Select(rumor => new { id = rumor.Id, title = context.Catalog.Folk.Gossip.First(known => known.Id == rumor.Id).Title, knownBy = rumor.Knowers.Keys }),
            rumorsYouMayStart = bonds.Pool(context),
            quarrelsOpen = state.Folk.Disputes.Where(dispute => !dispute.Settled).Select(dispute => context.Catalog.Folk.Disputes.First(known => known.Id == dispute.Id)).Select(quarrel => new { quarrel.A, quarrel.B, over = quarrel.Title }),
            occasionsToday = timetable.Notices(context),
            shopsShutNow = state.Villagers.Values.Where(villager => villager.Arrived && villager.Closed).Select(villager => villager.Id),
            goals = Goals(context),
            hungryNeighbors = state.Villagers.Values.Where(villager => villager.Arrived && villager.Neglect > 0).Select(villager => new { id = villager.Id, daysWithoutMeal = villager.Neglect, unhappy = villager.Unhappy }),
            farmAnimals = state.Animals.Select(animal => new { kind = animal.Kind, name = animal.Name, fed = animal.Fed }),
            hutchSlimes = state.Slimes.Select(slime => new { kind = Kind(context, slime), fed = slime.Fed }),
            pets = state.Pets.Select(pet => new { kind = context.Catalog.Pets.FirstOrDefault(info => info.Kind == pet.Kind)?.Species ?? pet.Kind, name = pet.Name, with = pet.Follows is null ? null : state.Players.GetValueOrDefault(pet.Follows)?.Name }),
            projectsBuilt = world.Projects,
            brewsDiscovered = context.Catalog.Brews.Where(brew => world.Brews.Contains(brew.Id)).Select(brew => context.Catalog.Items[brew.Id].Name),
            shrineBlessings = context.Catalog.Offerings.Where(offering => world.Boons.Contains(offering.Id)).Select(offering => offering.Boon),
            children = world.Children.Select(child => new { name = child.Name, parents = new[] { state.Players.GetValueOrDefault(child.Player)?.Name, context.Catalog.Villager(child.Villager)?.Name }, daysOld = world.Day - child.Born, helpsAround = child.IsHelper(world.Day) }),
            areasOpen = world.Cleared.Select(id => context.Catalog.Obstacles.First(obstacle => obstacle.Id == id).Area).Where(area => !area.IsUnderground && context.Catalog.Islands.All(island => island.Id != area)).Concat(state.CanDive ? ["reef"] : []).Concat(world.Works.Contains("airship") ? ["skyholm"] : []),
            // The players cook and carry for it; nothing but they can open it.
            tavernSupper = world.Projects.Contains("tavern")
                ? new
                {
                    renown = context.Catalog.SupperRanks.Last(rank => world.Total("supper_renown") >= rank.Renown).Name,
                    dinersFed = world.Total("supper_served"),
                    onNow = state.Supper.Running,
                    servedToday = state.Supper.Day == world.Day,
                    board = state.Supper.MenuDay == world.Day ? state.Supper.Menu.Select(dish => context.Catalog.Items[dish].Name) : [],
                }
                : null,
            // The tailor's weekly sewing circle, which only the players fill.
            sewingCircle = world.Commission is { } circle ? new { dye = context.Catalog.Dyes.FirstOrDefault(dye => dye.Id == circle.Dye)?.Name, circle.Count, given = circle.Given } : null,
            dyesMade = context.Catalog.Dyes.Where(dye => world.Dyes.Contains(dye.Id)).Select(dye => dye.Name),
            // Sable's pit in the forest, which only the players set going.
            arenaBestWave = world.Total("arena_best"),
            arenaBoutOn = state.Arena.Running,
            // The Valley Show judges the pedestals by itself every seventh night, and the lost books turn up on their own as the players work.
            valleyShowToday = world.IsShowDay,
            lostBooks = new { found = context.Catalog.Books.Where(book => world.Books.Contains(book.Id)).Select(book => book.Title), stillLost = context.Catalog.Books.Count(book => !world.Books.Contains(book.Id)) },
            birdsWatched = new { kinds = world.Total("bird_kinds"), of = context.Catalog.Birds.Count },
            snowAndSandPlay = new { snowmen = world.Total("snowmen"), sandcastles = world.Total("castles") },
            // The beacon on Gannet Head, which only the players light.
            beacon = new { litTonight = world.BeaconLit, fishingGuidedToday = world.Guided, nightsLit = world.Total("beacons") },
            // The hot pools of the steaming hollow, which only the players soak in: the glow is once a day each and winter makes it last longer.
            steamingHollow = new { longSoaksToday = state.Players.Values.Count(player => player.Soaked == world.Day), glowingNow = state.Players.Values.Count(player => player.Connected && player.Mellow(state.Minutes)), longSoaksEver = world.Total("soaks"), fishLanded = world.Total("hollow_fish"), glowLasts = world.Season == Season.Winter ? "the rest of the day" : "the rest of this part of the day and the next" },
            // Lantern Night is held on the 19th of summer, and its lanterns, fireworks and kites are only for the players to enjoy.
            lanternNight = new { tonight = world.Holiday == "Lantern Night", showHeld = world.Holiday == "Lantern Night" && world.FestivalOpened, firesLaunchedTonight = world.Launches.Count, lanternsFloated = world.Total("lanterns"), showsHeld = world.Total("firework_shows") },
            wind = new { today = world.Wind.ToString(), tomorrow = world.WindTomorrow.ToString(), kitesFlown = world.Total("kites") },
            // The ruins of the Aurel and what has been made of them, which only the players do.
            undervault = new
            {
                opened = world.Cleared.Contains("vaultdoor"),
                deepestFloor = world.Total("vault_depth"),
                machinesSketched = context.Catalog.Studies.Where(study => world.Studies.Contains(study.Id)).Select(study => study.Name),
                greatWorksBuilt = context.Catalog.Works.Where(work => world.Works.Contains(work.Id)).Select(work => work.Name),
                beingBuilt = context.Catalog.Works.FirstOrDefault(work => work.Id == world.Underway)?.Name ?? context.Catalog.Vehicle(world.Underway)?.Name,
                steamVehicles = context.Catalog.Vehicles.Where(vehicle => world.Vehicles.Contains(vehicle.Id)).Select(vehicle => vehicle.Name),
            },
            // Dungeon floors only exist once someone has been down to them that day.
            floorsToday = state.Maps.Keys.Where(id => id.IsUnderground).Order(StringComparer.Ordinal),
            recentEvents = world.Journal.TakeLast(10),
        });
    }

    /// <inheritdoc />
    public object Talk(ISimContext context, TalkRequest request)
    {
        GameState state = context.State;
        VillagerState villager = state.Villagers[request.Villager];
        VillagerInfo info = context.Catalog.Villager(request.Villager)!;
        PlayerState player = state.Players[request.Player];
        Relationship bond = player.Relationship(request.Villager);
        string? gift = request.Gift is null ? null : context.Catalog.Items[request.Gift].Name;
        string task = gift is not null
            ? $"{player.Name} just gave you {gift.WithArticle}. React to the gift."
            : request.Said.Length > 0
                ? $"{player.Name} says to you: \"{request.Said}\". Answer them."
                : $"{player.Name} walks up to you. Greet them or bring something up.";

        // The request is sent from another thread, so it is read out of the game in full while still on the game's.
        return JsonSerializer.SerializeToElement(new
        {
            Task = task + " Reply in character as JSON.",
            YouFeelAbout = gift is null ? null : context.Catalog.Paintings.TryGetValue(request.Gift!, out PaintingInfo? painting) ? painting.View.Admirers.Contains(info.Id) ? "you love it, a picture of a place dear to you" : "you like it, a picture painted by hand" : info.Loved.Contains(request.Gift!) ? "you love it" : info.Welcomes(request.Gift!) ? "you like it" : info.Disliked.Contains(request.Gift!) ? "you dislike it" : "you appreciate it",
            Day = $"day {state.World.DayOfSeason} of {state.World.Season}, the {state.Phase.Label.ToLowerInvariant()} ({state.Time}), {state.World.Weather}",
            Festival = state.World.Festival,
            AnglersCup = Cup(context),
            YouHaveLost = state.World.LostBy == request.Villager ? "your " + context.Catalog.Keepsakes.First(keepsake => keepsake.Villager == request.Villager).Name : null,
            SkyToday = state.World.Sky.Omen,
            // Only the keeper knows whether the lamp is lit.
            Beacon = request.Villager == "halvard" ? (state.World.BeaconLit ? "lit for tonight" : "not lit yet tonight") : null,
            // Only the innkeeper knows how the supper stands, the tailor what the sewing circle asks and the warden how the pit has gone.
            Supper = request.Villager == "juniper" && state.World.Projects.Contains("tavern") ? SupperNote(context) : null,
            SewingCircle = request.Villager == "teasel" && state.World.Commission is { } circle ? $"The sewing circle wants {circle.Count} {context.Catalog.Dyes.FirstOrDefault(dye => dye.Id == circle.Dye)?.Name ?? circle.Dye} dye, {circle.Given} brought so far." : null,
            Arena = request.Villager == "sable" ? $"The pit's best wave so far is {state.World.Total("arena_best")}.{(state.Arena.Running ? " A bout is on now." : "")}" : null,
            // Only the bathhouse keeper knows how this farmer has taken to the water.
            Bathhouse = request.Villager == "yarrow" ? $"{player.Name} {(player.Soaked == state.World.Day ? "has had a long soak today and is glowing from it" : "has not had a long soak today")}." : null,
            // Only the astronomer reads ahead.
            SkyTomorrow = request.Villager == "ione" ? state.World.SkyTomorrow.Omen : null,
            // Only who teaches songs knows which ones this farmer has.
            SongsYouHaveTaughtThem = context.Catalog.Songs.Any(song => song.Teacher == request.Villager) ? context.Catalog.Songs.Where(song => context.State.World.Songs.Contains(song.Id)).Select(song => song.Name) : null,
            SongsStillToTeach = context.Catalog.Songs.Where(song => song.Teacher == request.Villager && !context.State.World.Songs.Contains(song.Id)).Select(song => $"{song.Name} once they know the player as a {context.Catalog.Bonds[(song.Hearts + 1) / 2].Name.ToLowerInvariant()}"),
            // Only who knows brewing is told the mixes still unfound, and only as riddles, so none is given away.
            RiddlesYouMayDrop = context.Catalog.Brews.Any(brew => brew.Teacher == request.Villager) ? context.Catalog.Brews.Where(brew => brew.Teacher == request.Villager && !state.World.Brews.Contains(brew.Id)).Select(brew => brew.Riddle) : null,
            FarmAnimals = state.Animals.Select(animal => $"{animal.Name} the {animal.Kind}").Concat(state.Pets.Select(pet => $"{pet.Name} the {context.Catalog.Pets.First(known => known.Kind == pet.Kind).Species}")).Concat(state.Slimes.Select(slime => Kind(context, slime).WithArticle)),
            YourMood = villager.Mood,
            YourShopIsShut = villager.Closed ? context.Catalog.Closing(request.Villager) : null,
            WhatYouAreToTheOthers = state.Folk.Ties.Where(tie => tie.Other(request.Villager).Length > 0 && context.Lives(tie.Other(request.Villager))).Select(tie => $"{context.Catalog.Folk.Kinds[tie.Kind].ToLowerInvariant()} {context.Catalog.Villager(tie.Other(request.Villager))!.Name} (warmth {tie.Strength})"),
            RumorsYouKnow = state.Folk.Rumors.Where(rumor => !rumor.Cleared && rumor.Knowers.ContainsKey(request.Villager)).Select(rumor => context.Catalog.Folk.Gossip.First(known => known.Id == rumor.Id).Variants[Math.Clamp(rumor.Knowers[request.Villager], 0, context.Catalog.Folk.Gossip.First(known => known.Id == rumor.Id).Variants.Count - 1)]),
            YourActivity = villager.Following is null ? Told(context, villager.Doing(state.Minutes)) : $"out for the day with {state.Players.GetValueOrDefault(villager.Following)?.Name}",
            YourDayAhead = Ahead(context, villager),
            Friendship = $"knows {player.Name} as a {context.Catalog.Bonds[bond.Level].Name.ToLowerInvariant()}, {(bond.Status == RelationshipStatus.None ? "not courting" : bond.Status.ToString().ToLowerInvariant())}",
            Partner = villager.Partner is null ? null : state.Players.GetValueOrDefault(villager.Partner)?.Name,
            Neighbors = state.Villagers.Values.Where(other => other.Arrived && other.Id != villager.Id).Select(other => context.Catalog.Villager(other.Id)!.Name + " the " + context.Catalog.Villager(other.Id)!.Role),
            Settlement = $"{state.World.Name}, size {state.World.Tier} of 4",
            YourMemories = villager.Memories,
            RecentNews = state.World.Journal.TakeLast(5),
            Needs = Goals(context),
            // A favor only a good friend is asked; the game shows its own button for handing it over.
            YourErrandForThem = errands.Open(context.Catalog, player, request.Villager)?.Ask,
            // How the farmer's stomach and meal effects stand, which a neighbor may remark on, and a dish asked of a friend, which the game takes when it is held out.
            HowTheyLook = Stomach(context, player),
            YourDishRequestForThem = errands.Request(context.Catalog, player, request.Villager)?.Ask,
        });
    }

    private string? Stomach(ISimContext context, PlayerState player)
    {
        List<string> notes = [];

        if (player.Hunger != Hunger.Fed)
        {
            notes.Add(player.Hunger == Hunger.Starving ? "starving, with nothing in their stomach" : "hungry");
        }

        notes.AddRange(Enum.GetValues<BuffKind>().Where(kind => kind != BuffKind.None && player.Potency(kind) > 0).Select(kind => $"{kind.ToString().ToLowerInvariant()} {player.Potency(kind)} of 3 for the day"));

        if (player.Meal.Length > 0 && context.Catalog.Items.TryGetValue(player.Meal, out ItemInfo? meal))
        {
            notes.Add($"day's meal is {meal.Name.ToLowerInvariant()} (a meal replaces the day's effects)");
        }

        if (wards.Needs(player.Map) is { Count: > 0 } needs)
        {
            notes.Add($"{player.Map} asks for {string.Join(", ", needs.Select(need => $"{need.Kind.ToString().ToLowerInvariant()} {need.Potency}"))}");
        }

        if (player.Ring is "ember_ring" or "frost_ring" or "abyss_ring")
        {
            notes.Add($"wearing the {context.Catalog.Items[player.Ring].Name.ToLowerInvariant()}");
        }

        return notes.Count == 0 ? null : string.Join(", ", notes);
    }

    private string? Stop(ISimContext context, VillagerState villager)
        => villager.Doing(context.State.Minutes) is { } stop ? $"{Told(context, stop)} ({stop.Place})" : null;

    // What they are doing, with whoever they are doing it with.
    private string? Told(ISimContext context, ScheduleEntry? entry)
        => entry is null ? null : entry.Companions.Count == 0 ? entry.Activity : $"{entry.Activity}, with {string.Join(" and ", entry.Companions.Select(id => context.Catalog.Villager(id)?.Name ?? id))}";

    // What they will do for the rest of the day, for planning around.
    private IEnumerable<string> Ahead(ISimContext context, VillagerState villager)
        => villager.Schedule.Where(entry => entry.Start > context.State.Minutes).Take(5).Select(entry => $"{DayPhase.Format(entry.Start)}: {Told(context, entry)} ({entry.Place})");

    private string SupperNote(ISimContext context)
    {
        GameState state = context.State;
        SupperState supper = state.Supper;
        string rank = context.Catalog.SupperRanks.Last(known => state.World.Total("supper_renown") >= known.Renown).Name;
        string board = supper.MenuDay == state.World.Day && supper.Menu.Count > 0 ? string.Join(", ", supper.Menu.Select(dish => context.Catalog.Items[dish].Name)) : "not yet chalked up";
        return $"The tavern is known as the {rank}. {(supper.Running ? "Supper is on now." : supper.Day == state.World.Day ? "Tonight's supper is done." : "Supper has not been served today.")} Today's board: {board}.";
    }

    private string Kind(ISimContext context, SlimeState slime)
        => context.Catalog.Slimes.First(known => known.Id == slime.Colour).Name.ToLowerInvariant();

    // The season's fishing contest, on the day and the day before, in words.
    private string? Cup(ISimContext context)
    {
        GameState state = context.State;
        WorldFacts world = state.World;

        if (world.CupDay == world.Day)
        {
            (string id, bool villager, int points) = state.CupStandings()[0];
            string first = villager ? context.Catalog.Villager(id)!.Name : state.Players[id].Name;
            return world.CupJudged ? $"The Anglers' Cup was judged today: {first} won with {points} points." : $"The Anglers' Cup is being fished today, judged when the day ends. {first} leads with {points} points.";
        }

        return new WorldFacts { Day = world.Day + 1 }.IsCupDay && context.Catalog.Anglers.Any(angler => state.Villagers[angler.Villager].Arrived)
            ? "The Anglers' Cup, a day of competitive fishing, is tomorrow."
            : null;
    }
}
