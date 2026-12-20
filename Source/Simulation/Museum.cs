namespace Markwardt.TownSim;

/// <summary>The scholar's collection of gems and relics, which pays as it fills.</summary>
internal interface IMuseum
{
    /// <summary>Gives a gem or relic from a slot to the collection.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The giver.</param>
    /// <param name="slot">The slot.</param>
    void Donate(ISimContext context, PlayerState player, int slot);
}

/// <inheritdoc />
internal sealed class Museum(ISocial social) : IMuseum
{
    /// <inheritdoc />
    public void Donate(ISimContext context, PlayerState player, int slot)
    {
        WorldFacts world = context.State.World;

        if (!context.State.Villagers["cassius"].Arrived || slot < 0 || slot >= player.Inventory.Count || player.Inventory[slot] is not { } stack
            || !context.Catalog.Collectibles.Contains(stack.Item) || !world.Collection.Add(stack.Item))
        {
            return;
        }

        string given = stack.Item;
        string name = context.Catalog.Items[stack.Item].Name;
        stack.Count--;

        if (stack.Count == 0)
        {
            player.Inventory[slot] = null;
        }

        social.Befriend(player, "cassius", 100);
        context.Sound("gift", player.Map, player.X, player.Y);
        context.Announce($"{player.Name} added the {name.ToLowerInvariant()} to the collection ({world.Collection.Count}/{context.Catalog.Collectibles.Count}).");
        bool complete = world.Collection.Count == context.Catalog.Collectibles.Count;

        // The academy pays for a whole collection once, however it may grow afterwards.
        int reward = complete ? world.Total("collection_paid") > 0 ? 0 : 5000 : world.Collection.Count % 3 == 0 ? world.Collection.Count * 250 : 0;

        if (complete && reward > 0)
        {
            world.Count("collection_paid");
        }

        if (reward > 0)
        {
            world.Money += reward;
            context.Announce(reward == 5000 ? $"The collection is complete! A grateful academy sends {reward}g." : $"A patron admires the collection and sends {reward}g.");
        }

        foreach (CollectionSet set in context.Catalog.CollectionSets.Where(found => found.Items.Contains(given) && found.Items.All(world.Collection.Contains) && world.Total("set_" + found.Id) == 0))
        {
            world.Count("set_" + set.Id);
            world.Count("sets");
            world.Money += set.Money;

            if (set.Reward is { } prize)
            {
                context.Give(player, prize, set.RewardCount);
            }

            context.Events.Add(new SimEvent { Kind = SimEventKind.Learned, Player = player.Id, Text = "Set Completed" });
            context.Announce($"{set.Name} is complete, and the academy sends {set.Money}g. {set.Line}");
        }
    }
}
