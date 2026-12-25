namespace Markwardt.TownSim;

/// <summary>What the courier carries: presents sent to neighbors, and notes and goods sent to other farmers, all arriving the next morning.</summary>
internal interface IPost
{
    /// <summary>Gets the identifier of the villager who carries the post.</summary>
    string Courier { get; }

    /// <summary>Sends what the player holds to a neighbor, who has it the next morning.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player, with the courier.</param>
    /// <param name="villager">The neighbor it is addressed to.</param>
    void Send(ISimContext context, PlayerState player, string villager);

    /// <summary>Sends a note to another farmer, with the whole stack the player holds if any, which reaches them the next morning.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player, with the courier.</param>
    /// <param name="recipient">The identifier of the farmer it is addressed to.</param>
    /// <param name="note">What they write.</param>
    void SendCargo(ISimContext context, PlayerState player, string recipient, string note);

    /// <summary>Delivers everything sent the day before, once the day has turned: a letter of thanks for each present, and the goods and notes for each farmer.</summary>
    /// <param name="context">The game.</param>
    void Deliver(ISimContext context);
}

/// <inheritdoc />
internal sealed class Post(ISocial social) : IPost
{
    /// <summary>Gets the most a farmer may have in the courier's bag at once.</summary>
    private readonly int bagful = 8;

    /// <inheritdoc />
    public string Courier { get; } = "pell";

    /// <inheritdoc />
    public void Send(ISimContext context, PlayerState player, string villager)
    {
        WorldFacts world = context.State.World;

        if (context.Catalog.Villager(villager) is not { } info || !context.State.Villagers.TryGetValue(villager, out VillagerState? state) || !state.Arrived
            || player.Held is not { } item || !context.Catalog.Items[item].CanPost)
        {
            return;
        }

        Relationship bond = player.Relationship(villager);

        if (bond.GiftedToday || bond.GiftsThisWeek >= 2)
        {
            context.Refuse(player, $"{info.Name} has had presents enough from you for now.");
            return;
        }

        if (world.Money < context.Catalog.Postage)
        {
            context.Refuse(player, $"The stamps cost {context.Catalog.Postage}g.");
            return;
        }

        world.Money -= context.Catalog.Postage;
        player.Inventory.Remove(item);
        bond.GiftedToday = true;
        bond.GiftsThisWeek++;
        world.Parcels.Add(new ParcelState { Player = player.Id, Villager = villager, Item = item });
        world.Count("parcels");
        player.Do(PlayerAct.Gifting, 0.6f, item);
        context.Sound("gift", player.Map, player.X, player.Y);
        context.Effect("parcel", player.Map, player.X, player.Y - 1.4f);
        context.Toast(player.Id, $"Your {context.Catalog.Items[item].Name.InSentence} goes to {info.Name} with the morning post.");
    }

    /// <inheritdoc />
    public void SendCargo(ISimContext context, PlayerState player, string recipient, string note)
    {
        WorldFacts world = context.State.World;

        if (recipient == player.Id || !context.State.Players.TryGetValue(recipient, out PlayerState? farmer))
        {
            return;
        }

        string words = note.Trim();
        ItemStack? pack = player.Held is null ? null : player.Inventory[player.Selected];

        if (pack is null && words.Length == 0)
        {
            context.Refuse(player, "There is nothing to send.");
            return;
        }

        // The shop buys no tool, and the courier takes none either: one sent away may be one its farmer cannot replace.
        if (pack is not null && context.Catalog.Items[pack.Item].Kind == ItemKind.Tool)
        {
            context.Refuse(player, "Tools can't be sent.");
            return;
        }

        if (world.Parcels.Count(parcel => parcel.Player == player.Id && parcel.Recipient is not null) >= bagful)
        {
            context.Refuse(player, "The courier's bag is full.");
            return;
        }

        if (pack is not null && world.Money < context.Catalog.Freight)
        {
            context.Refuse(player, $"The courier charges {context.Catalog.Freight}g to carry goods.");
            return;
        }

        string? item = pack?.Item;
        int count = pack?.Count ?? 0;

        if (pack is not null)
        {
            world.Money -= context.Catalog.Freight;
            player.Inventory.Remove(pack.Item, count);
            player.Do(PlayerAct.Gifting, 0.6f, pack.Item);
            context.Sound("gift", player.Map, player.X, player.Y);
            context.Effect("parcel", player.Map, player.X, player.Y - 1.4f);
        }

        world.Parcels.Add(new ParcelState { Player = player.Id, Recipient = recipient, Item = item, Count = Math.Max(count, 1), Note = words });
        world.Count("parcels");
        context.Toast(player.Id, item is null
            ? $"Your note goes to {farmer.Name} with the morning post."
            : $"Your {context.Catalog.Items[item].Name.InSentence}{(count > 1 ? $" x{count}" : "")} goes to {farmer.Name} with the morning post.");
    }

    /// <inheritdoc />
    public void Deliver(ISimContext context)
    {
        WorldFacts world = context.State.World;

        foreach (ParcelState parcel in world.Parcels)
        {
            if (!context.State.Players.TryGetValue(parcel.Player, out PlayerState? sender))
            {
                continue;
            }

            if (parcel.Recipient is not null)
            {
                string text = parcel.Note.Length > 0 ? parcel.Note : "A parcel from me, carried by the courier.";
                world.Letters.Add(new Letter { Id = world.NextId++, From = sender.Name, To = parcel.Recipient, Day = world.Day, Text = text, Gift = parcel.Item, Count = parcel.Count });
                continue;
            }

            if (parcel.Villager is not { } neighbor || parcel.Item is not { } present || context.Catalog.Villager(neighbor) is not { } info)
            {
                continue;
            }

            string name = context.Catalog.Items[present].Name.InSentence;
            int appeal = social.Appeal(context, neighbor, present);

            // A present by post means half what one put into their hands does.
            int worth = appeal / 2 * (info.BornOn(world) ? 3 : 1);
            social.Befriend(sender, neighbor, worth);
            context.State.Villagers[neighbor].Remember($"Day {world.Day}: {sender.Name} sent you {name} by post.");

            string thanks = appeal switch
            {
                >= 80 => info.PostThanks,
                >= 45 => $"Your parcel came this morning. The {name} was kindly thought of, thank you.",
                > 0 => $"A parcel! The {name} arrived safely. Thank you for thinking of me.",
                _ => $"A parcel came with {name} in it. I am sure you meant well.",
            };
            string birthday = info.BornOn(world) && appeal > 0 ? " And on my birthday, too!" : "";
            world.Letters.Add(new Letter { Id = world.NextId++, From = info.Name, To = sender.Id, Day = world.Day, Text = $"Dear {sender.Name}, {thanks}{birthday}" });
        }

        world.Parcels.Clear();
    }
}
