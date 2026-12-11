namespace Markwardt.TownSim;

/// <summary>The evenings the settlement celebrates: on the fourteenth and twenty-fourth of each season, and any the director declares.</summary>
internal interface IFestivals
{
    /// <summary>Announces and sets up the season's festival at the start of a day.</summary>
    /// <param name="context">The game.</param>
    void NewDay(ISimContext context);

    /// <summary>Makes every villager spend the evening together.</summary>
    /// <param name="context">The game.</param>
    /// <param name="place">Where they gather.</param>
    void Gather(ISimContext context, string place);

    /// <summary>Takes a player's part in today's festival with a villager: a dance, a showing, a dish or a present.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="villager">The villager.</param>
    /// <returns>False when there is nothing festive to do, so the villager is talked to as usual.</returns>
    bool Join(ISimContext context, PlayerState player, string villager);

    /// <summary>Counts a catch for the derby and the Anglers' Cup.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The angler.</param>
    /// <param name="fish">What was landed.</param>
    /// <param name="count">How many.</param>
    void Caught(ISimContext context, PlayerState player, string fish, int count);

    /// <summary>Counts a painted egg for the hunt.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who found it.</param>
    void Found(ISimContext context, PlayerState player);

    /// <summary>Opens a contest, or holds the festival's closing event, once its time has come.</summary>
    /// <param name="context">The game.</param>
    void Update(ISimContext context);

    /// <summary>Holds a closing event still to come, because the day is ending first.</summary>
    /// <param name="context">The game.</param>
    void Conclude(ISimContext context);
}

/// <inheritdoc />
internal sealed class Festivals(ISocial social, ICombat combat, IAnglersCup cup, ILanternNight night) : IFestivals
{
    /// <inheritdoc />
    public void NewDay(ISimContext context)
    {
        WorldFacts world = context.State.World;
        world.Attended.Clear();
        world.Derby.Clear();
        world.FestivalClosed = false;
        world.FestivalOpened = false;
        world.Pot = 0;
        cup.NewDay(context);
        night.NewDay(context);
        bool eve = world.Season.FestivalOn(world.DayOfSeason + 1) is not null;

        if ((world.Season.FestivalOn(world.DayOfSeason + (eve ? 1 : 0)) is not { } name) || !context.State.Villagers.Values.Any(villager => villager.Arrived))
        {
            return;
        }

        string invitation = name switch
        {
            "Blossom Dance" => "From 18:00, dance with a neighbor who has at least four hearts for you.",
            "Fishing Derby" => "Land as many fish as you can before 22:00. The best angler wins a prize.",
            "Harvest Fair" => "From 17:00, hold your finest produce, artisan good or animal good and show it to a neighbor.",
            "Starlight Feast" => "At 19:00 there is a present for everyone at the table.",
            "Egg Hunt" => "At 17:00 painted eggs are hidden around the plaza. Whoever finds the most by 21:00 wins.",
            "Potluck" => "From 17:00, hold a dish and show it to a neighbor to add it to the pot, which is served at 20:00.",
            "Spirit Night" => "From 19:00 pumpkin spirits come out to play. Whoever sees off the most by midnight wins.",
            "Lantern Night" => "From 17:00, hold a paper lantern and send it up with a neighbor. After dark, light fireworks on the plaza: with enough together the sky puts on a show.",
            _ => "From 17:00, hold a present and hand it to a neighbor, and take one home.",
        };

        if (eve)
        {
            world.Letters.Add(new Letter { Id = world.NextId++, From = "The whole valley", Day = world.Day, Text = $"Tomorrow is the {name}, on the plaza. {invitation}" });
            context.Toast(null, $"Tomorrow is the {name}.");
            return;
        }

        world.Festival = name;
        Gather(context, "plaza");
        context.Announce($"Today is the {name}! {invitation}");
    }

    /// <inheritdoc />
    public void Gather(ISimContext context, string place)
    {
        foreach (VillagerState villager in context.State.Villagers.Values)
        {
            bool married = villager.Partner is { } partner && context.State.Players.TryGetValue(partner, out PlayerState? spouse) && spouse.Relationship(villager.Id).Status == RelationshipStatus.Married;
            villager.Schedule.RemoveAll(entry => entry.Minute >= 1020);
            villager.Schedule.Add(new ScheduleEntry { Minute = 1020, Place = place, Activity = "celebrating " + context.State.World.Festival });
            villager.Schedule.Add(new ScheduleEntry { Minute = 1380, Place = married ? "player_home" : "home", Activity = "heading home" });
        }
    }

