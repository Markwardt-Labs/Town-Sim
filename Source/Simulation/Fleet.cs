namespace Markwardt.TownSim;

/// <summary>The settlement's ships once the harbor office stands: refits that raise them, trade runs sent out under a villager, and the weekly bounties the chart posts.</summary>
internal interface IFleet
{
    /// <summary>Gets how many refits the ships have had.</summary>
    /// <param name="context">The game.</param>
    /// <returns>The level, from 0.</returns>
    int Level(ISimContext context);

    /// <summary>Gets how many ships can be out at once.</summary>
    /// <param name="context">The game.</param>
    /// <returns>The number.</returns>
    int Berths(ISimContext context);

    /// <summary>Gets the refit that comes next.</summary>
    /// <param name="context">The game.</param>
    /// <returns>The refit, or null when the ships are done.</returns>
    RefitInfo? NextRefit(ISimContext context);

    /// <summary>Gets what is asked for to send a run out.</summary>
    /// <param name="context">The game.</param>
    /// <returns>The gold.</returns>
    int Provisions(ISimContext context);

    /// <summary>Tells why a run to an island cannot be sent just now.</summary>
    /// <param name="context">The game.</param>
    /// <param name="island">The island's identifier.</param>
    /// <returns>The reason, or null when it can.</returns>
    string? Refusal(ISimContext context, string island);

    /// <summary>Refits the ships a level, paid for from the purse and the packs.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who asked.</param>
    void Refit(ISimContext context, PlayerState player);

    /// <summary>Sends a ship out on a trade run, in the care of the cunningest villager who lives here.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who asked.</param>
    /// <param name="island">The island's identifier.</param>
    void Dispatch(ISimContext context, PlayerState player, string island);

    /// <summary>Pays a bounty out to a farmer, when its deed is done and it has not been paid yet.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who claims.</param>
    /// <param name="bounty">The bounty's identifier.</param>
    void Claim(ISimContext context, PlayerState player, string bounty);

    /// <summary>Brings home the ships that are due, and turns the bounties over when a week has gone.</summary>
    /// <param name="context">The game.</param>
    void NewDay(ISimContext context);
}

/// <inheritdoc />
internal sealed class Fleet(ISettlement settlement) : IFleet
{
    /// <inheritdoc />
    public int Level(ISimContext context)
        => context.State.World.Total("ship_level");

    /// <inheritdoc />
    public int Berths(ISimContext context)
        => 1 + (Level(context) / 2);

    /// <inheritdoc />
    public RefitInfo? NextRefit(ISimContext context)
        => context.Catalog.Refits.FirstOrDefault(refit => refit.Level == Level(context) + 1);

    /// <inheritdoc />
    public int Provisions(ISimContext context)
        => 300;

    /// <inheritdoc />
    public string? Refusal(ISimContext context, string island)
    {
        WorldFacts world = context.State.World;

        if (!world.Works.Contains("harbor"))
        {
            return "The harbor office is not built.";
        }

        if (!context.Catalog.Islands.Any(known => known.Id == island) || world.Total("dock_" + island) == 0)
        {
            return "No dock there yet.";
        }

        if (world.Runs.Any(run => run.Island == island))
        {
            return "A ship is out there already.";
        }

        if (world.Runs.Count >= Berths(context))
        {
            return "Every ship is out.";
        }

        if (Crew(context) is null)
        {
            return "Nobody to captain her.";
        }

        return world.Money < Provisions(context) ? $"Provisions are {Provisions(context)}g." : null;
    }

    /// <inheritdoc />
    public void Refit(ISimContext context, PlayerState player)
    {
        if (!context.State.World.Works.Contains("harbor") || NextRefit(context) is not { } refit)
        {
            return;
        }

        if (!settlement.Pay(context, player, refit.Materials, refit.Gold))
        {
            context.Toast(player.Id, $"A refit takes {settlement.Price(context, refit.Materials, refit.Gold)}.");
            return;
        }

        context.State.World.Count("ship_level");
        context.State.World.Count("refits");
        context.Announce($"The ships are refitted: level {Level(context)}.");
        context.Sound("build", player.Map, player.X, player.Y);
    }

    /// <inheritdoc />
    public void Dispatch(ISimContext context, PlayerState player, string island)
    {
        if (Refusal(context, island) is { } reason)
        {
            context.Toast(player.Id, reason);
            return;
        }

        string crew = Crew(context)!;
        context.State.World.Money -= Provisions(context);
        context.State.World.Runs.Add(new ShipRun { Island = island, Crew = crew, Back = context.State.World.Day + 2 });
        context.Toast(player.Id, $"{context.Catalog.Villager(crew)!.Name} sails for {context.Catalog.Islands.First(known => known.Id == island).Name}");
        context.Sound("splash", player.Map, player.X, player.Y);
    }

