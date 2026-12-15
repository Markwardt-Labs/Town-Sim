namespace Markwardt.TownSim;

/// <summary>The weekly orders that everyone fills together.</summary>
internal interface IOrders
{
    /// <summary>Posts the next order when a week begins and none is still open, and the tailor's commission on its day.</summary>
    /// <param name="context">The game, on the morning of the new day.</param>
    void NewDay(ISimContext context);

    /// <summary>Hands over what a player carries toward the open order.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    void Give(ISimContext context, PlayerState player);

    /// <summary>Hands over the dye a player carries toward the tailor's commission, while talking to the tailor.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    void Sew(ISimContext context, PlayerState player);
}

/// <inheritdoc />
internal sealed class Orders(ISocial social, IProvisions provisions) : IOrders
{
    private readonly string[] prizes = ["fountain", "weathervane", "founder_statue"];

    private readonly string[] pieces = ["flag_garland", "pennant", "woven_rug", "dress_form"];

    private readonly string tailor = "teasel";

    /// <inheritdoc />
    public void NewDay(ISimContext context)
    {
        WorldFacts world = context.State.World;
        Stitch(context);

        // An order the game no longer knows is dropped without a fuss.
        if (world.Order is { } pinned && context.Catalog.Orders.All(known => known.Id != pinned.Id))
        {
            world.Order = null;
        }

        PutBy(context);

        // Notices go up with the start of a week, once there are neighbors enough to need things.
        if (world.Order is not null || world.Day % 7 != 1 || context.State.Villagers.Values.Count(villager => villager.Arrived) < 2)
        {
            return;
        }

        List<OrderInfo> open = [.. context.Catalog.Orders.Where(order => order.Seasons.Contains(world.Season)
            && context.State.Villagers[order.Villager].Arrived
            && (order.Project is null || world.Projects.Contains(order.Project))
            && Ripens(context, order)
            // An animal can be bought for what a building is there for; anything else has to be had as things stand.
            && (order.Project is not null || provisions.Requestable(context, order.Item)))];

        if (open.Count == 0)
        {
            return;
        }

        // What was put by goes back up before anything new.
        OrderInfo next = open.FirstOrDefault(order => world.SetAside.ContainsKey(order.Id)) ?? open[context.Random.Next(open.Count)];
        world.Order = new OrderState { Id = next.Id, Given = world.SetAside.GetValueOrDefault(next.Id) };
        world.SetAside.Remove(next.Id);
        context.Announce($"A settlement order is on the board: {next.Title}.");
    }

    /// <inheritdoc />
    public void Give(ISimContext context, PlayerState player)
    {
        WorldFacts world = context.State.World;

        if (world.Order is not { } order || context.Catalog.Orders.FirstOrDefault(known => known.Id == order.Id) is not { } info)
        {
            return;
        }

        int count = Math.Min(player.Inventory.CountOf(info.Item), info.Count - order.Given);
        string name = context.Catalog.Items[info.Item].Name;

        if (count <= 0 || !player.Inventory.Remove(info.Item, count))
        {
            context.Toast(player.Id, $"You are carrying no {name.ToLowerInvariant()}.");
            return;
        }

        order.Given += count;
        context.Sound("gift", player.Map, player.X, player.Y);

        if (order.Given < info.Count)
        {
            context.Toast(null, $"{player.Name} brought {name} x{count} for {info.Title} ({order.Given}/{info.Count}).");
            return;
        }

        string prize = prizes[world.Total("orders") % prizes.Length];
        world.Order = null;
        world.Money += info.Reward;
        world.Count("orders");

        foreach (PlayerState other in context.Active)
        {
            social.Befriend(other, info.Villager, 100);
        }

        world.Letters.Add(new Letter
        {
            Id = world.NextId++,
            From = context.Catalog.Villager(info.Villager)!.Name,
            Text = $"{info.Title} is filled, and the whole valley had a hand in it. Here is something to stand where everyone can see it.",
            Gift = prize,
            Day = world.Day,
        });
        context.State.Villagers[info.Villager].Remember($"Day {world.Day}: the settlement filled my order for {name.ToLowerInvariant()}.");
        context.Announce($"The settlement filled {info.Title} ({info.Reward}g). Check the mail.");
    }