    /// <inheritdoc />
    public bool Join(ISimContext context, PlayerState player, string villager)
    {
        WorldFacts world = context.State.World;

        if (world.Festival.Length == 0 || world.Attended.Contains(player.Id) || (player.Key is not null && world.Attended.Contains(player.Key)) || context.State.Minutes < 1020)
        {
            return false;
        }

        VillagerState state = context.State.Villagers[villager];
        ItemInfo? held = player.Held is { } item ? context.Catalog.Items[item] : null;
        string? holiday = world.Holiday;

        if (holiday is null)
        {
            // A festival the storyteller called: whoever joins in shares a bite with a neighbor.
            if (held is { IsGift: true })
            {
                return false;
            }

            string[] favors = ["bread", "salad", "berry_tart", "energy_tonic", "maple_candy"];
            string favor = favors[context.Random.Next(favors.Length)];
            context.Give(player, favor);
            social.Befriend(player, villager, 80);
            state.Bubble = "Come, have a bite!";
            context.Announce($"{player.Name} celebrated {world.Festival} with {context.Catalog.Villager(villager)!.Name}.");
        }
        else if (holiday == "Blossom Dance" && context.State.Minutes >= 1080 && held is not { IsGift: true } && player.Relationship(villager).Hearts >= 4)
        {
            social.Befriend(player, villager, 150);
            state.Bubble = "What a lovely dance!";
            context.Effect("heart", player.Map, player.X, player.Y - 1.4f);
            context.Announce($"{player.Name} danced with {context.Catalog.Villager(villager)!.Name}.");
        }
        else if (holiday == "Potluck" && held is { Kind: ItemKind.Food } && !world.FestivalClosed)
        {
            player.Inventory.Remove(held.Id);
            world.Pot += held.Price;

            // The score is what each cook put in, which sets how warmly the table takes to them.
            world.Derby[player.Id] = held.Price;
            state.Bubble = $"{held.Name}! Into the pot it goes.";
            context.Announce($"{player.Name} brought {held.Name.ToLowerInvariant()} to the potluck.");
        }
        else if (holiday == "Gift Exchange" && held is { IsGift: true, Id: not ("bouquet" or "lantern_pendant") })
        {
            social.Befriend(player, villager, social.Appeal(context, villager, held.Id) * 3);
            player.Inventory.Remove(held.Id);
            string[] returns = ["snowman", "energy_tonic", "maple_candy", "cheesecake"];
            string present = returns[context.Random.Next(returns.Length)];
            context.Give(player, present);
            state.Bubble = "For me? And this is for you!";
            context.Announce($"{player.Name} traded presents with {context.Catalog.Villager(villager)!.Name} and got {context.Catalog.Items[present].Name.ToLowerInvariant()}.");
        }
        else if (holiday == "Lantern Night" && held is { Id: "paper_lantern" })
        {
            night.Release(context, player, villager);
        }
        else if (holiday == "Harvest Fair" && held is { Kind: ItemKind.Produce or ItemKind.Artisan or ItemKind.AnimalGood, Price: > 0 })
        {
            int prize = held.Price * 2;
            world.Money += prize;
            social.Befriend(player, villager, 60);
            state.Bubble = $"What a fine {held.Name.ToLowerInvariant()}!";
            context.Announce($"{player.Name} won {prize}g at the Harvest Fair with {held.Name.ToLowerInvariant()}.");
        }
        else
        {
            return false;
        }

        world.Attended.Add(player.Id);
        world.Count("festivals");

        // The machine is noted too, so that another character of its own cannot claim a second prize.
        if (player.Key is not null)
        {
            world.Attended.Add(player.Key);
        }

        state.BubbleSeconds = 6;
        context.Effect("heart", state.Map, state.X, state.Y - 1.4f);
        context.Sound("catch", player.Map, player.X, player.Y);
        return true;
    }

