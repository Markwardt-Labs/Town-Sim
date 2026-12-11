namespace Markwardt.TownSim;

/// <summary>The supper service at the tavern: diners take seats and farmers carry them their dishes before patience runs out.</summary>
internal interface ISupper
{
    /// <summary>Opens tonight's service when the rules allow it, saying why when they do not.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who opens it, who has to be at the tavern.</param>
    /// <returns>True when it opened, and the opener is to be shown in.</returns>
    bool Open(ISimContext context, PlayerState player);

    /// <summary>Gets why a service cannot be opened now.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who would open it.</param>
    /// <returns>The reason, or null when it can.</returns>
    string? Refusal(ISimContext context, PlayerState player);

    /// <summary>Takes an interaction with a diner: they are served what they want from the pack, if it is there.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer.</param>
    /// <param name="target">The tile interacted with.</param>
    /// <returns>True when there was a diner there to answer.</returns>
    bool Serve(ISimContext context, PlayerState player, Cell target);

    /// <summary>Chalks up the day's bill of fare and moves a service on.</summary>
    /// <param name="context">The game.</param>
    /// <param name="seconds">The time passed.</param>
    void Update(ISimContext context, float seconds);

    /// <summary>Ends a service under way, sending everyone home with no harm to the streak.</summary>
    /// <param name="context">The game.</param>
    void Close(ISimContext context);

    /// <summary>Gets the dishes that could go on a bill of fare as the settlement stands.</summary>
    /// <param name="context">The game.</param>
    /// <param name="growable">Whether crops count that could be sown but are not yet growing.</param>
    /// <returns>The dishes.</returns>
    IReadOnlyList<string> Choices(ISimContext context, bool growable);

    /// <summary>Gets how well known the supper is.</summary>
    /// <param name="context">The game.</param>
    /// <returns>The rank, from 1.</returns>
    int Rank(ISimContext context);
}

/// <inheritdoc />
internal sealed class Supper(ISocial social, IEconomy economy, IFarmStand stand, ICompanions companions) : ISupper
{
    private readonly int opens = 1020;
    private readonly int lastOpening = 1320;
    private readonly int lastSeating = 1500;
    private readonly int seats = 12;
    private readonly int coversPerHelper = 3;
    private readonly int jarPerHelper = 40;
    private readonly int quickRenown = 2;
    private readonly float firstGuest = 3;
    private readonly float meal = 4;
    private readonly float patience = 90;
    private readonly float leastPatience = 55;
    private readonly float lull = 30;
    private readonly string room = "tavern_room";
    private readonly string host = "juniper";

    /// <inheritdoc />
    public bool Open(ISimContext context, PlayerState player)
    {
        SupperState supper = context.State.Supper;

        // A bare larder in the morning may have been filled since.
        if (supper.Menu.Count == 0)
        {
            supper.MenuDay = 0;
        }

        Post(context);

        if (Refusal(context, player) is { } refusal)
        {
            context.Toast(player.Id, refusal);
            return false;
        }

        supper.Running = true;
        supper.Day = context.State.World.Day;
        supper.Diners.Clear();
        supper.Dined.Clear();
        (supper.Arrived, supper.Served, supper.Walkouts, supper.Streak, supper.Takings, supper.Tips) = (0, 0, 0, 0, 0, 0);
        supper.Covers = Info(context).Covers;
        supper.Next = firstGuest;
        supper.Unattended = 0;

        MapState inside = context.State.Maps[room];
        VillagerState innkeeper = context.State.Villagers[host];

        // She cannot cook from the other end of the valley, so the supper calls her home from any outing.
        companions.Recall(context, innkeeper);
        Place(innkeeper, inside.Places["host"], Direction.Down);
        context.Sound("bell", room, player.X, player.Y);
        context.Announce($"{player.Name} opens the supper service. Come to the tavern!");
        return true;
    }

    /// <inheritdoc />
    public string? Refusal(ISimContext context, PlayerState player)
    {
        GameState state = context.State;
        WorldFacts world = state.World;

        if (!IsTrading(context))
        {
            return "There is no tavern with an innkeeper to serve in.";
        }

        if (state.Supper.Running)
        {
            return "The supper is already on.";
        }

        if (state.Supper.Day == world.Day)
        {
            return "Juniper has banked the stove. Supper is served once a day.";
        }

        if (world.Festival.Length > 0)
        {
            return "Everyone is out at the festival tonight.";
        }

        if (state.Minutes < opens || state.Minutes >= lastOpening)
        {
            return "Supper is served between 17:00 and 22:00.";
        }

        // A bare board is chalked up again on opening, so only a larder that is still bare refuses.
        if (state.Supper.MenuDay == world.Day && state.Supper.Menu.Count == 0 && Choices(context, true).Count == 0)
        {
            return "There is nothing to cook with tonight. Stock your packs or chests, or sow something.";
        }

        return AtTavern(context, player) ? null : "Go to the tavern to open the supper.";
    }

