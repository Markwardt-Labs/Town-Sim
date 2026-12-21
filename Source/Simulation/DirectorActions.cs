namespace Markwardt.TownSim;

/// <summary>
/// Everything the storyteller, AI or not, may change in the world. Each action checks and limits what it is given
/// and answers with what happened, so a poor choice by the AI can never break a game.
/// </summary>
internal interface IDirectorActions
{
    /// <summary>Sets where a villager spends the phases of the day: up to two places for each phase the entries name, while a phase they leave out keeps its plan.</summary>
    /// <param name="context">The game.</param>
    /// <param name="villager">The villager.</param>
    /// <param name="plan">The entries, each for a phase.</param>
    /// <returns>What happened.</returns>
    string SetSchedule(ISimContext context, string villager, IReadOnlyList<ScheduleEntry> plan);

    /// <summary>Sets tomorrow's weather.</summary>
    /// <param name="context">The game.</param>
    /// <param name="weather">The weather.</param>
    /// <returns>What happened.</returns>
    string SetForecast(ISimContext context, Weather weather);

    /// <summary>Shows a piece of news to everyone.</summary>
    /// <param name="context">The game.</param>
    /// <param name="text">The news.</param>
    /// <returns>What happened.</returns>
    string Announce(ISimContext context, string text);

    /// <summary>Has the courier bring a letter.</summary>
    /// <param name="context">The game.</param>
    /// <param name="from">The writer.</param>
    /// <param name="text">The words.</param>
    /// <param name="gift">An enclosed item, or null.</param>
    /// <returns>What happened.</returns>
    string SendLetter(ISimContext context, string from, string text, string? gift);

    /// <summary>Tells whether an item is small enough, and close enough to hand, to go in a letter.</summary>
    /// <param name="context">The game.</param>
    /// <param name="item">The item.</param>
    /// <returns>True when a letter may carry it.</returns>
    bool Giftable(ISimContext context, string item);

    /// <summary>Gets the monsters the players can get at, and so be asked to fell.</summary>
    /// <param name="context">The game.</param>
    /// <returns>Their kinds.</returns>
    IReadOnlyList<string> Prey(ISimContext context);

    /// <summary>Makes something happen out in the world.</summary>
    /// <param name="context">The game.</param>
    /// <param name="kind">"monsters", "treasure", "forage" or "meteor".</param>
    /// <param name="map">The map.</param>
    /// <param name="count">How much.</param>
    /// <param name="text">The news players see.</param>
    /// <returns>What happened.</returns>
    string Encounter(ISimContext context, string kind, string map, int count, string text);

    /// <summary>Has one of the things that turn up on a random day happen now, such as a flush of mushrooms or a wolf pack coming down.</summary>
    /// <param name="context">The game.</param>
    /// <param name="id">The happening, or "list" for those that could happen today.</param>
    /// <returns>What happened.</returns>
    string Happening(ISimContext context, string id);

    /// <summary>Has a passing ship drop a letter of thanks and a share of island goods at the post, once the settlement has a ship and has been to an island's dock.</summary>
    /// <param name="context">The game.</param>
    /// <param name="text">The news players see.</param>
    /// <returns>What happened.</returns>
    string Sighting(ISimContext context, string text);

    /// <summary>Has word come from an island where someone who lives here is from, with a share of the island's goods.</summary>
    /// <param name="context">The game.</param>
    /// <param name="text">The words of the letter, or nothing for the usual.</param>
    /// <returns>What happened.</returns>
    string IslanderLetter(ISimContext context, string text);

    /// <summary>Declares a festival for the evening.</summary>
    /// <param name="context">The game.</param>
    /// <param name="name">The name.</param>
    /// <param name="text">The invitation.</param>
    /// <returns>What happened.</returns>
    string Festival(ISimContext context, string name, string text);

