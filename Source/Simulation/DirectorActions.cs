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

    /// <summary>Pins a villager's request to the board.</summary>
    /// <param name="context">The game.</param>
    /// <param name="villager">Who asks.</param>
    /// <param name="item">What for.</param>
    /// <param name="count">How many.</param>
    /// <param name="text">The words.</param>
    /// <returns>What happened.</returns>
    string PostRequest(ISimContext context, string villager, string item, int count, string text);

    /// <summary>Pins a villager's bounty on a kind of monster to the board.</summary>
    /// <param name="context">The game.</param>
    /// <param name="villager">Who asks.</param>
    /// <param name="enemy">The kind of monster.</param>
    /// <param name="count">How many to fell.</param>
    /// <param name="text">The words.</param>
    /// <returns>What happened.</returns>
    string PostBounty(ISimContext context, string villager, string enemy, int count, string text);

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
}

/// <inheritdoc />
internal sealed class DirectorActions(ISettlement settlement, ICombat combat, IFestivals festivals, IMerchant merchant, IProvisions provisions) : IDirectorActions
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
        List<ScheduleEntry> valid = [.. plan.Where(entry => places.Contains(entry.Place) && Enum.IsDefined(entry.Phase)).Take(12).GroupBy(entry => entry.Phase).OrderBy(group => group.Key).SelectMany(group => group.Take(2))];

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

        // A phase that is not mentioned keeps the plan it had.
        List<ScheduleEntry> merged = [.. state.Schedule.Where(entry => valid.All(set => set.Phase != entry.Phase)).Concat(valid).OrderBy(entry => entry.Phase)];

        if (married)
        {
            KeepHome(state.Schedule, merged, DayPhase.Morning);
            KeepHome(state.Schedule, merged, DayPhase.Evening);
        }

        state.Schedule = merged;

        if (valid.Any(entry => entry.Phase == context.State.Phase))
        {
            state.Settled = null;
        }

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
        => context.Catalog.Villagers.SelectMany(villager => villager.Stock).Concat(context.Catalog.Caravan).Any(offer => offer.Item == item && offer.Price / offer.Count > 160)
            || merchant.PriceOf(item) > 160
            || context.Catalog.Recipes.Any(recipe => recipe.Output == item && recipe.Ingredients.Sum(part => context.Catalog.Items[part.Key].Price * part.Value) / recipe.Count > 200);

    // The finer pieces the trade runs bring home are theirs to bring.
    private bool BroughtHome(ISimContext context, string item, ItemInfo info)
        => info.Kind == ItemKind.Placeable && context.Catalog.Routes.Any(route => route.Finds.Contains(item));

    /// <inheritdoc />
    public string PostRequest(ISimContext context, string villager, string item, int count, string text)
    {
        if (!Lives(context, villager, out _))
        {
            return "No such villager lives here.";
        }

        if (!context.Catalog.Items.TryGetValue(item, out ItemInfo? info) || info.Price <= 0 || info.Kind is ItemKind.Tool or ItemKind.Painting || info.IsAward || Unbred(context, item))
        {
            return "That item cannot be requested.";
        }

        // What only comes up by chance cannot be had to order.
        if ((context.Catalog.Crops.TryGetValue(item, out CropInfo? crop) && crop.IsHybrid) || context.Catalog.Fish.Any(fish => fish.Id == item && fish.Legendary))
        {
            return "That item cannot be requested.";
        }

        if (!provisions.Requestable(context, item))
        {
            return "Nobody in the settlement can come by that just now.";
        }

        // Of the four places, one is always left for a bounty.
        if (context.State.World.Requests.Count >= 4 || context.State.World.Requests.Count(request => request.Enemy is null) >= 3
            || context.State.World.Requests.Any(request => request.Villager == villager))
        {
            return "The board is full, or they already have a request up.";
        }

        int wanted = Math.Clamp(count, 1, info.Price > 100 ? 2 : 15);
        context.State.World.Requests.Add(new RequestState
        {
            Id = context.State.World.NextId++,
            Villager = villager,
            Item = item,
            Count = wanted,
            Reward = Worth(context, info, wanted),
            // Words written for another number would ask for one thing while the board wants another.
            Text = Words(wanted == count ? text : "", 200, $"Could someone bring me these: {info.Name.ToLowerInvariant()} x{wanted}? I would be grateful."),
        });
        context.Toast(null, $"{context.Catalog.Villager(villager)!.Name} posted a request on the board.");
        return "Posted.";
    }

    // Twice what it sells for, but never more than a shop asks for it, or buying to deliver would print money.
    private int Worth(ISimContext context, ItemInfo info, int count)
    {
        int reward = Math.Max(60, info.Price * count * 2);
        List<int> asked = [.. context.Catalog.Villagers.SelectMany(villager => villager.Stock).Concat(context.Catalog.Caravan).Where(offer => offer.Item == info.Id).Select(offer => offer.Price * count / offer.Count)];
        if (merchant.PriceOf(info.Id) is { } carted)
        {
            asked.Add(carted * count);
        }

        // Nor more than buying what goes into it, or a shop's milk would come back as dear cheese.
        if (Makings(context, info.Id, 2) is { } made)
        {
            asked.Add((int)MathF.Ceiling(made * count));
        }

        return asked.Count > 0 ? Math.Min(reward, asked.Min()) : reward;
    }

    // What one of a thing costs to make from what shops sell, or null when it cannot all be bought.
    private float? Makings(ISimContext context, string item, int depth)
    {
        List<float> ways = [];

        float? Cost(string part)
        {
            List<float> shelves = [.. context.Catalog.Villagers.SelectMany(villager => villager.Stock).Concat(context.Catalog.Caravan).Where(offer => offer.Item == part).Select(offer => (float)offer.Price / offer.Count)];

            if (merchant.PriceOf(part) is { } carted)
            {
                shelves.Add(carted);
            }

            float? made = depth > 1 ? Makings(context, part, depth - 1) : null;
            return made is { } crafted ? shelves.Append(crafted).Min() : shelves.Count > 0 ? shelves.Min() : null;
        }

        // What a crab pot brings up is caught rather than made of its bait.
        foreach (MachineRecipe recipe in context.Catalog.Machines.Where(recipe => recipe.Output == item && recipe.Input is not null && recipe.Machine != "crab_pot"))
        {
            if (Cost(recipe.Input!) is { } each)
            {
                ways.Add(each * recipe.InputCount / recipe.Count);
            }
        }

        foreach (RecipeInfo recipe in context.Catalog.Recipes.Where(recipe => recipe.Output == item))
        {
            List<(float? Each, int Count)> parts = [.. recipe.Ingredients.Select(part => (Cost(part.Key), part.Value))];

            if (parts.All(part => part.Each is not null))
            {
                ways.Add(parts.Sum(part => part.Each!.Value * part.Count) / recipe.Count);
            }
        }

        foreach (string raw in context.Catalog.Roasts.Where(roast => roast.Value == item).Select(roast => roast.Key))
        {
            if (Cost(raw) is { } each)
            {
                ways.Add(each);
            }
        }

        return ways.Count > 0 ? ways.Min() : null;
    }

    /// <inheritdoc />
    public string PostBounty(ISimContext context, string villager, string enemy, int count, string text)
    {
        if (!Lives(context, villager, out _))
        {
            return "No such villager lives here.";
        }

        if (!Prey(context).Contains(enemy))
        {
            return "There is no bounty on that. The players can reach: " + string.Join(", ", Prey(context));
        }

        EnemyInfo info = context.Catalog.Enemies[enemy];

        if (context.State.World.Requests.Count >= 4 || context.State.World.Requests.Any(request => request.Villager == villager))
        {
            return "The board is full, or they already have a notice up.";
        }

        int wanted = Math.Clamp(count, 1, 8);
        context.State.World.Requests.Add(new RequestState
        {
            Id = context.State.World.NextId++,
            Villager = villager,
            Enemy = enemy,
            Count = wanted,
            Reward = Math.Max(100, info.Health * wanted * 2),
            Text = Words(wanted == count ? text : "", 200, $"Too many {info.Plural.ToLowerInvariant()} about. Thin them out and I will pay."),
        });
        context.Toast(null, $"{context.Catalog.Villager(villager)!.Name} posted a bounty on the board.");
        return "Posted.";
    }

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
            case "monsters" when map != "settlement" || (context.State.Phase == DayPhase.Evening && context.State.World.Festival.Length == 0):
                nowhere = combat.Scatter(context, map.IsBarrow ? "scarab_swarm" : map.IsVault ? "cog_beetle" : map == "ruins" ? "wisp" : map == "coast" ? "crab" : map == "highlands" ? "ram" : map == "marsh" ? "toad" : map == "dunes" ? "scorpion" : map == "isle" ? "monkey" : map == "frostpeak" ? "frost_wolf" : map == "headland" ? "petrel" : map == "hollow" ? "vapor_wisp" : map == "skyholm" ? "gustling" : map == "reef" ? "jellyfish" : map == "volcano" ? "magma_slime" : map == "forest" && amount > 2 ? "boar" : "slime", zone.Map, amount, zone.Id) == 0;
                break;
            case "monsters":
                return "Monsters only come to the settlement in the evening, and never on a festival day.";
            case "forage" when map.IsUnderground:
                return "Nothing grows down there. Send treasure, or a meteor's ore.";
            // What lies uncollected would otherwise pile up year on year.
            case "forage" or "meteor" when zone.Objects.Count(pair => pair.Value.Kind == (kind == "forage" ? ObjectKind.Forage : ObjectKind.Ore)) >= 40:
                return "There is already plenty lying about there.";
            case "treasure" when zone.Objects.Any(pair => pair.Value.Kind == ObjectKind.Treasure && pair.Value.Age == 2):
                return "There is already a chest waiting there to be found.";
            case "treasure":
                // Its age tells it apart from a floor's own chest, which is only filled again a week after it is opened.
                nowhere = Place(context, zone, 1, () => new MapObject { Kind = ObjectKind.Treasure, Item = "chest", Health = 1, Age = 2 }) == 0;
                break;
            case "forage":
                string[] finds = map == "coast" ? ["coconut", "coral", "seaweed", "shell"] : map == "highlands" ? ["edelweiss", "cloudberry"] : map == "marsh" ? ["cattail", "lotus", "bog_myrtle"] : map == "dunes" ? ["cactus_fruit", "desert_rose"] : map == "isle" ? ["pineapple", "banana"] : map == "frostpeak" ? ["frostberry", "pine_nut"] : map == "headland" ? ["samphire", "sea_thrift", "limpet"] : map == "hollow" ? ["steam_fern", "yuzu", "onsen_cress"] : map == "skyholm" ? ["skyberry", "cloud_cap", "drift_down"] : map == "reef" ? ["sea_urchin", "starfish"] : map == "volcano" ? ["sulfur"] : ["daffodil", "wild_mushroom", "blackberry", "mint_herb"];
                // Nothing turns up out of its season; the heights under snow have their own.
                string[] ripe = [.. finds.Where(find => find.IsInSeason(context.State.World.Season))];
                string[] turned = ripe.Length > 0 ? ripe : ["snow_flower", "holly"];
                nowhere = Place(context, zone, amount * 2, () => new MapObject { Kind = ObjectKind.Forage, Item = turned[context.Random.Next(turned.Length)], Health = 1 }) == 0;
                break;
            case "meteor":
                nowhere = Place(context, zone, amount, () => new MapObject { Kind = ObjectKind.Ore, Item = context.Random.Next(3) == 0 ? "ore_crystal" : "ore_iron", Health = 4 }) == 0;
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
            player.Energy = Math.Min(player.MaxEnergy, player.Energy + 60);
        }

        context.Announce($"{context.State.World.Festival}: {Words(text, 140, "Everyone is welcome this evening.")}");
        return $"Declared. Everyone gathers at the {place} in the evening.";
    }

    /// <inheritdoc />
    public string Welcome(ISimContext context, string villager)
        => context.State.Villagers.Values.Any(state => state.Arrived && state.ArrivalDay == context.State.World.Day)
            ? "Someone already arrived today."
            : settlement.Welcome(context, villager) ? "They have arrived." : "They are not eligible yet, or already live here.";

    /// <inheritdoc />
    public string Say(ISimContext context, string villager, string text)
    {
        if (!Lives(context, villager, out VillagerState? state))
        {
            return "No such villager lives here.";
        }

        state.Bubble = Trim(text, 70);
        state.BubbleSeconds = 8;
        return "Said.";
    }

    /// <inheritdoc />
    public string Remember(ISimContext context, string note)
    {
        string kept = Trim(note, 200);

        if (kept.Length == 0)
        {
            return "There is nothing to note.";
        }

        // The chronicle only holds so much, so a storyteller that notes everything would crowd out what really happened.
        if (context.State.World.NotesToday >= 4)
        {
            return "Nothing more is noted today.";
        }

        context.State.World.NotesToday++;
        context.State.World.Record(kept);
        return "Noted.";
    }

    // A husband or wife still starts the day at the players' door and ends it there, whatever else is planned around that.
    private void KeepHome(IReadOnlyList<ScheduleEntry> before, List<ScheduleEntry> plan, DayPhase phase)
    {
        ScheduleEntry? home = before.FirstOrDefault(entry => entry.Phase == phase && entry.Place == "player_home");

        if (home is null || plan.Any(entry => entry.Phase == phase && entry.Place == "player_home"))
        {
            return;
        }

        List<ScheduleEntry> day = [.. plan.Where(entry => entry.Phase == phase).Take(1)];
        day.Insert(phase == DayPhase.Morning ? 0 : day.Count, home);
        int at = plan.FindIndex(entry => entry.Phase >= phase);
        plan.RemoveAll(entry => entry.Phase == phase);
        plan.InsertRange(at < 0 ? plan.Count : at, day);
    }

    private bool Lives(ISimContext context, string villager, [NotNullWhen(true)] out VillagerState? state)
        => context.State.Villagers.TryGetValue(villager, out state) && state.Arrived;

    // A storyteller may leave a text out altogether, which must not stop a deed half way. Line breaks in it would stretch a banner, bubble or label over the screen.
    private string Trim(string? text, int length)
        => string.Join(' ', (text ?? "").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)).Clip(length);

    // What players read is never left blank, as a villager asked about a wordless notice would have nothing to say.
    private string Words(string? text, int length, string otherwise)
        => Trim(text, length) is { Length: > 0 } words ? words : otherwise;

    // A letter keeps its lines, though not the empty ones, which would only push its words out of sight.
    private string Lines(string text, int length)
        => string.Join('\n', text.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)).Clip(length);

    // A rare dye needs a cross-bred flower, so it is neither handed out nor asked for before the settlement has bred one, as the sewing circle never asks for it.
    private bool Unbred(ISimContext context, string item)
        => context.Catalog.Dyes.FirstOrDefault(dye => dye.Item == item) is { Rare: true } dye && !dye.Sources.Keys.Any(context.State.World.Hybrids.Contains);

    private bool Flown(ISimContext context, string item)
        => context.Catalog.Items[item].Kind == ItemKind.Seed && context.Catalog.Voyages.Any(voyage => voyage.Cargo.ContainsKey(item));

    private int Place(ISimContext context, Zone zone, int count, Func<MapObject> make)
    {
        MapState map = zone.Map;
        int placed = 0;
        // The summit's own chest comes back to its spot, which nothing else may take.
        Cell? summit = map.TryPlace(zone.Id, "summit", out Cell top) ? top : null;

        for (int attempt = 0; attempt < count * 40 && placed < count; attempt++)
        {
            if (zone.Pick(context.Random, 2) is not { } cell)
            {
                break;
            }

            Ground ground = map.GroundAt(cell);
            // A beach is where things wash up on the coast and Gull Isle; elsewhere sand is a bank or a path, left clear.
            bool open = ground is Ground.Grass or Ground.Alpine or Ground.Cave or Ground.Mud or Ground.Dune or Ground.Sandstone or Ground.Plating or Ground.Snow or Ground.Seabed or Ground.Ash or Ground.Heath or Ground.Shingle or Ground.Tuff
                || (ground == Ground.Sand && zone.Id is "coast" or "isle");

            if (open && !map.BesidePool(cell) && !map.BesideVent(cell) && map.ObjectAt(cell) is null && map.SoilAt(cell) is null && map.BuildingAt(cell) is null
                && cell != summit && !map.IsReserved(cell) && !context.State.IsWayThrough(map, cell)
                // Nothing lands on anyone, even across the lava.
                && !context.Occupied(map, cell))
            {
                map.Objects[map.Index(cell)] = make();
                context.Touch(map, cell);
                placed++;
            }
        }

        return placed;
    }
}