    /// <inheritdoc />
    public bool Serve(ISimContext context, PlayerState player, Cell target)
    {
        SupperState supper = context.State.Supper;

        // Only a tile near the farmer can be a seat of theirs; one from another machine could be any number at all.
        if (!supper.Running || player.Map != room || MathF.Abs(target.X + 0.5f - player.X) > 4 || MathF.Abs(target.Y + 0.5f - player.Y) > 4)
        {
            return false;
        }

        MapState inside = context.State.Maps[room];
        DinerState? diner = supper.Diners
            .Select(diner => (Diner: diner, Seat: inside.Places["seat_" + diner.Seat]))
            .Where(pair => Math.Abs(pair.Seat.X - target.X) <= 1 && Math.Abs(pair.Seat.Y - target.Y) <= 1
                && MathF.Abs(pair.Seat.X + 0.5f - player.X) <= 2.2f && MathF.Abs(pair.Seat.Y + 0.5f - player.Y) <= 2.2f)
            .OrderBy(pair => Math.Abs(pair.Seat.X - target.X) + Math.Abs(pair.Seat.Y - target.Y))
            .ThenByDescending(pair => pair.Diner.Waiting && player.Inventory.CountOf(pair.Diner.Dish) > 0)
            .Select(pair => pair.Diner)
            .FirstOrDefault();

        if (diner is null)
        {
            return false;
        }

        string dish = context.Catalog.Items[diner.Dish].Name;

        if (!diner.Waiting)
        {
            context.Toast(player.Id, $"{diner.Name} is enjoying the {dish.ToLowerInvariant()}.");
        }
        else if (!player.Inventory.Remove(diner.Dish))
        {
            context.Toast(player.Id, $"{diner.Name} would like {dish}.");
        }
        else
        {
            Fed(context, player, diner, inside.Places["seat_" + diner.Seat]);
        }

        return true;
    }

    /// <inheritdoc />
    public void Update(ISimContext context, float seconds)
    {
        SupperState supper = context.State.Supper;

        if (IsTrading(context))
        {
            Post(context);
        }

        if (!supper.Running)
        {
            return;
        }

        if (supper.Day != context.State.World.Day)
        {
            Close(context);
            return;
        }

        int here = context.Active.Count(player => player.Map == room);
        supper.Unattended = here == 0 ? supper.Unattended + seconds : 0;

        if (supper.Unattended >= lull)
        {
            context.Toast(null, "With nobody to wait on them, Juniper calls last orders.");
            Finish(context, false);
            return;
        }

        int hands = Math.Max(1, here);
        SupperRankInfo info = Info(context);
        supper.Covers = context.State.Minutes >= lastSeating ? supper.Arrived : Math.Max(supper.Arrived, info.Covers + (coversPerHelper * (hands - 1)));

        foreach (DinerState diner in supper.Diners.ToList())
        {
            if (!diner.Waiting)
            {
                diner.Eating -= seconds;

                if (diner.Eating <= 0)
                {
                    Leave(context, diner);
                }

                continue;
            }

            diner.Patience -= seconds;

            if (diner.Patience <= 0)
            {
                supper.Walkouts++;
                supper.Streak = 0;
                context.Sound("huff", room, context.State.Maps[room].Places["seat_" + diner.Seat].X, context.State.Maps[room].Places["seat_" + diner.Seat].Y);
                context.Toast(null, $"{diner.Name} gave up waiting for {context.Catalog.Items[diner.Dish].Name.ToLowerInvariant()} and left.");
                Leave(context, diner);
            }
        }

        supper.Next -= seconds;

        if (supper.Next <= 0 && supper.Arrived < supper.Covers && supper.Diners.Count < Math.Min(seats, Rank(context) + hands + 1))
        {
            Seat(context, hands);
            supper.Next = 11 / (1 + (0.4f * (hands - 1)));
        }

        if (supper.Arrived >= supper.Covers && supper.Diners.Count == 0)
        {
            Finish(context, context.State.Minutes < lastSeating);
        }
    }

    /// <inheritdoc />
    public void Close(ISimContext context)
    {
        if (context.State.Supper.Running)
        {
            Finish(context, false);
        }
    }