    /// <inheritdoc />
    public void Caught(ISimContext context, PlayerState player, string fish, int count)
    {
        WorldFacts world = context.State.World;
        cup.Caught(context, player, fish, count);

        if (world.Holiday == "Fishing Derby" && !world.FestivalClosed && context.State.Minutes < 1320)
        {
            world.Derby[player.Id] = world.Derby.GetValueOrDefault(player.Id) + count;
            context.Toast(player.Id, $"Derby catch: {world.Derby[player.Id]}");
        }
    }

    /// <inheritdoc />
    public void Found(ISimContext context, PlayerState player)
    {
        WorldFacts world = context.State.World;

        if (world.Holiday == "Egg Hunt" && !world.FestivalClosed)
        {
            world.Derby[player.Id] = world.Derby.GetValueOrDefault(player.Id) + 1;
            context.Toast(player.Id, $"Eggs found: {world.Derby[player.Id]}");
        }
    }

    /// <inheritdoc />
    public void Update(ISimContext context)
    {
        cup.Update(context);
        WorldFacts world = context.State.World;
        float minutes = context.State.Minutes;
        string? holiday = world.Holiday;

        if (!world.FestivalOpened && holiday == "Egg Hunt" && minutes >= 1020)
        {
            world.FestivalOpened = true;
            Hide(context);
        }
        else if (!world.FestivalOpened && holiday == "Spirit Night" && minutes >= 1140)
        {
            world.FestivalOpened = true;
            Loose(context);
        }

        int? closing = holiday switch { "Fishing Derby" => 1320, "Starlight Feast" => 1140, "Egg Hunt" => 1260, "Potluck" => 1200, "Spirit Night" => 1440, "Lantern Night" => 1350, _ => null };

        if (closing is { } time && minutes >= time)
        {
            Close(context);
        }
    }

    /// <inheritdoc />
    public void Conclude(ISimContext context)
    {
        cup.Judge(context);
        Close(context);
    }

    private void Close(ISimContext context)
    {
        WorldFacts world = context.State.World;

        if (world.Holiday is not { } holiday || world.FestivalClosed)
        {
            return;
        }

        if (holiday == "Egg Hunt")
        {
            world.FestivalClosed = true;
            Clear(context);
            Award(context, "Egg Hunt", "eggs", "bunny_ears", null);
        }
        else if (holiday == "Spirit Night")
        {
            world.FestivalClosed = true;
            context.State.Enemies.RemoveAll(enemy => enemy.Kind == "spirit");
            Award(context, "Spirit Night", "spirits", "witch_hat", "jack_o_lantern");
        }
        else if (holiday == "Potluck")
        {
            world.FestivalClosed = true;
            Serve(context);
        }
        else if (holiday == "Lantern Night")
        {
            world.FestivalClosed = true;
            night.Conclude(context);
        }
        else if (holiday == "Fishing Derby")
        {
            world.FestivalClosed = true;

            if (world.Derby.Count == 0)
            {
                context.Announce("The Fishing Derby ends without a single catch.");
                return;
            }

            (string id, int catches) = world.Derby.MaxBy(entry => entry.Value);
            world.Money += 600;
            world.Count("festivals", world.Derby.Count);
            context.Give(context.State.Players[id], "bait", 10);
            context.Announce($"{context.State.Players[id].Name} wins the Fishing Derby with {catches} fish: 600g and fresh bait!");
        }
        else if (holiday == "Starlight Feast")
        {
            world.FestivalClosed = true;
            string[] gifts = ["pumpkin_pie", "cheesecake", "energy_tonic"];
            world.Count("festivals", context.Active.Count());

            foreach (PlayerState player in context.Active)
            {
                context.Give(player, gifts[context.Random.Next(gifts.Length)]);

                foreach (VillagerState villager in context.State.Villagers.Values.Where(villager => villager.Arrived))
                {
                    social.Befriend(player, villager.Id, 60);
                }
            }

            context.Announce("The Starlight Feast is served. There is a present for everyone!");
        }
    }

