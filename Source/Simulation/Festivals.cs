namespace Markwardt.TownSim;

/// <summary>The evenings the settlement celebrates: one on the fourteenth of each season, and any the director declares.</summary>
internal interface IFestivals
{
    /// <summary>Announces and sets up the season's festival at the start of a day.</summary>
    /// <param name="context">The game.</param>
    void NewDay(ISimContext context);

    /// <summary>Makes every villager spend the evening together.</summary>
    /// <param name="context">The game.</param>
    /// <param name="place">Where they gather.</param>
    void Gather(ISimContext context, string place);

    /// <summary>Takes a player's part in today's festival with a villager: a dance, or a showing at the fair.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="villager">The villager.</param>
    /// <returns>False when there is nothing festive to do, so the villager is talked to as usual.</returns>
    bool Join(ISimContext context, PlayerState player, string villager);

    /// <summary>Counts a fish for the derby.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The angler.</param>
    void Caught(ISimContext context, PlayerState player);

    /// <summary>Holds the festival's closing event once its time has come.</summary>
    /// <param name="context">The game.</param>
    void Update(ISimContext context);

    /// <summary>Holds a closing event still to come, because the day is ending first.</summary>
    /// <param name="context">The game.</param>
    void Conclude(ISimContext context);
}

/// <inheritdoc />
internal sealed class Festivals(ISocial social) : IFestivals
{
    /// <inheritdoc />
    public void NewDay(ISimContext context)
    {
        WorldFacts world = context.State.World;
        world.Attended.Clear();
        world.Derby.Clear();
        world.FestivalClosed = false;

        if (world.DayOfSeason is not (13 or 14) || !context.State.Villagers.Values.Any(villager => villager.Arrived))
        {
            return;
        }

        string name = world.Season.Festival;
        string invitation = world.Season switch
        {
            Season.Spring => "From 18:00, dance with a neighbor who has at least four hearts for you.",
            Season.Summer => "Land as many fish as you can before 22:00. The best angler wins a prize.",
            Season.Fall => "From 17:00, hold your finest produce, artisan good or animal good and show it to a neighbor.",
            _ => "At 19:00 there is a present for everyone at the table.",
        };

        if (world.DayOfSeason == 13)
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
        bool seasonal = world.DayOfSeason == 14 && world.Festival == world.Season.Festival;

        if (!seasonal)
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
        else if (world.Season == Season.Spring && context.State.Minutes >= 1080 && held is not { IsGift: true } && player.Relationship(villager).Hearts >= 4)
        {
            social.Befriend(player, villager, 150);
            state.Bubble = "What a lovely dance!";
            context.Effect("heart", player.Map, player.X, player.Y - 1.4f);
            context.Announce($"{player.Name} danced with {context.Catalog.Villager(villager)!.Name}.");
        }
        else if (world.Season == Season.Fall && held is { Kind: ItemKind.Produce or ItemKind.Artisan or ItemKind.AnimalGood, Price: > 0 })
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
    public void Caught(ISimContext context, PlayerState player)
    {
        WorldFacts world = context.State.World;

        if (world.DayOfSeason == 14 && world.Season == Season.Summer && world.Festival.Length > 0 && !world.FestivalClosed && context.State.Minutes < 1320)
        {
            world.Derby[player.Id] = world.Derby.GetValueOrDefault(player.Id) + 1;
            context.Toast(player.Id, $"Derby catch: {world.Derby[player.Id]}");
        }
    }

    /// <inheritdoc />
    public void Update(ISimContext context)
    {
        Season season = context.State.World.Season;

        if ((season == Season.Summer && context.State.Minutes >= 1320) || (season == Season.Winter && context.State.Minutes >= 1140))
        {
            Conclude(context);
        }
    }

    /// <inheritdoc />
    public void Conclude(ISimContext context)
    {
        WorldFacts world = context.State.World;

        if (world.DayOfSeason != 14 || world.Festival.Length == 0 || world.FestivalClosed)
        {
            return;
        }

        if (world.Season == Season.Summer)
        {
            world.FestivalClosed = true;

            if (world.Derby.Count == 0)
            {
                context.Announce("The Fishing Derby ends without a single catch.");
                return;
            }

            (string id, int catches) = world.Derby.MaxBy(entry => entry.Value);
            world.Money += 600;
            context.Give(context.State.Players[id], "bait", 10);
            context.Announce($"{context.State.Players[id].Name} wins the Fishing Derby with {catches} fish: 600g and fresh bait!");
        }
        else if (world.Season == Season.Winter)
        {
            world.FestivalClosed = true;
            string[] gifts = ["pumpkin_pie", "cheesecake", "energy_tonic"];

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
}