    /// <inheritdoc />
    public void Sew(ISimContext context, PlayerState player)
    {
        WorldFacts world = context.State.World;

        if (player.Conversation?.Villager != tailor || world.Commission is not { } order || context.Catalog.Dyes.FirstOrDefault(known => known.Id == order.Dye) is not { } dye)
        {
            return;
        }

        int count = Math.Min(player.Inventory.CountOf(dye.Item), order.Count - order.Given);

        if (count <= 0 || !player.Inventory.Remove(dye.Item, count))
        {
            context.Toast(player.Id, $"The circle wants {order.Count - order.Given} more {dye.Name.ToLowerInvariant()} dye. You carry none.");
            return;
        }

        order.Given += count;
        context.Sound("gift", player.Map, player.X, player.Y);

        if (order.Given < order.Count)
        {
            context.Toast(null, $"{player.Name} brought {count} {dye.Name.ToLowerInvariant()} dye to the sewing circle ({order.Given}/{order.Count}).");
            return;
        }

        // Twice what the dye would have fetched, which is still no more than the plants themselves were worth.
        int reward = order.Count * dye.Price * 2;
        string piece = pieces[world.Total("commissions") % pieces.Length];
        world.Commission = null;
        world.Money += reward;
        world.Count("commissions");

        foreach (PlayerState other in context.Active)
        {
            social.Befriend(other, tailor, 100);
        }

        world.Letters.Add(new Letter
        {
            Id = world.NextId++,
            From = context.Catalog.Villager(tailor)!.Name,
            Text = $"The circle has finished the {dye.Name.ToLowerInvariant()} work, and not a stitch is out of place. Here is a little something to hang or lay where it will be admired.",
            Gift = piece,
            Day = world.Day,
        });
        context.State.Villagers[tailor].Remember($"Day {world.Day}: the sewing circle finished my {dye.Name.ToLowerInvariant()} commission.");
        context.Announce($"The sewing circle finished its {dye.Name.ToLowerInvariant()} commission ({reward}g). Check the mail.");
    }

    // A colour is worth asking for while something that makes it can still be grown or gathered.
    private bool InSeason(ISimContext context, string source)
        => context.Catalog.Crops.TryGetValue(source, out CropInfo? crop) && crop.IsHybrid
            ? context.State.World.Projects.Contains("greenhouse") || context.State.World.Heated || (crop.Seasons.Contains(context.State.World.Season) && crop.CanStillRipen(context.State.World)) || provisions.Obtainable(context, source, false)
            : provisions.Requestable(context, source);

    // An order for what only one season gives would otherwise hold the board until that season came round again. It is
    // put by with what was brought toward it, so that nothing is ever lost to the calendar.
    private void PutBy(ISimContext context)
    {
        WorldFacts world = context.State.World;

        if (world.Order is not { } order || context.Catalog.Orders.FirstOrDefault(known => known.Id == order.Id) is not { } info || info.Seasons.Contains(world.Season))
        {
            return;
        }

        world.SetAside[order.Id] = order.Given;
        world.Order = null;
        context.Announce($"{info.Title} is put by until its season comes round again, with what was brought kept for it.");
    }

    // A crop has to have time to come up before its order is put by.
    private bool Ripens(ISimContext context, OrderInfo order)
    {
        WorldFacts world = context.State.World;
        return !context.Catalog.Crops.TryGetValue(order.Item, out CropInfo? crop)
            || order.Seasons.Contains((Season)((((world.Day - 1) / 28) + 1) % 4)) || crop.Days <= 28 - world.DayOfSeason;
    }

    // A commission goes up on the fourth day of each week, sized to the company, and stays up until it is filled.
    private void Stitch(ISimContext context)
    {
        WorldFacts world = context.State.World;

        if (world.Commission is not null || world.Day % 7 != 4 || context.State.Villagers.GetValueOrDefault(tailor) is not { Arrived: true })
        {
            return;
        }

        // The rarest colours are only asked for once the flowers behind them have been raised.
        List<DyeInfo> open = [.. context.Catalog.Dyes.Where(dye => (!dye.Rare || dye.Sources.Keys.Any(world.Hybrids.Contains))
            && (provisions.Obtainable(context, dye.Item, false) || dye.Sources.Keys.Any(source => InSeason(context, source))))];

        if (open.Count == 0)
        {
            return;
        }

        DyeInfo next = open[context.Random.Next(open.Count)];
        int company = Math.Max(1, context.Active.Count());
        int wanted = next.Rare ? 2 + company : 4 + (2 * company);
        world.Commission = new CommissionState { Dye = next.Id, Count = wanted };
        context.Announce($"The sewing circle has a commission: {wanted} {next.Name.ToLowerInvariant()} dye, which Teasel will take in a talk.");
    }
}