    /// <summary>Moves in an eligible villager today.</summary>
    /// <param name="context">The game.</param>
    /// <param name="villager">The villager.</param>
    /// <returns>What happened.</returns>
    string Welcome(ISimContext context, string villager);

    /// <summary>Makes a villager say something aloud.</summary>
    /// <param name="context">The game.</param>
    /// <param name="villager">The villager.</param>
    /// <param name="text">The words.</param>
    /// <returns>What happened.</returns>
    string Say(ISimContext context, string villager, string text);

    /// <summary>Writes a story note in the journal.</summary>
    /// <param name="context">The game.</param>
    /// <param name="note">The note.</param>
    /// <returns>What happened.</returns>
    string Remember(ISimContext context, string note);

    /// <summary>Warms or cools what two villagers are to one another, a couple of times a day at most.</summary>
    /// <param name="context">The game.</param>
    /// <param name="villager">One villager.</param>
    /// <param name="other">The other.</param>
    /// <param name="how">"warm", "cool", "reconcile" or "spark".</param>
    /// <returns>What happened.</returns>
    string NudgeTie(ISimContext context, string villager, string other, string how);

    /// <summary>Starts a rumor from the authored pool, a couple of times a day at most.</summary>
    /// <param name="context">The game.</param>
    /// <param name="topic">The rumor, or "list" for those that could start now.</param>
    /// <returns>What happened.</returns>
    string SeedRumor(ISimContext context, string topic);

    /// <summary>Opens the authored quarrel of two villagers for the players to settle, while only a few are open.</summary>
    /// <param name="context">The game.</param>
    /// <param name="villager">One villager.</param>
    /// <param name="other">The other.</param>
    /// <returns>What happened.</returns>
    string OpenQuarrel(ISimContext context, string villager, string other);
}

/// <inheritdoc />
internal sealed class DirectorActions(ISettlement settlement, ICombat combat, IFestivals festivals, IMerchant merchant, IProvisions provisions, ILanding landing, IHappenings happenings, IBonds bonds) : IDirectorActions
{
    private readonly int festivalRest = 14;

    /// <inheritdoc />
    public string SetSchedule(ISimContext context, string villager, IReadOnlyList<ScheduleEntry> plan)
    {
        if (!Lives(context, villager, out VillagerState? state))
        {
            return "No such villager lives here.";
        }

        bool married = state.Partner is { } partner && context.State.Players.TryGetValue(partner, out PlayerState? spouse) && spouse.Relationship(villager).Status == RelationshipStatus.Married;
        string[] places = ["home", "work", "plaza", "pond", "farm", "tavern", "well", "market", "board", "forest_edge", "mine_entrance", "river_path", "ruins_gate", "ranch", .. married ? (string[])["player_home"] : []];
        List<ScheduleEntry> valid = [.. plan.Where(entry => places.Contains(entry.Place) && entry.Start is >= 360 and < 1440).Take(12).GroupBy(entry => entry.Phase).OrderBy(group => group.Key).SelectMany(group => group.Take(2))];

        if (valid.Count == 0)
        {
            return "No entry was valid. Phases: morning, afternoon, evening. Places: " + string.Join(", ", places);
        }

        bool tavern = context.State.World.Projects.Contains("tavern");

        foreach (ScheduleEntry entry in valid)
        {
            entry.Activity = Trim(entry.Activity, 60);

            if (entry.Place == "tavern" && !tavern)
            {
                entry.Place = "plaza";
                entry.Activity = "relaxing on the plaza";
            }
        }

        // Nobody is planned away from a festival.
        if (context.State.World.Festival.Length > 0)
        {
            valid.RemoveAll(entry => entry.Phase == DayPhase.Evening);

            if (valid.Count == 0)
            {
                return "Today's festival already fills the evening.";
            }
        }

        // A phase that is not mentioned keeps the plan it had, and each that is takes its whole stretch of the clock, shared between its entries.
        foreach (IGrouping<DayPhase, ScheduleEntry> phase in valid.GroupBy(entry => entry.Phase))
        {
            int from = phase.Key.Begins;
            int to = Math.Min(phase.Key.Ends, 1440);

            // A husband or wife still starts the day at the players' door and ends it there, whatever else is planned around that.
            if (married && phase.Key == DayPhase.Morning && state.Schedule.FirstOrDefault(entry => entry.Place == "player_home" && entry.Start == from) is { } breakfast)
            {
                from = breakfast.End;
            }

            if (married && phase.Key == DayPhase.Evening && state.Schedule.LastOrDefault() is { Place: "player_home" } bed && bed.Start > from)
            {
                to = bed.Start;
            }

            int split = from + ((to - from) / 2 / 15 * 15);
            List<ScheduleEntry> entries = [.. phase];

            for (int index = 0; index < entries.Count; index++)
            {
                entries[index].Start = entries.Count == 1 || index == 0 ? from : split;
                entries[index].End = entries.Count == 1 || index == 1 ? to : split;
            }

            context.State.Reschedule(state, from, to, entries);
        }

        state.Aimed = null;
        return $"Planned {valid.Count} entries.";
    }