    // The eggs lie about the square and the paths and fields around it, wherever there is room.
    private void Hide(ISimContext context)
    {
        MapState farm = context.State.Maps["settlement"];
        List<Cell> open = [.. Around(farm, 13, 10).Where(cell => farm.GroundAt(cell) is Ground.Grass or Ground.Path or Ground.Dirt && farm.SoilAt(cell) is null)];

        for (int count = 0; count < 30 && open.Count > 0; count++)
        {
            int pick = context.Random.Next(open.Count);
            farm.Objects[farm.Index(open[pick])] = new MapObject { Kind = ObjectKind.Forage, Item = "painted_egg", Health = 1 };
            context.Touch(farm, open[pick]);
            open.RemoveAt(pick);
        }

        context.Announce("The eggs are hidden. Go!");
    }

    private void Clear(ISimContext context)
    {
        MapState farm = context.State.Maps["settlement"];

        foreach (int index in farm.Objects.Where(pair => pair.Value.Item == "painted_egg" && pair.Value.Kind == ObjectKind.Forage).Select(pair => pair.Key).ToList())
        {
            farm.Objects.Remove(index);
            context.Touch(farm, farm.CellAt(index));
        }
    }

    private void Loose(ISimContext context)
    {
        MapState farm = context.State.Maps["settlement"];
        List<Cell> open = [.. Around(farm, 12, 9).Where(cell => !context.Active.Any(player => player.Map == farm.Id && MathF.Abs(player.X - cell.X) + MathF.Abs(player.Y - cell.Y) < 4))];

        for (int count = 8 + (3 * context.Active.Count()); count > 0 && open.Count > 0; count--)
        {
            int pick = context.Random.Next(open.Count);
            combat.Spawn(context, "spirit", farm, open[pick]);
            open.RemoveAt(pick);
        }

        context.Announce("The pumpkin spirits are out!");
    }

    private IEnumerable<Cell> Around(MapState farm, int across, int down)
    {
        Cell plaza = farm.Places["plaza"];

        for (int y = plaza.Y - down; y <= plaza.Y + down; y++)
        {
            for (int x = plaza.X - across; x <= plaza.X + across; x++)
            {
                Cell cell = new(x, y);

                if (farm.Contains(cell) && !farm.IsBlocked(cell) && farm.ObjectAt(cell) is null && farm.BuildingAt(cell) is null)
                {
                    yield return cell;
                }
            }
        }
    }

    // The most wins a hat, or its worth to one who has it already; a keepsake goes to all who took part.
    private void Award(ISimContext context, string name, string things, string hat, string? keepsake)
    {
        WorldFacts world = context.State.World;
        List<(PlayerState Player, int Score)> scores = [.. world.Derby.Where(entry => context.State.Players.ContainsKey(entry.Key)).Select(entry => (context.State.Players[entry.Key], entry.Value))];

        if (scores.Count == 0)
        {
            context.Announce($"The {name} ends with nothing to show for it.");
            return;
        }

        (PlayerState winner, int best) = scores.MaxBy(score => score.Score);
        bool owns = winner.Hat == hat || winner.Inventory.CountOf(hat) > 0;

        if (owns)
        {
            world.Money += 500;
        }
        else
        {
            context.Give(winner, hat);
        }

        if (keepsake is not null)
        {
            foreach ((PlayerState player, int _) in scores)
            {
                context.Give(player, keepsake);
            }
        }

        world.Count("festivals", scores.Count);
        context.Announce($"{winner.Name} wins the {name} with {best} {things}: {(owns ? "500g" : context.Catalog.Items[hat].Name.ToLowerInvariant())}!");
    }

    // A fuller pot makes warmer neighbors, and every cook is thanked for their dish.
    private void Serve(ISimContext context)
    {
        WorldFacts world = context.State.World;

        if (world.Pot == 0)
        {
            context.Announce("The potluck pot is empty. Everyone goes home hungry.");
            return;
        }

        int shared = Math.Clamp(world.Pot / 10, 20, 100);

        foreach (PlayerState player in context.Active)
        {
            int own = Math.Clamp(world.Derby.GetValueOrDefault(player.Id) / 5, 0, 80);

            foreach (VillagerState villager in context.State.Villagers.Values.Where(villager => villager.Arrived))
            {
                social.Befriend(player, villager.Id, shared + own);
            }

            if (world.Derby.ContainsKey(player.Id))
            {
                context.Give(player, "energy_tonic");
            }
        }

        context.Announce(world.Pot >= 800 ? "The potluck is a feast to remember!" : "The potluck is served, and nobody goes home hungry.");
    }
}