    /// <inheritdoc />
    public IReadOnlyList<string> Choices(ISimContext context, bool growable)
    {
        int renown = context.State.World.Total("supper_renown");

        return [.. context.Catalog.Recipes
            .Where(recipe => context.Catalog.Items[recipe.Output].Kind == ItemKind.Food && !context.Catalog.NotSupper.Contains(recipe.Output)
                && Known(context, recipe, renown) && recipe.Ingredients.Keys.All(part => Obtainable(context, part, growable, 0)))
            .Select(recipe => recipe.Output)];
    }

    /// <inheritdoc />
    public int Rank(ISimContext context)
        => context.Catalog.SupperRanks.Count(rank => context.State.World.Total("supper_renown") >= rank.Renown);

    private SupperRankInfo Info(ISimContext context)
        => context.Catalog.SupperRanks[Rank(context) - 1];

    private bool IsTrading(ISimContext context)
        => context.State.World.Projects.Contains("tavern") && context.State.Villagers[host].Arrived && context.State.Maps.ContainsKey(room);

    private bool AtTavern(ISimContext context, PlayerState player)
    {
        if (player.Map == room)
        {
            return true;
        }

        if (player.Map != "settlement" || context.State.Maps["settlement"].Buildings.FirstOrDefault(building => building.Id == "tavern") is not { } tavern)
        {
            return false;
        }

        return MathF.Abs(tavern.Door.X + 0.5f - player.X) <= 3 && MathF.Abs(tavern.Door.Y + 1.5f - player.Y) <= 3;
    }

    // Chalked up once a day, from a chance of its own, so that it is the same however often the game is loaded.
    private void Post(ISimContext context)
    {
        SupperState supper = context.State.Supper;
        WorldFacts world = context.State.World;

        if (supper.MenuDay == world.Day || !IsTrading(context))
        {
            return;
        }

        supper.MenuDay = world.Day;
        List<string> choices = [.. Choices(context, false)];

        // What is at hand makes the best evening; only a thin larder asks for sowing.
        if (choices.Count < 2)
        {
            choices.AddRange(Choices(context, true).Except(choices).ToList());
        }

        Random random = new(unchecked((world.Seed * 31337) + (world.Day * 7919)));
        supper.Menu = [.. choices.OrderBy(_ => random.Next()).Take(Info(context).Dishes)];
    }

    private bool Known(ISimContext context, RecipeInfo recipe, int renown)
        => recipe.Renown <= renown && (recipe.Teacher is null || context.State.Villagers[recipe.Teacher].Arrived);

    // Whether the settlement could come by something as it stands, following recipes and machines a few steps.
    private bool Obtainable(ISimContext context, string item, bool growable, int depth)
    {
        GameState state = context.State;
        ICatalog catalog = context.Catalog;
        Season season = state.World.Season;

        if (Stored(context, item) || ForSale(context, item) || catalog.ForageFinds[(int)season].Contains(item))
        {
            return true;
        }

        if (catalog.Crops.TryGetValue(item, out CropInfo? crop)
            && (state.Maps.Values.Any(map => map.Soil.Values.Any(soil => soil.Crop == item))
                || (growable && !crop.IsHybrid && ForSale(context, item + "_seeds") && (crop.Seasons.Contains(season) || state.World.Projects.Contains("greenhouse")))))
        {
            return true;
        }

        if (catalog.Animals.Values.Any(animal => animal.Product == item && state.Animals.Any(kept => kept.Kind == animal.Id))
            || catalog.Slimes.Any(slime => slime.Product == item && state.Slimes.Any(kept => kept.Colour == slime.Id))
            || (state.World.Fish.Contains(item) && catalog.Fish.Any(fish => fish.Id == item && fish.Seasons.Contains(season))))
        {
            return true;
        }

        if (catalog.Fruits.TryGetValue(item, out FruitInfo? fruit) && fruit.Seasons.Contains(season)
            && state.Maps.Values.Any(map => map.Objects.Values.Any(found => found.Kind == ObjectKind.FruitTree && found.Item == item && found.Age >= fruit.Days)))
        {
            return true;
        }

        if (depth >= 3)
        {
            return false;
        }

        int renown = state.World.Total("supper_renown");
        return catalog.Recipes.Any(recipe => recipe.Output == item && Known(context, recipe, renown) && recipe.Ingredients.Keys.All(part => Obtainable(context, part, growable, depth + 1)))
            || catalog.Machines.Any(recipe => recipe.Output == item && state.Maps.Values.Any(map => map.Objects.Values.Any(found => found.Kind == ObjectKind.Placed && found.Item == recipe.Machine))
                && (recipe.Input is null || Obtainable(context, recipe.Input, growable, depth + 1)));
    }