    /// <inheritdoc />
    public string SetForecast(ISimContext context, Weather weather)
    {
        bool winter = (Season)(context.State.World.Day / 28 % 4) == Season.Winter;

        if (winter ? weather is Weather.Rain or Weather.Storm : weather == Weather.Snow)
        {
            return "That weather does not happen in that season.";
        }

        WorldFacts world = context.State.World;

        if (world.ForecastSung == world.Day)
        {
            return "Tomorrow's weather has already been sung or rung for.";
        }

        world.Forecast = weather;

        // What the new weather has no room for will not happen after all.
        if (!world.SkyTomorrow.Suits((Season)(world.Day / 28 % 4), world.Weather, weather))
        {
            world.SkyTomorrow = SkyEvent.None;
        }

        return $"Tomorrow will be {weather}.";
    }

    /// <inheritdoc />
    public string Announce(ISimContext context, string text)
    {
        if (string.IsNullOrWhiteSpace(text) || context.State.World.AnnouncementsToday >= 4)
        {
            return "Not announced: empty, or too many today.";
        }

        context.State.World.AnnouncementsToday++;
        context.Announce(Trim(text, 160));
        return "Announced.";
    }

    /// <inheritdoc />
    public bool Giftable(ISimContext context, string item)
        // A treasure map is cheap to buy back but leads to far more, so it only ever has to be found.
        => item is not ("treasure_map" or "windsock" or "balloon_bunch") && context.Catalog.Items.TryGetValue(item, out ItemInfo? info) && !info.IsAward && !provisions.Shut(context, item) && !BroughtHome(context, item, info) && !Unbred(context, item) && !Flown(context, item) && !context.Catalog.Curios.Contains(item) && info.Kind is not (ItemKind.Tool or ItemKind.Painting) && info.Price is > 0 and <= 160 && !Costly(context, item);

    /// <inheritdoc />
    public string SendLetter(ISimContext context, string from, string text, string? gift)
    {
        if (string.IsNullOrWhiteSpace(text) || context.State.World.LettersToday >= 3)
        {
            return "Not sent: empty, or enough letters today.";
        }

        bool allowed = gift is { Length: > 0 } && Giftable(context, gift);
        context.State.World.LettersToday++;
        context.State.World.Letters.Add(new Letter { Id = context.State.World.NextId++, From = Words(from, 30, "A neighbor"), Text = Lines(text, 500), Gift = allowed ? gift : null, Day = context.State.World.Day });
        context.Toast(null, "A letter has come. Ask the courier for it.");
        return gift is { Length: > 0 } && !allowed ? "Sent without the gift, which is too valuable or unknown." : "Sent.";
    }

