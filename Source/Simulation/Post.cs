namespace Markwardt.TownSim;

/// <summary>Presents sent to neighbors from the mailbox, without walking round to hand them over.</summary>
internal interface IPost
{
    /// <summary>Sends what the player holds to a neighbor, who has it the next morning.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player, at the mailbox.</param>
    /// <param name="villager">The neighbor it is addressed to.</param>
    void Send(ISimContext context, PlayerState player, string villager);

    /// <summary>Delivers everything sent the day before, once the day has turned, each with a letter of thanks.</summary>
    /// <param name="context">The game.</param>
    void Deliver(ISimContext context);
}

/// <inheritdoc />
internal sealed class Post(ISocial social) : IPost
{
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
            context.Toast(player.Id, $"{info.Name} has had presents enough from you for now.");
            return;
        }

        if (world.Money < context.Catalog.Postage)
        {
            context.Toast(player.Id, $"The stamps cost {context.Catalog.Postage}g.");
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
        context.Toast(player.Id, $"Your {context.Catalog.Items[item].Name.ToLowerInvariant()} goes to {info.Name} with the morning post.");
    }

    /// <inheritdoc />
    public void Deliver(ISimContext context)
    {
        WorldFacts world = context.State.World;

        foreach (ParcelState parcel in world.Parcels)
        {
            if (context.Catalog.Villager(parcel.Villager) is not { } info || !context.State.Players.TryGetValue(parcel.Player, out PlayerState? sender))
            {
                continue;
            }

            string name = context.Catalog.Items[parcel.Item].Name.ToLowerInvariant();
            int appeal = social.Appeal(context, parcel.Villager, parcel.Item);

            // A present by post means half what one put into their hands does.
            int worth = appeal / 2 * (info.BornOn(world) ? 3 : 1);
            social.Befriend(sender, parcel.Villager, worth);
            context.State.Villagers[parcel.Villager].Remember($"Day {world.Day}: {sender.Name} sent you {name} by post.");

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