    private bool Stored(ISimContext context, string item)
        => context.Active.Any(player => player.Inventory.CountOf(item) > 0)
            || context.State.Maps.Values.Any(map => map.Objects.Values.Any(found => found.Contents?.CountOf(item) > 0));

    private bool ForSale(ISimContext context, string item)
        => context.Catalog.Villagers.Any(villager => context.State.Villagers[villager.Id].Arrived && villager.Stock.Any(ware => ware.Item == item && ware.Tier <= context.State.World.Tier))
            || (context.State.World.Cleared.Contains("dunegate") && context.Catalog.Caravan.Any(ware => ware.Item == item))
            || context.State.World.Wares.Any(ware => ware.Item == item);

    private void Place(VillagerState villager, Cell cell, Direction facing)
    {
        villager.Map = room;
        villager.X = cell.X + 0.5f;
        villager.Y = cell.Y + 0.85f;
        villager.Facing = facing;
        villager.Moving = false;
        villager.Path = [];
        villager.Goal = default;
        villager.Bubble = "";
    }

    // Back out at the tavern door, from where their own plans carry on.
    private void SendOut(ISimContext context, VillagerState villager)
    {
        if (villager.Map != room)
        {
            return;
        }

        Cell door = context.State.Maps["settlement"].Places["tavern"];
        villager.Map = "settlement";
        villager.X = door.X + 0.5f;
        villager.Y = door.Y + 0.6f;
        villager.Path = [];
        villager.Goal = default;
        villager.Bubble = "";
    }

    private void Seat(ISimContext context, int hands)
    {
        SupperState supper = context.State.Supper;
        WorldFacts world = context.State.World;
        MapState inside = context.State.Maps[room];
        Random random = new(unchecked((world.Seed * 486187739) + (world.Day * 7919) + (supper.Arrived * 31)));
        List<int> free = [.. Enumerable.Range(0, seats).Where(seat => supper.Diners.All(diner => diner.Seat != seat))];
        List<VillagerState> neighbors = [.. context.State.Villagers.Values
            .Where(villager => villager.Arrived && villager.Id != host && villager.Following is null && !supper.Dined.Contains(villager.Id)
                && !context.Active.Any(player => player.Conversation?.Villager == villager.Id))
            .OrderBy(villager => villager.Id, StringComparer.Ordinal)];
        float limit = MathF.Max(leastPatience, patience - (5 * (hands - 1)));
        DinerState diner = new() { Id = (world.Day * 1000) + supper.Arrived, Seat = free[random.Next(free.Count)], Patience = limit, Limit = limit };

        // Two neighbors for each traveller, while there are neighbors who have not been.
        if (neighbors.Count > 0 && supper.Arrived % 3 != 2)
        {
            VillagerState villager = neighbors[random.Next(neighbors.Count)];
            VillagerInfo taste = context.Catalog.Villager(villager.Id)!;
            List<string> welcome = [.. supper.Menu.Where(dish => !taste.Disliked.Contains(dish))];
            // A favourite on the board is twice as likely to be ordered.
            welcome.AddRange(welcome.Where(taste.Loved.Contains).ToList());
            diner.Villager = villager.Id;
            diner.Name = taste.Name;
            diner.Dish = welcome.Count > 0 ? welcome[random.Next(welcome.Count)] : supper.Menu[random.Next(supper.Menu.Count)];
            supper.Dined.Add(villager.Id);
            Place(villager, inside.Places["seat_" + diner.Seat], diner.Seat % 2 == 0 ? Direction.Right : Direction.Left);
        }
        else
        {
            SupperGuestInfo guest = context.Catalog.SupperGuests[random.Next(context.Catalog.SupperGuests.Count)];
            diner.Name = guest.Name;
            diner.Sprite = guest.Sprite;
            diner.Dish = supper.Menu[random.Next(supper.Menu.Count)];
        }

        supper.Diners.Add(diner);
        supper.Arrived++;
        Cell seat = inside.Places["seat_" + diner.Seat];
        context.Sound("bell", room, seat.X, seat.Y);
    }

    private void Leave(ISimContext context, DinerState diner)
    {
        context.State.Supper.Diners.Remove(diner);

        if (diner.Villager is not null)
        {
            SendOut(context, context.State.Villagers[diner.Villager]);
        }
    }