    // Much of what is bought or built sells for far less than it took to come by, so that is weighed too.
    private bool Costly(ISimContext context, string item)
        => context.Catalog.Villagers.SelectMany(villager => villager.Stock).Concat(context.Catalog.Caravan).Concat(context.Catalog.SeaWares).Any(offer => offer.Item == item && offer.Price / offer.Count > 160)
            || merchant.PriceOf(item) > 160
            || context.Catalog.Recipes.Any(recipe => recipe.Output == item && recipe.Ingredients.Sum(part => context.Catalog.Items[part.Key].Price * part.Value) / recipe.Count > 200);

    // The finer pieces the trade runs bring home are theirs to bring.
    private bool BroughtHome(ISimContext context, string item, ItemInfo info)
        => info.Kind == ItemKind.Placeable && context.Catalog.Routes.Any(route => route.Finds.Contains(item));

    /// <inheritdoc />
    public IReadOnlyList<string> Prey(ISimContext context)
    {
        HashSet<string> cleared = context.State.World.Cleared;
        List<string> prey = ["slime"];

        void Open(string obstacle, params ReadOnlySpan<string> kinds)
        {
            if (cleared.Contains(obstacle))
            {
                prey.AddRange(kinds);
            }
        }

        Open("log", "boar", "sporeling");
        Open("rockslide", "bat");

        // Spiders only live from a few floors down.
        if (context.State.World.Total("depth") >= 3)
        {
            Open("rockslide", "spider");
        }

        Open("bramble", "wisp", "skeleton", "ghost");
        Open("causeway", "crab");
        Open("rockfall", "ram", "hawk");
        Open("icefall", "frost_wolf", "yeti");
        Open("boardwalk", "toad", "mosquito");
        Open("dunegate", "scorpion", "serpent");
        Open("skiff", "monkey");
        Open("craterpath", "magma_slime", "cinder_bat", "salamander");
        Open("seastair", "petrel", "drowned", "wrackling");
        Open("hollowfall", "vapor_wisp", "tuskhog");

        if (context.State.World.Works.Contains("airship"))
        {
            prey.AddRange(["gustling", "weathercock"]);
        }

        if (context.State.CanDive)
        {
            prey.AddRange(["jellyfish", "moray", "shark"]);
        }

        Open("barrowdoor", "mummy", "scarab_swarm");

        // The urn spirits only rise from the fourth floor down.
        if (context.State.World.Total("barrow_depth") >= 4)
        {
            Open("barrowdoor", "urn_spirit");
        }

        Open("vaultdoor", "cog_beetle");

        // Sentries walk from the third floor of the Undervault down and boiler sprites from the fourth.
        if (context.State.World.Total("vault_depth") >= 3)
        {
            Open("vaultdoor", "brass_sentry");
        }

        if (context.State.World.Total("vault_depth") >= 4)
        {
            Open("vaultdoor", "boiler_sprite");
        }

        return prey;
    }