    /// <inheritdoc />
    public void Claim(ISimContext context, PlayerState player, string bounty)
    {
        if (context.State.World.Posted(context.Catalog).FirstOrDefault(known => known.Id == bounty) is not { } posted || context.State.World.Paid(posted) || context.State.World.Progress(posted) < posted.Goal)
        {
            return;
        }

        WorldFacts world = context.State.World;
        world.Count("bp_" + posted.Id, world.Week + 1 - world.Total("bp_" + posted.Id));
        int gold = posted.Gold * (player.Perks.Contains("wardenpride") ? 6 : 5) / 5;
        world.Money += gold;
        world.Count("bounties");

        if (posted.Item is { } item)
        {
            context.Give(player, item, posted.Count);
        }

        context.Toast(player.Id, $"Bounty paid: {gold}g");
        context.Sound("coin", player.Map, player.X, player.Y);
    }

    /// <inheritdoc />
    public void NewDay(ISimContext context)
    {
        WorldFacts world = context.State.World;
        int turn = world.Week + 1;

        if (world.Total("bounty_week") != turn)
        {
            world.Count("bounty_week", turn - world.Total("bounty_week"));

            foreach (BountyInfo bounty in context.Catalog.Bounties)
            {
                world.Count("bm_" + bounty.Id, world.Total(bounty.Total) - world.Total("bm_" + bounty.Id));
            }
        }

        foreach (ShipRun run in world.Runs.Where(run => run.Back <= world.Day).ToList())
        {
            world.Runs.Remove(run);
            Land(context, run);
        }
    }

    // The cunningest villager who lives here and is not already at sea.
    private string? Crew(ISimContext context)
        => context.Catalog.Villagers
            .Where(villager => context.State.Villagers[villager.Id].Arrived && context.State.World.Runs.All(run => run.Crew != villager.Id))
            .OrderByDescending(villager => villager.Cunning)
            .Select(villager => villager.Id)
            .FirstOrDefault();

    private void Land(ISimContext context, ShipRun run)
    {
        WorldFacts world = context.State.World;
        IslandInfo island = context.Catalog.Islands.First(known => known.Id == run.Island);
        VillagerInfo crew = context.Catalog.Villager(run.Crew)!;
        int level = Level(context);
        int money = (400 + (200 * level)) * (50 + crew.Cunning) / 100 + context.Random.Next(0, 300);
        world.Money += money;
        world.Count("runs");
        List<string> goods = [.. island.Loot];
        int hauls = 1 + level;
        string[] hauled = [.. Enumerable.Range(0, hauls).Select(_ => goods[context.Random.Next(goods.Count)])];

        foreach (IGrouping<string, string> haul in hauled.GroupBy(item => item))
        {
            world.Letters.Add(new Letter { Id = world.NextId++, From = crew.Name, Text = $"The ship is back from {island.Name}: {money}g in trade, and a share of what we hauled.", Gift = haul.Key, Count = haul.Count(), Day = world.Day });
        }

        context.State.Villagers[run.Crew].Remember($"Day {world.Day}: I brought the ship home from {island.Name}.");
        context.Announce($"The ship is home from {island.Name} with {money}g.");
    }
}

/// <summary>Questions the weekly bounties ask of the world.</summary>
internal static class FleetExtensions
{
    extension(WorldFacts world)
    {
        /// <summary>Gets the week's bounties, which are the same for everyone through the week.</summary>
        /// <param name="catalog">The content.</param>
        /// <returns>Three bounties.</returns>
        public IReadOnlyList<BountyInfo> Posted(ICatalog catalog)
        {
            Random random = new(unchecked((world.Seed * 31) + world.Week));
            return [.. catalog.Bounties.OrderBy(_ => random.Next()).Take(3)];
        }

        /// <summary>Gets how much of a bounty's deed has been done this week.</summary>
        /// <param name="bounty">The bounty.</param>
        /// <returns>The count, never more than the goal.</returns>
        public int Progress(BountyInfo bounty)
            => Math.Clamp(world.Total(bounty.Total) - world.Total("bm_" + bounty.Id), 0, bounty.Goal);

        /// <summary>Tells whether a bounty has been paid out this week.</summary>
        /// <param name="bounty">The bounty.</param>
        /// <returns>True when it has.</returns>
        public bool Paid(BountyInfo bounty)
            => world.Total("bp_" + bounty.Id) == world.Week + 1;
    }
}