    // A dish pays what selling it would, and a tip while the night's jar has room. What money alone could get is never
    // paid more for than it costs, so nothing bought to be served makes a profit.
    private void Fed(ISimContext context, PlayerState player, DinerState diner, Cell seat)
    {
        SupperState supper = context.State.Supper;
        WorldFacts world = context.State.World;
        int hands = Math.Max(1, context.Active.Count(other => other.Map == room));
        int before = Rank(context);
        float left = diner.Patience / diner.Limit;
        int value = economy.ValueOf(context, player, diner.Dish);
        supper.Streak++;
        int praise = 8 + (value / 10);
        praise = (left > 0.5f ? praise : left > 0.2f ? praise * 2 / 3 : praise / 3) + (Math.Min(supper.Streak - 1, 10) * 2);
        int jar = Info(context).TipJar + (jarPerHelper * (hands - 1));
        int tip = Math.Clamp(praise, 0, Math.Max(0, jar - supper.Tips));
        int pay = value;

        if (stand.Cost(context, diner.Dish) is { } cost)
        {
            pay = Math.Min(pay, cost);
            tip = Math.Min(tip, cost - pay);
        }

        diner.Eating = meal;
        supper.Served++;
        supper.Takings += pay;
        supper.Tips += tip;
        world.Money += pay + tip;
        world.Count("supper_served");
        world.Count("supper_renown", left > 0.5f ? quickRenown : 1);
        context.Sound("coin", room, seat.X, seat.Y);
        context.Effect("heart", room, seat.X + 0.5f, seat.Y - 0.8f);
        context.Toast(null, $"{player.Name} served {diner.Name}: {pay}g{(tip > 0 ? $" and a {tip}g tip" : "")}.{(supper.Streak >= 3 ? $" Streak {supper.Streak}!" : "")}");

        if (diner.Villager is { } id)
        {
            VillagerState villager = context.State.Villagers[id];
            VillagerInfo taste = context.Catalog.Villager(id)!;
            social.Befriend(player, id, taste.Loved.Contains(diner.Dish) ? 45 : 30);
            villager.Bubble = taste.Loved.Contains(diner.Dish) ? "My favourite!" : "Delicious!";
            villager.BubbleSeconds = meal;
            villager.Remember($"Day {world.Day}: {player.Name} served me {context.Catalog.Items[diner.Dish].Name} at the tavern supper.");
        }

        Honor(context, player, before);
    }

    private void Honor(ISimContext context, PlayerState player, int before)
    {
        WorldFacts world = context.State.World;
        int now = Rank(context);

        for (int rank = before; rank < now; rank++)
        {
            SupperRankInfo info = context.Catalog.SupperRanks[rank];
            context.Announce($"The tavern's supper is now known as the {info.Name}!");

            foreach (RecipeInfo recipe in context.Catalog.Recipes.Where(recipe => recipe.Renown > context.Catalog.SupperRanks[rank - 1].Renown && recipe.Renown <= info.Renown))
            {
                context.Toast(null, $"Juniper writes out a new recipe: {context.Catalog.Items[recipe.Output].Name}.");
            }
        }

        // Late hands, and those who had no room, earn theirs the next time they serve.
        foreach (SupperRankInfo info in context.Catalog.SupperRanks.Take(now))
        {
            if (info.Gift is { } gift && world.Total("supper_gift_" + gift) == 0 && Carry(context, player, gift))
            {
                world.Count("supper_gift_" + gift);
                context.Toast(null, $"Juniper gives the settlement a {context.Catalog.Items[gift].Name}, which {player.Name} carries.");
            }

            if (info.Hat is { } hat && !player.Honors.Contains(hat) && Carry(context, player, hat))
            {
                player.Honors.Add(hat);
                context.Toast(player.Id, $"Juniper ties you into a {context.Catalog.Items[hat].Name}.");
            }
        }
    }

    // Never left at their feet: the dining room is shut once the service ends, and what is given only once would lie there.
    private bool Carry(ISimContext context, PlayerState player, string item)
    {
        if (player.Inventory.Add(context.Catalog.Items[item]))
        {
            return true;
        }

        context.Toast(player.Id, $"Juniper has a {context.Catalog.Items[item].Name} for you. Make room in your pack.");
        return false;
    }

    private void Finish(ISimContext context, bool completed)
    {
        SupperState supper = context.State.Supper;

        foreach (DinerState diner in supper.Diners.ToList())
        {
            Leave(context, diner);
        }

        SendOut(context, context.State.Villagers[host]);
        supper.Running = false;

        if (completed && supper.Walkouts == 0 && supper.Served >= context.Catalog.SupperRanks[0].Covers)
        {
            context.State.World.Count("supper_flawless");
        }

        context.Announce($"Supper is over: {supper.Served} fed, {supper.Walkouts} left hungry, {supper.Takings}g for dishes and {supper.Tips}g in tips.");
    }
}