    /// <inheritdoc />
    public string Encounter(ISimContext context, string kind, string map, int count, string text)
    {
        if (context.State.World.EncountersToday >= 3)
        {
            return "Enough has happened today.";
        }

        if (map == "skyholm" && context.State.MapOf(map) is null)
        {
            return "Nobody has been up to Skyholm yet.";
        }

        if (context.Catalog.Islands.Any(island => island.Id == map))
        {
            return "Nobody lives on the far islands to hear of it.";
        }

        if (context.State.ZoneOf(map) is not { } zone || zone.Map.IsIndoors && !map.IsUnderground && map != "reef")
        {
            return "Unknown outdoor map. Use settlement, forest, river, ruins, coast, highlands, marsh, dunes, isle, frostpeak, headland, hollow, volcano, reef or skyholm.";
        }

        // News of trouble somewhere nobody can get to would only puzzle the players.
        if (context.Catalog.Obstacles.FirstOrDefault(obstacle => obstacle.Area == map && !context.State.World.Cleared.Contains(obstacle.Id)) is not null)
        {
            return map == "frostpeak" ? "Frostpeak is still cut off." : $"The {map} {(map is "highlands" or "ruins" or "dunes" ? "are" : "is")} still cut off.";
        }

        if (map == "reef" && !context.State.CanDive)
        {
            return "Nobody can get down to the reef yet.";
        }

        if (map == "reef" && kind == "meteor")
        {
            return "A meteor would only fizzle out in the sea.";
        }

        int amount = Math.Clamp(count, 1, 5);

        // Whether there turned out to be nowhere at all to put what was to be found.
        bool nowhere = false;

        switch (kind)
        {
            case "monsters" when map == "settlement":
                return "Monsters never come to the settlement.";
            case "monsters":
                nowhere = combat.Scatter(context, map.IsBarrow ? "scarab_swarm" : map.IsVault ? "cog_beetle" : map == "ruins" ? "wisp" : map == "coast" ? "crab" : map == "highlands" ? "ram" : map == "marsh" ? "toad" : map == "dunes" ? "scorpion" : map == "isle" ? "monkey" : map == "frostpeak" ? "frost_wolf" : map == "headland" ? "petrel" : map == "hollow" ? "vapor_wisp" : map == "skyholm" ? "gustling" : map == "reef" ? "jellyfish" : map == "volcano" ? "magma_slime" : map == "forest" && amount > 2 ? "boar" : "slime", zone.Map, amount, zone.Id) == 0;
                break;
            case "forage" when map.IsUnderground:
                return "Nothing grows down there. Send treasure, or a meteor's ore.";
            // What lies uncollected would otherwise pile up year on year.
            case "forage" or "meteor" when zone.Objects.Count(pair => pair.Value.Kind == (kind == "forage" ? ObjectKind.Forage : ObjectKind.Ore)) >= 80:
                return "There is already plenty lying about there.";
            case "treasure" when zone.Objects.Any(pair => pair.Value.Kind == ObjectKind.Treasure && pair.Value.Age == 2):
                return "There is already a chest waiting there to be found.";
            case "treasure":
                // Its age tells it apart from a floor's own chest, which is only filled again a week after it is opened.
                nowhere = landing.Place(context, zone, 1, () => new MapObject { Kind = ObjectKind.Treasure, Item = "chest", Health = 1, Age = 2 }) == 0;
                break;
            case "forage":
                string[] finds = map == "coast" ? ["coconut", "coral", "seaweed", "shell"] : map == "highlands" ? ["edelweiss", "cloudberry"] : map == "marsh" ? ["cattail", "lotus", "bog_myrtle"] : map == "dunes" ? ["cactus_fruit", "desert_rose"] : map == "isle" ? ["pineapple", "banana"] : map == "frostpeak" ? ["frostberry", "pine_nut"] : map == "headland" ? ["samphire", "sea_thrift", "limpet"] : map == "hollow" ? ["steam_fern", "yuzu", "onsen_cress"] : map == "skyholm" ? ["skyberry", "cloud_cap", "drift_down"] : map == "reef" ? ["sea_urchin", "starfish"] : map == "volcano" ? ["sulfur"] : ["daffodil", "wild_mushroom", "blackberry", "mint_herb"];
                // Nothing turns up out of its season; the heights under snow have their own.
                string[] ripe = [.. finds.Where(find => find.IsInSeason(context.State.World.Season))];
                string[] turned = ripe.Length > 0 ? ripe : ["snow_flower", "holly"];
                nowhere = landing.Place(context, zone, amount * 2, () => new MapObject { Kind = ObjectKind.Forage, Item = turned[context.Random.Next(turned.Length)], Health = 1 }) == 0;
                break;
            case "meteor":
                nowhere = landing.Place(context, zone, amount, () => new MapObject { Kind = ObjectKind.Ore, Item = context.Random.Next(3) == 0 ? "ore_crystal" : "ore_iron", Health = 4 }) == 0;
                break;
            default:
                return "Unknown kind. Use monsters, treasure, forage or meteor.";
        }

        // Nothing is announced or counted that nobody would find.
        if (nowhere)
        {
            return "There is no room for it there.";
        }

        context.State.World.EncountersToday++;

        if (!string.IsNullOrWhiteSpace(text))
        {
            context.Announce(Trim(text, 160));
        }

        return "It happened.";
    }

