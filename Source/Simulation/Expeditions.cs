namespace Markwardt.TownSim;

/// <summary>The trade runs that carry the settlement's goods abroad.</summary>
internal interface IExpeditions
{
    /// <summary>Loads goods from the players' packs and sends them off along a route.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player sending them.</param>
    /// <param name="route">The identifier of the route.</param>
    void Send(ISimContext context, PlayerState player, string route);

    /// <summary>Brings home a run that is due.</summary>
    /// <param name="context">The game, on the morning of the new day.</param>
    void NewDay(ISimContext context);
}

/// <inheritdoc />
internal sealed class Expeditions : IExpeditions
{
    private readonly string master = "samira";

    /// <inheritdoc />
    public void Send(ISimContext context, PlayerState player, string route)
    {
        WorldFacts world = context.State.World;

        if (context.Catalog.Routes.FirstOrDefault(known => known.Id == route) is not { } info
            || !context.State.Villagers.TryGetValue(master, out VillagerState? leader) || !leader.Arrived)
        {
            return;
        }

        if (world.Expedition is not null)
        {
            context.Refuse(player, "The wagons are already out.");
            return;
        }

        // The sender's own pack is emptied first, and the others make up what is short.
        List<PlayerState> givers = [player, .. context.Active.Where(other => other != player)];

        if (info.Needs.Any(need => givers.Sum(giver => giver.Inventory.CountOf(need.Key)) < need.Value))
        {
            context.Refuse(player, "There is not enough in your packs to fill the wagons.");
            return;
        }

        foreach ((string item, int count) in info.Needs)
        {
            int left = count;

            foreach (PlayerState giver in givers)
            {
                int share = Math.Min(left, giver.Inventory.CountOf(item));
                giver.Inventory.Remove(item, share);
                left -= share;
            }
        }

        world.Expedition = new ExpeditionState { Route = info.Id, Back = world.Day + info.Days };
        context.Sound("horse", player.Map, player.X, player.Y);
        context.Announce($"The wagons set out for {info.Destination}. Expected back {world.Date(world.Expedition.Back)}.");
    }

    /// <inheritdoc />
    public void NewDay(ISimContext context)
    {
        WorldFacts world = context.State.World;

        if (world.Expedition is not { } run || world.Day < run.Back)
        {
            return;
        }

        world.Expedition = null;

        if (context.Catalog.Routes.FirstOrDefault(known => known.Id == run.Route) is not { } info)
        {
            return;
        }

        string find = info.Finds[context.Random.Next(info.Finds.Count)];
        world.Money += info.Pay;
        world.Count("expeditions");
        world.Letters.Add(new Letter
        {
            Id = world.NextId++,
            From = context.Catalog.Villager(master)!.Name,
            Text = $"Back from {info.Destination} with every wheel still on. The goods fetched {info.Pay}g, and this caught my eye on the way.",
            Gift = find,
            Day = world.Day,
        });
        context.Announce($"The wagons are home from {info.Destination}: {info.Pay}g. Check the mail.");
    }
}