    /// <inheritdoc />
    public string Happening(ISimContext context, string id)
    {
        if (id == "list")
        {
            IReadOnlyList<HappeningInfo> options = happenings.Options(context);
            IReadOnlyList<string> offers = happenings.Offers(context);
            string listed = string.Join("; ", options.Select(option => $"{option.Id} ({option.Area})").Concat(offers));
            return listed.Length == 0 ? "Nothing more could happen today." : listed;
        }

        return happenings.Run(context, id) || happenings.Bring(context, id) ? "It happened." : "That cannot happen today.";
    }

    /// <inheritdoc />
    public string Sighting(ISimContext context, string text)
    {
        WorldFacts world = context.State.World;
        IslandInfo[] docked = [.. context.Catalog.Islands.Where(island => world.Total("dock_" + island.Id) > 0)];

        if (docked.Length == 0)
        {
            return "No ship has been to an island dock yet, so none would know the way.";
        }

        if (world.Total("sighting_day") != 0 && world.Day - world.Total("sighting_day") < 10)
        {
            return "A ship was sighted not long ago. They come at most once every 10 days.";
        }

        if (world.EncountersToday >= 3)
        {
            return "Enough has happened today.";
        }

        IslandInfo island = docked[context.Random.Next(docked.Length)];
        string find = island.Loot[context.Random.Next(island.Loot.Count)];
        world.Count("sighting_day", world.Day - world.Total("sighting_day"));
        world.EncountersToday++;
        world.Letters.Add(new Letter { Id = world.NextId++, From = "A passing captain", Text = $"We put in at {island.Name} on the way and thought of your docks. Take this.", Gift = find, Count = 2, Day = world.Day });
        context.Announce(Trim(string.IsNullOrWhiteSpace(text) ? "A sail was seen off the coast." : text, 160));
        return "A ship passed and left a letter at the post.";
    }

    /// <inheritdoc />
    public string IslanderLetter(ISimContext context, string text)
    {
        WorldFacts world = context.State.World;
        VillagerInfo[] settled = [.. context.Catalog.Villagers.Where(villager => villager.Island is not null && context.State.Villagers[villager.Id].Arrived)];

        if (settled.Length == 0)
        {
            return "Nobody from the islands lives here yet, so nobody would hear from home.";
        }

        if (world.Total("islander_day") != 0 && world.Day - world.Total("islander_day") < 5)
        {
            return "Word came from an island not long ago. It comes at most once every 5 days.";
        }

        if (world.EncountersToday >= 3)
        {
            return "Enough has happened today.";
        }

        VillagerInfo writer = settled[context.Random.Next(settled.Length)];
        IslandInfo island = context.Catalog.Islands.First(known => known.Id == writer.Island);
        string gift = island.Loot[context.Random.Next(island.Loot.Count)];
        world.Count("islander_day", world.Day - world.Total("islander_day"));
        world.EncountersToday++;
        world.Letters.Add(new Letter { Id = world.NextId++, From = $"A friend of {writer.Name}", Text = string.IsNullOrWhiteSpace(text) ? $"{writer.Name} will want to know that {island.Name} is quiet. Take this for the trouble." : Lines(text, 500), Gift = gift, Count = 2, Day = world.Day });
        return $"Word came from {island.Name}, for {writer.Name}'s sake.";
    }

    /// <inheritdoc />
    public string Festival(ISimContext context, string name, string text)
    {
        if (context.State.World.Festival.Length > 0 || string.IsNullOrWhiteSpace(name))
        {
            return "There is already a festival today, or it has no name.";
        }

        WorldFacts world = context.State.World;

        if (world.FestivalDeclared > 0 && world.Day - world.FestivalDeclared < festivalRest)
        {
            return $"A festival was declared not long ago. They come at most once every {festivalRest} days.";
        }

        if (context.State.Villagers.Values.Count(villager => villager.Arrived) < 2 || context.State.Phase == DayPhase.Evening)
        {
            return "A festival needs at least two villagers and must be declared before the evening.";
        }

        context.State.World.Festival = Trim(name, 40);
        context.State.World.FestivalDeclared = context.State.World.Day;
        string place = context.State.World.Projects.Contains("tavern") ? "tavern" : "plaza";
        festivals.Gather(context, place);

        foreach (PlayerState player in context.Active)
        {
            player.Health = Math.Min(player.MaxHealth, player.Health + 30);
        }

        context.Announce($"{context.State.World.Festival}: {Words(text, 140, "Everyone is welcome this evening.")}");
        return $"Declared. Everyone gathers at the {place} in the evening.";
    }

    /// <inheritdoc />
    public string Welcome(ISimContext context, string villager)
        => !context.State.World.Recruits.Contains(villager)
            ? "Only a villager the players have recruited at the message board can be welcomed."
            : settlement.Welcome(context, villager) ? "They have arrived." : "They live here already.";

    /// <inheritdoc />
    public string Say(ISimContext context, string villager, string text)
    {
        if (!Lives(context, villager, out VillagerState? state))
        {
            return "No such villager lives here.";
        }

        state.Say(Trim(text, 70));
        return "Said.";
    }

    /// <inheritdoc />
    public string NudgeTie(ISimContext context, string villager, string other, string how)
        => bonds.Nudge(context, villager.Trim(), other.Trim(), how);

    /// <inheritdoc />
    public string SeedRumor(ISimContext context, string topic)
        => bonds.Rumor(context, topic);

    /// <inheritdoc />
    public string OpenQuarrel(ISimContext context, string villager, string other)
        => bonds.Quarrel(context, villager.Trim(), other.Trim());

    /// <inheritdoc />
    public string Remember(ISimContext context, string note)
    {
        string kept = Trim(note, 200);

        if (kept.Length == 0)
        {
            return "There is nothing to note.";
        }

        // The event log only holds so much, so a storyteller that notes everything would crowd out what really happened.
        if (context.State.World.NotesToday >= 4)
        {
            return "Nothing more is noted today.";
        }

        context.State.World.NotesToday++;
        context.State.World.Record(kept);
        return "Noted.";
    }

    private bool Lives(ISimContext context, string villager, [NotNullWhen(true)] out VillagerState? state)
        => context.State.Villagers.TryGetValue(villager, out state) && state.Arrived;

    // A storyteller may leave a text out altogether, which must not stop a deed half way. Line breaks in it would stretch a banner, bubble or label over the screen.
    private string Trim(string? text, int length)
        => string.Join(' ', (text ?? "").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)).Clip(length);

    // What players read is never left blank.
    private string Words(string? text, int length, string otherwise)
        => Trim(text, length) is { Length: > 0 } words ? words : otherwise;

    // A letter keeps its lines, though not the empty ones, which would only push its words out of sight.
    private string Lines(string text, int length)
        => string.Join('\n', text.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)).Clip(length);

    // A rare dye needs a cross-bred flower, so it is not handed out before the settlement has bred one, as the sewing circle never asks for it.
    private bool Unbred(ISimContext context, string item)
        => context.Catalog.Dyes.FirstOrDefault(dye => dye.Item == item) is { Rare: true } dye && !dye.Sources.Keys.Any(context.State.World.Hybrids.Contains);

    private bool Flown(ISimContext context, string item)
        => context.Catalog.Items[item].Kind == ItemKind.Seed && context.Catalog.Voyages.Any(voyage => voyage.Cargo.ContainsKey(item));
}
